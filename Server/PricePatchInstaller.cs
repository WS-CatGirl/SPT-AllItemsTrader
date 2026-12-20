using System.Collections.Generic;
using System.Globalization;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Models.Common;

namespace FurinaTrader.Server;

internal sealed class PricePatchInstaller
{
    private readonly ISptLogger<ModEntry> _logger;

    public PricePatchInstaller(ISptLogger<ModEntry> logger)
    {
        _logger = logger;
    }

    public PatchInstallResult Install(
        IEnumerable<MongoId> traderIds,
        HashSet<MongoId> sellSupplyTemplates,
        double fallbackPrice,
        PatchInstallResult unpackPatch)
    {
        var sellPatch = ServerPatchManager.InstallSellPricePatch(
            traderIds,
            sellSupplyTemplates,
            fallbackPrice,
            _logger);

        _logger.Info($"[Furina-Trader] Patch status: {unpackPatch}; {sellPatch}.", null);

        if (sellPatch.Enabled)
        {
            _logger.Info(
                $"[Furina-Trader] Sell-price fallback patch installed: traders={TraderDefinitions.All.Count}, " +
                $"candidateTemplates={sellSupplyTemplates.Count}, " +
                $"fallbackPrice={fallbackPrice.ToString(CultureInfo.InvariantCulture)} " +
                "(fills missing/non-positive static prices in a per-response copy for our traders only; " +
                "handbook and shared cache untouched; priceOverrides and priceMultiplier not used).",
                null);
        }

        return sellPatch;
    }
}
