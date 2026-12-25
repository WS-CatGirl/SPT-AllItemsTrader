using System;
using System.Collections.Generic;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Helpers.Quest;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Inventory;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Match;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Eft.Quests;
using SPTarkov.Server.Core.Services.InRaid;

namespace FurinaTrader.Server;

/// <summary>
/// Installs server Harmony patches independently. A missing or incompatible
/// patch target degrades only the feature that depends on it; other features
/// and the four traders remain available.
/// </summary>
internal static class ServerPatchManager
{
    private const string UnpackName = "SICC unpack patch";
    private const string SellPriceName = "sell-price fallback patch";
    private const string FirstContactVisibilityName = "first-contact visibility patch";
    private const string FirstContactTriggerName = "first-contact raid trigger patch";

    public static PatchInstallResult InstallUnpackPatch(
        ModEntry handler,
        ISptLogger<ModEntry> logger)
    {
        var targetName = nameof(InventoryController.OpenRandomLootContainer);
        try
        {
            var target = PatchDiagnostics.RequireMethod(
                typeof(InventoryController),
                targetName,
                new[]
                {
                    typeof(PmcData),
                    typeof(OpenRandomLootContainerRequestData),
                    typeof(MongoId),
                    typeof(ItemEventRouterResponse),
                });
            OpenRandomLootContainerPatch.Install(handler, target);
            return new PatchInstallResult(UnpackName, true, PatchDiagnostics.Describe(target), null);
        }
        catch (Exception ex)
        {
            logger.Warning(
                $"[Furina-Trader] {UnpackName} unavailable; custom SICC will be skipped, traders remain enabled. " +
                $"Target={targetName}. Reason={ex.Message}",
                ex);
            return new PatchInstallResult(UnpackName, false, targetName, ex.Message);
        }
    }

    public static PatchInstallResult InstallSellPricePatch(
        IEnumerable<MongoId> traderIds,
        IEnumerable<MongoId> fallbackTemplates,
        double fallbackPrice,
        ISptLogger<ModEntry> logger)
    {
        var targetName = nameof(TraderController.GetItemPrices);
        try
        {
            var target = PatchDiagnostics.RequireMethod(typeof(TraderController), targetName);
            SellPriceSupplyPatch.Install(traderIds, fallbackTemplates, fallbackPrice, target);
            return new PatchInstallResult(SellPriceName, true, PatchDiagnostics.Describe(target), null);
        }
        catch (Exception ex)
        {
            logger.Warning(
                $"[Furina-Trader] {SellPriceName} unavailable; buyback fallback prices will not be supplied. " +
                $"Target={targetName}. Reason={ex.Message}",
                ex);
            return new PatchInstallResult(SellPriceName, false, targetName, ex.Message);
        }
    }

    public static PatchInstallResult InstallFirstContactVisibilityPatch(
        FirstContactService service,
        ISptLogger<ModEntry> logger)
    {
        var targetName = nameof(QuestHelper.GetClientQuests);
        try
        {
            var target = PatchDiagnostics.RequireMethod(
                typeof(QuestHelper),
                targetName,
                new[] { typeof(MongoId) });
            FirstContactVisibilityPatch.Install(service, target);
            return new PatchInstallResult(
                FirstContactVisibilityName,
                true,
                PatchDiagnostics.Describe(target),
                null);
        }
        catch (Exception ex)
        {
            logger.Warning(
                $"[Furina-Trader] {FirstContactVisibilityName} unavailable; First Contact will be skipped, "
                + $"traders remain enabled. Target={targetName}. Reason={ex.Message}",
                ex);
            return new PatchInstallResult(FirstContactVisibilityName, false, targetName, ex.Message);
        }
    }

    public static PatchInstallResult InstallFirstContactTriggerPatch(
        FirstContactService service,
        ISptLogger<ModEntry> logger)
    {
        const string targetName = "HandlePostRaidPmc";
        try
        {
            var target = PatchDiagnostics.RequireMethod(
                typeof(LocationLifecycleService),
                targetName,
                new[]
                {
                    typeof(MongoId),
                    typeof(SptProfile),
                    typeof(PmcData),
                    typeof(bool),
                    typeof(bool),
                    typeof(bool),
                    typeof(EndLocalRaidRequestData),
                    typeof(string),
                });
            FirstContactTriggerPatch.Install(service, target);
            return new PatchInstallResult(
                FirstContactTriggerName,
                true,
                PatchDiagnostics.Describe(target),
                null);
        }
        catch (Exception ex)
        {
            logger.Warning(
                $"[Furina-Trader] {FirstContactTriggerName} unavailable; First Contact will be skipped, "
                + $"traders remain enabled. Target={targetName}. Reason={ex.Message}",
                ex);
            return new PatchInstallResult(FirstContactTriggerName, false, targetName, ex.Message);
        }
    }

