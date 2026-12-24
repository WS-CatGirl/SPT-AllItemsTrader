using System;
using System.Collections.Generic;
using System.Linq;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace FurinaTrader.Server;

/// <summary>
/// Collects the live firearm root template ids shared by the kill objectives.
/// The table is scanned at registration time so modded weapons follow the same
/// Item + non-empty WeapClass rule as First Contact.
/// </summary>
internal static class FirearmTemplateScanner
{
    public static List<string> Collect(TemplateTable templateTable)
    {
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in templateTable.Items)
        {
            var item = pair.Value;
            if (item is null || !FirstContactRules.IsFirearmTemplate(item.Type, item.Properties?.WeapClass))
            {
                continue;
            }

            var id = pair.Key.ToString();
            if (!string.IsNullOrWhiteSpace(id))
            {
                ids.Add(id);
            }
        }

        return ids.OrderBy(id => id, StringComparer.OrdinalIgnoreCase).ToList();
    }
}
