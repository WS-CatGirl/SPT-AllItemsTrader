using System;
using System.Reflection;
using HarmonyLib;
using SPTarkov.Server.Core.Controllers;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Inventory;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;

namespace FurinaTrader.Server;

/// <summary>
/// The client's vanilla "Unpack" interaction sends OpenRandomLootContainer.
/// This prefix lets our custom SICC be handled by ModEntry instead of the
/// random-loot handler. Every other item (and every failure before our item is
/// touched) falls through to the original method.
/// </summary>
internal static class OpenRandomLootContainerPatch
{
    private static ModEntry? _handler;
    private static bool _installed;
    private static Harmony? _harmony;

    public static void Install(ModEntry handler)
    {
        _handler = handler;
        if (_installed)
        {
            return;
        }

        var target = AccessTools.Method(
            typeof(InventoryController),
            nameof(InventoryController.OpenRandomLootContainer),
            new[]
            {
                typeof(PmcData),
                typeof(OpenRandomLootContainerRequestData),
                typeof(MongoId),
                typeof(ItemEventRouterResponse),
            });
        if (target is null)
        {
            throw new MissingMethodException(
                typeof(InventoryController).FullName,
                nameof(InventoryController.OpenRandomLootContainer));
        }

        var prefix = typeof(OpenRandomLootContainerPatch).GetMethod(
            nameof(Prefix),
            BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(
                typeof(OpenRandomLootContainerPatch).FullName,
                nameof(Prefix));

        _harmony = new Harmony(FurinaTrader.Shared.FurinaConstants.ModGuid + ".server");
        _harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        _installed = true;
    }

    // ReSharper disable once InconsistentNaming
    private static bool Prefix(
        PmcData pmcData,
        OpenRandomLootContainerRequestData request,
        MongoId sessionId,
        ItemEventRouterResponse output)
    {
        var handler = _handler;
        return handler is null || !handler.TryUnpackCustomSicc(pmcData, request, sessionId, output);
    }
}
