using System;

namespace FurinaTrader.Server;

/// <summary>
/// Constants and small, dependency-free rules for the third main quest,
/// "Trust Takes Time - 02". Kept free of SPT types so the test project can
/// link and verify the contract without the server runtime.
/// </summary>
internal static class TrustTakesTime02Rules
{
    public const string QuestId = "f1c057a1c7e14b679a0b0003";
    public const string PrerequisiteQuestId = TrustTakesTimeRules.QuestId;
    public const string FurinaTraderId = "50a657066b26143f24f86f09";
    public const string LocalIdPrefix = "f1c057a1c7e14b679a0b";
    public const int LocalIdMaxSuffix = 9999;

    public const int ScavKills = 40;
    public const int PmcKills = 30;
    public const int KillaKills = 3;
    public const int TagillaKills = 3;

    public const string KillaRole = "bossKilla";
    public const string TagillaRole = "bossTagilla";

    public const int RewardRoubles = 900000;
    public const int RewardExperience = 12000;
    public const double RewardStanding = 0.09d;
    public const int RewardPosterCount = 1;
    public const int RewardKillaDollCount = 1;
    public const int RewardTagillaDollCount = 1;
    public const int RewardGrizzlyCount = 3;
    public const int RewardEtgCount = 3;

    public const string RoubleTemplateId = "5449016a4bdc2d6f028b456f";
    public const string PosterTemplateId = "675a04fdb8913ff13e0496bb";
    public const string KillaDollTemplateId = "66572c82ad599021091c6118";
    public const string TagillaDollTemplateId = "66572cbdad599021091c611a";
    public const string GrizzlyTemplateId = "590c657e86f77412b013051d";
    public const string EtgChangeTemplateId = "5c0e534186f7747fa1419867";

    /// <summary>SPT's native QuestStatusEnum.Success value.</summary>
    public const int StatusSuccess = 4;

    public static bool IsPrerequisiteSatisfied(int? trustTakesTime01Status) =>
        trustTakesTime01Status == StatusSuccess;

    public static string LocalId(int suffix)
    {
        if (suffix < 0 || suffix > LocalIdMaxSuffix)
        {
            throw new ArgumentOutOfRangeException(
                nameof(suffix),
                "Local id suffix must fit in four decimal digits.");
        }

        return $"{LocalIdPrefix}{suffix:D4}";
    }
}
