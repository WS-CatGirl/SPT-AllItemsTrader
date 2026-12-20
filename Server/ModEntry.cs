using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FurinaTrader.Shared;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Inventory;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Services.Modding.Custom;
using SPTarkov.Server.Core.Utils;
using Path = System.IO.Path;

namespace FurinaTrader.Server;

/// <summary>
/// Entry point of the server mod. Runs just before TraderRegistration callbacks:
/// other mods' Preload/GameCallbacks content and default presets are visible,
/// while profiles and trader callbacks have not loaded yet.
/// </summary>
[Injectable(InjectionType.Singleton, OnLoadOrder.TraderRegistration + 99999)]
public sealed class ModEntry : IOnLoad
{
    private const double UnlimitedStack = 9_999_999d;
    private const int ResupplySeconds = 3600;

    private readonly ISptLogger<ModEntry> _logger;
    private readonly CustomItemService _customItemService;
    private readonly TemplateTable _templateTable;
    private readonly TradersTable _tradersTable;
    private readonly ImageRouter _imageRouter;
    private readonly LocaleTable _localeTable;
    private readonly ModHelper _modHelper;
    private readonly TraderConfig _traderConfig;
    private readonly InventoryHelper _inventoryHelper;
    private readonly HttpResponseUtil _httpResponseUtil;
    private readonly PresetHelper _presetHelper;
    private readonly RagfairConfig _ragfairConfig;

    private string _dataDir = string.Empty;
    private RuntimeConfig? _config;
    private List<string> _keys = new();
    private bool _siccReady;

