using System;
using System.Collections.Generic;
using System.Linq;

namespace FurinaTrader.Server;

/// <summary>
/// Pure rules for the fixed 268-key All-Keys SICC and its all-or-nothing unpack.
/// </summary>
internal static class SiccRules
{
    public const int ExpectedKeyCount = 268;

    public static bool ValidateKeys(
        IReadOnlyCollection<string> keys,
        Func<string, bool> templateExists)
    {
        if (keys is null || keys.Count != ExpectedKeyCount)
        {
            return false;
        }

        if (keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != ExpectedKeyCount)
        {
            return false;
        }

        return keys.All(templateExists);
    }

    public static bool RequiresRollback(
        int expectedCount,
        IReadOnlyCollection<string> expectedTemplates,
        int addedCount,
        IReadOnlyCollection<string> addedTemplates,
        bool hadWarnings)
    {
        if (hadWarnings || addedCount != expectedCount)
        {
            return true;
        }

        var expected = new HashSet<string>(expectedTemplates, StringComparer.OrdinalIgnoreCase);
        var added = new HashSet<string>(addedTemplates, StringComparer.OrdinalIgnoreCase);
        return expected.Count != expectedCount || added.Count != expectedCount || !added.SetEquals(expected);
    }
}
