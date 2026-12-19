using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FurinaTrader.Server;

/// <summary>Shape of Data/config.json as written by hand.</summary>
public sealed class ModConfig
{
    public bool Enabled { get; set; } = true;
    public double PriceMultiplier { get; set; } = 1.0;
    public Dictionary<string, double>? PriceOverrides { get; set; }
    public Dictionary<string, double>? StockOverrides { get; set; }
    public List<string>? ExcludedTemplates { get; set; }
}

/// <summary>Validated view consumed while building the trader assort.</summary>
public sealed class RuntimeConfig
{
    public bool Enabled { get; init; } = true;
    public double PriceMultiplier { get; init; } = 1.0;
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