    public ModEntry(
        ISptLogger<ModEntry> logger,
        CustomItemService customItemService,
        TemplateTable templateTable,
        TradersTable tradersTable,
        ImageRouter imageRouter,
        LocaleTable localeTable,
        ModHelper modHelper,
        TraderConfig traderConfig,
        InventoryHelper inventoryHelper,
        HttpResponseUtil httpResponseUtil,
        PresetHelper presetHelper,
        RagfairConfig ragfairConfig)
    {
        _logger = logger;
        _customItemService = customItemService;
        _templateTable = templateTable;
        _tradersTable = tradersTable;
        _imageRouter = imageRouter;
        _localeTable = localeTable;
        _modHelper = modHelper;
        _traderConfig = traderConfig;
        _inventoryHelper = inventoryHelper;
        _httpResponseUtil = httpResponseUtil;
        _presetHelper = presetHelper;
        _ragfairConfig = ragfairConfig;
    }

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            Run();
        }
        catch (Exception ex)
        {
            _logger.Error("[Furina-Trader] Fatal error during load; mod not enabled: " + ex, ex);
        }

        return Task.CompletedTask;
    }

    private void Run()
    {
        var modDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (string.IsNullOrWhiteSpace(modDir))
        {
            _logger.Error("[Furina-Trader] Cannot locate mod directory from assembly path.", null);
            return;
        }

        _dataDir = Path.Combine(modDir, "Data");

        _config = LoadConfig(Path.Combine(_dataDir, "config.jsonc"));
        if (_config is null)
        {
            _logger.Info("[Furina-Trader] Not loaded (config missing/invalid/disabled).", null);
            return;
        }

        _logger.Info(
            $"[Furina-Trader] Config loaded: enabled=true, enable_mode_items={(_config.EnableModeItems ? "true" : "false")}.",
            null);

        CatalogDocument? catalog;
        if (_config.EnableModeItems)
        {
            _logger.Info(
                "[Furina-Trader] Catalogue mode: runtime (enable_mode_items=true); reading live templates, default presets and prices.",
                null);
            catalog = new RuntimeCatalogBuilder(_templateTable, _presetHelper, _logger).Build();
            if (catalog is null)
            {
                return;
            }
        }
        else
        {
            _logger.Info(
                "[Furina-Trader] Catalogue mode: bundled 4.1.6 baseline snapshot (enable_mode_items=false).",
                null);
            if (!LoadCatalog(out catalog))
            {
                return;
            }
        }

        var sicc = LoadSiccDefinition();
        if (sicc is null || !ValidateSiccDefinition(sicc))
        {
            return;
        }

        if (!CreateCustomSicc())
        {
            return;
        }

        RegisterLocaleTexts();

        // From this point on every custom-SICC unpack request is ours. Keep
        // this list immutable so a request handler never reads a half-built one.
        _keys = sicc.Keys.ToList();
        _siccReady = true;
        try
        {
            OpenRandomLootContainerPatch.Install(this);
        }
        catch (Exception ex)
        {
            _siccReady = false;
            _logger.Error("[Furina-Trader] Failed to install the client unpack route; trader not registered: " + ex, ex);
            return;
        }

        if (!BuildAssorts(catalog!, sicc, out var buckets))
        {
            return;
        }

        var traderBases = new Dictionary<TraderKind, TraderBase>();
        foreach (var definition in TraderDefinitions.All)
        {
            var baseData = LoadTraderBase(definition);
            if (baseData is null)
            {
                return;
            }

            traderBases[definition.Kind] = baseData;
        }

        foreach (var definition in TraderDefinitions.All)
        {
            if (_tradersTable.ContainsKey(definition.Id))
            {
                _logger.Error(
                    $"[Furina-Trader] Trader id {definition.Id} ({definition.Key}) already exists; refusing to overwrite it or to register the other traders.",
                    null);
                return;
            }
        }

        var sellSupplyTemplates = CollectSellSupplyTemplates(catalog!);
        try
        {
            SellPriceSupplyPatch.Install(
                TraderDefinitions.All.Select(d => d.Id),
                sellSupplyTemplates,
                _config.FallbackPrice);
        }
        catch (Exception ex)
        {
            _siccReady = false;
            _logger.Error(
                "[Furina-Trader] Failed to install the sell-price fallback patch; traders not registered: " + ex,
                ex);
            return;
        }

        _logger.Info(
            $"[Furina-Trader] Sell-price fallback patch installed: traders={TraderDefinitions.All.Count}, " +
            $"candidateTemplates={sellSupplyTemplates.Count}, " +
            $"fallbackPrice={_config.FallbackPrice.ToString(CultureInfo.InvariantCulture)} " +
            "(fills missing/non-positive static prices in a per-response copy for our traders only; " +
            "handbook and shared cache untouched; priceOverrides and priceMultiplier not used).",
            null);

        var refresh = _traderConfig.UpdateTimeDefault > 0 ? _traderConfig.UpdateTimeDefault : ResupplySeconds;
        var totalOffers = 0;
        var totalRecords = 0;
        foreach (var definition in TraderDefinitions.All)
        {
            var bucket = buckets[definition.Kind];
            var trader = new Trader
            {
                Base = traderBases[definition.Kind],
                Assort = new TraderAssort
                {
                    NextResupply = ResupplySeconds,
                    Items = bucket.Items,
                    BarterScheme = bucket.Scheme,
                    LoyalLevelItems = bucket.Loyalty,
                },
                Dialogue = new Dictionary<string, List<string>?>(),
                QuestAssort = new Dictionary<string, Dictionary<MongoId, MongoId>>
                {
                    // SPT 4.1.6 PostDbLoadService.ValidateQuestAssortUnlocksExist
                    // reads these three keys with exact lowercase names.
                    ["started"] = new(),
                    ["success"] = new(),
                    ["fail"] = new(),
                },
            };

            if (!_tradersTable.TryAdd(definition.Id, trader))
            {
                _logger.Error(
                    $"[Furina-Trader] Trader id {definition.Id} ({definition.Key}) already exists; refusing to overwrite it.",
                    null);
                return;
            }

            _traderConfig.UpdateTime.Add(new UpdateTime
            {
                Name = FurinaConstants.ModName + " " + definition.EnglishName,
                TraderId = definition.Id,
                Seconds = new MinMax<int>(refresh, refresh),
            });

            var avatarPath = TraderDefinitions.AvatarPath(_dataDir, definition);
            if (File.Exists(avatarPath))
            {
                _imageRouter.AddRoute(definition.AvatarRouteKey, avatarPath);
            }
            else
            {
                _logger.Warning(
                    $"[Furina-Trader] Avatar file not found at {avatarPath}; {definition.Key} is registered without a local avatar route.",
                    null);
            }

            totalOffers += bucket.RootOffers;
            totalRecords += bucket.Items.Count;
            _logger.Info(
                $"[Furina-Trader] Registered trader {definition.Key} ({definition.Id}): {bucket.RootOffers} root offers, {bucket.Items.Count} item records.",
                null);
        }

        // SPT builds flea offers only for traders listed in RagfairConfig.Traders
        // (RagfairServer.RefreshTraderOffers/RagfairHelper.GetDisplayableAssorts).
        // Our OnLoad runs before RagfairCallbacks.OnLoad, so adding the four IDs
        // here makes SPT generate and expose their offers on the flea market at
        // startup and again on every resupply. The dictionary value is not a
        // toggle in SPT's reader; the key's presence marks the trader as a seller.
        foreach (var definition in TraderDefinitions.All)
        {
            if (_ragfairConfig.Traders.TryAdd(definition.Id, true))
            {
                continue;
            }

            _logger.Warning(
                $"[Furina-Trader] RagfairConfig.Traders already contains trader id {definition.Id} ({definition.Key}); keeping the existing entry unchanged.",
                null);
        }

        var fleaSellerIds = string.Join(
            ", ",
            TraderDefinitions.All.Select(definition => $"{definition.Key}={definition.Id}"));
        _logger.Info(
            $"[Furina-Trader] Flea market: seller IDs active in RagfairConfig.Traders: {fleaSellerIds}; SPT will generate flea offers from their assortments.",
            null);

        _logger.Info(
            $"[Furina-Trader] Registered traders={TraderDefinitions.All.Count}: {totalOffers} root offers, {totalRecords} item records. Custom SICC={(siccListingAdded ? "listed" : "not listed")} (Rossi).",
            null);
    }

    private bool siccListingAdded;

    private RuntimeConfig? LoadConfig(string path)
    {
        if (!File.Exists(path))
        {
            _logger.Error($"[Furina-Trader] Config not found: {path}", null);
            return null;
        }

        ModConfig? raw;
        try
        {
            raw = JsonSerializer.Deserialize<ModConfig>(File.ReadAllText(path), RuntimeConfig.JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.Error($"[Furina-Trader] Cannot read config {path}: {ex.Message}", ex);
            return null;
        }

        if (raw is null)
        {
            _logger.Error("[Furina-Trader] Config file is empty.", null);
            return null;
        }

        if (!raw.Enabled)
        {
            _logger.Info(
                "[Furina-Trader] enabled=false; mod disabled (no SICC template, trader offer or unpack handler installed).",
                null);
            return null;
        }

        if (double.IsNaN(raw.PriceMultiplier) || double.IsInfinity(raw.PriceMultiplier) || raw.PriceMultiplier <= 0)
        {
            _logger.Error("[Furina-Trader] priceMultiplier must be a positive finite number; mod not loaded.", null);
            return null;
        }

        if (double.IsNaN(raw.FallbackPrice) || double.IsInfinity(raw.FallbackPrice) || raw.FallbackPrice <= 0)
        {
            _logger.Error("[Furina-Trader] fallbackPrice must be a positive finite number; mod not loaded.", null);
            return null;
        }

        var knownTemplates = new HashSet<string>(
            _templateTable.Items.Keys.Select(k => k.ToString()),
            StringComparer.OrdinalIgnoreCase);

        var priceOverrides = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        if (raw.PriceOverrides is not null)
        {
            foreach (var (tpl, price) in raw.PriceOverrides)
            {
                if (!knownTemplates.Contains(tpl))
                {
                    _logger.Warning($"[Furina-Trader] priceOverrides: unknown template id '{tpl}' ignored.", null);
                    continue;
                }

                if (double.IsNaN(price) || double.IsInfinity(price) || price <= 0)
                {
                    _logger.Warning($"[Furina-Trader] priceOverrides: price for '{tpl}' must be positive; ignored.", null);
                    continue;
                }

                priceOverrides[tpl] = price;
            }
        }

        var stockOverrides = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        if (raw.StockOverrides is not null)
        {
            foreach (var (tpl, stock) in raw.StockOverrides)
            {
                if (!knownTemplates.Contains(tpl))
                {
                    _logger.Warning($"[Furina-Trader] stockOverrides: unknown template id '{tpl}' ignored.", null);
                    continue;
                }

                if (double.IsNaN(stock) || double.IsInfinity(stock) || stock < 1 || stock != Math.Floor(stock))
                {
                    _logger.Warning($"[Furina-Trader] stockOverrides: '{tpl}' must be a positive integer; ignored.", null);
                    continue;
                }

                stockOverrides[tpl] = stock;
            }
        }

        var excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (raw.ExcludedTemplates is not null)
        {
            foreach (var tpl in raw.ExcludedTemplates)
            {
                if (!knownTemplates.Contains(tpl) &&
                    !tpl.Equals(FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.Warning($"[Furina-Trader] excludedTemplates: unknown template id '{tpl}' ignored.", null);
                    continue;
                }

                excluded.Add(tpl);
            }
        }

        return new RuntimeConfig
        {
            Enabled = true,
            EnableModeItems = raw.EnableModeItems,
            PriceMultiplier = raw.PriceMultiplier,
            FallbackPrice = raw.FallbackPrice,
            PriceOverrides = priceOverrides,
            StockOverrides = stockOverrides,
            ExcludedTemplates = excluded,
        };
    }

    private bool LoadCatalog(out CatalogDocument? catalog)
    {
        catalog = null;
        var path = Path.Combine(_dataDir, "catalog.json");
        try
        {
            catalog = JsonSerializer.Deserialize<CatalogDocument>(
                File.ReadAllText(path),
                RuntimeConfig.JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.Error($"[Furina-Trader] Cannot read catalog {path}: {ex.Message}", ex);
            return false;
        }

        if (catalog is null || catalog.SchemaVersion != 1 || catalog.Listings is null || catalog.Listings.Count == 0)
        {
            _logger.Error("[Furina-Trader] catalog.json is empty or has an unsupported schemaVersion.", null);
            return false;
        }

        return true;
    }

    private SiccDefinition? LoadSiccDefinition()
    {
        var path = Path.Combine(_dataDir, "sicc-keys.json");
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

    private bool ValidateSiccDefinition(SiccDefinition sicc)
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

        if (sicc.KeyCount != 241 || sicc.Keys is null || sicc.Keys.Count != 241 ||
            sicc.Keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != 241)
        {
            _logger.Error("[Furina-Trader] sicc-keys.json must contain exactly 241 distinct key template ids.", null);
            return false;
        }

        var missingKeys = sicc.Keys.Where(k => !_templateTable.Items.ContainsKey(new MongoId(k))).ToList();
        if (missingKeys.Count > 0)
        {
            _logger.Error(
                $"[Furina-Trader] {missingKeys.Count} key template(s) are missing from this SPT installation (first: {missingKeys[0]}); SICC not created.",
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

    private bool CreateCustomSicc()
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

        // Belt and braces: an empty grid list guarantees there is no 5x5
        // storage even if a future SPT clone routine changes its override merge.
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

    private void RegisterLocaleTexts()
    {
        var siccId = FurinaConstants.SiccTemplateId;

        foreach (var pair in _localeTable.Global)
        {
            var language = pair.Key;
            var lazy = pair.Value;
            if (lazy is null)
            {
                continue;
            }

            lazy.AddTransformer(data =>
            {
                if (data is null)
                {
                    return data;
                }

                foreach (var definition in TraderDefinitions.All)
                {
                    data[$"{definition.Id} FullName"] = definition.DisplayName;
                    data[$"{definition.Id} FirstName"] = definition.DisplayName;
                    data[$"{definition.Id} Nickname"] = definition.DisplayName;
                    data[$"{definition.Id} Location"] = LocalizationTexts.TraderLocation(language);
                    data[$"{definition.Id} Description"] =
                        LocalizationTexts.TraderDescription(language, definition.Kind);
                }

                data[$"{siccId} Name"] = LocalizationTexts.SiccName(language);
                data[$"{siccId} ShortName"] = LocalizationTexts.SiccShortName(language);
                data[$"{siccId} Description"] = LocalizationTexts.SiccDescription(language);

                return data;
            });
        }
    }

    private TraderBase? LoadTraderBase(TraderDefinition definition)
    {
        try
        {
            var baseData = _modHelper.GetJsonDataFromFile<TraderBase>(
                _dataDir,
                definition.BaseDataRelativePath);
            if (baseData is null)
            {
                _logger.Error($"[Furina-Trader] {definition.BaseDataRelativePath} is empty.", null);
                return null;
            }

            if (baseData.Id.ToString() != definition.Id.ToString())
            {
                _logger.Error(
                    $"[Furina-Trader] {definition.BaseDataRelativePath} id {baseData.Id} does not match {definition.Id}.",
                    null);
                return null;
            }

            if (baseData.LoyaltyLevels is null || baseData.LoyaltyLevels.Count == 0)
            {
                _logger.Error(
                    $"[Furina-Trader] {definition.BaseDataRelativePath} has no loyaltyLevels.",
                    null);
                return null;
            }

            baseData.Name = definition.DisplayName;
            baseData.Surname = definition.DisplayName;
            baseData.Nickname = definition.DisplayName;
            baseData.Avatar = definition.AvatarRoute;
            baseData.NextResupply = ResupplySeconds;
            return baseData;
        }
        catch (Exception ex)
        {
            _logger.Error(
                $"[Furina-Trader] Cannot read {definition.BaseDataRelativePath}: " + ex.Message,
                ex);
            return null;
        }
    }

    private sealed class OfferBucket
    {
        public List<Item> Items { get; } = new();
        public Dictionary<MongoId, List<List<BarterScheme>>> Scheme { get; } = new();
        public Dictionary<MongoId, int> Loyalty { get; } = new();
        public int RootOffers { get; set; }
    }

    private bool BuildAssorts(
        CatalogDocument catalog,
        SiccDefinition sicc,
        out Dictionary<TraderKind, OfferBucket> buckets)
    {
        var bucketMap = TraderDefinitions.All.ToDictionary(d => d.Kind, _ => new OfferBucket());
        buckets = bucketMap;
        siccListingAdded = false;
        var config = _config!;
        var rossi = bucketMap[TraderKind.Rossi];

        // Put the custom gift container at the head of Rossi's item list so it
        // leads that trader's server-side order (the client pins it to the
        // front of the final trading grid as well). The original SICC remains
        // a normal catalogue entry on the same trader and stays independently
        // excludable.
        if (!config.ExcludedTemplates.Contains(FurinaConstants.SiccTemplateId))
        {
            double basePrice;
            if (!config.PriceOverrides.TryGetValue(FurinaConstants.SiccTemplateId, out basePrice) &&
                !config.PriceOverrides.TryGetValue(FurinaConstants.OriginalSiccTemplateId, out basePrice))
            {
                if (config.EnableModeItems)
                {
                    basePrice = RuntimeCatalogBuilder.LookupLiveBasePrice(
                                     _templateTable,
                                     FurinaConstants.OriginalSiccTemplateId)
                                 ?? config.FallbackPrice;
                }
                else
                {
                    basePrice = double.IsFinite(sicc.BasePrice) && sicc.BasePrice > 0
                        ? sicc.BasePrice
                        : config.FallbackPrice;
                }
            }

            if (TryRoundPrice(basePrice, config.PriceMultiplier, out var siccPrice))
            {
                var root = new Item
                {
                    Id = new MongoId(),
                    Template = FurinaConstants.SiccTemplateId,
                    ParentId = "hideout",
                    SlotId = "hideout",
                };
                ApplyRootStock(root.Template, root, config);
                AddOffer(rossi.Items, rossi.Scheme, rossi.Loyalty, new List<Item> { root }, siccPrice);
                rossi.RootOffers++;
                siccListingAdded = true;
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

            if (config.ExcludedTemplates.Contains(listing.Tpl))
            {
                skippedExcluded++;
                continue;
            }

            if (!TryResolveListingBasePrice(listing, config, out var baseSum))
            {
                skippedBadTemplate++;
                continue;
            }

            if (!TryRoundPrice(baseSum, config.PriceMultiplier, out var price))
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
            ApplyRootStock(root.Template, root, config);
            AddOffer(bucket.Items, bucket.Scheme, bucket.Loyalty, built, price);
            bucket.RootOffers++;
        }

        var totalOffers = bucketMap.Values.Sum(b => b.RootOffers);
        var mode = config.EnableModeItems ? "runtime" : "baseline";
        var perTrader = string.Join(
            ", ",
            TraderDefinitions.All.Select(d => $"{d.Key}={bucketMap[d.Kind].RootOffers}"));
        _logger.Info(
            $"[Furina-Trader] Assort summary ({mode}): listings={catalog.Listings.Count}, offered={totalOffers}, " +
            $"fallbackPrice={config.FallbackPrice.ToString(CultureInfo.InvariantCulture)}, " +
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

    private static HashSet<MongoId> CollectSellSupplyTemplates(CatalogDocument catalog)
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

    private bool TryResolveListingBasePrice(
        CatalogListing listing,
        RuntimeConfig config,
        out double baseSum)
    {
        baseSum = 0d;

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

            if (!_templateTable.Items.ContainsKey(new MongoId(node.Tpl)))
            {
                return false;
            }

            var basePrice = GetBasePrice(node, config);
            baseSum += basePrice;
        }

        return listing.Nodes.Count > 0;
    }

    private static double GetBasePrice(CatalogNode node, RuntimeConfig config)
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

    private bool TryRoundPrice(double baseSum, double multiplier, out long price)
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

    private void ApplyRootStock(MongoId rootTemplate, Item root, RuntimeConfig config)
    {
        var templateId = rootTemplate.ToString();
        double? stock = null;
        if (config.StockOverrides.TryGetValue(templateId, out var direct))
        {
            stock = direct;
        }
        else if (templateId.Equals(FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase) &&
                 config.StockOverrides.TryGetValue(FurinaConstants.OriginalSiccTemplateId, out var original))
        {
            // Convenience: a stock override aimed at the original SICC also
            // applies to the custom All-Keys SICC unless the custom id has its own.
            stock = original;
        }

        if (stock is { } finite)
        {
            root.Upd = new Upd
            {
                UnlimitedCount = false,
                StackObjectsCount = finite,
            };
        }
        else
        {
            root.Upd = new Upd
            {
                UnlimitedCount = true,
                StackObjectsCount = 9_999_999d,
            };
        }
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

    /// <summary>
    /// Called from the Harmony prefix for every OpenRandomLootContainer event.
    /// Returns false when this is not our custom SICC (let SPT handle it);
    /// returns true for our SICC even when the operation was cancelled/failed,
    /// so the random-loot handler never touches it.
    /// </summary>
    internal bool TryUnpackCustomSicc(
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
            if (!_siccReady || _keys.Count != 241)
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

            if (output.Warnings is { Count: > 0 })
            {
                var warningCount = output.Warnings.Count;
                RollbackAddedItems(pmcData, sessionId, output, before);
                _logger.Warning(
                    $"[Furina-Trader] Unpack aborted after {warningCount} stash warning(s); rolled back any added keys and kept the SICC.",
                    null);
                return true;
            }

            var added = pmcData.Inventory.Items.Where(i => !before.Contains(i.Id)).ToList();
            var addedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var addedItem in added)
            {
                addedTemplates.Add(addedItem.Template.ToString());
            }

            if (added.Count != _keys.Count ||
                addedTemplates.Count != _keys.Count ||
                !addedTemplates.SetEquals(_keys))
            {
                _logger.Error(
                    $"[Furina-Trader] Post-add validation failed (expected 241 keys, added {added.Count}, distinct templates {addedTemplates.Count}); rolling back and keeping the SICC.",
                    null);
                RollbackAddedItems(pmcData, sessionId, output, before);
                AppendError(
                    output,
                    FurinaConstants.ModName + ": the SICC unpack could not be verified. All added keys were rolled back and the SICC was kept.");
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
