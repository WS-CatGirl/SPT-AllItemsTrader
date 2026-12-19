using System;
using System.Collections.Generic;
using System.IO;
using FurinaTrader.Shared;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace FurinaTrader.Server;

public enum TraderKind
{
    Rossi,
    Furina,
    Kei,
    Ceobo,
}

public sealed record TraderDefinition(
    TraderKind Kind,
    string Key,
    MongoId Id,
    string ChineseName,
    string EnglishName)
{
    public string DisplayName => $"{ChineseName} ({EnglishName})";
    public string AvatarFileName => Key + ".jpg";
    public string AvatarRoute => "/files/trader/avatar/" + Key + ".jpg";
    public string AvatarRouteKey => "/files/trader/avatar/" + Key;
    public string BaseDataRelativePath => "traders/" + Key + ".json";
}

/// <summary>
/// The four custom traders and the single rule that routes every catalogue
/// root to exactly one of them.
/// </summary>
public static class TraderDefinitions
{
    private const string KeyBase = "543be5e94bdc2df1348b4568";
    private const string WeaponBase = "5422acb9af1c889c16000029";
    private const string ModBase = "5448fe124bdc2da5018b4567";
    private const string AmmoBase = "5485a8684bdc2da71d8b4567";
    private const string AmmoBoxBase = "543be5cb4bdc2deb348b4568";

    public static readonly TraderDefinition Rossi = new(
        TraderKind.Rossi,
        "rossi",
        new MongoId(FurinaConstants.RossiTraderId),
        "洛茜",
        "Rossi");

    public static readonly TraderDefinition Furina = new(
        TraderKind.Furina,
        "furina",
        new MongoId(FurinaConstants.FurinaTraderId),
        "芙宁娜",
        "Furina");

    public static readonly TraderDefinition Kei = new(
        TraderKind.Kei,
        "kei",
        new MongoId(FurinaConstants.KeiTraderId),
        "凯伊",
        "Kei");

    public static readonly TraderDefinition Ceobo = new(
        TraderKind.Ceobo,
        "ceobo",
        new MongoId(FurinaConstants.CeoboTraderId),
        "刻俄柏",
        "Ceobo");

    public static readonly IReadOnlyList<TraderDefinition> All = new[]
    {
        Rossi,
        Furina,
        Kei,
        Ceobo,
    };

    public static string AvatarPath(string dataDir, TraderDefinition definition) =>
        Path.Combine(dataDir, "avatars", definition.AvatarFileName);

    public static string TraderDataPath(string dataDir, TraderDefinition definition) =>
        Path.Combine(dataDir, "traders", definition.Key + ".json");

    /// <summary>
    /// Routes a root template to its trader. Both the original SICC and the
    /// custom All-Keys SICC go to Rossi as confirmed in the review; neither is
    /// a key descendant, so they are special-cased. Everything else is decided
    /// by walking the real template parents:
    ///   Key                     -> Rossi
    ///   Ammo / AmmoBox          -> Kei
    ///   Weapon / WeaponMod      -> Furina
    ///   everything else         -> Ceobo
    /// </summary>
    public static TraderKind Classify(TemplateTable templates, string templateId)
    {
        if (string.Equals(templateId, FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(templateId, FurinaConstants.OriginalSiccTemplateId, StringComparison.OrdinalIgnoreCase))
        {
            return TraderKind.Rossi;
        }

        if (IsA(templates, templateId, KeyBase))
        {
            return TraderKind.Rossi;
        }

        if (IsA(templates, templateId, AmmoBase) || IsA(templates, templateId, AmmoBoxBase))
        {
            return TraderKind.Kei;
        }

        if (IsA(templates, templateId, WeaponBase) || IsA(templates, templateId, ModBase))
        {
            return TraderKind.Furina;
        }

        return TraderKind.Ceobo;
    }

    private static bool IsA(TemplateTable templates, string templateId, string baseTemplateId)
    {
        var current = templateId;
        for (var depth = 0; depth < 64; depth++)
        {
            if (string.Equals(current, baseTemplateId, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (!templates.Items.TryGetValue(new MongoId(current), out var item) || item is null)
            {
                return false;
            }

            var parent = item.Parent.ToString();
            if (string.IsNullOrEmpty(parent) ||
                string.Equals(parent, current, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            current = parent;
        }

        return false;
    }
}
