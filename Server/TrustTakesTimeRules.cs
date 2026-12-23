using System;
using System.Collections.Generic;

namespace FurinaTrader.Server;

public sealed record HandoverRequirement(string ConditionId, string TemplateId, int RequiredCount);

public enum HandoverVerdict
{
    Allowed,
    NotTrustQuest,
    UnknownCondition,
    QuestNotActive,
    InvalidQuantity,
    MissingOrUnqualifiedItems,
    AlreadyHandedExceedsTarget,
    InsufficientQualifiedProvenance,
}

/// <summary>
/// Pure rules for the second main quest, "Trust Takes Time - 01". Kept free
/// of SPT assemblies so boundary decisions can be exercised by offline tests.
/// </summary>
public static class TrustTakesTimeRules
{
    public const string QuestId = "f1c057a1c7e14b679a0b0002";
    public const string PrerequisiteQuestId = FirstContactRules.QuestId;
    public const string FurinaTraderId = "50a657066b26143f24f86f09";
    public const string ChenTraderId = "60cbe772fe891e0c2ad159c7";
    public const string SidecarModKey = "furina-trader-trust-takes-time";
    public const string LocalIdPrefix = "f1c057a1c7e14b679a0b";
    public const int LocalIdMaxSuffix = 9999;

    // SPT's post-raid locationName is the lowercased location id from ServerId.
    // Customs' id is "bigmap"; "Customs" is only its display name.
    public const string CustomsLocation = "bigmap";
    public const string ReserveLocation = FirstContactRules.ReserveLocation;
    public const string QuestImage = FirstContactRules.QuestImage;

    public const int ScavKills = 20;
    public const int PmcKills = 15;
    public const int BossKills = 2;
    public const string BossRole = "bossGluhar";

    public const int RewardRoubles = 300000;
    public const int RewardExperience = 4000;
    public const double RewardStanding = 0.03d;
    public const int RewardGrizzlyCount = 2;
    public const int RewardEtgCount = 2;

    public const string RoubleTemplateId = "5449016a4bdc2d6f028b456f";
    public const string GrizzlyTemplateId = "590c657e86f77412b013051d";
    public const string EtgChangeTemplateId = "5c0e534186f7747fa1419867";

    public const string WaterTemplateId = "5448fee04bdc2dbc018b4567";
    public const string SugarTemplateId = "59e3577886f774176a362503";
    public const string MilkTemplateId = "5734773724597737fd047c14";

    public const string WaterHandoverConditionId = "f1c057a1c7e14b679a0b2010";
    public const string SugarHandoverConditionId = "f1c057a1c7e14b679a0b2020";
    public const string MilkHandoverConditionId = "f1c057a1c7e14b679a0b2030";

    public const int StatusStarted = 2;
    public const int StatusAvailableForFinish = 3;
    public const int StatusSuccess = 4;

    public const int ExitSurvived = 0;
    public const int ExitRunner = 3;
    public const int ExitTransit = 5;

    public static readonly IReadOnlyList<HandoverRequirement> HandoverItems = new[]
    {
        new HandoverRequirement(WaterHandoverConditionId, WaterTemplateId, 3),
        new HandoverRequirement(SugarHandoverConditionId, SugarTemplateId, 3),
        new HandoverRequirement(MilkHandoverConditionId, MilkTemplateId, 2),
    };

    public static bool IsSuccessfulExit(int? exitStatus) =>
        exitStatus is ExitSurvived or ExitRunner or ExitTransit;

    public static bool IsCustoms(string? locationName) =>
        string.Equals(locationName, CustomsLocation, StringComparison.OrdinalIgnoreCase);

    public static bool IsReserve(string? locationName) =>
        FirstContactRules.IsReserve(locationName);

    public static bool IsActiveStatus(int? status) =>
        status is StatusStarted or StatusAvailableForFinish;

    public static bool IsPrerequisiteSatisfied(int? firstContactStatus) =>
        firstContactStatus == StatusSuccess;

