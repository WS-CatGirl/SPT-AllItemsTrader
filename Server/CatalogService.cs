using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using FurinaTrader.Shared;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;
using Path = System.IO.Path;

namespace FurinaTrader.Server;

internal sealed class CatalogService
{
    private readonly ISptLogger<ModEntry> _logger;
    private readonly TemplateTable _templateTable;
    private readonly PresetHelper _presetHelper;
    private readonly RuntimeConfig _config;

    public CatalogService(
        ISptLogger<ModEntry> logger,
        TemplateTable templateTable,
        PresetHelper presetHelper,
        RuntimeConfig config)
    {
        _logger = logger;
        _templateTable = templateTable;
        _presetHelper = presetHelper;
        _config = config;
    }

    public bool SiccListingAdded { get; private set; }

    public CatalogDocument? Load(bool enableModeItems, string dataDir)
    {
        if (enableModeItems)
        {
            _logger.Info(
                "[Furina-Trader] Catalogue mode: runtime (enable_mode_items=true); reading live templates, default presets and prices.",
                null);
            return new RuntimeCatalogBuilder(_templateTable, _presetHelper, _logger).Build();
        }

        _logger.Info(
            "[Furina-Trader] Catalogue mode: bundled 5.0.0 baseline snapshot (enable_mode_items=false).",
            null);
        var path = Path.Combine(dataDir, "catalog.json");
        CatalogDocument? catalog;
        try
        {
            catalog = JsonSerializer.Deserialize<CatalogDocument>(
                File.ReadAllText(path),
                RuntimeConfig.JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.Error($"[Furina-Trader] Cannot read catalog {path}: {ex.Message}", ex);
            return null;
        }

        if (catalog is null || catalog.SchemaVersion != 1 || catalog.Listings is null || catalog.Listings.Count == 0)
        {
            _logger.Error("[Furina-Trader] catalog.json is empty or has an unsupported schemaVersion.", null);
            return null;
        }

        return catalog;
    }

    public bool BuildAssorts(
        CatalogDocument catalog,
        SiccDefinition sicc,
        bool includeSicc,
        out Dictionary<TraderKind, OfferBucket> buckets)
    {
        var bucketMap = TraderDefinitions.All.ToDictionary(d => d.Kind, _ => new OfferBucket());
        buckets = bucketMap;
        SiccListingAdded = false;
        var rossi = bucketMap[TraderKind.Rossi];

        if (includeSicc && !_config.ExcludedTemplates.Contains(FurinaConstants.SiccTemplateId))
        {
            double basePrice;
            if (!_config.PriceOverrides.TryGetValue(FurinaConstants.SiccTemplateId, out basePrice) &&
                !_config.PriceOverrides.TryGetValue(FurinaConstants.OriginalSiccTemplateId, out basePrice))
            {
                if (_config.EnableModeItems)
                {
                    basePrice = RuntimeCatalogBuilder.LookupLiveBasePrice(
                                     _templateTable,
                                     FurinaConstants.OriginalSiccTemplateId)
                                 ?? _config.FallbackPrice;
                }
                else
                {
                    basePrice = double.IsFinite(sicc.BasePrice) && sicc.BasePrice > 0
                        ? sicc.BasePrice
                        : _config.FallbackPrice;
                }
            }

            if (PricingRules.TryRoundPrice(basePrice, _config.PriceMultiplier, out var siccPrice))
            {
                var root = new Item
                {
                    Id = new MongoId(),
                    Template = FurinaConstants.SiccTemplateId,
                    ParentId = "hideout",
                    SlotId = "hideout",
                };
                ApplyRootStock(root.Template, root);
                AddOffer(rossi.Items, rossi.Scheme, rossi.Loyalty, new List<Item> { root }, siccPrice);
                rossi.RootOffers++;
                SiccListingAdded = true;
            }
            else
            {
                _logger.Warning("[Furina-Trader] Custom SICC price is invalid; custom SICC not listed.", null);
            }
        }

        var skippedExcluded = 0;
        var skippedBadTemplate = 0;
        var skippedBadShape = 0;

        foreach (var listing in catalog.Listings)
        {
            if (listing is null || string.IsNullOrWhiteSpace(listing.Tpl) || listing.Nodes is null || listing.Nodes.Count == 0)
            {
                skippedBadShape++;
                continue;
            }

            if (_config.ExcludedTemplates.Contains(listing.Tpl))
            {
                skippedExcluded++;
                continue;
            }

            if (!PricingRules.TryResolveBasePrice(
                    listing,
                    _config,
                    tpl => _templateTable.Items.ContainsKey(new MongoId(tpl)),
                    out var baseSum))
            {
                skippedBadTemplate++;
                continue;
            }

            if (!PricingRules.TryRoundPrice(baseSum, _config.PriceMultiplier, out var price))
            {
                _logger.Warning($"[Furina-Trader] Listing {listing.Tpl}: price overflows, skipped.", null);
                continue;
            }

            if (!TryBuildListingItems(listing, out var built))
            {
                skippedBadShape++;
                continue;
            }

            var kind = TraderDefinitions.Classify(_templateTable, listing.Tpl);
            var bucket = bucketMap[kind];
            var root = built[0];
            ApplyRootStock(root.Template, root);
            AddOffer(bucket.Items, bucket.Scheme, bucket.Loyalty, built, price);
            bucket.RootOffers++;
        }

        var totalOffers = bucketMap.Values.Sum(b => b.RootOffers);
        var mode = _config.EnableModeItems ? "runtime" : "baseline";
        var perTrader = string.Join(
            ", ",
            TraderDefinitions.All.Select(d => $"{d.Key}={bucketMap[d.Kind].RootOffers}"));
        _logger.Info(
            $"[Furina-Trader] Assort summary ({mode}): listings={catalog.Listings.Count}, offered={totalOffers}, " +
            $"fallbackPrice={_config.FallbackPrice.ToString(CultureInfo.InvariantCulture)}, " +
            $"skippedExcluded={skippedExcluded}, skippedMissingTemplate={skippedBadTemplate}, skippedBadShape={skippedBadShape}, " +
            $"perTrader=[{perTrader}].",
            null);

        if (totalOffers == 0)
        {
            _logger.Error("[Furina-Trader] No offers were built; traders not registered.", null);
            return false;
        }

        foreach (var definition in TraderDefinitions.All)
        {
            if (bucketMap[definition.Kind].RootOffers == 0)
            {
                _logger.Warning(
                    $"[Furina-Trader] Trader {definition.Key} has no offers (all excluded or unavailable?).",
                    null);
            }
        }

        return true;
    }

    public static HashSet<MongoId> CollectSellSupplyTemplates(CatalogDocument catalog)
    {
        var templates = new HashSet<MongoId> { new(FurinaConstants.SiccTemplateId) };
        foreach (var listing in catalog.Listings)
        {
            if (listing?.Nodes is null)
            {
                continue;
            }

            foreach (var node in listing.Nodes)
            {
                if (node is null || string.IsNullOrWhiteSpace(node.Tpl))
                {
                    continue;
                }

                templates.Add(new MongoId(node.Tpl));
            }
        }

        return templates;
    }

    private bool TryBuildListingItems(CatalogListing listing, out List<Item> built)
    {
        built = new List<Item>(listing.Nodes.Count);
        var ids = new MongoId[listing.Nodes.Count];
        for (var i = 0; i < listing.Nodes.Count; i++)
        {
            var node = listing.Nodes[i];
            if (i > 0 && (node.Parent < 0 || node.Parent >= i))
            {
                return false;
            }

            ids[i] = new MongoId();
            var item = new Item
            {
                Id = ids[i],
                Template = node.Tpl,
                ParentId = i == 0 ? "hideout" : ids[node.Parent].ToString(),
                SlotId = i == 0 ? "hideout" : node.Slot,
                Location = null,
                Desc = null,
                Upd = i == 0 ? null : TryConvertUpd(node.Upd),
            };
            built.Add(item);
        }

        return built.Count > 0;
    }

    private static Upd? TryConvertUpd(JsonElement? update)
    {
        if (update is not { } element || element.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        bool? foldedValue = null;
        if (element.TryGetProperty("Foldable", out var foldable) &&
            foldable.ValueKind == JsonValueKind.Object &&
            foldable.TryGetProperty("Folded", out var folded) &&
            (folded.ValueKind == JsonValueKind.True || folded.ValueKind == JsonValueKind.False))
        {
            foldedValue = folded.GetBoolean();
        }

        double? stackCount = null;
        if (element.TryGetProperty("StackObjectsCount", out var stack) &&
            stack.ValueKind == JsonValueKind.Number &&
            stack.TryGetDouble(out var count) &&
            double.IsFinite(count) && count > 0)
        {
            stackCount = count;
        }

        if (foldedValue is null && stackCount is null)
        {
            return null;
        }

        return new Upd
        {
            Foldable = foldedValue is { } foldedBool ? new UpdFoldable { Folded = foldedBool } : null,
            StackObjectsCount = stackCount,
        };
    }

    private void ApplyRootStock(MongoId rootTemplate, Item root)
    {
        var templateId = rootTemplate.ToString();
        double? stock = null;
        if (_config.StockOverrides.TryGetValue(templateId, out var direct))
        {
            stock = direct;
        }
        else if (templateId.Equals(FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase) &&
                 _config.StockOverrides.TryGetValue(FurinaConstants.OriginalSiccTemplateId, out var original))
        {
            stock = original;
        }

        root.Upd = stock is { } finite
            ? new Upd { UnlimitedCount = false, StackObjectsCount = finite }
            : new Upd { UnlimitedCount = true, StackObjectsCount = 9_999_999d };
    }

    private static void AddOffer(
        List<Item> items,
        Dictionary<MongoId, List<List<BarterScheme>>> scheme,
        Dictionary<MongoId, int> loyalty,
        List<Item> built,
        long price)
    {
        var rootId = built[0].Id;
        items.AddRange(built);
        scheme[rootId] = new List<List<BarterScheme>>
        {
            new()
            {
                new BarterScheme
                {
                    Count = price,
                    Template = FurinaConstants.RoublesTemplateId,
                },
            },
        };
        loyalty[rootId] = 1;
    }

    internal sealed class OfferBucket
    {
        public List<Item> Items { get; } = new();
        public Dictionary<MongoId, List<List<BarterScheme>>> Scheme { get; } = new();
        public Dictionary<MongoId, int> Loyalty { get; } = new();
        public int RootOffers { get; set; }
    }
}
