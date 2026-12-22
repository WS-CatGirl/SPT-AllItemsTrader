using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using FurinaTrader.Shared;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Traders;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Match;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Eft.Quests;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Utils.Json;

namespace FurinaTrader.Server;

/// <summary>
/// Registers the second mainline quest, "Trust Takes Time - 01", and owns the
/// server-authoritative FiR provenance for its handover conditions. Native SPT
/// remains responsible for kill counters, handover counts and one-time rewards.
/// </summary>
internal sealed class TrustTakesTimeService
{
    private static readonly MongoId QuestKey = new(TrustTakesTimeRules.QuestId);
    private static readonly MongoId PrerequisiteKey = new(TrustTakesTimeRules.PrerequisiteQuestId);
    private static readonly MongoId FurinaId = new(TrustTakesTimeRules.FurinaTraderId);

    private readonly ISptLogger<ModEntry> _logger;
    private readonly TemplateTable _templateTable;
    private readonly TraderHelper _traderHelper;
    private readonly ProfileHelper _profileHelper;
    private readonly EventOutputHolder _eventOutputHolder;
    private readonly HttpResponseUtil _httpResponseUtil;
    private readonly TrustTakesTimeStore _store;
    private readonly ConcurrentDictionary<string, Dictionary<string, int>> _pendingSnapshots = new(StringComparer.Ordinal);

