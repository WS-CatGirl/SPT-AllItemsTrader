using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Quests;

namespace FurinaTrader.Server;

/// <summary>Hides quest 03 until Trust Takes Time - 01 is recorded as Success in the profile.</summary>
internal static class TrustTakesTime02VisibilityPatch
{
    private static TrustTakesTime02Service? _service;
    private static bool _installed;
    private static Harmony? _harmony;

    public static void Install(TrustTakesTime02Service service, MethodInfo target)
    {
        if (target is null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        _service = service;
        if (_installed)
        {
            return;
        }

        var postfix = typeof(TrustTakesTime02VisibilityPatch).GetMethod(
            nameof(Postfix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(typeof(TrustTakesTime02VisibilityPatch).FullName, nameof(Postfix));
        _harmony = new Harmony(FurinaTrader.Shared.FurinaConstants.ModGuid + ".server.trust-takes-time-02-visibility");
        _harmony.Patch(target, postfix: new HarmonyMethod(postfix));
        _installed = true;
    }

    // ReSharper disable once InconsistentNaming
    private static void Postfix(object[] __args, ref List<Quest>? __result)
    {
        var service = _service;
        if (service is null || __args is null || __args.Length == 0 || __args[0] is not MongoId sessionId || __result is null)
        {
            return;
        }

        __result = service.FilterClientQuests(sessionId, __result) ?? __result;
    }
}
