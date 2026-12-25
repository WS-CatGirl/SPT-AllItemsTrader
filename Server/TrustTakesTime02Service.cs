using System;
using System.Collections.Generic;
using System.Linq;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Quests;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Utils.Json;

namespace FurinaTrader.Server;

/// <summary>
/// Registers the third mainline quest, "Trust Takes Time - 02". It is a pure
/// combat quest: no sidecar, no FiR snapshot, no handover guard and no trader
/// unlock. Native SPT owns kill counters, one-time rewards and visibility once
/// this service and its visibility patch are registered.
/// </summary>
internal sealed class TrustTakesTime02Service
{
    private static readonly MongoId QuestKey = new(TrustTakesTime02Rules.QuestId);
    private static readonly MongoId PrerequisiteKey = new(TrustTakesTime02Rules.PrerequisiteQuestId);
    private static readonly MongoId FurinaId = new(TrustTakesTime02Rules.FurinaTraderId);

    private readonly ISptLogger<ModEntry> _logger;
    private readonly TemplateTable _templateTable;
    private readonly ProfileHelper _profileHelper;

    public TrustTakesTime02Service(
        ISptLogger<ModEntry> logger,
        TemplateTable templateTable,
        ProfileHelper profileHelper)
    {
        _logger = logger;
        _templateTable = templateTable;
        _profileHelper = profileHelper;
    }

    public bool Registered { get; private set; }

    public int FirearmTemplateCount { get; private set; }

    public bool Register()
    {
        if (Registered)
        {
            return true;
        }

        if (_templateTable.Quests.ContainsKey(QuestKey))
        {
            _logger.Warning(
                $"[Furina-Trader] Quest id {QuestKey} already exists; Trust Takes Time - 02 was not registered.",
                null);
            return false;
        }

        var firearms = CollectFirearms();
        if (firearms.Count == 0)
        {
            _logger.Warning(
                "[Furina-Trader] Trust Takes Time - 02 was not registered because no firearm root templates were found.",
                null);
            return false;
        }

        _templateTable.Quests[QuestKey] = BuildQuest(firearms);
        FirearmTemplateCount = firearms.Count;
        Registered = true;
        _logger.Info(
            $"[Furina-Trader] Registered Trust Takes Time - 02 ({QuestKey}): prerequisite={TrustTakesTime02Rules.PrerequisiteQuestId}, "
            + $"firearm templates={firearms.Count}; Scav/PMC kills require firearms, Killa/Tagilla kills allow any weapon or method, no map restriction and no trader unlock.",
            null);
        return true;
    }

    public List<Quest>? FilterClientQuests(MongoId sessionId, List<Quest>? quests)
    {
        if (!Registered || quests is null || quests.Count == 0)
        {
            return quests;
        }

        try
        {
            var pmc = _profileHelper.GetPmcProfile(sessionId);
            var prerequisiteStatus = pmc?.Quests?
                .FirstOrDefault(quest => quest is not null && quest.QId.Equals(PrerequisiteKey))?
                .Status;
            if (TrustTakesTime02Rules.IsPrerequisiteSatisfied((int?)prerequisiteStatus))
            {
                return quests;
            }

            var filtered = quests
                .Where(quest => quest is null || !quest.Id.Equals(QuestKey))
                .ToList();
            return filtered.Count == quests.Count ? quests : filtered;
        }
        catch (Exception ex)
        {
            _logger.Error(
                "[Furina-Trader] Trust Takes Time - 02 visibility filter failed; returning the native quest list. " + ex.Message,
                ex);
            return quests;
        }
    }

    private List<string> CollectFirearms()
    {
        return FirearmTemplateScanner.Collect(_templateTable);
    }

