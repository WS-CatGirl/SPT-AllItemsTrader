using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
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
        Run("First Contact contact message localization", TestFirstContactContactMessage);
        Run("quest templates omit empty Started/Success condition buckets", TestQuestTemplateConditionBuckets);
        Run("Trust Takes Time contract constants", TestTrustTakesTimeContract);
        Run("Trust Takes Time sidecar defaults beside the server binaries", TestTrustTakesTimeSidecarRoot);
        Run("Trust Takes Time customs FiR qualification", TestTrustTakesTimeQualification);
        Run("Trust Takes Time quantity delta and accumulation", TestTrustTakesTimeDelta);
        Run("Trust Takes Time handover verdicts", TestTrustTakesTimeHandover);
        Run("Trust Takes Time - 02 contract constants", TestTrustTakesTime02Contract);
        Run("Trust Takes Time - 02 localization coverage", TestTrustTakesTime02Texts);
        Run("Trust Takes Time - 02 template and fail-soft source contracts", TestTrustTakesTime02SourceContracts);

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

        Check(FirstContactRules.QuestImage == "/files/quest/icon/default.jpg",
            "First Contact must reference an existing quest image instead of an empty URL");
        Check(TrustTakesTimeRules.QuestImage == FirstContactRules.QuestImage,
            "quest 02 must use the same existing quest image");
        Check(FirstContactRules.LocalId(100) == "f1c057a1c7e14b679b000100",
            "First Contact level condition id must remain stable");
        Check(FirstContactRules.LocalId(110) == "f1c057a1c7e14b679b000110",
            "First Contact Scav objective locale id must match the generated condition id");
        Check(FirstContactRules.LocalId(120) == "f1c057a1c7e14b679b000120",
            "First Contact PMC objective locale id must match the generated condition id");
        Check(FirstContactRules.LocalId(130) == "f1c057a1c7e14b679b000130",
            "First Contact Boss objective locale id must match the generated condition id");
        var firstContactLocaleIds = new[] { 100, 110, 120, 130 }
            .Select(FirstContactRules.LocalId)
            .ToList();
        Check(firstContactLocaleIds.Distinct(StringComparer.OrdinalIgnoreCase).Count() == firstContactLocaleIds.Count,
            "First Contact objective locale ids must be unique");
        Check(firstContactLocaleIds.All(id => id.Length == 24 && id.All(Uri.IsHexDigit)),
            "First Contact objective locale ids must be valid 24-hex MongoIds");
        Check(ThrowsArgumentOutOfRange(() => FirstContactRules.LocalId(-1)), "negative First Contact id suffix must throw");
        Check(ThrowsArgumentOutOfRange(() => FirstContactRules.LocalId(10000)), "five-digit First Contact id suffix must throw");
    }

    private static void TestFirstContactContactMessage()
    {
        Check(!string.IsNullOrWhiteSpace(FirstContactRules.MessageLocaleKey),
            "First Contact message locale key must not be blank");
        Check(!string.Equals(FirstContactRules.MessageLocaleKey, FirstContactRules.QuestId, StringComparison.Ordinal),
            "message locale key must not collide with the quest id");

        const string expectedZh = """
哦？你居然真的从储备站活着走出来了。Glukhar 倒下的动静，我在这儿都听得一清二楚——别误会，这可不是在夸你。只是……这片陌生的土地不会为任何人鼓掌，我总得为自己找一位还靠得住的搭档。而你的表现，勉强值得我把下一句话说完。

我替你留了一份试炼，叫《初次联系》。它可不会自己开场——我可没有替你点头。若你愿意赴约，就亲自来我面前，把这份约定亲口应下。

在你开口之前，这场试炼不会揭幕，你之后的表现也一笔都不会算数。别让我等太久呀，我亲爱的候选人。至于报酬……只要你把这场戏演好，一枚卢布都不会少。
""";
        const string expectedEn = """
Oh? So you really did walk out of Reserve alive. I heard Glukhar fall from all the way over here—do not mistake that for praise. It is simply that this unfamiliar land will not applaud anyone, and I need a partner I can still count on. Your performance was... just barely enough to earn my next sentence.

I have left a trial for you: First Contact. It will not begin on its own—and I certainly will not answer for you. If you intend to come, come to me in person and give me your word.

Until I hear it from your own lips, the curtain stays down, and none of what you do afterward will count. Do not keep me waiting too long, my dear prospective partner. As for your reward... play your part well, and not a single rouble will be missing.
""";

        string Normalize(string text) => text.Replace("\r\n", "\n");

        Check(Normalize(FirstContactTexts.ContactMessage("ch")) == Normalize(expectedZh),
            "Chinese First Contact message must match the confirmed copy");
        Check(Normalize(FirstContactTexts.ContactMessage("zh-CN")) == Normalize(expectedZh),
            "Chinese language variants must use the Chinese message");
        Check(Normalize(FirstContactTexts.ContactMessage("en")) == Normalize(expectedEn),
            "English First Contact message must match the confirmed copy");
        Check(FirstContactTexts.ContactMessage("en") != FirstContactTexts.ContactMessage("ch"),
            "Chinese and English messages must differ");
        Check(Normalize(FirstContactTexts.ContactMessage("de")) == Normalize(expectedEn),
            "non-Chinese languages must fall back to English");
        Check(expectedZh.Contains("Glukhar", StringComparison.Ordinal), "Chinese copy must use the English Glukhar name");
        Check(expectedEn.Contains("Glukhar", StringComparison.Ordinal), "English copy must name Glukhar");

        var zh = new Dictionary<string, string>();
        FirstContactTexts.Apply(zh, "ch");
        Check(zh.TryGetValue(FirstContactRules.MessageLocaleKey, out var zhMessage),
            "First Contact Apply must publish the message key for Chinese");
        Check(Normalize(zhMessage!) == Normalize(expectedZh),
            "First Contact Apply must publish the Chinese message under the shared key");

        var en = new Dictionary<string, string>();
        FirstContactTexts.Apply(en, "en");
        Check(en.TryGetValue(FirstContactRules.MessageLocaleKey, out var enMessage),
            "First Contact Apply must publish the message key for English");
        Check(Normalize(enMessage!) == Normalize(expectedEn),
            "First Contact Apply must publish the English message under the shared key");
        Check(en.ContainsKey($"{FirstContactRules.QuestId} name"),
            "publishing the message key must not replace the native quest text keys");
    }

    private static void TestTrustTakesTimeContract()
    {
        Check(TrustTakesTimeRules.QuestId.Length == 24, "quest 02 id must be a 24-hex MongoId");
        Check(TrustTakesTimeRules.QuestId.All(Uri.IsHexDigit), "quest 02 id must be hexadecimal");
        Check(TrustTakesTimeRules.QuestId != TrustTakesTimeRules.PrerequisiteQuestId, "quest 02 id must differ from First Contact");
        Check(
            TrustTakesTimeRules.PrerequisiteQuestId == FirstContactRules.QuestId,
            "quest 02 prerequisite must be First Contact");
        Check(TrustTakesTimeRules.FurinaTraderId == FurinaConstants.FurinaTraderId, "quest 02 issuer must be Furina");
        Check(typeof(TrustTakesTimeRules).GetField("ChenTraderId") is null,
            "quest 02 must not carry a Chen Qianyu trader-unlock constant");

        Check(TrustTakesTimeRules.ScavKills == 20, "Scav objective must be 20");
        Check(TrustTakesTimeRules.PmcKills == 15, "PMC objective must be 15");
        Check(TrustTakesTimeRules.BossKills == 2, "Glukhar objective must be 2");
        Check(TrustTakesTimeRules.BossRole == "bossGluhar", "quest 02 boss role must be bossGluhar");
        Check(!string.Equals(TrustTakesTimeRules.CustomsLocation, TrustTakesTimeRules.ReserveLocation, StringComparison.OrdinalIgnoreCase),
            "kill location and supply location must be distinct");
        Check(TrustTakesTimeRules.BossRole != "bossTest", "bossTest must never be a quest 02 target");

        Check(TrustTakesTimeRules.RewardRoubles == 300000, "rouble reward must be 300000");
        Check(TrustTakesTimeRules.RewardExperience == 4000, "EXP reward must be 4000");
        Check(TrustTakesTimeRules.RewardStanding == 0.03d, "Furina standing reward must be 0.03");
        Check(TrustTakesTimeRules.RewardGrizzlyCount == 2, "Grizzly reward count must be 2");
        Check(TrustTakesTimeRules.RewardEtgCount == 2, "eTG-c change reward count must be 2");

        Check(TrustTakesTimeRules.HandoverItems.Count == 3, "there must be three handover conditions");
        Check(
            TrustTakesTimeRules.HandoverItems.Select(item => item.ConditionId).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 3,
            "handover condition ids must be unique");
        Check(
            TrustTakesTimeRules.HandoverItems.Select(item => item.TemplateId).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 3,
            "handover templates must be unique");
        Check(
            TrustTakesTimeRules.HandoverItems.SequenceEqual(new[]
            {
                new HandoverRequirement("f1c057a1c7e14b679a0b2010", "5448fee04bdc2dbc018b4567", 3),
                new HandoverRequirement("f1c057a1c7e14b679a0b2020", "59e3577886f774176a362503", 3),
                new HandoverRequirement("f1c057a1c7e14b679a0b2030", "5734773724597737fd047c14", 2),
            }),
            "handover items must be Water x3, Sugar x3, Milk x2");

        foreach (var requirement in TrustTakesTimeRules.HandoverItems)
        {
            Check(requirement.ConditionId.Length == 24 && requirement.ConditionId.All(Uri.IsHexDigit),
                "handover condition id must be a 24-hex MongoId");
            Check(requirement.TemplateId.Length == 24 && requirement.TemplateId.All(Uri.IsHexDigit),
                "handover template id must be a 24-hex MongoId");
            Check(requirement.RequiredCount > 0, "handover requirement must be positive");
        }

        foreach (var templateId in new[]
                 {
                     TrustTakesTimeRules.RoubleTemplateId, TrustTakesTimeRules.GrizzlyTemplateId,
                     TrustTakesTimeRules.EtgChangeTemplateId, TrustTakesTimeRules.WaterTemplateId,
                     TrustTakesTimeRules.SugarTemplateId, TrustTakesTimeRules.MilkTemplateId,
                 })
        {
            Check(templateId.Length == 24 && templateId.All(Uri.IsHexDigit), $"template {templateId} must be a 24-hex MongoId");
        }

        Check(TrustTakesTimeRules.LocalId(2) == TrustTakesTimeRules.QuestId, "LocalId(2) must equal the quest id");
        Check(TrustTakesTimeRules.LocalId(110) == "f1c057a1c7e14b679a0b0110", "LocalId must be deterministic across restarts");
        Check(TrustTakesTimeRules.LocalId(110) == TrustTakesTimeRules.LocalId(110), "repeated LocalId calls must be identical");
        var usedLocalIds = new[]
        {
            2, 100, 110, 111, 112, 113, 120, 121, 122, 123, 130, 131, 132, 133,
            2010, 2020, 2030, 300, 301, 302, 310, 311, 320, 321, 330, 400, 410, 411, 420, 421,
        }.Select(TrustTakesTimeRules.LocalId).ToList();
        Check(usedLocalIds.Count == usedLocalIds.Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            "all quest 02 condition, counter and reward LocalIds must be unique");
        Check(usedLocalIds.All(id => id.Length == 24 && id.All(Uri.IsHexDigit)),
            "all LocalIds must be 24-hex MongoIds");
        Check(usedLocalIds.Contains(TrustTakesTimeRules.QuestId), "LocalId set includes the stable quest id");
        Check(!usedLocalIds.Contains(TrustTakesTimeRules.PrerequisiteQuestId), "LocalId set must not collide with First Contact");
        foreach (var requirement in TrustTakesTimeRules.HandoverItems)
        {
            Check(usedLocalIds.Contains(requirement.ConditionId), $"LocalId set must include fixed handover id {requirement.ConditionId}");
        }
        Check(ThrowsArgumentOutOfRange(() => TrustTakesTimeRules.LocalId(-1)), "negative LocalId suffix must throw");
        Check(ThrowsArgumentOutOfRange(() => TrustTakesTimeRules.LocalId(10000)), "five-digit LocalId suffix must throw");
    }

    private static void TestTrustTakesTime02Contract()
    {
        Check(TrustTakesTime02Rules.QuestId.Length == 24 && TrustTakesTime02Rules.QuestId.All(Uri.IsHexDigit),
            "quest 03 id must be a 24-hex MongoId");
        Check(TrustTakesTime02Rules.QuestId == "f1c057a1c7e14b679a0b0003",
            "quest 03 id must stay the approved stable id");
        Check(TrustTakesTime02Rules.PrerequisiteQuestId == TrustTakesTimeRules.QuestId,
            "quest 03 prerequisite must be Trust Takes Time - 01");
        Check(TrustTakesTime02Rules.FurinaTraderId == FurinaConstants.FurinaTraderId,
            "quest 03 issuer must be Furina");

        Check(TrustTakesTime02Rules.ScavKills == 40, "quest 03 Scav objective must be 40");
        Check(TrustTakesTime02Rules.PmcKills == 30, "quest 03 PMC objective must be 30");
        Check(TrustTakesTime02Rules.KillaKills == 3, "quest 03 Killa objective must be 3");
        Check(TrustTakesTime02Rules.TagillaKills == 3, "quest 03 Tagilla objective must be 3");
        Check(TrustTakesTime02Rules.KillaRole == "bossKilla", "quest 03 Killa role must be exact bossKilla");
        Check(TrustTakesTime02Rules.TagillaRole == "bossTagilla", "quest 03 Tagilla role must be exact bossTagilla");
        Check(TrustTakesTime02Rules.KillaRole != TrustTakesTime02Rules.TagillaRole,
            "Killa and Tagilla must use separate roles");
        Check(FirstContactRules.BossRoles.Contains(TrustTakesTime02Rules.KillaRole),
            "Killa must be in First Contact's conventional boss whitelist");
        Check(FirstContactRules.BossRoles.Contains(TrustTakesTime02Rules.TagillaRole),
            "Tagilla must be in First Contact's conventional boss whitelist");

        Check(TrustTakesTime02Rules.RewardRoubles == 900000, "quest 03 rouble reward must be 900000");
        Check(TrustTakesTime02Rules.RewardExperience == 12000, "quest 03 EXP reward must be 12000");
        Check(TrustTakesTime02Rules.RewardStanding == 0.09d, "quest 03 Furina standing reward must be 0.09");
        Check(TrustTakesTime02Rules.RewardPosterCount == 1, "quest 03 poster reward must be 1");
        Check(TrustTakesTime02Rules.RewardKillaDollCount == 1, "quest 03 Killa doll reward must be 1");
        Check(TrustTakesTime02Rules.RewardTagillaDollCount == 1, "quest 03 Tagilla doll reward must be 1");
        Check(TrustTakesTime02Rules.RewardGrizzlyCount == 3, "quest 03 Grizzly reward must be 3 separate entries");
        Check(TrustTakesTime02Rules.RewardEtgCount == 3, "quest 03 eTG-change reward must be 3 separate entries");

        Check(TrustTakesTime02Rules.RoubleTemplateId == "5449016a4bdc2d6f028b456f", "quest 03 rouble template must stay rouble");
        Check(TrustTakesTime02Rules.PosterTemplateId == "675a04fdb8913ff13e0496bb", "quest 03 poster template must stay the Killa/Tagilla poster");
        Check(TrustTakesTime02Rules.KillaDollTemplateId == "66572c82ad599021091c6118", "quest 03 Killa doll template mismatch");
        Check(TrustTakesTime02Rules.TagillaDollTemplateId == "66572cbdad599021091c611a", "quest 03 Tagilla doll template mismatch");
        Check(TrustTakesTime02Rules.GrizzlyTemplateId == "590c657e86f77412b013051d", "quest 03 Grizzly template mismatch");
        Check(TrustTakesTime02Rules.EtgChangeTemplateId == "5c0e534186f7747fa1419867", "quest 03 eTG-change template mismatch");
        foreach (var templateId in new[]
                 {
                     TrustTakesTime02Rules.RoubleTemplateId, TrustTakesTime02Rules.PosterTemplateId,
                     TrustTakesTime02Rules.KillaDollTemplateId, TrustTakesTime02Rules.TagillaDollTemplateId,
                     TrustTakesTime02Rules.GrizzlyTemplateId, TrustTakesTime02Rules.EtgChangeTemplateId,
                 })
        {
            Check(templateId.Length == 24 && templateId.All(Uri.IsHexDigit), $"template {templateId} must be a 24-hex MongoId");
        }

        Check(TrustTakesTime02Rules.IsPrerequisiteSatisfied(4), "QuestStatusEnum.Success (4) must unlock quest 03 visibility");
        foreach (var status in new int?[] { null, 0, 1, 2, 3, 5 })
        {
            Check(!TrustTakesTime02Rules.IsPrerequisiteSatisfied(status),
                $"status {status?.ToString() ?? "null"} must not satisfy the quest 03 prerequisite");
        }

        Check(TrustTakesTime02Rules.LocalId(3) == TrustTakesTime02Rules.QuestId,
            "LocalId(3) must equal the quest 03 id");
        Check(TrustTakesTime02Rules.LocalId(2500) == "f1c057a1c7e14b679a0b2500",
            "quest 03 LocalId must be deterministic across restarts");
        var usedLocalIds = new[]
        {
            3, 2500, 2510, 2511, 2512, 2520, 2521, 2522, 2530, 2531, 2532, 2540, 2541, 2542,
            2700, 2701, 2702, 2710, 2711, 2712, 2713, 2714, 2715, 2716, 2717, 2718,
            2800, 2810, 2811, 2812, 2813, 2814, 2815, 2816, 2817, 2818,
        }.Select(TrustTakesTime02Rules.LocalId).ToList();
        Check(usedLocalIds.Count == usedLocalIds.Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            "all quest 03 condition, counter and reward LocalIds must be unique");
        Check(usedLocalIds.All(id => id.Length == 24 && id.All(Uri.IsHexDigit)),
            "all quest 03 LocalIds must be 24-hex MongoIds");
        Check(usedLocalIds.Contains(TrustTakesTime02Rules.QuestId), "quest 03 LocalId set must include its quest id");
        Check(!usedLocalIds.Contains(TrustTakesTimeRules.QuestId), "quest 03 LocalIds must not collide with quest 02");
        Check(!usedLocalIds.Contains(FirstContactRules.QuestId), "quest 03 LocalIds must not collide with First Contact");

        var ttt01LocalIds = new[]
        {
            2, 100, 110, 111, 112, 113, 120, 121, 122, 123, 130, 131, 132, 133,
            2010, 2020, 2030, 300, 301, 302, 310, 311, 320, 321, 330, 400, 410, 411, 420, 421,
        }.Select(TrustTakesTimeRules.LocalId);
        Check(!usedLocalIds.Intersect(ttt01LocalIds, StringComparer.OrdinalIgnoreCase).Any(),
            "quest 03 LocalIds must be disjoint from every quest 02 condition and reward id");
        Check(ThrowsArgumentOutOfRange(() => TrustTakesTime02Rules.LocalId(-1)), "negative LocalId suffix must throw for quest 03");
        Check(ThrowsArgumentOutOfRange(() => TrustTakesTime02Rules.LocalId(10000)), "five-digit LocalId suffix must throw for quest 03");
    }

    private static void TestTrustTakesTime02Texts()
    {
        var id = TrustTakesTime02Rules.QuestId;
        var fields = new[]
        {
            "name", "description", "note", "acceptPlayerMessage", "startedMessageText", "successMessageText",
            "declinePlayerMessage", "completePlayerMessage", "changeQuestMessageText", "failMessageText",
        };
        var conditionKeys = new[]
        {
            TrustTakesTime02Rules.LocalId(2500), TrustTakesTime02Rules.LocalId(2510),
            TrustTakesTime02Rules.LocalId(2520), TrustTakesTime02Rules.LocalId(2530),
            TrustTakesTime02Rules.LocalId(2540),
        };

        var zh = new Dictionary<string, string>();
        TrustTakesTime02Texts.Apply(zh, "ch");
        var en = new Dictionary<string, string>();
        TrustTakesTime02Texts.Apply(en, "en");

        Check(zh.Count == fields.Length + conditionKeys.Length, "quest 03 Chinese Apply must publish exactly the quest and condition keys");
        Check(en.Count == fields.Length + conditionKeys.Length, "quest 03 English Apply must publish exactly the quest and condition keys");
        foreach (var field in fields)
        {
            var key = $"{id} {field}";
            Check(zh.ContainsKey(key) && !string.IsNullOrWhiteSpace(zh[key]), $"quest 03 Chinese text missing: {field}");
            Check(en.ContainsKey(key) && !string.IsNullOrWhiteSpace(en[key]), $"quest 03 English text missing: {field}");
            Check(zh[key] != en[key], $"quest 03 text should actually be localized: {field}");
        }

        foreach (var key in conditionKeys)
        {
            Check(zh.ContainsKey(key) && !string.IsNullOrWhiteSpace(zh[key]), $"quest 03 Chinese condition text missing: {key}");
            Check(en.ContainsKey(key) && !string.IsNullOrWhiteSpace(en[key]), $"quest 03 English condition text missing: {key}");
            Check(zh[key] != en[key], $"quest 03 condition text should be localized: {key}");
            Check(!zh[key].Contains("f1c057a1c7e14b679a0b", StringComparison.OrdinalIgnoreCase),
                $"quest 03 Chinese condition text must not leak a raw id: {key}");
        }

        Check(TrustTakesTime02Texts.QuestName("ch") == "信任是需要时间的-02", "quest 03 Chinese title mismatch");
        Check(TrustTakesTime02Texts.QuestName("en") == "Trust Takes Time - 02", "quest 03 English title mismatch");
        Check(zh[$"{id} description"].Contains("Killa 三次，Tagilla 三次"), "quest 03 Chinese description must name both boss counts");
        Check(en[$"{id} description"].Contains("Killa three times and Tagilla three times"),
            "quest 03 English description must name both boss counts");
        Check(zh[TrustTakesTime02Rules.LocalId(2510)].Contains("40") && zh[TrustTakesTime02Rules.LocalId(2520)].Contains("30"),
            "quest 03 Chinese objectives must show 40 Scavs and 30 PMCs");
        Check(en[TrustTakesTime02Rules.LocalId(2510)].Contains("40") && en[TrustTakesTime02Rules.LocalId(2520)].Contains("30"),
            "quest 03 English objectives must show 40 Scavs and 30 PMCs");
        Check(zh[TrustTakesTime02Rules.LocalId(2530)].Contains("Killa ×3") && zh[TrustTakesTime02Rules.LocalId(2540)].Contains("Tagilla ×3"),
            "quest 03 Chinese boss objectives must show x3 for both bosses");
        Check(en[TrustTakesTime02Rules.LocalId(2530)].Contains("Killa ×3") && en[TrustTakesTime02Rules.LocalId(2540)].Contains("Tagilla ×3"),
            "quest 03 English boss objectives must show x3 for both bosses");
        Check(zh[$"{id} note"].Contains("不限地图"), "quest 03 Chinese note must state there is no map restriction");
        Check(en[$"{id} note"].Contains("no map", StringComparison.OrdinalIgnoreCase),
            "quest 03 English note must state there is no map restriction");
        Check(!zh[$"{id} note"].Contains("海关", StringComparison.Ordinal) && !en[$"{id} note"].Contains("Customs", StringComparison.OrdinalIgnoreCase),
            "quest 03 must not mention the old Customs-only requirement");

        var oldZhSuccess = TrustTakesTimeTexts.Success("ch");
        var oldEnSuccess = TrustTakesTimeTexts.Success("en");
        Check(oldZhSuccess.Contains("硬骨头") && oldZhSuccess.Contains("亲爱的搭档"),
            "quest 02 Chinese success text must now point to the next hard fight and partner");
        Check(oldEnSuccess.Contains("next act", StringComparison.OrdinalIgnoreCase) && oldEnSuccess.Contains("my dear partner"),
            "quest 02 English success text must now point to the next act and partner");
        Check(!oldZhSuccess.Contains("新的客人") && !oldZhSuccess.Contains("暗处的“观众”"),
            "quest 02 Chinese success text must drop the removed new-guest hook");
        Check(!oldEnSuccess.Contains("new guest", StringComparison.OrdinalIgnoreCase) && !oldEnSuccess.Contains("audience hiding in the shadows"),
            "quest 02 English success text must drop the removed new-guest hook");
    }

    private static void TestTrustTakesTime02SourceContracts()
    {
        var service = File.ReadAllText(FindRepositoryFile(Path.Combine("Server", "TrustTakesTime02Service.cs")));
        var ttt01Service = File.ReadAllText(FindRepositoryFile(Path.Combine("Server", "TrustTakesTimeService.cs")));
        var modEntry = File.ReadAllText(FindRepositoryFile(Path.Combine("Server", "ModEntry.cs")));
        var patchManager = File.ReadAllText(FindRepositoryFile(Path.Combine("Server", "ServerPatchManager.cs")));
        var registrar = File.ReadAllText(FindRepositoryFile(Path.Combine("Server", "TraderRegistrar.cs")));

        foreach (var reference in new[]
                 {
                     "TrustTakesTime02Rules.ScavKills", "TrustTakesTime02Rules.PmcKills",
                     "TrustTakesTime02Rules.KillaKills", "TrustTakesTime02Rules.TagillaKills",
                     "TrustTakesTime02Rules.KillaRole", "TrustTakesTime02Rules.TagillaRole",
                     "TrustTakesTime02Rules.PosterTemplateId", "TrustTakesTime02Rules.KillaDollTemplateId",
                     "TrustTakesTime02Rules.TagillaDollTemplateId", "TrustTakesTime02Rules.GrizzlyTemplateId",
                     "TrustTakesTime02Rules.EtgChangeTemplateId",
                     "TrustTakesTime02Rules.RewardGrizzlyCount", "TrustTakesTime02Rules.RewardEtgCount",
                     "TrustTakesTime02Rules.RewardPosterCount", "TrustTakesTime02Rules.RewardKillaDollCount",
                     "TrustTakesTime02Rules.RewardTagillaDollCount",
                     "TrustTakesTime02Rules.PrerequisiteQuestId",
                 })
        {
            Check(service.Contains(reference, StringComparison.Ordinal), $"quest 03 service must use the rules constant {reference}");
        }

        Check(Regex.IsMatch(service, @"Weapon\s*=\s*restrictToFirearms\s*\?\s*new\s+HashSet<string>\(firearms,\s*StringComparer\.OrdinalIgnoreCase\)\s*:\s*null"),
            "quest 03 Kills condition must set the live firearm set only for Scav/PMC and leave bosses unrestricted");
        Check(Regex.IsMatch(service, @"TrustTakesTime02Rules\.ScavKills,\s*restrictToFirearms:\s*true"),
            "quest 03 Scav kills must be firearm-restricted");
        Check(Regex.IsMatch(service, @"TrustTakesTime02Rules\.PmcKills,\s*restrictToFirearms:\s*true"),
            "quest 03 PMC kills must be firearm-restricted");
        Check(Regex.IsMatch(service, @"TrustTakesTime02Rules\.KillaKills,\s*restrictToFirearms:\s*false"),
            "quest 03 Killa kills must not be firearm-restricted");
        Check(Regex.IsMatch(service, @"TrustTakesTime02Rules\.TagillaKills,\s*restrictToFirearms:\s*false"),
            "quest 03 Tagilla kills must not be firearm-restricted");
        Check(!Regex.IsMatch(service, @"ConditionType\s*=\s*""Location"""),
            "quest 03 must not add any Location counter condition; bosses count on every map");
        Check(!service.Contains("HandoverItem", StringComparison.Ordinal) &&
              !service.Contains("TrustTakesTimeStore", StringComparison.Ordinal),
            "quest 03 must stay a pure combat quest with no handover or FiR sidecar");
        Check(!service.Contains("TraderUnlock", StringComparison.Ordinal),
            "quest 03 must not grant any trader unlock");
        Check(Regex.IsMatch(service, @"BuildItemReward\(2700,\s*2800,\s*TrustTakesTime02Rules\.RoubleTemplateId,\s*TrustTakesTime02Rules\.RewardRoubles,\s*TrustTakesTime02Rules\.RewardRoubles\)"),
            "quest 03 must build the 900000 rouble reward from the live rules constant");
        Check(Regex.IsMatch(service, @"BuildItemReward\(2713\s*\+\s*i,\s*2813\s*\+\s*i,\s*TrustTakesTime02Rules\.GrizzlyTemplateId"),
            "quest 03 must create one Grizzly entry per count with distinct ids");
        Check(Regex.IsMatch(service, @"BuildItemReward\(2716\s*\+\s*i,\s*2816\s*\+\s*i,\s*TrustTakesTime02Rules\.EtgChangeTemplateId"),
            "quest 03 must create one eTG-change entry per count with distinct ids");

        Check(!ttt01Service.Contains("TraderUnlock", StringComparison.Ordinal) && !ttt01Service.Contains("ChenTraderId", StringComparison.Ordinal),
            "quest 02 service must no longer carry the Chen Qianyu TraderUnlock reward or constant reference");
        Check(!modEntry.Contains("TraderUnlock", StringComparison.Ordinal), "mod entry must not grant a trader unlock directly");
        Check(modEntry.Contains("new TrustTakesTime02Service(", StringComparison.Ordinal),
            "mod entry must construct the quest 03 service");
        Check(modEntry.Contains("InstallTrustTakesTime02VisibilityPatch(_trustTakesTime02Service, _logger)", StringComparison.Ordinal),
            "mod entry must install the quest 03 visibility patch fail-soft");
        Check(modEntry.Contains("_trustTakesTime02Service.Register()", StringComparison.Ordinal),
            "mod entry must register quest 03 after its visibility patch is installed");
        Check(patchManager.Contains("InstallTrustTakesTime02VisibilityPatch(", StringComparison.Ordinal) &&
              patchManager.Contains("QuestHelper.GetClientQuests", StringComparison.Ordinal),
            "patch manager must validate and install the quest 03 QuestHelper.GetClientQuests postfix");
        Check(registrar.Contains("TrustTakesTime02Texts.Apply(data, language)", StringComparison.Ordinal),
            "trader registrar must register both quest 03 locales");
    }

    private static void TestTrustTakesTimeSidecarRoot()
    {
        var store = new TrustTakesTimeStore();
        var path = store.GetPath("profile-1");
        var expected = Path.Combine(
            AppContext.BaseDirectory,
            "user",
            "profileData",
            "profile-1",
            TrustTakesTimeRules.SidecarModKey + ".json");
        Check(Path.IsPathFullyQualified(path), "the default sidecar path must be absolute");
        Check(path == expected, "the default sidecar root must be anchored to AppContext.BaseDirectory, not the process working directory");
        Check(typeof(TrustTakesTimeStore).GetMethod("AddQualifiedCount") is null,
            "the unused public AddQualifiedCount write bypass must not be reintroduced");
    }

    private static void TestTrustTakesTimeQualification()
    {
        Check(TrustTakesTimeRules.IsSuccessfulExit(0), "SURVIVED must qualify");
        Check(TrustTakesTimeRules.IsSuccessfulExit(3), "RUNNER (Run Through) must qualify");
        Check(TrustTakesTimeRules.IsSuccessfulExit(5), "TRANSIT must qualify");
        Check(!TrustTakesTimeRules.IsSuccessfulExit(1), "KILLED must not qualify");
        Check(!TrustTakesTimeRules.IsSuccessfulExit(2), "LEFT must not qualify");
        Check(!TrustTakesTimeRules.IsSuccessfulExit(4), "MISSINGINACTION must not qualify");
        Check(!TrustTakesTimeRules.IsSuccessfulExit(null), "missing exit status must not qualify");

        Check(TrustTakesTimeRules.IsCustoms("bigmap"), "the production SPT Customs location id must match");
        Check(TrustTakesTimeRules.IsCustoms("BigMap"), "Customs id casing must not matter");
        Check(TrustTakesTimeRules.IsCustoms("BIGMAP"), "uppercase Customs id must match");
        Check(!TrustTakesTimeRules.IsCustoms("Customs"), "the Customs display name is not the SPT location id");
        Check(!TrustTakesTimeRules.IsCustoms("RezervBase"), "Reserve is not the supply location");
        Check(!TrustTakesTimeRules.IsCustoms("Interchange"), "unrelated map must not qualify");
        Check(!TrustTakesTimeRules.IsCustoms(null), "missing location must not qualify");
        Check(TrustTakesTimeRules.IsReserve("RezervBase"), "Reserve match must reuse First Contact rules");
        Check(!TrustTakesTimeRules.IsReserve("bigmap"), "Customs is not Reserve");
        Check(TrustTakesTimeRules.IsReserve("rezervbase"), "Reserve must match case-insensitively");

        Check(TrustTakesTimeRules.IsActiveStatus(2), "Started must be active");
        Check(TrustTakesTimeRules.IsActiveStatus(3), "AvailableForFinish must be active");
        Check(!TrustTakesTimeRules.IsActiveStatus(0), "Locked must not be active");
        Check(!TrustTakesTimeRules.IsActiveStatus(1), "AvailableForStart must not be active");
        Check(!TrustTakesTimeRules.IsActiveStatus(4), "Success must not be active");
        Check(!TrustTakesTimeRules.IsActiveStatus(5), "Fail must not be active");
        Check(!TrustTakesTimeRules.IsActiveStatus(null), "missing quest state must not be active");

        Check(!TrustTakesTimeRules.IsPrerequisiteSatisfied(null), "missing First Contact status must not unlock quest 02");
        Check(!TrustTakesTimeRules.IsPrerequisiteSatisfied(0), "Locked First Contact must not unlock quest 02");
        Check(!TrustTakesTimeRules.IsPrerequisiteSatisfied(2), "started First Contact must not unlock quest 02");
        Check(!TrustTakesTimeRules.IsPrerequisiteSatisfied(3), "ready-to-finish First Contact must not unlock quest 02");
        Check(!TrustTakesTimeRules.IsPrerequisiteSatisfied(5), "failed First Contact must not unlock quest 02");
        Check(TrustTakesTimeRules.IsPrerequisiteSatisfied(4), "only successful First Contact unlocks quest 02");

        foreach (var exit in new[] { 0, 3, 5 })
        {
            Check(TrustTakesTimeRules.ShouldCountQualifiedItems(false, exit, "bigmap", true),
                $"active quest, alive PMC, Customs id, exit {exit} must count");
            Check(TrustTakesTimeRules.ShouldCountQualifiedItems(false, exit, "BigMap", true),
                $"Customs id must match case-insensitively for exit {exit}");
        }

        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(true, 0, "bigmap", true), "death must not count even with a success-shaped result");
        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(false, 1, "bigmap", true), "KILLED must not count");
        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(false, 2, "bigmap", true), "MISSINGINACTION must not count");
        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(false, 4, "bigmap", true), "LEFT must not count");
        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(false, null, "bigmap", true), "missing exit must not count");
        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(false, 0, "Customs", true), "Customs display name must not count as a location id");
        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(false, 0, "RezervBase", true), "Reserve must not count supplies");
        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(false, 0, null, true), "missing location must not count");
        Check(!TrustTakesTimeRules.ShouldCountQualifiedItems(false, 0, "bigmap", false), "inactive quest must not count");
    }

    private static void TestTrustTakesTimeDelta()
    {
        Check(TrustTakesTimeRules.QualifiedDelta(0, 0) == 0, "no items before or after gives zero");
        Check(TrustTakesTimeRules.QualifiedDelta(2, 5) == 3, "newly acquired FiR quantity is the delta");
        Check(TrustTakesTimeRules.QualifiedDelta(5, 5) == 0, "pre-existing FiR carried out alone gives zero");
        Check(TrustTakesTimeRules.QualifiedDelta(5, 3) == 0, "losing pre-existing FiR gives zero");
        Check(TrustTakesTimeRules.QualifiedDelta(0, 2) == 2, "stash-found FiR after raid counts by delta");
        Check(TrustTakesTimeRules.QualifiedDelta(3, 4) == 1, "partial overlap counts only the increment");
        Check(TrustTakesTimeRules.QualifiedDelta(-4, 3) == 3, "negative pre snapshot is clamped");
        Check(TrustTakesTimeRules.QualifiedDelta(0, -2) == 0, "negative post snapshot gives zero");

        Check(TrustTakesTimeRules.AccumulateQualified(0, 0, 2) == 2, "first raid adds delta");
        Check(TrustTakesTimeRules.AccumulateQualified(2, 2, 5) == 5, "second raid adds only new delta");
        Check(TrustTakesTimeRules.AccumulateQualified(5, 5, 5) == 5, "carrying the same items again adds nothing");
        Check(TrustTakesTimeRules.AccumulateQualified(2, 5, 3) == 2, "losing items never decreases or adds");
        Check(TrustTakesTimeRules.AccumulateQualified(-3, 0, 2) == 2, "negative accumulated count is clamped");
        Check(TrustTakesTimeRules.AccumulateQualified(3, 1, 4) == 6, "repeated extraction adds the incremental FiR quantity");
    }

    private static void TestTrustTakesTimeHandover()
    {
        Check(TrustTakesTimeRules.TryGetHandoverRequirement("f1c057a1c7e14b679a0b2010", out var water), "Water condition must resolve");
        Check(water.TemplateId == TrustTakesTimeRules.WaterTemplateId && water.RequiredCount == 3, "Water condition must require 3 Water");
        Check(TrustTakesTimeRules.TryGetHandoverRequirement("F1C057A1C7E14B679A0B2020".ToLowerInvariant(), out var sugar), "condition lookup must ignore case");
        Check(sugar.TemplateId == TrustTakesTimeRules.SugarTemplateId && sugar.RequiredCount == 3, "Sugar condition must require 3 Sugar");
        Check(TrustTakesTimeRules.TryGetHandoverRequirement("f1c057a1c7e14b679a0b2030", out var milk), "Milk condition must resolve");
        Check(milk.TemplateId == TrustTakesTimeRules.MilkTemplateId && milk.RequiredCount == 2, "Milk condition must require 2 Milk");
        Check(!TrustTakesTimeRules.TryGetHandoverRequirement(null, out _), "null condition must not resolve");
        Check(!TrustTakesTimeRules.TryGetHandoverRequirement("", out _), "blank condition must not resolve");
        Check(!TrustTakesTimeRules.TryGetHandoverRequirement("f1c057a1c7e14b679a0b2011", out _), "unknown condition must not resolve");

        Check(TrustTakesTimeRules.EvaluateHandover(false, TrustTakesTimeRules.WaterHandoverConditionId, true, 3, 3, 3)
            == HandoverVerdict.NotTrustQuest, "other quests must be left to native code");
        Check(TrustTakesTimeRules.EvaluateHandover(true, "unknown", true, 1, 3, 3)
            == HandoverVerdict.UnknownCondition, "unknown condition must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, null, true, 1, 3, 3)
            == HandoverVerdict.UnknownCondition, "missing condition must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, false, 1, 3, 3)
            == HandoverVerdict.QuestNotActive, "inactive quest must reject handovers");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 0, 3, 3)
            == HandoverVerdict.InvalidQuantity, "zero quantity must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, -1, 3, 3)
            == HandoverVerdict.InvalidQuantity, "negative quantity must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 4, 4, 4)
            == HandoverVerdict.InvalidQuantity, "quantity above native condition value must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 2, 1, 5)
            == HandoverVerdict.MissingOrUnqualifiedItems, "non-FiR or missing inventory item must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 3, 0)
            == HandoverVerdict.InsufficientQualifiedProvenance, "no qualified provenance must be rejected even with FiR items");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 3, 3, 2)
            == HandoverVerdict.InsufficientQualifiedProvenance, "one short of cumulative provenance must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 3, 0)
            == HandoverVerdict.InsufficientQualifiedProvenance, "partial handover without provenance must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 3, 3, 3)
            == HandoverVerdict.Allowed, "full Water handover at exact provenance boundary must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 3, 5, 4)
            == HandoverVerdict.Allowed, "full Water handover with provenance above required must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 3, 1)
            == HandoverVerdict.Allowed, "partial Water handover within cumulative provenance must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.SugarHandoverConditionId, true, 3, 3, 3)
            == HandoverVerdict.Allowed, "full Sugar handover at exact boundary must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.MilkHandoverConditionId, true, 2, 2, 2)
            == HandoverVerdict.Allowed, "full Milk handover at exact boundary must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.MilkHandoverConditionId, true, 3, 3, 3)
            == HandoverVerdict.InvalidQuantity, "Milk quantity above its own requirement must be rejected");

        // Consumed-provenance accounting: cumulative qualified minus already handed must cover this request.
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 1, 2, 2)
            == HandoverVerdict.InsufficientQualifiedProvenance,
            "found 2 Water, already handed 2, third request for 1 must be rejected even with another FiR Water in inventory");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 2, 2, 3, 1)
            == HandoverVerdict.Allowed,
            "found 3 Water, already handed 1, requesting the remaining 2 must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 1, 2, 1)
            == HandoverVerdict.Allowed, "found 2 Water, handed 1, requesting 1 more must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 2, 2, 2, 1)
            == HandoverVerdict.InsufficientQualifiedProvenance, "found 2 Water, handed 1, requesting 2 must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 1, 3, 3)
            == HandoverVerdict.InvalidQuantity, "fully handed Water must reject any further request");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 1, 4, 3)
            == HandoverVerdict.InvalidQuantity, "fully handed Water must reject even with extra provenance");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 1, 4, 2)
            == HandoverVerdict.Allowed, "found 4 Water, handed 2, requesting the final 1 must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 2, 2, 4, 2)
            == HandoverVerdict.InvalidQuantity, "request exceeding remaining native quantity must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 3, 3, 5, 1)
            == HandoverVerdict.InvalidQuantity, "already handed plus requested must not exceed the requirement");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 1, 6, 4)
            == HandoverVerdict.AlreadyHandedExceedsTarget, "already handed above target must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 1, 2, -1)
            == HandoverVerdict.InvalidQuantity, "negative already handed count must be rejected");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 3, 3, 3, 0)
            == HandoverVerdict.Allowed, "no prior handovers at exact boundary must still be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.WaterHandoverConditionId, true, 1, 0, 3, 0)
            == HandoverVerdict.MissingOrUnqualifiedItems, "provenance does not excuse missing or non-FiR inventory");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.SugarHandoverConditionId, true, 1, 1, 3, 2)
            == HandoverVerdict.Allowed, "Sugar found 3, handed 2, requesting final 1 must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.SugarHandoverConditionId, true, 1, 1, 2, 2)
            == HandoverVerdict.InsufficientQualifiedProvenance, "Sugar found 2, handed 2 must reject another request");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.MilkHandoverConditionId, true, 1, 1, 2, 1)
            == HandoverVerdict.Allowed, "Milk found 2, handed 1, requesting final 1 must be allowed");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.MilkHandoverConditionId, true, 1, 1, 2, 2)
            == HandoverVerdict.InvalidQuantity, "Milk found 2, handed 2 must reject another request");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.MilkHandoverConditionId, true, 1, 1, 3, 2)
            == HandoverVerdict.InvalidQuantity, "Milk fully handed must reject even with extra provenance");
        Check(TrustTakesTimeRules.EvaluateHandover(true, TrustTakesTimeRules.MilkHandoverConditionId, true, 1, 1, 3, 3)
            == HandoverVerdict.AlreadyHandedExceedsTarget, "Milk handed above its requirement must be rejected");
    }

    private static bool ThrowsArgumentOutOfRange(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }

    private static void TestQuestTemplateConditionBuckets()
    {
        foreach (var file in new[] { "FirstContactService.cs", "TrustTakesTimeService.cs", "TrustTakesTime02Service.cs" })
        {
            var source = File.ReadAllText(FindRepositoryFile(Path.Combine("Server", file)));
            Check(Regex.IsMatch(source, @"Conditions\s*=\s*new\s+QuestConditionTypes\s*\{"), $"{file} should build an explicit Conditions block");
            Check(Regex.IsMatch(source, @"\bAvailableForStart\s*=\s*startConditions\b"), $"{file} should keep AvailableForStart conditions");
            Check(Regex.IsMatch(source, @"\bAvailableForFinish\s*=\s*finishConditions\b"), $"{file} should keep AvailableForFinish conditions");
            Check(Regex.IsMatch(source, @"\bFail\s*=\s*new\s+List<QuestCondition>\s*\(\s*\)"), $"{file} should keep Fail conditions");
            Check(!Regex.IsMatch(source, @"\b(?:Started|Success)\s*=\s*new\s+List<QuestCondition>\s*\(\s*\)"),
                $"{file} must not send empty Started/Success condition buckets; the client advances empty buckets on its own");
        }
    }

    private static string FindRepositoryFile(string relativePath)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException($"Could not find {relativePath} above {AppContext.BaseDirectory}");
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
