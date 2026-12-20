using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Game;

namespace FurinaTrader.Server;

/// <summary>
/// The client prices every item it buys from the player with SPT's static
/// handbook price cache. Items without a positive handbook price therefore
/// get no sell quote even when the trader is willing to buy their category.
/// Our postfix copies that cache for our four traders only and fills missing
/// or non-positive entries with fallbackPrice. It never mutates the shared
/// cache, never touches handbook data and never uses priceOverrides or the
/// purchase-price multiplier.
/// </summary>
internal static class SellPriceSupplyPatch
{
    private static HashSet<MongoId> _traderIds = new();
    private static HashSet<MongoId> _fallbackTemplates = new();
    private static double _fallbackPrice = 30000d;
    private static bool _installed;
    private static Harmony? _harmony;

    public static void Install(
        IEnumerable<MongoId> traderIds,
        IEnumerable<MongoId> fallbackTemplates,
        double fallbackPrice)
    {
        if (double.IsNaN(fallbackPrice) || double.IsInfinity(fallbackPrice) || fallbackPrice <= 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(fallbackPrice), "fallbackPrice must be a positive finite number.");
        }

        _traderIds = new HashSet<MongoId>(traderIds);
        _fallbackTemplates = new HashSet<MongoId>(fallbackTemplates);
        _fallbackPrice = fallbackPrice;

        if (_installed)
        {
            return;
        }

        var target = AccessTools.Method(typeof(TraderController), nameof(TraderController.GetItemPrices))
            ?? throw new MissingMethodException(
                typeof(TraderController).FullName,
                nameof(TraderController.GetItemPrices));
        var postfix = typeof(SellPriceSupplyPatch).GetMethod(
            nameof(Postfix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(
                typeof(SellPriceSupplyPatch).FullName,
                nameof(Postfix));

        _harmony = new Harmony(FurinaTrader.Shared.FurinaConstants.ModGuid + ".server.sell-supply");
        _harmony.Patch(target, postfix: new HarmonyMethod(postfix));
        _installed = true;
    }

    // ReSharper disable once InconsistentNaming
    private static void Postfix(
        [HarmonyArgument(1)] MongoId traderId,
        ref GetItemPricesResponse __result)
    {
        var response = __result;
        var prices = response?.Prices;
        if (response is null ||
            prices is null ||
            _traderIds.Count == 0 ||
            _fallbackTemplates.Count == 0 ||
            !_traderIds.Contains(traderId))
        {
            return;
        }

        // TraderController.GetItemPrices returns the shared all-static-prices
        // cache by reference. Work only on a response-local copy when this
        // response actually needs a fallback price.
        Dictionary<MongoId, double>? filled = null;
        foreach (var template in _fallbackTemplates)
        {
            if (prices.TryGetValue(template, out var price) && price > 0d)
            {
                continue;
            }

            filled ??= new Dictionary<MongoId, double>(prices);
            filled[template] = _fallbackPrice;
        }

        if (filled is not null)
        {
            response.Prices = filled;
        }
    }
}
