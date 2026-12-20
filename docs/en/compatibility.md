# Compatibility

> This document covers catalogue modes and mod load timing, flea-market sellers and prerequisites, refresh timers, Harmony patch compatibility/degradation and coexistence with other mods.
>
> Related docs: [Configuration and pricing rules](configuration.md) · [Verification and acceptance](verification.md) · [Main README](../../README.en.md)

[中文](../compatibility.md)

## Refresh timer and compatibility

- At registration, each of the four traders adds its own `TraderConfig.UpdateTime` entry whose interval is `[refresh, refresh]`. `refresh` is read at startup from the global `TraderConfig.UpdateTimeDefault` (benchmark 3600), falling back to 3600 if it is non-positive or missing. The `nextResupply` field in `Data\traders\*.json` is not the final authority: `TraderController.Load()` calls `TraderHelper.GetNextUpdateTimestamp()` → `GetTraderUpdateSeconds()`, which takes the **first `UpdateTime` entry matching the trader ID**; only when none exists does SPT use `UpdateTimeDefault` and append an entry. After expiry, `TraderAssortHelper.ResetExpiredTrader` resets the offers and recomputes `Base.NextResupply`.
- The conflict rule is simply "the first matching `UpdateTime` entry wins". The installed SVM changes only the vanilla Fence `UpdateTime` (`StockTime × 60` seconds) and leaves our entries and `UpdateTimeDefault` alone, so **there is currently no timer conflict with SVM**. If another mod deliberately overrides the entry for the same trader ID or the whole list, the entry actually present in `UpdateTime` at startup decides; this mod does not add interoperability code or hot-reload.
- This mod has no separate refresh-interval option. To change the cadence globally, change SPT's global `TraderConfig.UpdateTimeDefault` or use a mod that deliberately overrides `UpdateTime`. Other SVM trader options (price or quantity multipliers, etc.) can still affect this mod's offers; that is a separate compatibility surface and has not been specifically tested in game.

## Catalogue modes and mod load timing

- **Baseline snapshot mode (`enable_mode_items=false`, default)**: the catalogue is generated at development time from the local SPT 4.1.6 baseline `items.json`, `prices.json`, `handbook.json` and `globals.json`, then shipped as `Data\catalog.json`. The server reads only that snapshot and does not scan other mods' content. At startup each node's template ID is still checked against the live template table; if a template required by a root was removed, that whole root is skipped and counted in `skippedMissingTemplate`.
- **Live scan mode (`enable_mode_items=true`)**: at the `OnLoadOrder.TraderRegistration + 99999` (`399999`) load moment the server scans the **current** `TemplateTable`, `PresetHelper.GetDefaultPresets()` (default weapon and equipment presets) and live price tables, then builds trees with the same rules and routes live roots with the same `TraderDefinitions.Classify` rules. It only reflects content registered up to the scan. If another mod registers templates, presets or prices after this mod's scan, the scan cannot see them. The catalogue is not rebuilt at runtime or hot-reloaded; restart the server after changing the mod set. Live mode is not a blanket compatibility guarantee, especially for mods that mutate baseline templates or presets at runtime.

### Are items added by other mods included?

Not in the default baseline mode: it reads only the packaged 4.1.6 `catalog.json` and does not scan, merge or hot-reload. With `enable_mode_items=true`, during startup at order `399999` the server reads the template table, default presets and price tables **as they exist then**, and rebuilds the catalogue. Templates already registered at that moment with `_type=Item` and a non-empty prefab path are included, along with their default weapon/equipment presets, slot plates, ammo-pack completion and prices. Mod content registered after that scan is not seen, and later runtime changes to templates, presets or prices do not trigger a rebuild. This mode only affects this mod's own offers and never modifies other mods; full compatibility depends on each mod's load timing and data and has not been verified in game. Live-added roots are also routed to one of the four traders by parent chain; roots with no matching specific chain go to Ceobo.

## Flea-market sellers and prerequisites

- After registration succeeds, this mod makes sure its four trader IDs are present in `RagfairConfig.Traders`: an ID is added only when absent; if an ID is already in the table, the existing value is kept and a warning is written instead of overwriting another mod's setting. The success log lists all four seller IDs (`rossi=…, furina=…, kei=…, ceobo=…`).
- SPT's `RagfairServer` builds flea offers from their assortments at startup (inside `RagfairCallbacks.OnLoad`, after this mod's load point) and again on every resupply; therefore modded items picked up by `enable_mode_items=true` are searchable on the flea market as well.
- **Flea-market prerequisite**: whether those offers appear also depends on SPT's `ragfair.json`. This mod does not modify that file. With the local SPT 4.1.6 default `dynamic.blacklist.traderItems=false`, traders' offers are not filtered again by `CanSellOnRagfair`. If you set it to `true`, SPT's `RagfairOfferGenerator.GenerateFleaOffersForTrader` skips trader offers whose `CanSellOnRagfair != true` (which includes this mod's flea-banned items and the All-Keys SICC); ordinary trader offer lists are unaffected. Check this switch first when troubleshooting missing flea offers.
- Flea-banned items (`CanSellOnRagfair=false`) are not filtered or re-priced by this mod: eligible roots are offered and routed by parent chain like any other item. See [Configuration and pricing FAQ](configuration.md#configuration-and-pricing-faq) for their pricing.
- If an item does not appear on the flea market, first confirm `dynamic.blacklist.traderItems` is `false` and check the server log for `ragfair-no_trader_assorts_cant_generate_flea_offers` or any warning containing `flea`.

## Harmony patch compatibility and degradation

- Both the client and the server record the full signature of each patch target. If a target is missing or its signature changes, only the feature that depends on it is degraded (SICC first-offer pinning, the unpack confirmation, SICC unpacking or buyback fallback prices); the four traders and normal offers still load. The `Patch status:` startup log shows the result for each patch.
- The patch targets are the client's `TradingGridView.ApplyFilter` (offer-ordering transpiler) and unpack confirmation flow, plus the server's `InventoryController.OpenRandomLootContainer` prefix and `TraderController.GetItemPrices` postfix. A missing target or incompatible pattern degrades only the related feature and does not prevent the four traders from registering.
- Implementation: `Client/ClientPatchManager.cs`, `Server/ServerPatchManager.cs` and the `PatchDiagnostics.cs` files on both sides.

## Coexistence with other mods

- This mod neither depends on nor modifies `BlueheadsAIOTrader`. Running both side by side has not been specifically tested; duplicate offers are expected if you do. Full runtime coexistence with the server/client and `BlueheadsAIOTrader` is unverified (see [Verification and acceptance](verification.md#not-yet-verified-must-be-confirmed-by-you-in-game)).
- SVM only changes the vanilla Fence `UpdateTime`, so there is currently no timer conflict (see [Refresh timer and compatibility](#refresh-timer-and-compatibility)). Other SVM trader options (price or quantity multipliers, etc.) can still affect this mod's offers and have not been specifically tested in game.
- Other mods that add or mutate templates, presets or price tables are subject to the load-timing notes in [Catalogue modes and mod load timing](#catalogue-modes-and-mod-load-timing). Live scan is not a blanket compatibility guarantee.
