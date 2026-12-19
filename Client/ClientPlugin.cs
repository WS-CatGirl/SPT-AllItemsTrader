using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Logging;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using FurinaTrader.Shared;
using HarmonyLib;

namespace FurinaTrader.Client;

#pragma warning disable CS0618 // InGameStatus.InRaid is the same signal the vanilla unpack button uses.
[BepInPlugin(FurinaConstants.ClientPluginGuid, FurinaConstants.ModName + " Client", FurinaConstants.ModVersion)]
public sealed class ClientPlugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;

    private Harmony? _harmony;

    private void Awake()
    {
        Log = Logger;
        try
        {
            _harmony = new Harmony(FurinaConstants.ClientPluginGuid);
            _harmony.PatchAll(typeof(UnpackItemPatch));
            _harmony.PatchAll(typeof(TraderOfferOrderPatch));
            Logger.LogInfo("Furina-Trader client ready: the All-Keys SICC confirmation and first-offer hooks are installed.");
        }
        catch (Exception ex)
        {
            Logger.LogError("Furina-Trader client failed to install its confirmation hook: " + ex);
        }
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
        _harmony = null;
    }
}

/// <summary>
/// The vanilla trader screen sorts the grid again on the client with
/// ItemSorter.Sort (ammo, ammo boxes, grenades, magazines, meds, mods and
/// weapons first), so the server's item order alone cannot keep the custom
/// SingleUseContainer on top. Pin it to the front whenever it is present in
/// the prepared trader grid. Other items keep their relative order, and a
/// loyalty tab that does not contain the SICC is left untouched.
/// </summary>
[HarmonyPatch(typeof(TraderDealScreen), nameof(TraderDealScreen.PrepareTraderGrid))]
internal static class TraderOfferOrderPatch
{
    private static void Postfix(ref IReadOnlyCollection<Item> __result)
    {
        try
        {
            if (__result is null || __result.Count == 0)
            {
                return;
            }

            Item? target = null;
            foreach (var item in __result)
            {
                if (item is not null &&
                    string.Equals(item.StringTemplateId, FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase))
                {
                    target = item;
                    break;
                }
            }

            if (target is null)
            {
                return;
            }

            var reordered = new List<Item>(__result.Count) { target };
            foreach (var item in __result)
            {
                if (!ReferenceEquals(item, target))
                {
                    reordered.Add(item);
                }
            }

            __result = reordered;
        }
        catch (Exception ex)
        {
            ClientPlugin.Log?.LogWarning("Furina-Trader offer-order postfix failed; leaving vanilla order: " + ex);
        }
    }
}

/// <summary>
/// Adds a second confirmation step for the custom All-Keys SICC only. Every
/// other item uses the untouched vanilla unpack flow.
/// </summary>
[HarmonyPatch(typeof(BaseItemContextInteractions), nameof(BaseItemContextInteractions.UnpackItem))]
internal static class UnpackItemPatch
{
    private static int _busy;

