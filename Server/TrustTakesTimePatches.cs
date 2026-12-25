using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Match;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Eft.Quests;

namespace FurinaTrader.Server;

/// <summary>Hides quest 02 until First Contact is recorded as Success in the profile.</summary>
internal static class TrustTakesTimeVisibilityPatch
{
    private static TrustTakesTimeService? _service;
    private static bool _installed;
    private static Harmony? _harmony;

    public static void Install(TrustTakesTimeService service, MethodInfo target)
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

        var postfix = typeof(TrustTakesTimeVisibilityPatch).GetMethod(
            nameof(Postfix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(typeof(TrustTakesTimeVisibilityPatch).FullName, nameof(Postfix));
        _harmony = new Harmony(FurinaTrader.Shared.FurinaConstants.ModGuid + ".server.trust-takes-time-visibility");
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

/// <summary>Rejects quest 02 handovers that are not backed by qualified Customs FiR provenance.</summary>
internal static class TrustTakesTimeHandoverPatch
{
    private static TrustTakesTimeService? _service;
    private static bool _installed;
    private static Harmony? _harmony;
    private static readonly MongoId QuestKey = new(TrustTakesTimeRules.QuestId);

    public static void Install(TrustTakesTimeService service, MethodInfo target)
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

        var prefix = typeof(TrustTakesTimeHandoverPatch).GetMethod(
            nameof(Prefix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(typeof(TrustTakesTimeHandoverPatch).FullName, nameof(Prefix));
        _harmony = new Harmony(FurinaTrader.Shared.FurinaConstants.ModGuid + ".server.trust-takes-time-handover");
        _harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        _installed = true;
    }

    // ReSharper disable once InconsistentNaming
    private static bool Prefix(object[] __args, ref ItemEventRouterResponse __result)
    {
        var service = _service;
        if (service is null || !service.Registered || __args is null || __args.Length < 3)
        {
            return true;
        }

        if (__args[0] is not PmcData pmcData ||
            __args[1] is not HandoverQuestRequestData request ||
            __args[2] is not MongoId sessionId)
        {
            return true;
        }

        if (!request.QuestId.Equals(QuestKey))
        {
            return true;
        }

        try
        {
            if (service.AllowHandover(pmcData, request, sessionId, out var error))
            {
                return true;
            }

            __result = service.BuildHandoverRejection(sessionId, error);
            return false;
        }
        catch (Exception ex)
        {
            service.LogGuardException(ex);
            __result = service.BuildHandoverRejection(
                sessionId,
                "Only Found in Raid items acquired in Customs after accepting Trust Takes Time - 01 can be handed over.");
            return false;
        }
    }
}

/// <summary>Snapshots pre-raid FiR quantities and records post-settlement deltas.</summary>
internal static class TrustTakesTimeRaidPatch
{
    // SPT 5.0.0 HandlePostRaidPmc parameters, validated by name at install time:
    // __args: [0]=sessionId, [1]=fullServerProfile, [2]=scavProfile, [3]=isDead,
    // [4]=isSurvived, [5]=isTransfer, [6]=request, [7]=locationName.
    private static TrustTakesTimeService? _service;
    private static bool _installed;
    private static Harmony? _harmony;

    public static void Install(TrustTakesTimeService service, MethodInfo target)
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

        var prefix = typeof(TrustTakesTimeRaidPatch).GetMethod(
            nameof(Prefix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(typeof(TrustTakesTimeRaidPatch).FullName, nameof(Prefix));
        var postfix = typeof(TrustTakesTimeRaidPatch).GetMethod(
            nameof(Postfix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(typeof(TrustTakesTimeRaidPatch).FullName, nameof(Postfix));
        _harmony = new Harmony(FurinaTrader.Shared.FurinaConstants.ModGuid + ".server.trust-takes-time-raid");
        _harmony.Patch(target, prefix: new HarmonyMethod(prefix), postfix: new HarmonyMethod(postfix));
        _installed = true;
    }

    // ReSharper disable once InconsistentNaming
    private static void Prefix(object[] __args)
    {
        var service = _service;
        if (service is null || !service.Registered || __args is null || __args.Length < 8)
        {
            return;
        }

        if (__args[0] is MongoId sessionId &&
            __args[1] is SptProfile profile &&
            __args[6] is EndLocalRaidRequestData request)
        {
            service.TrySnapshotBeforeRaid(sessionId, profile, request);
        }
    }

    // ReSharper disable once InconsistentNaming
    private static void Postfix(object[] __args)
    {
        var service = _service;
        if (service is null || !service.Registered || __args is null || __args.Length < 8)
        {
            return;
        }

        if (__args[0] is MongoId sessionId &&
            __args[1] is SptProfile profile &&
            __args[3] is bool isDead &&
            __args[6] is EndLocalRaidRequestData request)
        {
            service.ApplyAfterRaid(sessionId, profile, isDead, request, __args[7] as string);
        }
    }
}