    /// <summary>
    /// Installs every patch required by quest "Trust Takes Time - 01" fail-soft.
    /// If any target is missing or rejects the patch, returns false so the quest
    /// is not registered; First Contact and the four traders keep working.
    /// </summary>
    public static bool InstallTrustTakesTimePatches(
        TrustTakesTimeService service,
        ISptLogger<ModEntry> logger)
    {
        var allInstalled = true;

        try
        {
            var target = PatchDiagnostics.RequireMethod(
                typeof(QuestHelper),
                nameof(QuestHelper.GetClientQuests),
                new[] { typeof(MongoId) });
            TrustTakesTimeVisibilityPatch.Install(service, target);
            logger.Info(
                $"[Furina-Trader] trust-takes-time visibility patch installed: {PatchDiagnostics.Describe(target)}",
                null);
        }
        catch (Exception ex)
        {
            allInstalled = false;
            logger.Warning(
                "[Furina-Trader] trust-takes-time visibility patch unavailable; quest 02 will not be registered. "
                + $"Target=QuestHelper.GetClientQuests. Reason={ex.Message}",
                ex);
        }

        try
        {
            var target = PatchDiagnostics.RequireMethod(
                typeof(QuestController),
                "HandoverQuest",
                new[]
                {
                    typeof(PmcData),
                    typeof(HandoverQuestRequestData),
                    typeof(MongoId),
                });
            TrustTakesTimeHandoverPatch.Install(service, target);
            logger.Info(
                $"[Furina-Trader] trust-takes-time handover guard installed: {PatchDiagnostics.Describe(target)}",
                null);
        }
        catch (Exception ex)
        {
            allInstalled = false;
            logger.Warning(
                "[Furina-Trader] trust-takes-time handover guard unavailable; quest 02 will not be registered. "
                + $"Target=QuestController.HandoverQuest. Reason={ex.Message}",
                ex);
        }

        try
        {
            var target = PatchDiagnostics.RequireMethod(
                typeof(LocationLifecycleService),
                "HandlePostRaidPmc",
                new[]
                {
                    typeof(MongoId),
                    typeof(SptProfile),
                    typeof(PmcData),
                    typeof(bool),
                    typeof(bool),
                    typeof(bool),
                    typeof(EndLocalRaidRequestData),
                    typeof(string),
                });
            // Harmony binds these arguments positionally. Verify the SPT 5.0.0 parameter names as well as
            // the types above, so a future reordering degrades only quest 02 instead of misreading isDead.
            PatchDiagnostics.RequireParameterNames(
                target,
                "sessionId", "fullServerProfile", "scavProfile", "isDead",
                "isSurvived", "isTransfer", "request", "locationName");
            TrustTakesTimeRaidPatch.Install(service, target);
            logger.Info(
                $"[Furina-Trader] trust-takes-time raid provenance patch installed: {PatchDiagnostics.Describe(target)}",
                null);
        }
        catch (Exception ex)
        {
            allInstalled = false;
            logger.Warning(
                "[Furina-Trader] trust-takes-time raid provenance patch unavailable; quest 02 will not be registered. "
                + $"Target=LocationLifecycleService.HandlePostRaidPmc. Reason={ex.Message}",
                ex);
        }

        return allInstalled;
    }

    /// <summary>
    /// Installs the visibility filter for quest "Trust Takes Time - 02" fail-soft.
    /// A missing or incompatible target disables only quest 03 and leaves
    /// quest 02, First Contact and the four traders untouched.
    /// </summary>
    public static bool InstallTrustTakesTime02VisibilityPatch(
        TrustTakesTime02Service service,
        ISptLogger<ModEntry> logger)
    {
        try
        {
            var target = PatchDiagnostics.RequireMethod(
                typeof(QuestHelper),
                nameof(QuestHelper.GetClientQuests),
                new[] { typeof(MongoId) });
            TrustTakesTime02VisibilityPatch.Install(service, target);
            logger.Info(
                $"[Furina-Trader] trust-takes-time-02 visibility patch installed: {PatchDiagnostics.Describe(target)}",
                null);
            return true;
        }
        catch (Exception ex)
        {
            logger.Warning(
                "[Furina-Trader] trust-takes-time-02 visibility patch unavailable; quest 03 will not be registered. "
                + $"Target=QuestHelper.GetClientQuests. Reason={ex.Message}",
                ex);
            return false;
        }
    }
}
