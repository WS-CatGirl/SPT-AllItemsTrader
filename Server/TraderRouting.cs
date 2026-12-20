using System;
using FurinaTrader.Shared;

namespace FurinaTrader.Server;

public enum TraderKind
{
    Rossi,
    Furina,
    Kei,
    Ceobo,
}

/// <summary>
/// Minimal view of template ancestry needed for trader routing. Implemented by
/// the SPT TemplateTable adapter in the server and by fakes in tests.
/// </summary>
internal interface ITemplateAncestry
{
    bool IsDescendantOf(string templateId, string baseTemplateId);
}

/// <summary>
/// Pure four-trader routing rules.
/// </summary>
internal static class TraderRouting
{
    internal const string KeyBase = "543be5e94bdc2df1348b4568";
    internal const string WeaponBase = "5422acb9af1c889c16000029";
    internal const string ModBase = "5448fe124bdc2da5018b4567";
    internal const string AmmoBase = "5485a8684bdc2da71d8b4567";
    internal const string AmmoBoxBase = "543be5cb4bdc2deb348b4568";

    public static TraderKind Classify(ITemplateAncestry ancestry, string templateId)
    {
        if (string.Equals(templateId, FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(templateId, FurinaConstants.OriginalSiccTemplateId, StringComparison.OrdinalIgnoreCase))
        {
            return TraderKind.Rossi;
        }

        if (ancestry.IsDescendantOf(templateId, KeyBase))
        {
            return TraderKind.Rossi;
        }

        if (ancestry.IsDescendantOf(templateId, AmmoBase) ||
            ancestry.IsDescendantOf(templateId, AmmoBoxBase))
        {
            return TraderKind.Kei;
        }

        if (ancestry.IsDescendantOf(templateId, WeaponBase) ||
            ancestry.IsDescendantOf(templateId, ModBase))
        {
            return TraderKind.Furina;
        }

        return TraderKind.Ceobo;
    }
}
