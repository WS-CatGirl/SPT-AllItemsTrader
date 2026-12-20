using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using FurinaTrader.Shared;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Inventory;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Modding.Custom;
using SPTarkov.Server.Core.Utils;
using Path = System.IO.Path;

namespace FurinaTrader.Server;

internal sealed class SiccService
{
    private readonly ISptLogger<ModEntry> _logger;
    private readonly TemplateTable _templateTable;
    private readonly CustomItemService _customItemService;
    private readonly InventoryHelper _inventoryHelper;
    private readonly HttpResponseUtil _httpResponseUtil;

    private List<string> _keys = new();
    private bool _ready;

    public SiccService(
        ISptLogger<ModEntry> logger,
        TemplateTable templateTable,
        CustomItemService customItemService,
        InventoryHelper inventoryHelper,
        HttpResponseUtil httpResponseUtil)
    {
        _logger = logger;
        _templateTable = templateTable;
        _customItemService = customItemService;
        _inventoryHelper = inventoryHelper;
        _httpResponseUtil = httpResponseUtil;
    }

    public SiccDefinition? LoadDefinition(string dataDir)
    {
        var path = Path.Combine(dataDir, "sicc-keys.json");
        try
        {
            return JsonSerializer.Deserialize<SiccDefinition>(File.ReadAllText(path), RuntimeConfig.JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.Error($"[Furina-Trader] Cannot read sicc-keys.json: {ex.Message}", ex);
            return null;
        }
    }

    public bool TryInitialize(SiccDefinition sicc)
    {
        if (!ValidateDefinition(sicc) || !CreateTemplate())
        {
            _ready = false;
            return false;
        }

        // Keep this list immutable so a request handler never reads a half-built one.
        _keys = sicc.Keys.ToList();
        _ready = true;
        return true;
    }

    public bool TryUnpack(
        PmcData pmcData,
        OpenRandomLootContainerRequestData request,
        MongoId sessionId,
        ItemEventRouterResponse output)
    {
        var before = new HashSet<MongoId>();
        try
        {
            if (pmcData?.Inventory?.Items is null || request is null || output is null)
            {
                return false;
            }

            var item = pmcData.Inventory.Items.FirstOrDefault(i => i.Id == request.Item);
            if (item is null || !item.Template.ToString().Equals(FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            _logger.Info($"[Furina-Trader] Unpack requested for SICC instance {item.Id} by session {sessionId}.", null);
            if (!_ready || _keys.Count != SiccRules.ExpectedKeyCount)
            {
                _logger.Error("[Furina-Trader] Unpack requested before the SICC data was ready; SICC kept.", null);
                AppendError(output, FurinaConstants.ModName + ": the SICC data is not ready. Nothing was changed.");
                return true;
            }

            foreach (var existing in pmcData.Inventory.Items)
            {
                before.Add(existing.Id);
            }

            var keyLists = new List<List<Item>>(_keys.Count);
            foreach (var keyTpl in _keys)
            {
                keyLists.Add(new List<Item>
                {
                    new()
                    {
                        Id = new MongoId(),
                        Template = keyTpl,
                    },
                });
            }

            if (!_inventoryHelper.CanPlaceItemsInInventory(sessionId, keyLists))
            {
                _logger.Info(
                    "[Furina-Trader] Unpack cancelled: the stash has not enough free space for 241 keys; SICC kept.",
                    null);
                AppendError(
                    output,
                    FurinaConstants.ModName + ": not enough free stash space to unpack the All-Keys SICC. Nothing was changed and the SICC was kept.");
                return true;
            }

            _inventoryHelper.AddItemsToStash(
                sessionId,
                new AddItemsDirectRequest
                {
                    ItemsWithModsToAdd = keyLists,
                    FoundInRaid = false,
                    Callback = null,
                    UseSortingTable = false,
                },
                pmcData,
                output);

            var hadWarnings = output.Warnings is { Count: > 0 };
            var warningCount = hadWarnings ? output.Warnings!.Count : 0;
            var added = pmcData.Inventory.Items.Where(i => !before.Contains(i.Id)).ToList();
            var addedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var addedItem in added)
            {
                addedTemplates.Add(addedItem.Template.ToString());
            }

            if (SiccRules.RequiresRollback(_keys.Count, _keys, added.Count, addedTemplates, hadWarnings))
            {
                RollbackAddedItems(pmcData, sessionId, output, before);
                if (hadWarnings)
                {
                    _logger.Warning(
                        $"[Furina-Trader] Unpack aborted after {warningCount} stash warning(s); rolled back any added keys and kept the SICC.",
                        null);
                }
                else
                {
                    _logger.Error(
                        $"[Furina-Trader] Post-add validation failed (expected 241 keys, added {added.Count}, distinct templates {addedTemplates.Count}); rolling back and keeping the SICC.",
                        null);
                    AppendError(
                        output,
                        FurinaConstants.ModName + ": the SICC unpack could not be verified. All added keys were rolled back and the SICC was kept.");
                }
                return true;
            }

            _inventoryHelper.RemoveItem(pmcData, request.Item, sessionId, output);
            _logger.Info(
                $"[Furina-Trader] Unpacked All-Keys SICC {item.Id}: granted {added.Count} keys (not FiR) and consumed the SICC.",
                null);
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error("[Furina-Trader] Exception while unpacking the All-Keys SICC; attempting rollback.", ex);
            try
            {
                RollbackAddedItems(pmcData, sessionId, output, before);
                AppendError(
                    output,
                    FurinaConstants.ModName + ": the SICC unpack failed unexpectedly. Any added keys were rolled back and the SICC was kept where possible.");
            }
            catch (Exception rollbackEx)
            {
                _logger.Error("[Furina-Trader] Rollback after unpack failure also failed: " + rollbackEx, rollbackEx);
            }

            return true;
        }
    }

    private bool ValidateDefinition(SiccDefinition sicc)
    {
        if (sicc.TemplateId != FurinaConstants.SiccTemplateId ||
            sicc.TraderId != FurinaConstants.RossiTraderId ||
            sicc.OriginalTemplateId != FurinaConstants.OriginalSiccTemplateId ||
            sicc.ParentTemplateId != FurinaConstants.RandomLootContainerParentTemplateId)
        {
            _logger.Error(
                $"[Furina-Trader] sicc-keys.json ids do not match this build (SICC {sicc.TemplateId}, trader {sicc.TraderId}).",
                null);
            return false;
        }

        if (sicc.KeyCount != SiccRules.ExpectedKeyCount || sicc.Keys is null ||
            !SiccRules.ValidateKeys(
                sicc.Keys,
                k => _templateTable.Items.ContainsKey(new MongoId(k))))
        {
            _logger.Error(
                "[Furina-Trader] sicc-keys.json must contain exactly 241 distinct known key template ids.",
                null);
            return false;
        }

        if (_templateTable.Items.ContainsKey(new MongoId(FurinaConstants.SiccTemplateId)))
        {
            _logger.Error(
                $"[Furina-Trader] Template id {FurinaConstants.SiccTemplateId} already exists in this SPT installation; SICC not created.",
                null);
            return false;
        }

        return true;
    }

    private bool CreateTemplate()
    {
        var details = new NewItemFromCloneDetails
        {
            ItemTplToClone = FurinaConstants.OriginalSiccTemplateId,
            ParentId = FurinaConstants.RandomLootContainerParentTemplateId,
            NewId = FurinaConstants.SiccTemplateId,
            NewItemName = "item_container_allkeys_sicc",
            OverrideProperties = new TemplateItemProperties
            {
                Grids = new List<Grid>(),
            },
            AddToHandbook = false,
            AddToFleaPriceDb = false,
            AddToWeaponShelf = false,
            Locales = new Dictionary<string, LocaleDetails>(),
        };

        CreateItemResult result;
        try
        {
            result = _customItemService.CreateItemFromClone(details, Assembly.GetExecutingAssembly());
        }
        catch (Exception ex)
        {
            _logger.Error("[Furina-Trader] CustomItemService failed while cloning the SICC: " + ex, ex);
            return false;
        }

        if (!result.Success)
        {
            _logger.Error(
                "[Furina-Trader] Could not create the custom SICC template: " + string.Join("; ", result.Errors ?? new List<string>()),
                null);
            return false;
        }

        if (!_templateTable.Items.TryGetValue(new MongoId(FurinaConstants.SiccTemplateId), out var created) ||
            created.Properties is null)
        {
            _logger.Error("[Furina-Trader] CustomItemService reported success but the SICC template is missing.", null);
            return false;
        }

        if (created.Parent.ToString() != FurinaConstants.RandomLootContainerParentTemplateId)
        {
            _logger.Error(
                $"[Furina-Trader] Custom SICC has unexpected parent {created.Parent}; expected {FurinaConstants.RandomLootContainerParentTemplateId} (SingleUseContainer).",
                null);
            return false;
        }

        created.Properties.Grids = new List<Grid>();
        created.Properties.Width = 2;
        created.Properties.Height = 1;
        created.Properties.StackMaxSize = 1;

        if (_templateTable.Items.TryGetValue(new MongoId(FurinaConstants.OriginalSiccTemplateId), out var original) &&
            (original.Properties?.Prefab is null || string.IsNullOrEmpty(original.Properties.Prefab.Path)))
        {
            _logger.Error("[Furina-Trader] Original SICC prefab is not available in this installation.", null);
            return false;
        }

        return true;
    }

    private void RollbackAddedItems(
        PmcData pmcData,
        MongoId sessionId,
        ItemEventRouterResponse output,
        HashSet<MongoId> before)
    {
        if (pmcData?.Inventory?.Items is null || before.Count == 0)
        {
            return;
        }

        var addedIds = new HashSet<MongoId>(
            pmcData.Inventory.Items.Where(i => !before.Contains(i.Id)).Select(i => i.Id));
        if (addedIds.Count == 0)
        {
            return;
        }

        pmcData.Inventory.Items.RemoveAll(i => addedIds.Contains(i.Id));

        if (output?.ProfileChanges is not null &&
            output.ProfileChanges.TryGetValue(sessionId, out var profileChange) &&
            profileChange?.Items?.NewItems is not null)
        {
            profileChange.Items.NewItems.RemoveAll(i => addedIds.Contains(i.Id));
        }

        _logger.Info($"[Furina-Trader] Rolled back {addedIds.Count} added key item(s).", null);
    }

    private void AppendError(ItemEventRouterResponse output, string message)
    {
        try
        {
            _httpResponseUtil.AppendErrorToOutput(output, message, BackendErrorCodes.NotEnoughSpace);
        }
        catch (Exception ex)
        {
            _logger.Error("[Furina-Trader] Could not append an error to the unpack response: " + ex.Message, ex);
        }
    }
}