    // ReSharper disable once InconsistentNaming
    private static bool Prefix(BaseItemContextInteractions __instance)
    {
        try
        {
            if (__instance is null)
            {
                return true;
            }

            var item = __instance.Item;
            var uiContext = __instance.ItemUiContext;
            if (item is null || uiContext is null)
            {
                return true;
            }

            if (!string.Equals(item.StringTemplateId, FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (InGameStatus.InRaid)
            {
                // The unpack button is not offered in raid. Keep vanilla
                // behaviour if anything reaches this point in a raid.
                return true;
            }

            // Only one confirmation/unpack flow at a time. Returning false
            // means the original method (and its silent dispatch) is skipped.
            if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
            {
                return false;
            }

            _ = ConfirmAndUnpackAsync(__instance, item, uiContext);
            return false;
        }
        catch (Exception ex)
        {
            ClientPlugin.Log?.LogError("Furina-Trader unpack prefix failed; falling back to vanilla: " + ex);
            Interlocked.Exchange(ref _busy, 0);
            return true;
        }
    }

    private static async Task ConfirmAndUnpackAsync(
        BaseItemContextInteractions interactions,
        Item item,
        ItemUiContext uiContext)
    {
        try
        {
            var chinese = IsChinese();
            while (true)
            {
                var description = chinese
                    ? "拆开这个全钥匙 SICC？\n\n会一次性把基准数据库中的全部 241 把钥匙放入你的仓库，其中包含 3 把任务钥匙和 14 张钥匙卡。\n\n· 发放的钥匙全部不标记为 FiR\n· 不会去重，固定发齐 241 把\n· SICC 会被消耗\n\n拆开前请确认仓库有足够空间；如果空间不足，整单取消并保留 SICC。"
                    : "Unpack this All-Keys SICC?\n\nAll 241 keys from the baseline database will be added to your stash at once, including 3 quest keys and 14 keycards.\n\n- None of the granted keys are FiR\n- No de-duplication: all 241 are always granted\n- The SICC will be consumed\n\nMake sure your stash has enough free space first. If it does not, the whole action is cancelled and the SICC is kept.";
                var caption = chinese ? "拆开全钥匙 SICC？" : "Unpack the All-Keys SICC?";

                var confirmed = await uiContext.ShowMessageWindow(out _, description, caption);
                if (!confirmed)
                {
                    return;
                }

                if (interactions.Item is null ||
                    !ReferenceEquals(interactions.Item, item) ||
                    !string.Equals(item.StringTemplateId, FurinaConstants.SiccTemplateId, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                var result = await uiContext.UnpackItem(item);
                if (result is null)
                {
                    await ShowErrorAsync(uiContext, chinese
                        ? "服务器没有返回结果。请检查服务器控制台；如果 SICC 还在，可以稍后重试。"
                        : "The server returned no result. Check the server console; if the SICC is still there you can retry later.");
                    return;
                }

                if (result.Failed)
                {
                    ClientPlugin.Log?.LogWarning("Unpack rejected by server: " + result.Error + " (code " + result.ErrorCode + ")");
                    await ShowErrorAsync(uiContext, chinese
                        ? "拆开失败：\n" + (string.IsNullOrWhiteSpace(result.Error) ? "未知错误。" : result.Error) +
                          "\n\n如果仓库空间不足，整单已取消并保留 SICC。请清理出足够空间后再试。"
                        : "Unpack failed:\n" + (string.IsNullOrWhiteSpace(result.Error) ? "Unknown error." : result.Error) +
                          "\n\nIf the stash was too full, the whole action was cancelled and the SICC was kept. Free some space and try again.");
                    return;
                }

                ClientPlugin.Log?.LogInfo("All-Keys SICC unpack accepted by server.");
                return;
            }
        }
        catch (Exception ex)
        {
            ClientPlugin.Log?.LogError("Furina-Trader confirmation/unpack flow threw: " + ex);
            if (IsChinese())
            {
                await ShowErrorAsync(uiContext, "拆开流程遇到异常。请查看 BepInEx 日志；如果 SICC 还在，可以稍后重试。");
            }
            else
            {
                await ShowErrorAsync(uiContext, "The unpack flow hit an unexpected error. Check the BepInEx log; if the SICC is still there you can retry later.");
            }
        }
        finally
        {
            Interlocked.Exchange(ref _busy, 0);
        }
    }

    private static async Task ShowErrorAsync(ItemUiContext uiContext, string message)
    {
        try
        {
            var caption = IsChinese() ? "全钥匙 SICC" : "All-Keys SICC";
            await uiContext.ShowMessageWindow(out _, message, caption);
        }
        catch (Exception ex)
        {
            ClientPlugin.Log?.LogError("Furina-Trader failed to display an error dialog: " + ex);
        }
    }

    private static bool IsChinese()
    {
        try
        {
            var culture = LocalizationManager.Instance?.Culture ?? string.Empty;
            return culture.StartsWith("zh", StringComparison.OrdinalIgnoreCase) ||
                   culture.StartsWith("ch", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}
#pragma warning restore CS0618
