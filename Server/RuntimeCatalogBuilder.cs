using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using FurinaTrader.Shared;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace FurinaTrader.Server;

/// <summary>
/// Builds the trader catalogue from the live 4.1.6 template/preset/price tables.
/// It mirrors the rules used by tools/generate_catalog.py for the bundled
/// baseline snapshot, but only relies on public SPT server APIs and runs after
/// other mods have registered their content.
/// </summary>
internal sealed class RuntimeCatalogBuilder
{
    private const string AmmoPackParentId = "543be5cb4bdc2deb348b4568";

    private static readonly HashSet<string> EquipmentBaseClasses = new(StringComparer.OrdinalIgnoreCase)
    {
        "5448e54d4bdc2dcc718b4568", // Armor
        "5a341c4086f77401f2541505", // Headwear
        "5448e5284bdc2dcb718b4567", // Vest
    };

    private readonly TemplateTable _templates;
    private readonly PresetHelper _presetHelper;
    private readonly ISptLogger<ModEntry> _logger;
    private readonly Dictionary<string, double> _handbookPrices =
        new(StringComparer.OrdinalIgnoreCase);

    public RuntimeCatalogBuilder(
        TemplateTable templates,
        PresetHelper presetHelper,
        ISptLogger<ModEntry> logger)
    {
        _templates = templates;
        _presetHelper = presetHelper;
        _logger = logger;

        var handbookItems = _templates.Handbook?.Items;
        if (handbookItems is not null)
        {
            foreach (var entry in handbookItems)
            {
                if (entry is null || entry.Price is not { } price ||
                    !double.IsFinite(price) || price <= 0)
                {
                    continue;
                }

                var tpl = entry.Id.ToString();
                if (!string.IsNullOrWhiteSpace(tpl))
                {
                    _handbookPrices[tpl] = price;
                }
            }
        }
    }

