using BepInEx.Logging;
using HarmonyLib;

namespace FurinaTrader.Client;

/// <summary>
/// Installs client Harmony patches independently. A missing or incompatible
/// target degrades only the feature that depends on it; the plugin and the
/// other patch remain active.
/// </summary>
internal sealed class ClientPatchManager
{
    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;

    public ClientPatchManager(Harmony harmony, ManualLogSource log)
    {
        _harmony = harmony;
        _log = log;
    }

    public void Install()
    {
        var order = TraderOfferOrderPatch.TryInstall(_harmony, _log);
        var unpack = UnpackItemPatch.TryInstall(_harmony, _log);
        _log.LogInfo($"[Furina-Trader] Patch status: {order}; {unpack}.");
    }
}
