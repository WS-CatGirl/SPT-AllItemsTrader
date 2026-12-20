using System;
using System.Collections.Generic;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Inventory;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;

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
}
