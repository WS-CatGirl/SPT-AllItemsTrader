using System;
using System.Collections.Generic;
using System.Linq;

namespace FurinaTrader.Server;

/// <summary>
/// Pure rules for the first main quest, "First Contact". Kept free of SPT
/// assemblies so the same boundary decisions can be exercised by the offline
/// rule tests.
/// </summary>
public static class FirstContactRules
{
    public const string QuestId = "f1c057a1c7e14b679a0b0001";
    public const string ReserveLocation = "RezervBase";
    public const string QuestImage = "/files/quest/icon/default.jpg";
    public const string LocalIdPrefix = "f1c057a1c7e14b679b00";
    public const string MessageLocaleKey = "f1c057a1c7e14b679a0b0001 contactMessage";

    public const int ScavKills = 10;
    public const int PmcKills = 10;
    public const int BossKills = 1;

    public const int RewardRoubles = 150000;
    public const int RewardExperience = 2500;
    public const double RewardStanding = 0.02d;
    public const int RewardAfakCount = 3;
    public const int RewardPropitalCount = 3;

    public const string RoubleTemplateId = "5449016a4bdc2d6f028b456f";
    public const string AfakTemplateId = "60098ad7c2240c0fe85c570a";
    public const string PropitalTemplateId = "5c0e530286f7747fa1419862";

    public const int ExitSurvived = 0;
    public const int ExitRunner = 3;
    public const int ExitTransit = 5;

    /// <summary>
    /// Conventional boss roles only. Followers, guards, raiders, event helpers
    /// and infected variants are deliberately excluded from the Boss objective.
    /// </summary>
    public static readonly IReadOnlyList<string> BossRoles = new[]
    {
        "bossBully",
        "bossGluhar",
        "bossKilla",
        "bossKojaniy",
        "bossSanitar",
        "bossTagilla",
        "bossKnight",
        "bossZryachiy",
        "bossBoar",
        "bossBoarSniper",
        "bossKolontay",
        "bossPartisan",
    };

    public static bool IsSuccessfulExit(int? exitStatus) =>
        exitStatus is ExitSurvived or ExitRunner or ExitTransit;

    public static bool IsReserve(string? locationName) =>
        string.Equals(locationName, ReserveLocation, StringComparison.OrdinalIgnoreCase);

    public static bool IsGlukharRole(string? role) =>
        string.Equals(role, "bossGluhar", StringComparison.OrdinalIgnoreCase);

    public static bool IsGlukhar(string? role, string? name) => IsGlukharRole(role);

    public static bool ShouldUnlockAfterRaid(
        string? locationName,
        int? exitStatus,
        IEnumerable<(string? Role, string? Name)>? victims,
        bool alreadyUnlocked)
    {
        if (alreadyUnlocked || !IsReserve(locationName) || !IsSuccessfulExit(exitStatus) || victims is null)
        {
            return false;
        }

        return victims.Any(victim => IsGlukhar(victim.Role, victim.Name));
    }

    public static bool IsFirearmTemplate(string? itemType, string? weaponClass) =>
        string.Equals(itemType, "Item", StringComparison.Ordinal) &&
        !string.IsNullOrWhiteSpace(weaponClass);

    public static string LocalId(int suffix)
    {
        if (suffix < 0 || suffix > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(suffix), "Local id suffix must fit four decimal digits.");
        }

        return $"{LocalIdPrefix}{suffix:D4}";
    }
}
