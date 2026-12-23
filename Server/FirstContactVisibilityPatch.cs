using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace FurinaTrader.Server;

/// <summary>
/// Postfix for QuestHelper.GetClientQuests. SPT returns all quests whose
/// trader exists in the profile; it does not check TraderInfo.Unlocked. Our
/// filter removes only the custom traders' quests while their trader is not
/// explicitly unlocked, so First Contact cannot appear before the trigger.
/// </summary>
internal static class FirstContactVisibilityPatch
{
    private static FirstContactService? _service;
    private static bool _installed;
    private static Harmony? _harmony;

    public static void Install(FirstContactService service, MethodInfo target)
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

        var postfix = typeof(FirstContactVisibilityPatch).GetMethod(
            nameof(Postfix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(
                typeof(FirstContactVisibilityPatch).FullName,
                nameof(Postfix));

        _harmony = new Harmony(FurinaTrader.Shared.FurinaConstants.ModGuid + ".server.first-contact-visibility");
        _harmony.Patch(target, postfix: new HarmonyMethod(postfix));
        _installed = true;
    }

    // ReSharper disable once InconsistentNaming
    private static void Postfix(object[] __args, ref List<Quest> __result)
    {
        var service = _service;
        if (service is null ||
            __args is null ||
            __args.Length == 0 ||
            __args[0] is not MongoId sessionId ||
            __result is null)
        {
            return;
        }

        __result = service.FilterClientQuests(sessionId, __result) ?? __result;
    }
}
