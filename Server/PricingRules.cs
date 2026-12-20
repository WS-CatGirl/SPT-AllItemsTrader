using System;

namespace FurinaTrader.Server;

/// <summary>
/// Pure pricing rules shared by the live mod and the automated tests.
/// </summary>
internal static class PricingRules
{
    public static double EffectivePrice(CatalogNode node, RuntimeConfig config)
    {
        if (config.PriceOverrides.TryGetValue(node.Tpl, out var overridden))
        {
            return overridden;
        }

        if (node.BasePrice is { } basePrice && double.IsFinite(basePrice) && basePrice > 0)
        {
            return basePrice;
        }

        return config.FallbackPrice;
    }

    public static bool TryResolveBasePrice(
        CatalogListing listing,
        RuntimeConfig config,
        Func<string, bool> templateExists,
        out double baseSum)
    {
        baseSum = 0d;
        if (listing.Nodes is null || listing.Nodes.Count == 0)
        {
            return false;
        }

        for (var i = 0; i < listing.Nodes.Count; i++)
        {
            var node = listing.Nodes[i];
            if (node is null || string.IsNullOrWhiteSpace(node.Tpl))
            {
                return false;
            }

            if (i == 0)
            {
                if (!string.Equals(node.Tpl, listing.Tpl, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            else if (node.Parent < 0 || node.Parent >= i)
            {
                return false;
            }

            if (!templateExists(node.Tpl))
            {
                return false;
            }

            baseSum += EffectivePrice(node, config);
        }

        return true;
    }

    public static bool TryRoundPrice(double baseSum, double multiplier, out long price)
    {
        price = 0;
        var raw = baseSum * multiplier;
        if (double.IsNaN(raw) || double.IsInfinity(raw) || raw < 0)
        {
            return false;
        }

        var rounded = Math.Round(raw, MidpointRounding.AwayFromZero);
        if (rounded > long.MaxValue - 1d)
        {
            return false;
        }

        price = Math.Max(1L, (long)rounded);
        return true;
    }
}
