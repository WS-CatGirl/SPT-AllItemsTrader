using System.Collections.Generic;
using SemanticVersioning;
using SPTarkov.Server.Core.Models.Spt.Mod;

namespace FurinaTrader.Server;

/// <summary>
/// The only IModMetadata implementation in this assembly. SPT discovers it by
/// reflection while loading the mod folder and calls the parameterless ctor.
/// </summary>
public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = FurinaTrader.Shared.FurinaConstants.ModGuid;
    public string Name { get; init; } = FurinaTrader.Shared.FurinaConstants.ModName;
    public string Author { get; init; } = FurinaTrader.Shared.FurinaConstants.ModAuthor;
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; }
    public Range SptVersion { get; init; }
    public bool HasPrepatcher { get; init; }
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = FurinaTrader.Shared.FurinaConstants.License;

    public ModMetadata()
    {
        Version = new Version(FurinaTrader.Shared.FurinaConstants.ModVersion, false);
        SptVersion = new Range("~5.0.0", false);
        Incompatibilities = new List<string>();
        Url = FurinaTrader.Shared.FurinaConstants.ModUrl;
    }
}
