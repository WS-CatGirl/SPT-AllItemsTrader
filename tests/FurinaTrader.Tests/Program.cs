using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using FurinaTrader.Server;
using FurinaTrader.Shared;

namespace FurinaTrader.Tests;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    private static int Main()
    {
        Run("config parsing and enable_mode_items binding", TestConfigBinding);
        Run("pricing fallback and rounding chain", TestPricingRules);
        Run("four-trader classification", TestTraderRouting);
        Run("catalog topology integrity", TestCatalogTopology);
        Run("241-key uniqueness", TestSiccKeys);
        Run("SICC rollback conditions", TestSiccRollback);
        Run("First Contact trigger boundaries", TestFirstContactTrigger);
        Run("First Contact targets and rewards", TestFirstContactObjectivesAndRewards);

        Console.WriteLine($"Tests: {_passed} passed, {_failed} failed.");
        return _failed == 0 ? 0 : 1;
    }

    private static void Run(string name, Action test)
    {
        try
        {
            test();
            _passed++;
            Console.WriteLine($"PASS: {name}");
        }
        catch (Exception ex)
        {
            _failed++;
            Console.WriteLine($"FAIL: {name} -> {ex.Message}");
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void TestConfigBinding()
    {
        var committed = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "config.jsonc"));
        var config = JsonSerializer.Deserialize<ModConfig>(committed, RuntimeConfig.JsonOptions)
            ?? throw new InvalidOperationException("committed config.jsonc did not deserialize");
        Check(config.Enabled, "enabled should default to true in the shipped config");
        Check(!config.EnableModeItems, "shipped config should default to baseline mode");
        Check(config.FallbackPrice == 30000, "shipped fallbackPrice should be 30000");

        const string jsonc = """
        {
          "enabled": true,
          "enable_mode_items": true,
          "fallbackPrice": 12345,
        }
        """;
        var bound = JsonSerializer.Deserialize<ModConfig>(jsonc, RuntimeConfig.JsonOptions)
            ?? throw new InvalidOperationException("JSONC sample did not deserialize");
        Check(bound.EnableModeItems, "snake_case enable_mode_items was not bound");
        Check(bound.FallbackPrice == 12345, "fallbackPrice was not bound");
    }

    private static void TestPricingRules()
    {
        var config = new RuntimeConfig
        {
            PriceOverrides = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                ["override"] = 100,
            },
            FallbackPrice = 30000,
        };

        Check(
            PricingRules.EffectivePrice(new CatalogNode { Tpl = "override", BasePrice = 500 }, config) == 100,
            "priceOverrides must win over node base price");
        Check(
            PricingRules.EffectivePrice(new CatalogNode { Tpl = "base", BasePrice = 500 }, config) == 500,
            "positive node base price must win over fallbackPrice");
        Check(
            PricingRules.EffectivePrice(new CatalogNode { Tpl = "none", BasePrice = null }, config) == 30000,
            "missing node base price must fall back to fallbackPrice");

        var listing = new CatalogListing
        {
            Tpl = "root",
            Nodes = new List<CatalogNode>
            {
                new() { Tpl = "root", Parent = -1, BasePrice = 100 },
                new() { Tpl = "child", Parent = 0, BasePrice = 200 },
            },
        };
        Check(
            PricingRules.TryResolveBasePrice(listing, config, _ => true, out var sum) && sum == 300,
            "listing base price should sum all nodes");
        Check(
            !PricingRules.TryResolveBasePrice(listing, config, tpl => tpl != "child", out _),
            "unknown template should invalidate the listing");

        Check(PricingRules.TryRoundPrice(100.5d, 1d, out var rounded) && rounded == 101, "rounding should be AwayFromZero");
        Check(PricingRules.TryRoundPrice(0d, 1d, out var minimum) && minimum == 1, "price should be clamped to at least 1");
    }

    private static void TestTraderRouting()
    {
        var ancestry = new FakeAncestry();
        ancestry.Add("key", TraderRouting.KeyBase);
        ancestry.Add("ammo", TraderRouting.AmmoBase);
        ancestry.Add("ammo-box", TraderRouting.AmmoBoxBase);
        ancestry.Add("weapon", TraderRouting.WeaponBase);
        ancestry.Add("mod", TraderRouting.ModBase);
        ancestry.Add("misc", "misc-base");

        Check(TraderRouting.Classify(ancestry, "key") == TraderKind.Rossi, "Key descendants must route to Rossi");
        Check(TraderRouting.Classify(ancestry, "ammo") == TraderKind.Kei, "Ammo descendants must route to Kei");
        Check(TraderRouting.Classify(ancestry, "ammo-box") == TraderKind.Kei, "AmmoBox descendants must route to Kei");
        Check(TraderRouting.Classify(ancestry, "weapon") == TraderKind.Furina, "Weapon descendants must route to Furina");
        Check(TraderRouting.Classify(ancestry, "mod") == TraderKind.Furina, "WeaponMod descendants must route to Furina");
        Check(TraderRouting.Classify(ancestry, "misc") == TraderKind.Ceobo, "unmatched items must route to Ceobo");
        Check(
            TraderRouting.Classify(ancestry, FurinaConstants.SiccTemplateId) == TraderKind.Rossi,
            "custom SICC must route to Rossi");
    }

    private static void TestCatalogTopology()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "catalog.json");
        var catalog = JsonSerializer.Deserialize<CatalogDocument>(
                File.ReadAllText(path),
                RuntimeConfig.JsonOptions)
            ?? throw new InvalidOperationException("catalog.json did not deserialize");
        Check(catalog.SchemaVersion == 1, "catalog schemaVersion must be 1");
        Check(catalog.Listings.Count > 4000, "catalog should contain the baseline listing set");

        foreach (var listing in catalog.Listings)
        {
            Check(listing.Nodes.Count > 0, $"listing {listing.Tpl} has no nodes");
            Check(
                string.Equals(listing.Nodes[0].Tpl, listing.Tpl, StringComparison.OrdinalIgnoreCase),
                $"listing {listing.Tpl} root node does not match listing tpl");
            for (var i = 0; i < listing.Nodes.Count; i++)
            {
                var node = listing.Nodes[i];
                Check(!string.IsNullOrWhiteSpace(node.Tpl), $"listing {listing.Tpl} node {i} has empty tpl");
                if (i > 0)
                {
                    Check(node.Parent >= 0 && node.Parent < i, $"listing {listing.Tpl} node {i} has invalid parent");
                }
            }
        }
    }

    private static void TestSiccKeys()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "sicc-keys.json");
        var sicc = JsonSerializer.Deserialize<SiccDefinition>(
                File.ReadAllText(path),
                RuntimeConfig.JsonOptions)
            ?? throw new InvalidOperationException("sicc-keys.json did not deserialize");
        Check(sicc.KeyCount == SiccRules.ExpectedKeyCount, "keyCount must be 241");
        Check(sicc.Keys.Count == SiccRules.ExpectedKeyCount, "keys must contain 241 entries");
        Check(
            sicc.Keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() == SiccRules.ExpectedKeyCount,
            "all key template ids must be distinct");
        Check(SiccRules.ValidateKeys(sicc.Keys, _ => true), "ValidateKeys should accept the shipped set");
        Check(!SiccRules.ValidateKeys(new[] { "dup", "dup" }, _ => true), "ValidateKeys should reject duplicates");
    }

    private static void TestSiccRollback()
    {
        var expected = new[] { "a", "b", "c" };
        Check(
            !SiccRules.RequiresRollback(3, expected, 3, new[] { "a", "b", "c" }, false),
            "matching additions must not roll back");
        Check(
            SiccRules.RequiresRollback(3, expected, 2, new[] { "a", "b" }, false),
            "wrong added count must roll back");
        Check(
            SiccRules.RequiresRollback(3, expected, 3, new[] { "a", "b", "d" }, false),
            "wrong template set must roll back");
        Check(
            SiccRules.RequiresRollback(3, expected, 3, new[] { "a", "b", "c" }, true),
            "stash warnings must roll back");
    }

    private static void TestFirstContactTrigger()
    {
        Check(FirstContactRules.IsReserve("RezervBase"), "Reserve location must match");
        Check(FirstContactRules.IsReserve("rezervbase"), "Reserve location must match case-insensitively");
        Check(!FirstContactRules.IsReserve("Woods"), "Woods must not trigger the Reserve contact");

        Check(FirstContactRules.IsSuccessfulExit(0), "SURVIVED must count as successful");
        Check(FirstContactRules.IsSuccessfulExit(3), "Runner must count as successful");
        Check(FirstContactRules.IsSuccessfulExit(5), "Transit must count as successful");
        foreach (var failure in new int?[] { 1, 2, 4, null })
        {
            Check(!FirstContactRules.IsSuccessfulExit(failure), $"exit {failure?.ToString() ?? "null"} must not count as successful");
        }

        (string? Role, string? Name)[] glukhar = { ("bossGluhar", "Glukhar") };
        (string? Role, string? Name)[] ordinary = { ("assault", "Scav") };
        Check(
            FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, glukhar, false),
            "Reserve + Glukhar + SURVIVED must unlock");
        Check(
            FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 3, glukhar, false),
            "Reserve + Glukhar + Runner must unlock");
        Check(
            FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 5, glukhar, false),
            "Reserve + Glukhar + Transit must unlock");
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("Woods", 0, glukhar, false),
            "Glukhar on another map must not unlock");
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 1, glukhar, false),
            "Glukhar followed by death must not unlock");
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 4, glukhar, false),
            "Glukhar followed by MIA must not unlock");
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, ordinary, false),
            "ordinary Scav kill must not unlock");
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, glukhar, true),
            "already unlocked Furina must not retrigger");
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, null, false),
            "missing victim data must not unlock");
        (string? Role, string? Name)[] sameNameOrdinary = { ("assault", "Glukhar") };
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, sameNameOrdinary, false),
            "a non-Glukhar role must not unlock just because its name matches");
        (string? Role, string? Name)[] glukharGuard = { ("followerGluharAssault", "Glukhar") };
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, glukharGuard, false),
            "a Glukhar guard carrying the boss name must not unlock");
        (string? Role, string? Name)[] glukharUpper = { ("BOSSGLUHAR", "") };
        Check(
            FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, glukharUpper, false),
            "boss role matching must be case-insensitive and ignore the victim name");
        (string? Role, string? Name)[] mixedVictims = { ("assault", "Scav"), (null, "Glukhar"), ("bossGluhar", "Glukhar") };
        Check(
            FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, mixedVictims, false),
            "any Glukhar victim in the raid list must unlock");
        (string? Role, string? Name)[] nullRole = { (null, "Glukhar") };
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid("RezervBase", 0, nullRole, false),
            "victims without a role must not unlock");
        Check(
            !FirstContactRules.ShouldUnlockAfterRaid(null, 0, glukhar, false),
            "missing location must not unlock");
    }

    private static void TestFirstContactObjectivesAndRewards()
    {
        Check(FirstContactRules.QuestId.Length == 24, "quest id must be a 24-hex MongoId");
        Check(FirstContactRules.QuestId.All(Uri.IsHexDigit), "quest id must be hexadecimal");
        Check(FirstContactRules.ScavKills == 10, "Scav objective must be 10");
        Check(FirstContactRules.PmcKills == 10, "PMC objective must be 10");
        Check(FirstContactRules.BossKills == 1, "Boss objective must be 1");
        Check(FirstContactRules.RewardRoubles == 150000, "rouble reward must be 150000");
        Check(FirstContactRules.RewardExperience == 2500, "EXP reward must be 2500");
        Check(FirstContactRules.RewardStanding == 0.02d, "Furina standing reward must be 0.02");
        Check(FirstContactRules.RewardAfakCount == 3, "AFAK reward count must be 3");
        Check(FirstContactRules.RewardPropitalCount == 3, "Propital reward count must be 3");

        Check(FirstContactRules.BossRoles.Count == 12, "Boss role list must contain the 12 conventional bosses");
        Check(FirstContactRules.BossRoles.Distinct(StringComparer.OrdinalIgnoreCase).Count() == 12, "Boss roles must be unique");
        Check(FirstContactRules.BossRoles.Contains("bossGluhar"), "Glukhar must be a Boss target role");
        Check(!FirstContactRules.BossRoles.Contains("followerGluharAssault"), "Glukhar guards must not be Boss targets");
        Check(!FirstContactRules.BossRoles.Contains("exUsec"), "Rogues are PMC targets, not Boss targets");

        Check(
            FirstContactRules.IsFirearmTemplate("Item", "assaultRifle"),
            "weapon root item with a weapon class is a firearm");
        Check(
            !FirstContactRules.IsFirearmTemplate("Node", "smg"),
            "weapon base node must not be included");
        Check(
            !FirstContactRules.IsFirearmTemplate("Item", null),
            "ordinary items without a weapon class must not be included");
        Check(
            !FirstContactRules.IsFirearmTemplate("Item", "   "),
            "blank weapon class must not be included");
        Check(
            !FirstContactRules.IsFirearmTemplate("item", "assaultRifle"),
            "only Item templates count as firearms");
        Check(
            FirstContactRules.IsFirearmTemplate("Item", "grenadeLauncher"),
            "weapons with a non-standard weapon class are still firearms");
        Check(
            FirstContactRules.BossRoles.SequenceEqual(
                new[]
                {
                    "bossBully", "bossGluhar", "bossKilla", "bossKojaniy", "bossSanitar", "bossTagilla",
                    "bossKnight", "bossZryachiy", "bossBoar", "bossBoarSniper", "bossKolontay", "bossPartisan",
                },
                StringComparer.OrdinalIgnoreCase),
            "Boss role list must match the approved 12 conventional bosses");
        Check(
            !FirstContactRules.BossRoles.Contains("bossTagillaAgro") && !FirstContactRules.BossRoles.Contains("bossKillaAgro"),
            "event boss variants are outside the approved Boss target list");
    }

    private sealed class FakeAncestry : ITemplateAncestry
    {
        private readonly Dictionary<string, string> _parents = new(StringComparer.OrdinalIgnoreCase);

        public void Add(string id, string parent) => _parents[id] = parent;

        public bool IsDescendantOf(string templateId, string baseTemplateId)
        {
            var current = templateId;
            for (var depth = 0; depth < 64; depth++)
            {
                if (string.Equals(current, baseTemplateId, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (!_parents.TryGetValue(current, out var parent))
                {
                    return false;
                }

                current = parent;
            }

            return false;
        }
    }
}