    public TrustTakesTimeService(
        ISptLogger<ModEntry> logger,
        TemplateTable templateTable,
        TraderHelper traderHelper,
        ProfileHelper profileHelper,
        EventOutputHolder eventOutputHolder,
        HttpResponseUtil httpResponseUtil,
        TrustTakesTimeStore? store = null)
    {
        _logger = logger;
        _templateTable = templateTable;
        _traderHelper = traderHelper;
        _profileHelper = profileHelper;
        _eventOutputHolder = eventOutputHolder;
        _httpResponseUtil = httpResponseUtil;
        _store = store ?? new TrustTakesTimeStore(logWarning: message => _logger.Warning("[Furina-Trader] " + message, null));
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
                $"[Furina-Trader] Quest id {QuestKey} already exists; Trust Takes Time - 01 was not registered.",
                null);
            return false;
        }

        var firearms = CollectFirearms();
        if (firearms.Count == 0)
        {
            _logger.Warning(
                "[Furina-Trader] Trust Takes Time - 01 was not registered because no firearm root templates were found.",
                null);
            return false;
        }

        _templateTable.Quests[QuestKey] = BuildQuest(firearms);
        FirearmTemplateCount = firearms.Count;
        Registered = true;
        _logger.Info(
            $"[Furina-Trader] Registered Trust Takes Time - 01 ({QuestKey}): prerequisite={TrustTakesTimeRules.PrerequisiteQuestId}, "
            + $"firearm templates={firearms.Count}, kills require Reserve and a firearm; handovers require post-accept Customs FiR provenance.",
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
            var firstContactStatus = pmc?.Quests?
                .FirstOrDefault(quest => quest is not null && quest.QId.Equals(PrerequisiteKey))?
                .Status;
            if (TrustTakesTimeRules.IsPrerequisiteSatisfied((int?)firstContactStatus))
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
                "[Furina-Trader] Trust Takes Time - 01 visibility filter failed; returning the native quest list. " + ex.Message,
                ex);
            return quests;
        }
    }

    /// <summary>Called from a Harmony prefix before native PMC raid settlement.</summary>
    public void TrySnapshotBeforeRaid(MongoId sessionId, SptProfile? profile, EndLocalRaidRequestData? request)
    {
        if (!Registered)
        {
            return;
        }

        try
        {
            var pmc = profile?.CharacterData?.PmcData;
            if (pmc?.Inventory?.Items is null)
            {
                return;
            }

            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var requirement in TrustTakesTimeRules.HandoverItems)
            {
                counts[requirement.TemplateId] = CountFiRQuantities(pmc.Inventory.Items, requirement.TemplateId);
            }

            _pendingSnapshots[Key(sessionId)] = counts;
        }
        catch (Exception ex)
        {
            _logger.Error(
                "[Furina-Trader] Trust Takes Time - 01 pre-raid snapshot failed; native settlement continues. " + ex.Message,
                ex);
        }
    }

    /// <summary>
    /// Called from a Harmony postfix after native PMC raid settlement. Counts the
    /// quantity delta of FiR handover items on a successful non-death Customs
    /// settlement while the quest is active, then persists cumulative provenance.
    /// </summary>
    public void ApplyAfterRaid(
        MongoId sessionId,
        SptProfile? profile,
        bool isDead,
        EndLocalRaidRequestData? request,
        string? locationName)
    {
        if (!Registered)
        {
            return;
        }

        try
        {
            var profileKey = Key(sessionId);
            _pendingSnapshots.TryRemove(profileKey, out var preQuantities);
            if (preQuantities is null)
            {
                return;
            }

            var pmc = profile?.CharacterData?.PmcData;
            if (pmc?.Inventory?.Items is null || pmc.Quests is null)
            {
                return;
            }

            var exitStatus = request?.Results?.Result is ExitStatus status ? (int)status : (int?)null;
            var questActive = pmc.Quests.Any(quest =>
                quest is not null && quest.QId.Equals(QuestKey) && TrustTakesTimeRules.IsActiveStatus((int?)quest.Status));
            if (!TrustTakesTimeRules.ShouldCountQualifiedItems(isDead, exitStatus, locationName, questActive))
            {
                return;
            }

            var progress = _store.Load(profileKey);
            var changed = false;
            foreach (var requirement in TrustTakesTimeRules.HandoverItems)
            {
                var pre = preQuantities.TryGetValue(requirement.TemplateId, out var preCount) ? preCount : 0;
                var post = CountFiRQuantities(pmc.Inventory.Items, requirement.TemplateId);
                var delta = TrustTakesTimeRules.QualifiedDelta(pre, post);
                if (delta <= 0)
                {
                    continue;
                }

                progress.QualifiedCounts.TryGetValue(requirement.TemplateId, out var existing);
                progress.QualifiedCounts[requirement.TemplateId] = TrustTakesTimeRules.AccumulateQualified(existing, pre, post);
                changed = true;
            }

            if (changed)
            {
                _store.Save(profileKey, progress);
                _logger.Info(
                    "[Furina-Trader] Trust Takes Time - 01: qualified Customs FiR provenance updated after successful settlement.",
                    null);
            }
        }
        catch (Exception ex)
        {
            _logger.Error(
                "[Furina-Trader] Trust Takes Time - 01 post-raid provenance update failed; native settlement continues. " + ex.Message,
                ex);
        }
    }

    public bool AllowHandover(PmcData? pmcData, HandoverQuestRequestData? request, MongoId sessionId, out string error)
    {
        error = string.Empty;
        var inventoryItems = pmcData?.Inventory?.Items;
        var inventoryList = inventoryItems?.Where(item => item is not null).ToList() ?? new List<Item>();
        var quest = pmcData?.Quests?.FirstOrDefault(q => q is not null && q.QId.Equals(QuestKey));
        var questActive = TrustTakesTimeRules.IsActiveStatus(quest is null ? null : (int?)quest.Status);

        if (request?.Items is null || request.Items.Count == 0)
        {
            error = VerdictMessage(TrustTakesTimeRules.EvaluateHandover(true, request?.ConditionId.ToString(), questActive, 0, 0, 0));
            return false;
        }

        var conditionId = request.ConditionId.ToString();
        if (!TrustTakesTimeRules.TryGetHandoverRequirement(conditionId, out var requirement))
        {
            error = VerdictMessage(TrustTakesTimeRules.EvaluateHandover(true, conditionId, questActive, 0, 0, 0));
            return false;
        }

        var requestedById = new Dictionary<string, int>(StringComparer.Ordinal);
        var requestedTotal = 0;
        foreach (var line in request.Items)
        {
            if (line is null)
            {
                error = VerdictMessage(HandoverVerdict.InvalidQuantity);
                return false;
            }

            var count = line.Count ?? 0d;
            if (count <= 0d || count != Math.Floor(count) || count > int.MaxValue)
            {
                error = VerdictMessage(HandoverVerdict.InvalidQuantity);
                return false;
            }

            var lineId = line.Id.ToString();
            var item = inventoryList.FirstOrDefault(candidate => candidate.Id.Equals(line.Id));
            if (item is null ||
                !item.Template.ToString().Equals(requirement.TemplateId, StringComparison.OrdinalIgnoreCase) ||
                item.Upd?.SpawnedInSession != true)
            {
                error = VerdictMessage(HandoverVerdict.MissingOrUnqualifiedItems);
                return false;
            }

            var stack = item.Upd?.StackObjectsCount is double stackCount ? (int)Math.Floor(Math.Max(0d, stackCount)) : 1;
            requestedById.TryGetValue(lineId, out var alreadyRequested);
            var newTotalForLine = alreadyRequested + (int)count;
            if (newTotalForLine > stack)
            {
                error = VerdictMessage(HandoverVerdict.MissingOrUnqualifiedItems);
                return false;
            }

            requestedById[lineId] = newTotalForLine;
            requestedTotal += (int)count;
        }

        var qualifiedInventory = inventoryList
            .Where(item => item.Upd?.SpawnedInSession == true &&
                           item.Template.ToString().Equals(requirement.TemplateId, StringComparison.OrdinalIgnoreCase))
            .Sum(item => item.Upd?.StackObjectsCount is double stackCount
                ? (int)Math.Floor(Math.Max(0d, stackCount))
                : 1);
        var cumulative = _store.GetQualifiedCount(Key(sessionId), requirement.TemplateId);
        var alreadyHanded = GetAlreadyHanded(pmcData, conditionId);
        var verdict = TrustTakesTimeRules.EvaluateHandover(
            true,
            conditionId,
            questActive,
            requestedTotal,
            qualifiedInventory,
            cumulative,
            alreadyHanded);
        if (verdict == HandoverVerdict.Allowed)
        {
            return true;
        }

        error = VerdictMessage(verdict);
        return false;
    }

    public void LogGuardException(Exception ex) =>
        _logger.Error(
            "[Furina-Trader] Trust Takes Time - 01 handover guard failed; the handover was rejected. " + ex.Message,
            ex);

    public ItemEventRouterResponse BuildHandoverRejection(MongoId sessionId, string error)
    {
        // Use the same session-scoped response store as the native handover
        // path so the client always receives a complete profileChanges block
        // (including a no-op rejection, where no item actually changed).
        var response = _eventOutputHolder.GetOutput(sessionId);
        var message = string.IsNullOrWhiteSpace(error)
            ? VerdictMessage(HandoverVerdict.MissingOrUnqualifiedItems)
            : error;
        return _httpResponseUtil.AppendErrorToOutput(response, message);
    }

    private static string VerdictMessage(HandoverVerdict verdict) => verdict switch
    {
        HandoverVerdict.UnknownCondition => "Unknown handover condition for Trust Takes Time - 01.",
        HandoverVerdict.QuestNotActive => "Trust Takes Time - 01 is not active.",
        HandoverVerdict.InvalidQuantity => "Invalid item quantity for this handover.",
        HandoverVerdict.AlreadyHandedExceedsTarget => "This handover already exceeds the quest requirement.",
        HandoverVerdict.InsufficientQualifiedProvenance =>
            "Only Found in Raid items acquired in Customs after accepting Trust Takes Time - 01 can be handed over.",
        HandoverVerdict.MissingOrUnqualifiedItems =>
            "Only Found in Raid items of the required type can be handed over.",
        _ => "This handover does not satisfy Trust Takes Time - 01.",
    };

    private static string Key(MongoId sessionId) => sessionId.ToString();

    private static int GetAlreadyHanded(PmcData? pmcData, string conditionId)
    {
        if (pmcData?.TaskConditionCounters is null ||
            !pmcData.TaskConditionCounters.TryGetValue(new MongoId(conditionId), out var counter))
        {
            return 0;
        }

        var value = counter?.Value ?? 0d;
        if (double.IsNaN(value) || value <= 0d)
        {
            return 0;
        }

        return value >= int.MaxValue ? int.MaxValue : (int)Math.Floor(value);
    }

    private static int CountFiRQuantities(IEnumerable<Item> items, string templateId)
    {
        var total = 0;
        foreach (var item in items)
        {
            if (item is null ||
                item.Upd?.SpawnedInSession != true ||
                !item.Template.ToString().Equals(templateId, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            total += item.Upd?.StackObjectsCount is double stackCount
                ? (int)Math.Floor(Math.Max(0d, stackCount))
                : 1;
        }

        return total;
    }

    private List<string> CollectFirearms()
    {
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in _templateTable.Items)
        {
            var item = pair.Value;
            if (item is null || !FirstContactRules.IsFirearmTemplate(item.Type, item.Properties?.WeapClass))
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
        var questKey = TrustTakesTimeRules.QuestId;
        var startConditions = new List<QuestCondition>
        {
            new()
            {
                Id = LocalId(100),
                Index = 0,
                ConditionType = "Quest",
                Target = new ListOrT<string>(null!, TrustTakesTimeRules.PrerequisiteQuestId),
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
            BuildKillCondition(0, 110, "Savage", Array.Empty<string>(), TrustTakesTimeRules.ScavKills, firearms),
            BuildKillCondition(1, 120, "AnyPmc", Array.Empty<string>(), TrustTakesTimeRules.PmcKills, firearms),
            BuildKillCondition(
                2,
                130,
                "Savage",
                new[] { TrustTakesTimeRules.BossRole },
                TrustTakesTimeRules.BossKills,
                firearms),
        };

        var handoverIndex = finishConditions.Count;
        foreach (var requirement in TrustTakesTimeRules.HandoverItems)
        {
            finishConditions.Add(new QuestCondition
            {
                Id = new MongoId(requirement.ConditionId),
                Index = handoverIndex++,
                ConditionType = "HandoverItem",
                Target = new ListOrT<string>(new List<string> { requirement.TemplateId }, null!),
                Value = requirement.RequiredCount,
                OnlyFoundInRaid = true,
                DogtagLevel = 0,
                MaxDurability = 100,
                MinDurability = 0,
                DynamicLocale = false,
                GlobalQuestCounterId = string.Empty,
                ParentId = string.Empty,
                IsEncoded = false,
                VisibilityConditions = new List<VisibilityCondition>(),
            });
        }

        var successRewards = new List<Reward>
        {
            BuildItemReward(300, 400, TrustTakesTimeRules.RoubleTemplateId, TrustTakesTimeRules.RewardRoubles, TrustTakesTimeRules.RewardRoubles),
            new()
            {
                Id = LocalId(301),
                Type = RewardType.Experience,
                Value = TrustTakesTimeRules.RewardExperience,
                IsHidden = false,
                Unknown = false,
                IsEncoded = false,
                GameMode = new[] { "regular", "pve" },
                AvailableInGameEditions = new HashSet<string>(),
            },
            new()
            {
                Id = LocalId(302),
                Type = RewardType.TraderStanding,
                Value = TrustTakesTimeRules.RewardStanding,
                Target = TrustTakesTimeRules.FurinaTraderId,
                IsHidden = false,
                Unknown = false,
                GameMode = new[] { "regular", "pve" },
                AvailableInGameEditions = new HashSet<string>(),
            },
        };

        for (var i = 0; i < TrustTakesTimeRules.RewardGrizzlyCount; i++)
        {
            successRewards.Add(BuildItemReward(310 + i, 410 + i, TrustTakesTimeRules.GrizzlyTemplateId, 1d, 1));
        }

        for (var i = 0; i < TrustTakesTimeRules.RewardEtgCount; i++)
        {
            successRewards.Add(BuildItemReward(320 + i, 420 + i, TrustTakesTimeRules.EtgChangeTemplateId, 1d, 1));
        }

        successRewards.Add(new Reward
        {
            Id = LocalId(330),
            Type = RewardType.TraderUnlock,
            Target = TrustTakesTimeRules.ChenTraderId,
            IsHidden = false,
            Unknown = false,
            IsEncoded = false,
            GameMode = new[] { "regular", "pve" },
            AvailableInGameEditions = new HashSet<string>(),
        });

        return new Quest
        {
            Id = QuestKey,
            QuestName = "Trust Takes Time - 01",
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
            Image = TrustTakesTimeRules.QuestImage,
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
                    new()
                    {
                        Id = LocalId(idBase + 3),
                        ConditionType = "Location",
                        DynamicLocale = false,
                        Target = new ListOrT<string>(new List<string> { TrustTakesTimeRules.ReserveLocation }, null!),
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

    private static MongoId LocalId(int suffix) => new(TrustTakesTimeRules.LocalId(suffix));
}
