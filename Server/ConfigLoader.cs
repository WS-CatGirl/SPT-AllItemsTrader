using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using FurinaTrader.Shared;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace FurinaTrader.Server;

internal sealed class ConfigLoader
{
    private readonly ISptLogger<ModEntry> _logger;
    private readonly TemplateTable _templateTable;

    public ConfigLoader(ISptLogger<ModEntry> logger, TemplateTable templateTable)
    {
        _logger = logger;
        _templateTable = templateTable;
    }

    public RuntimeConfig? Load(string path)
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
}