    /// <summary>
    /// Qualified FiR items are counted only on a successful, non-death Customs
    /// settlement of the PMC raid while quest 02 is active.
    /// </summary>
    public static bool ShouldCountQualifiedItems(
        bool isDead,
        int? exitStatus,
        string? locationName,
        bool questActive) =>
        !isDead && questActive && IsCustoms(locationName) && IsSuccessfulExit(exitStatus);

    public static int QualifiedDelta(int preExistingQuantity, int postRaidQuantity) =>
        Math.Max(0, postRaidQuantity - Math.Max(0, preExistingQuantity));

    public static int AccumulateQualified(int currentQualified, int preExistingQuantity, int postRaidQuantity) =>
        Math.Max(0, currentQualified) + QualifiedDelta(preExistingQuantity, postRaidQuantity);

    /// <summary>
    /// Deterministic 24-hex id for quest 02 conditions, counters and rewards.
    /// Must stay stable across server restarts because native progress is keyed by it.
    /// Handover condition ids are the fixed 2010/2020/2030 ids from HandoverItems.
    /// </summary>
    public static string LocalId(int suffix)
    {
        if (suffix < 0 || suffix > LocalIdMaxSuffix)
        {
            throw new ArgumentOutOfRangeException(nameof(suffix), "Local id suffix must fit four decimal digits.");
        }

        return $"{LocalIdPrefix}{suffix:D4}";
    }

    public static bool TryGetHandoverRequirement(string? conditionId, out HandoverRequirement requirement)
    {
        if (!string.IsNullOrWhiteSpace(conditionId))
        {
            foreach (var item in HandoverItems)
            {
                if (string.Equals(item.ConditionId, conditionId, StringComparison.OrdinalIgnoreCase))
                {
                    requirement = item;
                    return true;
                }
            }
        }

        requirement = null!;
        return false;
    }

    public static HandoverVerdict EvaluateHandover(
        bool isTrustQuest,
        string? conditionId,
        bool questActive,
        int requestedCount,
        int qualifiedFiRInventoryCount,
        int cumulativeQualified)
        => EvaluateHandover(
            isTrustQuest,
            conditionId,
            questActive,
            requestedCount,
            qualifiedFiRInventoryCount,
            cumulativeQualified,
            0);

    public static HandoverVerdict EvaluateHandover(
        bool isTrustQuest,
        string? conditionId,
        bool questActive,
        int requestedCount,
        int qualifiedFiRInventoryCount,
        int cumulativeQualified,
        int alreadyHanded)
    {
        if (!isTrustQuest)
        {
            return HandoverVerdict.NotTrustQuest;
        }

        if (!TryGetHandoverRequirement(conditionId, out var requirement))
        {
            return HandoverVerdict.UnknownCondition;
        }

        if (!questActive)
        {
            return HandoverVerdict.QuestNotActive;
        }

        if (requestedCount <= 0 || requestedCount > requirement.RequiredCount)
        {
            return HandoverVerdict.InvalidQuantity;
        }

        if (alreadyHanded < 0 || alreadyHanded > requirement.RequiredCount)
        {
            return alreadyHanded > requirement.RequiredCount
                ? HandoverVerdict.AlreadyHandedExceedsTarget
                : HandoverVerdict.InvalidQuantity;
        }

        if ((long)alreadyHanded + requestedCount > requirement.RequiredCount)
        {
            return HandoverVerdict.InvalidQuantity;
        }

        if (qualifiedFiRInventoryCount < requestedCount)
        {
            return HandoverVerdict.MissingOrUnqualifiedItems;
        }

        // Only provenance not already consumed by earlier handovers may back
        // this request: cumulative qualified - already handed >= requested.
        if ((long)cumulativeQualified - alreadyHanded < requestedCount)
        {
            return HandoverVerdict.InsufficientQualifiedProvenance;
        }

        return HandoverVerdict.Allowed;
    }
}
