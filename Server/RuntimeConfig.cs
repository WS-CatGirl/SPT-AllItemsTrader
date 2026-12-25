using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FurinaTrader.Server;

/// <summary>Shape of Data/config.jsonc as written by hand.</summary>
public sealed class ModConfig
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;
    /// <summary>
    /// false: bundled 5.0.0 baseline snapshot; true: build from the live
    /// template/preset/price tables after other mods have loaded.
    /// </summary>
    [JsonPropertyName("enable_mode_items")]
    public bool EnableModeItems { get; set; }
    [JsonPropertyName("priceMultiplier")]
    public double PriceMultiplier { get; set; } = 1.0;
    /// <summary>Roubles used for a node without override, price book or handbook price.</summary>
    [JsonPropertyName("fallbackPrice")]
    public double FallbackPrice { get; set; } = 30000;
    [JsonPropertyName("priceOverrides")]
    public Dictionary<string, double>? PriceOverrides { get; set; }
    [JsonPropertyName("stockOverrides")]
    public Dictionary<string, double>? StockOverrides { get; set; }
    [JsonPropertyName("excludedTemplates")]
    public List<string>? ExcludedTemplates { get; set; }
}

/// <summary>Validated view consumed while building the trader assort.</summary>
public sealed class RuntimeConfig
{
    public bool Enabled { get; init; } = true;
    public bool EnableModeItems { get; init; }
    public double PriceMultiplier { get; init; } = 1.0;
    public double FallbackPrice { get; init; } = 30000;
    public Dictionary<string, double> PriceOverrides { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, double> StockOverrides { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> ExcludedTemplates { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        NumberHandling = JsonNumberHandling.Strict,
    };
}