    /// <summary>
    /// Price-book value for an item at runtime: live flea price sheet first,
    /// then a positive handbook price. Missing prices are returned as null;
    /// the caller applies priceOverrides and fallbackPrice.
    /// </summary>
    public static double? LookupLiveBasePrice(TemplateTable templates, string tpl)
    {
        if (templates.Prices is not null &&
            templates.Prices.TryGetValue(new MongoId(tpl), out var sheetPrice) &&
            double.IsFinite(sheetPrice) && sheetPrice > 0)
        {
            return sheetPrice;
        }

        var handbookItems = templates.Handbook?.Items;
        if (handbookItems is not null)
        {
            foreach (var entry in handbookItems)
            {
                if (entry is null ||
                    !string.Equals(entry.Id.ToString(), tpl, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (entry.Price is { } price && double.IsFinite(price) && price > 0)
                {
                    return price;
                }
            }
        }

        return null;
    }

    public CatalogDocument? Build()
    {
        try
        {
            var eligible = new List<TemplateItem>();
            foreach (var template in _templates.Items.Values)
            {
                if (template is null || template.Type is null ||
                    !string.Equals(template.Type, "Item", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var templateId = template.Id.ToString();
                if (templateId.Equals(FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase))
                {
                    // The custom SICC is added explicitly at the front by BuildAssort.
                    continue;
                }

                if (string.IsNullOrWhiteSpace(template.Properties?.Prefab?.Path))
                {
                    continue;
                }

                eligible.Add(template);
            }

            eligible.Sort((a, b) => string.CompareOrdinal(a.Id.ToString(), b.Id.ToString()));

            var presetByRoot = new Dictionary<string, Preset>(StringComparer.OrdinalIgnoreCase);
            var duplicatePresetRoots = 0;
            foreach (var preset in _presetHelper.GetDefaultPresets().Values
                         .OrderBy(p => p.Id.ToString(), StringComparer.Ordinal))
            {
                if (preset is null || preset.Encyclopedia is not { } encyclopedia)
                {
                    continue;
                }

                var rootTpl = encyclopedia.ToString();
                if (string.IsNullOrWhiteSpace(rootTpl))
                {
                    continue;
                }

                if (!presetByRoot.TryAdd(rootTpl, preset))
                {
                    duplicatePresetRoots++;
                }
            }

            var listings = new List<CatalogListing>(eligible.Count);
            var presetRootsUsed = 0;
            var malformedPresets = 0;
            var lockedPlateRoots = 0;
            var lockedPlateNodes = 0;
            var ammoPacksFilled = 0;
            var ammoNodesInserted = 0;

            foreach (var template in eligible)
            {
                var rootTpl = template.Id.ToString();
                var nodes = new List<CatalogNode>();
                var hasPreset = presetByRoot.TryGetValue(rootTpl, out var preset);

                if (hasPreset)
                {
                    if (TryBuildPresetNodes(preset!, rootTpl, out var presetNodes, out var error))
                    {
                        nodes = presetNodes;
                        presetRootsUsed++;
                    }
                    else
                    {
                        malformedPresets++;
                        _logger.Warning(
                            $"[Furina-Trader] Runtime preset for root {rootTpl} is malformed ({error}); using a single root item instead.",
                            null);
                        nodes.Add(NewNode(rootTpl, null, -1, null));
                        AppendNonPresetChildren(template, nodes, out var plates, out var ammoPacks);
                        TrackNonPresetChildren(plates, ammoPacks, ref lockedPlateRoots, ref lockedPlateNodes, ref ammoNodesInserted, ref ammoPacksFilled);
                    }
                }
                else
                {
                    nodes.Add(NewNode(rootTpl, null, -1, null));
                    AppendNonPresetChildren(template, nodes, out var plates, out var ammoPacks);
                    TrackNonPresetChildren(plates, ammoPacks, ref lockedPlateRoots, ref lockedPlateNodes, ref ammoNodesInserted, ref ammoPacksFilled);
                }

                listings.Add(new CatalogListing { Tpl = rootTpl, Nodes = nodes });
            }

            _logger.Info(
                $"[Furina-Trader] Runtime catalogue: eligibleRoots={eligible.Count}, presetsUsed={presetRootsUsed}, " +
                $"duplicatePresetRoots={duplicatePresetRoots}, malformedPresets={malformedPresets}, " +
                $"lockedPlateRoots={lockedPlateRoots}, lockedPlateNodes={lockedPlateNodes}, " +
                $"ammoPacksFilled={ammoPacksFilled}, ammoNodesInserted={ammoNodesInserted}.",
                null);

            return new CatalogDocument { SchemaVersion = 1, Listings = listings };
        }
        catch (Exception ex)
        {
            _logger.Error("[Furina-Trader] Runtime catalogue build failed: " + ex, ex);
            return null;
        }
    }

    private void TrackNonPresetChildren(
        int plates,
        int ammoPacks,
        ref int lockedPlateRoots,
        ref int lockedPlateNodes,
        ref int ammoNodesInserted,
        ref int ammoPacksFilled)
    {
        if (plates > 0)
        {
            lockedPlateRoots++;
            lockedPlateNodes += plates;
        }

        if (ammoPacks > 0)
        {
            ammoPacksFilled++;
            ammoNodesInserted += ammoPacks;
        }
    }

    private void AppendNonPresetChildren(
        TemplateItem template,
        List<CatalogNode> nodes,
        out int platesAdded,
        out int ammoNodesAdded)
    {
        platesAdded = 0;
        ammoNodesAdded = 0;

        if (IsEquipment(template))
        {
            platesAdded = AppendLockedPlateNodes(template, nodes);
        }
        else if (string.Equals(template.Parent.ToString(), AmmoPackParentId, StringComparison.OrdinalIgnoreCase))
        {
            ammoNodesAdded = AppendAmmoPackNode(template, nodes);
        }
    }

    private bool IsEquipment(TemplateItem template)
    {
        TemplateItem? current = template;
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (current is not null && visited.Add(current.Id.ToString()))
        {
            var currentId = current.Id.ToString();
            if (EquipmentBaseClasses.Contains(currentId))
            {
                return true;
            }

            if (!_templates.Items.TryGetValue(current.Parent, out var parent))
            {
                return false;
            }

            current = parent;
        }

        return false;
    }

    private int AppendLockedPlateNodes(TemplateItem template, List<CatalogNode> nodes)
    {
        var added = 0;
        foreach (var slot in template.Properties?.Slots ?? Enumerable.Empty<Slot>())
        {
            var first = slot.Properties?.Filters?.FirstOrDefault();
            if (first is null || first.Locked != true || first.Plate is not { } plate)
            {
                continue;
            }

            var plateTpl = plate.ToString();
            if (string.IsNullOrWhiteSpace(plateTpl))
            {
                continue;
            }

            nodes.Add(NewNode(plateTpl, slot.Name, 0, null));
            added++;
        }

        return added;
    }

    private int AppendAmmoPackNode(TemplateItem template, List<CatalogNode> nodes)
    {
        var stack = template.Properties?.StackSlots?.FirstOrDefault();
        if (stack is null)
        {
            return 0;
        }

        var first = stack.Properties?.Filters?.FirstOrDefault();
        MongoId? ammoId = first?.Filter?.FirstOrDefault();
        if (ammoId is not { } ammo)
        {
            return 0;
        }

        var ammoTpl = ammo.ToString();
        if (string.IsNullOrWhiteSpace(ammoTpl))
        {
            return 0;
        }

        var count = stack.MaxCount is { } maxCount && maxCount > 0
            ? Math.Floor(maxCount)
            : 0d;
        if (count <= 0)
        {
            return 0;
        }

        var upd = JsonSerializer.SerializeToElement(
            new Dictionary<string, object?> { ["StackObjectsCount"] = count });
        nodes.Add(NewNode(ammoTpl, stack.Name, 0, upd));
        return 1;
    }

    private bool TryBuildPresetNodes(
        Preset preset,
        string rootTpl,
        out List<CatalogNode> nodes,
        out string? error)
    {
        nodes = new List<CatalogNode>();
        error = null;

        var raw = preset.Items;
        if (raw is null || raw.Count == 0)
        {
            error = "empty _items";
            return false;
        }

        var first = raw[0];
        if (first is null || !string.Equals(first.Id.ToString(), preset.Parent.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            error = "root _id does not match preset _parent";
            return false;
        }

        if (!string.Equals(first.Template.ToString(), rootTpl, StringComparison.OrdinalIgnoreCase))
        {
            error = "root _tpl does not match _encyclopedia";
            return false;
        }

        if (preset.Encyclopedia is { } encyclopedia &&
            !string.Equals(encyclopedia.ToString(), rootTpl, StringComparison.OrdinalIgnoreCase))
        {
            error = "preset _encyclopedia does not match the root item";
            return false;
        }

        var index = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < raw.Count; i++)
        {
            var rawItem = raw[i];
            var id = rawItem?.Id.ToString();
            if (rawItem is null || string.IsNullOrWhiteSpace(id) || !index.TryAdd(id, i))
            {
                error = "duplicate or empty item _id";
                return false;
            }
        }

        for (var i = 0; i < raw.Count; i++)
        {
            var rawItem = raw[i];
            var tpl = rawItem.Template.ToString();
            if (string.IsNullOrWhiteSpace(tpl))
            {
                error = "empty item _tpl";
                return false;
            }

            if (i == 0)
            {
                nodes.Add(NewNode(tpl, null, -1, null));
                continue;
            }

            var parentId = rawItem.ParentId;
            if (string.IsNullOrWhiteSpace(parentId) ||
                !index.TryGetValue(parentId, out var parentIndex) ||
                parentIndex >= i)
            {
                error = "parentId does not reference an earlier item";
                return false;
            }

            nodes.Add(NewNode(tpl, rawItem.SlotId, parentIndex, TryConvertPresetUpd(rawItem.Upd)));
        }

        return nodes.Count == raw.Count;
    }

    private static JsonElement? TryConvertPresetUpd(Upd? upd)
    {
        if (upd is null)
        {
            return null;
        }

        var payload = new Dictionary<string, object?>();
        if (upd.Foldable is { } foldable && foldable.Folded is { } folded)
        {
            payload["Foldable"] = new Dictionary<string, object?> { ["Folded"] = folded };
        }

        if (upd.StackObjectsCount is { } count)
        {
            payload["StackObjectsCount"] = count;
        }

        return payload.Count == 0 ? null : JsonSerializer.SerializeToElement(payload);
    }

    private CatalogNode NewNode(string tpl, string? slot, int parent, JsonElement? upd)
    {
        return new CatalogNode
        {
            Tpl = tpl,
            Slot = slot,
            Parent = parent,
            Upd = upd,
            BasePrice = PriceAt(tpl),
        };
    }

    private double? PriceAt(string tpl)
    {
        if (_templates.Prices is not null &&
            _templates.Prices.TryGetValue(new MongoId(tpl), out var sheetPrice) &&
            double.IsFinite(sheetPrice) && sheetPrice > 0)
        {
            return sheetPrice;
        }

        if (_handbookPrices.TryGetValue(tpl, out var handbookPrice) &&
            double.IsFinite(handbookPrice) && handbookPrice > 0)
        {
            return handbookPrice;
        }

        return null;
    }
}
