using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Helpers.Traders;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Inventory;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Services.Commerce;
using SPTarkov.Server.Core.Services.Modding.Custom;
using SPTarkov.Server.Core.Utils;

namespace FurinaTrader.Server;

/// <summary>
/// Entry point of the server mod. Runs just before TraderRegistration callbacks:
/// other mods' Preload/GameCallbacks content and default presets are visible,
/// while profiles and trader callbacks have not loaded yet.
/// </summary>
[Injectable(InjectionType.Singleton, OnLoadOrder.TraderRegistration + 99999)]
public sealed class ModEntry : IOnLoad
{
    private readonly ISptLogger<ModEntry> _logger;
    private readonly TemplateTable _templateTable;
    private readonly PresetHelper _presetHelper;
    private readonly ConfigLoader _configLoader;
    private readonly SiccService _siccService;
    private readonly TraderRegistrar _traderRegistrar;
    private readonly PricePatchInstaller _pricePatchInstaller;
    private readonly FirstContactService _firstContactService;
    private readonly TrustTakesTimeService _trustTakesTimeService;
    private readonly TrustTakesTime02Service _trustTakesTime02Service;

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
        RagfairConfig ragfairConfig,
        TraderHelper traderHelper,
        ProfileHelper profileHelper,
        MailSendService mailSendService,
        EventOutputHolder eventOutputHolder)
    {
        _logger = logger;
        _templateTable = templateTable;
        _presetHelper = presetHelper;
        _configLoader = new ConfigLoader(logger, templateTable);
        _siccService = new SiccService(
            logger,
            templateTable,
            customItemService,
            inventoryHelper,
            httpResponseUtil);
        _traderRegistrar = new TraderRegistrar(
            logger,
            modHelper,
            localeTable,
            imageRouter,
            tradersTable,
            traderConfig,
            ragfairConfig);
        _pricePatchInstaller = new PricePatchInstaller(logger);
        _firstContactService = new FirstContactService(
            logger,
            templateTable,
            traderHelper,
            profileHelper,
            mailSendService);
        _trustTakesTimeService = new TrustTakesTimeService(
            logger,
            templateTable,
            traderHelper,
            profileHelper,
            eventOutputHolder,
            httpResponseUtil);
        _trustTakesTime02Service = new TrustTakesTime02Service(
            logger,
            templateTable,
            profileHelper);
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

        var dataDir = Path.Combine(modDir, "Data");
        var config = _configLoader.Load(Path.Combine(dataDir, "config.jsonc"));
        if (config is null)
        {
            _logger.Info("[Furina-Trader] Not loaded (config missing/invalid/disabled).", null);
            return;
        }

        _logger.Info(
            $"[Furina-Trader] Config loaded: enabled=true, enable_mode_items={(config.EnableModeItems ? "true" : "false")}.",
            null);

        var catalogService = new CatalogService(_logger, _templateTable, _presetHelper, config);
        var catalog = catalogService.Load(config.EnableModeItems, dataDir);
        if (catalog is null)
        {
            return;
        }

        var sicc = _siccService.LoadDefinition(dataDir);
        if (sicc is null)
        {
            return;
        }

        _traderRegistrar.RegisterLocaleTexts();

        // Install patches independently. If the SICC unpack target is missing or
        // incompatible, skip only the custom SICC; the four traders still load.
        var unpackPatch = ServerPatchManager.InstallUnpackPatch(this, _logger);
        var siccEnabled = unpackPatch.Enabled && _siccService.TryInitialize(sicc);
        if (!siccEnabled)
        {
            _logger.Warning(
                "[Furina-Trader] Custom SICC is disabled for this run; normal traders remain available.",
                null);
        }

        if (!catalogService.BuildAssorts(catalog, sicc, siccEnabled, out var buckets))
        {
            return;
        }

        var sellSupplyTemplates = CatalogService.CollectSellSupplyTemplates(catalog);
        _pricePatchInstaller.Install(
            TraderDefinitions.All.Select(d => d.Id),
            sellSupplyTemplates,
            config.FallbackPrice,
            unpackPatch);

        if (!_traderRegistrar.Register(dataDir, buckets, catalogService.SiccListingAdded))
        {
            return;
        }

        // The first main quest depends on two independent Harmony patches. If
        // either target is missing or incompatible, skip only this feature and
        // keep the normal traders, prices and SICC behaviour unchanged.
        var visibilityPatch = ServerPatchManager.InstallFirstContactVisibilityPatch(_firstContactService, _logger);
        if (!visibilityPatch.Enabled)
        {
            _logger.Warning(
                "[Furina-Trader] First Contact feature disabled for this run; traders remain available.",
                null);
            return;
        }

        var triggerPatch = ServerPatchManager.InstallFirstContactTriggerPatch(_firstContactService, _logger);
        if (!triggerPatch.Enabled)
        {
            _logger.Warning(
                "[Furina-Trader] First Contact feature disabled for this run; traders remain available.",
                null);
            return;
        }

        if (!_firstContactService.Register())
        {
            _logger.Warning(
                "[Furina-Trader] First Contact was not registered; Trust Takes Time - 01 is skipped for this run.",
                null);
            return;
        }

        // Quest 02 depends on its own visibility, handover-provenance and raid
        // provenance patches. Install them fail-soft; if any target is missing
        // or incompatible, do not register quest 02 and keep everything else.
        if (!ServerPatchManager.InstallTrustTakesTimePatches(_trustTakesTimeService, _logger))
        {
            _logger.Warning(
                "[Furina-Trader] Trust Takes Time - 01 feature disabled for this run; First Contact and traders remain available.",
                null);
            return;
        }

        if (!_trustTakesTimeService.Register())
        {
            _logger.Warning(
                "[Furina-Trader] Trust Takes Time - 01 was not registered; Trust Takes Time - 02 is skipped for this run.",
                null);
            return;
        }

        // Quest 03 only needs its own GetClientQuests filter. Validate and
        // install it fail-soft: a missing target disables only TTT-02 and keeps
        // TTT-01, First Contact, the four traders and normal offers available.
        if (!ServerPatchManager.InstallTrustTakesTime02VisibilityPatch(_trustTakesTime02Service, _logger))
        {
            _logger.Warning(
                "[Furina-Trader] Trust Takes Time - 02 feature disabled for this run; Trust Takes Time - 01 and traders remain available.",
                null);
            return;
        }

        if (!_trustTakesTime02Service.Register())
        {
            _logger.Warning(
                "[Furina-Trader] Trust Takes Time - 02 was not registered; Trust Takes Time - 01 and traders remain available.",
                null);
        }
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
        ItemEventRouterResponse output) =>
        _siccService.TryUnpack(pmcData, request, sessionId, output);
}
