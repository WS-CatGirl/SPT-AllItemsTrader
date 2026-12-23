using System;
using System.Collections.Generic;
using System.Linq;
using FurinaTrader.Shared;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Traders;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Match;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Services.Commerce;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Utils.Json;

namespace FurinaTrader.Server;

/// <summary>
/// Registers "First Contact" in the live quest template table and owns the two
/// narrow pieces of runtime state the task needs:
///   * unlock Furina once, after a Reserve raid that killed Glukhar and ended
///     in a successful extraction;
///   * hide our quests while their trader is still locked.
/// Quest progress and one-time rewards remain native SPT quest/profile state
/// and are not duplicated in a custom profile file.
/// Completing First Contact deliberately does not unlock any further trader.
/// </summary>
internal sealed class FirstContactService
{
    private static readonly MongoId FurinaId = new(FurinaConstants.FurinaTraderId);
    private static readonly MongoId QuestId = new(FirstContactRules.QuestId);

    private static readonly HashSet<MongoId> OurTraderIds =
        new(TraderDefinitions.All.Select(definition => definition.Id));

    private readonly ISptLogger<ModEntry> _logger;
    private readonly TemplateTable _templateTable;
    private readonly TraderHelper _traderHelper;
    private readonly ProfileHelper _profileHelper;
    private readonly MailSendService _mailSendService;

    public FirstContactService(
        ISptLogger<ModEntry> logger,
        TemplateTable templateTable,
        TraderHelper traderHelper,
        ProfileHelper profileHelper,
        MailSendService mailSendService)
    {
        _logger = logger;
        _templateTable = templateTable;
        _traderHelper = traderHelper;
        _profileHelper = profileHelper;
        _mailSendService = mailSendService;
    }

    public bool Registered { get; private set; }

    public int FirearmTemplateCount { get; private set; }

    public bool Register()
    {
        if (Registered)
        {
            return true;
        }

        if (_templateTable.Quests.ContainsKey(QuestId))
        {
            _logger.Warning(
                $"[Furina-Trader] Quest id {QuestId} already exists; First Contact was not registered.",
                null);
            return false;
        }

        var firearms = CollectFirearms();
        if (firearms.Count == 0)
        {
            _logger.Warning(
                "[Furina-Trader] First Contact was not registered because no firearm root templates were found.",
                null);
            return false;
        }

        _templateTable.Quests[QuestId] = BuildQuest(firearms);
        FirearmTemplateCount = firearms.Count;
        Registered = true;
        _logger.Info(
            $"[Furina-Trader] Registered First Contact ({QuestId}): trader=Furina, firearm templates={firearms.Count}, "
            + "success rewards include no TraderUnlock; completing it unlocks no other trader.",
            null);
        return true;
    }

