using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FurinaTrader.Shared;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Utils;

namespace FurinaTrader.Server;

internal sealed class TraderRegistrar
{
    private const int ResupplySeconds = 3600;

    private readonly ISptLogger<ModEntry> _logger;
    private readonly ModHelper _modHelper;
    private readonly LocaleTable _localeTable;
    private readonly ImageRouter _imageRouter;
    private readonly TradersTable _tradersTable;
    private readonly TraderConfig _traderConfig;
    private readonly RagfairConfig _ragfairConfig;

    public TraderRegistrar(
        ISptLogger<ModEntry> logger,
        ModHelper modHelper,
        LocaleTable localeTable,
        ImageRouter imageRouter,
        TradersTable tradersTable,
        TraderConfig traderConfig,
        RagfairConfig ragfairConfig)
    {
        _logger = logger;
        _modHelper = modHelper;
        _localeTable = localeTable;
        _imageRouter = imageRouter;
        _tradersTable = tradersTable;
        _traderConfig = traderConfig;
        _ragfairConfig = ragfairConfig;
    }

    public void RegisterLocaleTexts()
    {
        var siccId = FurinaConstants.SiccTemplateId;
        var firstContactId = FirstContactRules.QuestId;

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

                data[$"{firstContactId} name"] = FirstContactTexts.QuestName(language);
                data[$"{firstContactId} description"] = FirstContactTexts.Description(language);
                data[$"{firstContactId} note"] = FirstContactTexts.Note(language);
                data[$"{firstContactId} acceptPlayerMessage"] = FirstContactTexts.Accept(language);
                data[$"{firstContactId} startedMessageText"] = FirstContactTexts.Accept(language);
                data[$"{firstContactId} successMessageText"] = FirstContactTexts.Success(language);
                data[$"{firstContactId} declinePlayerMessage"] = FirstContactTexts.Decline(language);
                data[$"{firstContactId} completePlayerMessage"] = FirstContactTexts.Success(language);
                data[$"{firstContactId} changeQuestMessageText"] = FirstContactTexts.Change(language);
                data[$"{firstContactId} failMessageText"] = FirstContactTexts.Fail(language);

                TrustTakesTimeTexts.Apply(data, language);

                return data;
            });
        }
    }

    public bool Register(
        string dataDir,
        Dictionary<TraderKind, CatalogService.OfferBucket> buckets,
        bool siccListingAdded)
    {
        var traderBases = new Dictionary<TraderKind, TraderBase>();
        foreach (var definition in TraderDefinitions.All)
        {
            var baseData = LoadTraderBase(dataDir, definition);
            if (baseData is null)
            {
                return false;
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
                return false;
            }
        }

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
                return false;
            }

            _traderConfig.UpdateTime.Add(new UpdateTime
            {
                Name = FurinaConstants.ModName + " " + definition.EnglishName,
                TraderId = definition.Id,
                Seconds = new MinMax<int>(refresh, refresh),
            });

            var avatarPath = TraderDefinitions.AvatarPath(dataDir, definition);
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

        // SPT builds flea offers only for traders listed in RagfairConfig.Traders.
        // Our OnLoad runs before RagfairCallbacks.OnLoad, so adding the four IDs
        // here makes SPT generate and expose their offers on the flea market.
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
        return true;
    }

    private TraderBase? LoadTraderBase(string dataDir, TraderDefinition definition)
    {
        try
        {
            var baseData = _modHelper.GetJsonDataFromFile<TraderBase>(
                dataDir,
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
            // New profiles start with all four traders locked. SPT still
            // returns their TraderBase to the client, but hides locked offers
            // on the flea and our visibility patch hides locked quests.
            // Existing profiles keep an already-true TraderInfo.Unlocked value.
            baseData.UnlockedByDefault = false;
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
}