    private static Quest BuildQuest(IReadOnlyList<string> firearms)
    {
        var questKey = TrustTakesTime02Rules.QuestId;
        var startConditions = new List<QuestCondition>
        {
            new()
            {
                Id = LocalId(2500),
                Index = 0,
                ConditionType = "Quest",
                Target = new ListOrT<string>(null!, TrustTakesTime02Rules.PrerequisiteQuestId),
                Status = new HashSet<QuestStatusEnum> { QuestStatusEnum.Success },
                AvailableAfter = 0,
                Dispersion = 0,
                DynamicLocale = false,
                GlobalQuestCounterId = string.Empty,
                ParentId = string.Empty,
                VisibilityConditions = new List<VisibilityCondition>(),
            },
        };

        var finishConditions = new List<QuestCondition>
        {
            BuildKillCondition(
                0,
                2510,
                "Savage",
                Array.Empty<string>(),
                TrustTakesTime02Rules.ScavKills,
                restrictToFirearms: true,
                firearms),
            BuildKillCondition(
                1,
                2520,
                "AnyPmc",
                Array.Empty<string>(),
                TrustTakesTime02Rules.PmcKills,
                restrictToFirearms: true,
                firearms),
            BuildKillCondition(
                2,
                2530,
                "Savage",
                new[] { TrustTakesTime02Rules.KillaRole },
                TrustTakesTime02Rules.KillaKills,
                restrictToFirearms: false,
                firearms),
            BuildKillCondition(
                3,
                2540,
                "Savage",
                new[] { TrustTakesTime02Rules.TagillaRole },
                TrustTakesTime02Rules.TagillaKills,
                restrictToFirearms: false,
                firearms),
        };

        var successRewards = new List<Reward>
        {
            BuildItemReward(2700, 2800, TrustTakesTime02Rules.RoubleTemplateId, TrustTakesTime02Rules.RewardRoubles, TrustTakesTime02Rules.RewardRoubles),
            new()
            {
                Id = LocalId(2701),
                Type = RewardType.Experience,
                Value = TrustTakesTime02Rules.RewardExperience,
                IsHidden = false,
                Unknown = false,
                IsEncoded = false,
                GameMode = new[] { "regular", "pve" },
                AvailableInGameEditions = new HashSet<string>(),
            },
            new()
            {
                Id = LocalId(2702),
                Type = RewardType.TraderStanding,
                Value = TrustTakesTime02Rules.RewardStanding,
                Target = TrustTakesTime02Rules.FurinaTraderId,
                IsHidden = false,
                Unknown = false,
                GameMode = new[] { "regular", "pve" },
                AvailableInGameEditions = new HashSet<string>(),
            },
            BuildItemReward(2710, 2810, TrustTakesTime02Rules.PosterTemplateId, 1d, TrustTakesTime02Rules.RewardPosterCount),
            BuildItemReward(2711, 2811, TrustTakesTime02Rules.KillaDollTemplateId, 1d, TrustTakesTime02Rules.RewardKillaDollCount),
            BuildItemReward(2712, 2812, TrustTakesTime02Rules.TagillaDollTemplateId, 1d, TrustTakesTime02Rules.RewardTagillaDollCount),
        };

        for (var i = 0; i < TrustTakesTime02Rules.RewardGrizzlyCount; i++)
        {
            successRewards.Add(BuildItemReward(2713 + i, 2813 + i, TrustTakesTime02Rules.GrizzlyTemplateId, 1d, 1));
        }

        for (var i = 0; i < TrustTakesTime02Rules.RewardEtgCount; i++)
        {
            successRewards.Add(BuildItemReward(2716 + i, 2816 + i, TrustTakesTime02Rules.EtgChangeTemplateId, 1d, 1));
        }

        return new Quest
        {
            Id = QuestKey,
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
            RankingModes = new List<string>(),
            ArenaLocations = new List<string>(),
            Restartable = false,
            CanShowNotificationsInGame = true,
            InstantComplete = false,
            SecretQuest = false,
            IsKey = false,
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
        bool restrictToFirearms,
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
                        // SPT only requires a weapon match when this set
                        // is present. Omitting it (null) leaves Killa/Tagilla
                        // kills open to any weapon or method; Scav/PMC keep
                        // the live firearm template set from First Contact.
                        Weapon = restrictToFirearms
                            ? new HashSet<string>(firearms, StringComparer.OrdinalIgnoreCase)
                            : null,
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

    private static MongoId LocalId(int suffix) => new(TrustTakesTime02Rules.LocalId(suffix));
}