    /// <summary>
    /// Called from a Harmony postfix after SPT handled the PMC raid result. The
    /// exit enum is checked by value because only SURVIVED, RUNNER and TRANSIT
    /// are successful extractions. The profile and the native quest state are
    /// the source of truth, so no extra save file is written.
    /// </summary>
    public bool TryUnlockAfterRaid(
        MongoId sessionId,
        SptProfile? profile,
        EndLocalRaidRequestData? request,
        string? locationName)
    {
        if (!Registered)
        {
            return false;
        }

        try
        {
            var pmc = profile?.CharacterData?.PmcData;
            if (pmc is null)
            {
                return false;
            }

            var alreadyUnlocked =
                pmc.TradersInfo is not null &&
                pmc.TradersInfo.TryGetValue(FurinaId, out var furinaInfo) &&
                furinaInfo?.Unlocked == true;

            var exitStatus = request?.Results?.Result is ExitStatus status ? (int)status : (int?)null;
            var victims = request?.Results?.Profile?.Stats?.Eft?.Victims;
            var victimFacts = victims?
                .Select(victim => victim is null
                    ? ((string?)null, (string?)null)
                    : ((string?)victim.Role, (string?)victim.Name))
                .ToList();

            if (!FirstContactRules.ShouldUnlockAfterRaid(
                    locationName,
                    exitStatus,
                    victimFacts,
                    alreadyUnlocked))
            {
                return false;
            }

            if (pmc.TradersInfo is null || !pmc.TradersInfo.ContainsKey(FurinaId))
            {
                _traderHelper.ResetTrader(sessionId, FurinaId);
            }

            _traderHelper.SetTraderUnlockedState(FurinaId, true, sessionId);
            _logger.Info(
                "[Furina-Trader] First Contact triggered: Reserve + Glukhar + successful exit; Furina is now unlocked. "
                + "The quest is available for the player to accept.",
                null);
            TrySendContactMessage(sessionId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(
                "[Furina-Trader] First Contact trigger failed; the raid result and normal traders are left intact. "
                + ex.Message,
                ex);
            return false;
        }
    }

    /// <summary>
    /// Leaves a localized, attachment-free private message in Furina's native
    /// dialogue after the one-time unlock. A message failure is logged as a
    /// warning only: the unlock and the native raid settlement stay intact.
    /// </summary>
    private void TrySendContactMessage(MongoId sessionId)
    {
        try
        {
            _mailSendService.SendLocalisedNpcMessageToPlayer(
                sessionId,
                FurinaId,
                MessageType.NpcTraderMessage,
                FirstContactRules.MessageLocaleKey,
                null);
            _logger.Info(
                "[Furina-Trader] First Contact message queued in Furina's dialog; the quest is not auto-accepted.",
                null);
        }
        catch (Exception ex)
        {
            _logger.Warning(
                "[Furina-Trader] Furina is unlocked, but the First Contact message could not be queued; "
                + "the raid settlement is unaffected. " + ex.Message,
                null);
        }
    }

    /// <summary>
    /// Removes our quests from a client's quest list while their issuing
    /// trader is not explicitly unlocked. Native quests are returned unchanged.
    /// </summary>
    public List<Quest>? FilterClientQuests(MongoId sessionId, List<Quest>? quests)
    {
        if (!Registered || quests is null || quests.Count == 0)
        {
            return quests;
        }

        try
        {
            var tradersInfo = _profileHelper.GetPmcProfile(sessionId)?.TradersInfo;
            var filtered = quests.Where(quest =>
            {
                if (quest is null || !OurTraderIds.Contains(quest.TraderId))
                {
                    return true;
                }

                return tradersInfo is not null &&
                       tradersInfo.TryGetValue(quest.TraderId, out var info) &&
                       info?.Unlocked == true;
            }).ToList();

            return filtered.Count == quests.Count ? quests : filtered;
        }
        catch (Exception ex)
        {
            // Never hide the whole quest list because of a mod-side failure.
            _logger.Error(
                "[Furina-Trader] First Contact visibility filter failed; returning the native quest list. "
                + ex.Message,
                ex);
            return quests;
        }
    }

    private List<string> CollectFirearms()
    {
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in _templateTable.Items)
        {
            var item = pair.Value;
            if (item is null ||
                !FirstContactRules.IsFirearmTemplate(item.Type, item.Properties?.WeapClass))
            {
                continue;
            }

            var id = pair.Key.ToString();
            if (!string.IsNullOrWhiteSpace(id))
            {
                ids.Add(id);
            }
        }

        return ids.OrderBy(id => id, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static Quest BuildQuest(IReadOnlyList<string> firearms)
    {
        var zhEnFallbackName = "First Contact";
        var questKey = FirstContactRules.QuestId;

        var startConditions = new List<QuestCondition>
        {
            new()
            {
                Id = LocalId(100),
                ConditionType = "Level",
                CompareMethod = ">=",
                Value = 1d,
                DynamicLocale = false,
            },
        };

        var finishConditions = new List<QuestCondition>
        {
            BuildKillCondition(0, 110, "Savage", Array.Empty<string>(), FirstContactRules.ScavKills, firearms),
            BuildKillCondition(1, 120, "AnyPmc", Array.Empty<string>(), FirstContactRules.PmcKills, firearms),
            BuildKillCondition(
                2,
                130,
                "Savage",
                FirstContactRules.BossRoles,
                FirstContactRules.BossKills,
                firearms),
        };

        var successRewards = new List<Reward>
        {
            BuildItemReward(
                200,
                300,
                FirstContactRules.RoubleTemplateId,
                FirstContactRules.RewardRoubles,
                FirstContactRules.RewardRoubles),
            new()
            {
                Id = LocalId(201),
                Type = RewardType.Experience,
                Value = FirstContactRules.RewardExperience,
                IsHidden = false,
                Unknown = false,
                IsEncoded = false,
                GameMode = new[] { "regular", "pve" },
                AvailableInGameEditions = new HashSet<string>(),
            },
            new()
            {
                Id = LocalId(202),
                Type = RewardType.TraderStanding,
                Value = FirstContactRules.RewardStanding,
                Target = FurinaId.ToString(),
                IsHidden = false,
                Unknown = false,
                GameMode = new[] { "regular", "pve" },
                AvailableInGameEditions = new HashSet<string>(),
            },
        };

        for (var i = 0; i < FirstContactRules.RewardAfakCount; i++)
        {
            var rewardId = 210 + i;
            var itemId = 310 + i;
            successRewards.Add(BuildItemReward(
                rewardId,
                itemId,
                FirstContactRules.AfakTemplateId,
                1,
                1));
        }

        for (var i = 0; i < FirstContactRules.RewardPropitalCount; i++)
        {
            var rewardId = 220 + i;
            var itemId = 320 + i;
            successRewards.Add(BuildItemReward(
                rewardId,
                itemId,
                FirstContactRules.PropitalTemplateId,
                1,
                1));
        }

        // Completing First Contact deliberately awards no TraderUnlock. Later
        // mainline quests will decide how the other traders become available.

        return new Quest
        {
            Id = QuestId,
            QuestName = zhEnFallbackName,
            Name = questKey + " name",
            Description = questKey + " description",
            Note = questKey + " note",
            AcceptPlayerMessage = questKey + " acceptPlayerMessage",
            StartedMessageText = questKey + " startedMessageText",
            SuccessMessageText = questKey + " successMessageText",
            DeclinePlayerMessage = questKey + " declinePlayerMessage",
            CompletePlayerMessage = questKey + " completePlayerMessage",
            ChangeQuestMessageText = questKey + " changeQuestMessageText",
            FailMessageText = questKey + " failMessageText",
            TraderId = FurinaId,
            Location = "any",
            Image = FirstContactRules.QuestImage,
            Type = QuestTypeEnum.Elimination,
            Side = "Pmc",
            AcceptanceAndFinishingSource = "eft",
            ProgressSource = "eft",
            GameModes = new List<string> { "regular", "pve" },
            Restartable = false,
            CanShowNotificationsInGame = true,
            InstantComplete = false,
            SecretQuest = false,
            IsKey = false,
            KeyQuest = false,
            Status = 0,
            // Do not add empty "Started" or "Success" condition lists here.
            // The client treats an empty condition bucket as already satisfied
            // and advances the quest state without sending an accept request.
            Conditions = new QuestConditionTypes
            {
                AvailableForStart = startConditions,
                AvailableForFinish = finishConditions,
                Fail = new List<QuestCondition>(),
            },
            Rewards = new Dictionary<string, List<Reward>>
            {
                ["Success"] = successRewards,
                ["Started"] = new List<Reward>(),
                ["Fail"] = new List<Reward>(),
            },
        };
    }

    private static QuestCondition BuildKillCondition(
        int index,
        int idBase,
        string target,
        IReadOnlyList<string> savageRoles,
        int requiredCount,
        IReadOnlyList<string> firearms)
    {
        return new QuestCondition
        {
            Id = LocalId(idBase),
            Index = index,
            ConditionType = "CounterCreator",
            Type = "Elimination",
            CompareMethod = ">=",
            Value = requiredCount,
            DynamicLocale = false,
            GlobalQuestCounterId = string.Empty,
            ParentId = string.Empty,
            OneSessionOnly = false,
            IsResetOnConditionFailed = false,
            DoNotResetIfCounterCompleted = false,
            IsNecessary = false,
            Counter = new QuestConditionCounter
            {
                Id = LocalId(idBase + 1).ToString(),
                Conditions = new List<QuestConditionCounterCondition>
                {
                    new()
                    {
                        Id = LocalId(idBase + 2),
                        ConditionType = "Kills",
                        CompareMethod = ">=",
                        Value = 1,
                        Target = new ListOrT<string>(null!, target),
                        Weapon = new HashSet<string>(firearms, StringComparer.OrdinalIgnoreCase),
                        SavageRole = savageRoles.ToList(),
                        DynamicLocale = false,
                        ResetOnSessionEnd = false,
                    },
                },
            },
        };
    }

    private static Reward BuildItemReward(
        int rewardId,
        int itemId,
        string templateId,
        double value,
        int stackCount)
    {
        var rootItemId = LocalId(itemId);
        return new Reward
        {
            Id = LocalId(rewardId),
            Type = RewardType.Item,
            Target = rootItemId.ToString(),
            Value = value,
            FindInRaid = false,
            IsHidden = false,
            Unknown = false,
            IsEncoded = false,
            GameMode = new[] { "regular", "pve" },
            AvailableInGameEditions = new HashSet<string>(),
            Items = new List<Item>
            {
                new()
                {
                    Id = rootItemId,
                    Template = new MongoId(templateId),
                    Upd = new Upd
                    {
                        StackObjectsCount = stackCount,
                        SpawnedInSession = false,
                    },
                },
            },
        };
    }

    private static MongoId LocalId(int suffix) => new(FirstContactRules.LocalId(suffix));
}
