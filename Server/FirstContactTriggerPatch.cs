using System;
using System.Reflection;
using HarmonyLib;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Match;
using SPTarkov.Server.Core.Models.Eft.Profile;

namespace FurinaTrader.Server;

/// <summary>
/// Postfix for LocationLifecycleService.HandlePostRaidPmc. It only observes the
/// same raid-result object SPT has just applied, then asks FirstContactService
/// whether that raid satisfies the Reserve + Glukhar + successful-exit rule.
/// The handler catches its own failures so a quest problem cannot break the
/// native raid settlement.
/// </summary>
internal static class FirstContactTriggerPatch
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

        var postfix = typeof(FirstContactTriggerPatch).GetMethod(
            nameof(Postfix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(
                typeof(FirstContactTriggerPatch).FullName,
                nameof(Postfix));

        _harmony = new Harmony(FurinaTrader.Shared.FurinaConstants.ModGuid + ".server.first-contact-trigger");
        _harmony.Patch(target, postfix: new HarmonyMethod(postfix));
        _installed = true;
    }

    // ReSharper disable once InconsistentNaming
    private static void Postfix(object[] __args)
    {
        var service = _service;
        if (service is null ||
            __args is null ||
            __args.Length < 8 ||
            __args[0] is not MongoId sessionId ||
            __args[1] is not SptProfile profile ||
            __args[6] is not EndLocalRaidRequestData request ||
            __args[7] is not string locationName)
        {
            return;
        }

        service.TryUnlockAfterRaid(sessionId, profile, request, locationName);
    }
}
