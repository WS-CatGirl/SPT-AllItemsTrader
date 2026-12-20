# Furina-Trader (four traders and the All-Keys SICC)

> A dual-side SPT 4.1.6 mod: four category traders, plus an "All-Keys SICC" sold only by Rossi that releases all 241 keys at once.

[中文 README](README.md) · [MIT License](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md) · Author: 白丝小猫娘

## The four traders

All four traders share the Furina-Trader mod name but are independent traders; every offer belongs to exactly one of them. The baseline catalogue contains **4470 root offers / 6341 item records** in total.

| Display name (same in every language) | Trader ID | Baseline offers | Root offers | Item records |
| --- | --- | --- | ---: | ---: |
| 洛茜 (Rossi) | `bae2ba4b12f0eb254c80af7e` | all 241 keys, the original SICC, the custom All-Keys SICC | 243 | 243 |
| 芙宁娜 (Furina) | `50a657066b26143f24f86f09` | firearms (Weapon descendants) and weapon attachments (WeaponMod descendants); guns use default presets | 2169 | 3215 |
| 凯伊 (Kei) | `60cbe772fe891e0c2ad159c7` | bullet-type ammunition (Ammo descendants) and ammo boxes/packs (AmmoBox descendants) | 413 | 626 |
| 刻俄柏 (Ceobo) | `964f0c4187f5d341b97fe368` | every other available root (armour/helmets, containers, medical, food, misc, grenades, etc.) | 1645 | 2257 |
| **Total** | | | **4470** | **6341** |

- All four live in the Hideout, trade in roubles, and satisfy every requirement of all four loyalty levels from the start. They have no quests, dialogue or voice content. Stock is unlimited by default. Each trader receives its own `UpdateTime` entry whose interval comes from the global `TraderConfig.UpdateTimeDefault` read at startup (benchmark 3600 s; falls back to 3600 s if missing or non-positive). All four are registered as flea-market sellers, so SPT also generates trader flea offers from their assortments. See "Refresh timer and compatibility" below.
- Display names are always "中文名 (English)" in game and in the docs; descriptions are Chinese for the `ch` locale and English for every other locale. The four background descriptions are currently category-level placeholders.
- A root is routed to one trader by walking its real template parent chain (for weapon/equipment presets, the root template's chain decides). Routing affects only which trader sells it, never prices or children.

| Order | Parent-chain rule | Trader |
| --- | --- | --- |
| 1 | custom All-Keys SICC or the original SICC `5d235bb686f77443f4331278` | Rossi |
| 2 | descends from Key `543be5e94bdc2df1348b4568` | Rossi |
| 3 | descends from Ammo `5485a8684bdc2da71d8b4567` or AmmoBox `543be5cb4bdc2deb348b4568` | Kei |
| 4 | descends from Weapon `5422acb9af1c889c16000029` or WeaponMod `5448fe124bdc2da5018b4567` | Furina |
| 5 | any other eligible root | Ceobo |

> Baseline counts come from the local SPT 4.1.6 baseline. Live-scan counts depend on the mods and data actually loaded at startup; check the `Assort summary` line in the server log.

## All-items catalogue (bundled baseline snapshot or live startup scan)

- With the default `enable_mode_items=false` (bundled baseline snapshot), the packaged 4.1.6 `catalog.json` is used. All 4469 baseline root candidates are offered (missing prices fall back to `fallbackPrice`); with the custom All-Keys SICC there are **4470 root offers** and **6341 item records**.
- With `enable_mode_items=true` (live scan), the server rebuilds the catalogue at startup from the live template table, default weapon/equipment presets and price tables **as loaded at that moment**. Items registered by other mods before this mod's scan are therefore included. The All-Keys SICC still grants the fixed baseline set of 241 keys.
- Guns and armour/helmets use the default **complete weapon/equipment presets**, including attachments, armour plates and ammo in magazines. Outside those presets, armour roots receive built-in locked plates from their slots and ammo packs receive a full default ammo stack. Every eligible template is also offered as its own root item.
- No filtering by `QuestItem`, `IsUnbuyable`, `IsUnsaleable`, `DiscardingBlock` or `CanSellOnRagfair=false`.
- After registration succeeds, this mod makes sure its four trader IDs are present in `RagfairConfig.Traders`: an ID is added only when absent; if an ID is already in the table, the existing value is kept and a warning is written instead of overwriting another mod's setting. SPT's `RagfairServer` builds flea offers from their assortments at startup (inside `RagfairCallbacks.OnLoad`, after this mod's load point) and again on every resupply; therefore modded items picked up by `enable_mode_items=true` are searchable on the flea market as well. The success log lists all four seller IDs (`rossi=…, furina=…, kei=…, ceobo=…`).
- **Flea-market prerequisite**: whether those offers appear also depends on SPT's `ragfair.json`. This mod does not modify that file. With the local SPT 4.1.6 default `dynamic.blacklist.traderItems=false`, traders' offers are not filtered again by `CanSellOnRagfair`. If you set it to `true`, SPT's `RagfairOfferGenerator.GenerateFleaOffersForTrader` skips trader offers whose `CanSellOnRagfair != true` (which includes this mod's flea-banned items and the All-Keys SICC); ordinary trader offer lists are unaffected. Check this switch first when troubleshooting missing flea offers.
- Both modes exclude `_type=Node` templates, Item templates with an empty prefab path, and this mod's own All-Keys SICC (generated separately and always routed to Rossi).

## The All-Keys SICC

- **First entry in the default offer view**: the server adds it to Rossi's `Items` first. On the client, `TradingGridView.ApplyFilter` calls `ItemSorter.Sort` again on the filtered list, so a Harmony transpiler pins the custom SICC to the front of that **final** sorted list — only when the current filtered result contains it. If it is excluded by config or has an invalid price, the following offers shift up.
- Reuses the original SICC icon, model and 2×1 size; name and description are separate localized strings. It is sold only by Rossi, and the original SICC is sold by Rossi as well.
- It cannot be opened as an ordinary container. It is a one-shot gift container used only through "Unpack".
- Outside a raid, the right-click menu shows "Unpack". A second confirmation describes what will happen; confirming places all **241 snapshot keys** into the stash at once — including 3 quest keys, 14 keycards and one 1×2 key (`item_key_labyrinth_torch`).
- All 241 keys are **not FiR**, **not de-duplicated** (keys you already own are granted again) and **not random**.
- The SICC is **consumed** on success. If the stash lacks space the whole action is cancelled and the SICC is kept. If a warning appears or the count/template check fails, newly added items are rolled back and the SICC is kept.

## Selling items to the traders (buyback)

- All four traders buy items back. Each trader's `items_buy.category` now has **38 base classes**: the previous 36 plus `CompoundItem` (`566162e44bdc2d3f298b4573`) and `Flyer` (`6759673c76e93d8eb20b2080`); `items_buy_prohibited` remains empty. Under the client's `TraderInfo.CanBuyItem` category test, **every node of all 4469 / 4469 catalogue root offers** is eligible for buyback (previously 4304 / 4469). The custom All-Keys SICC's parent chain also ends at `CompoundItem`, so it is sellable too.
- Eligibility comes from the client's `items_buy` / `items_buy_prohibited` check: the root and **all** of its children must match the categories and must not be prohibited. `sell_category` / `items_sell` are not used by this client path. `excludedTemplates` only suppresses offers; it does not block buyback of that template.
- Buyback uses the stock client formula `floor(static base price × (1 − buy_price_coef / 100))`. All four loyalty levels of all four traders have `buy_price_coef = 50`, i.e. **50% of the base price, rounded down**, paid in roubles. `priceOverrides`, `priceMultiplier` and this mod's purchase pricing rules **do not affect** sell prices.
- The static base price comes from SPT's handbook price cache (`RagfairPriceService.GetAllStaticPrices()`). A server-side Harmony postfix on `TraderController.GetItemPrices` fills, for our four traders' responses only, **missing or ≤ 0** `prices` entries of catalogue nodes and the custom SICC with `fallbackPrice` (default 30000). The postfix copies the response's price dictionary before filling it, leaves the shared cache, the handbook and other traders' responses untouched, and never reads `priceOverrides`. The baseline data has 359 catalogue nodes with a missing/zero handbook price, plus the custom SICC; with `enable_mode_items=true` the same fallback covers scanned nodes that lack a positive handbook price.
- The stock client `PriceCalculator` restrictions still apply: items below or past their durability threshold, medical/food items with insufficient resources, containers holding loose (non-slot) items, and other abnormal-state items cannot be sold. This mod does not patch that client logic and does not add abnormal-state buyback.
- Example: with the default `fallbackPrice=30000`, an ordinary catalogue node without a handbook price sells for `floor(30000 × 50%) = 15000` roubles. Items with a positive handbook price use that static handbook price, not `prices.json`, `priceOverrides` or our purchase offers. The All-Keys SICC uses `fallbackPrice → 50%` as well.

## Refresh timer and compatibility

- At registration, each of the four traders adds its own `TraderConfig.UpdateTime` entry whose interval is `[refresh, refresh]`. `refresh` is read at startup from the global `TraderConfig.UpdateTimeDefault` (benchmark 3600), falling back to 3600 if it is non-positive or missing. The `nextResupply` field in `Data\traders\*.json` is not the final authority: `TraderController.Load()` calls `TraderHelper.GetNextUpdateTimestamp()` → `GetTraderUpdateSeconds()`, which takes the **first `UpdateTime` entry matching the trader ID**; only when none exists does SPT use `UpdateTimeDefault` and append an entry. After expiry, `TraderAssortHelper.ResetExpiredTrader` resets the offers and recomputes `Base.NextResupply`.
- The conflict rule is simply "the first matching `UpdateTime` entry wins". The installed SVM changes only the vanilla Fence `UpdateTime` (`StockTime × 60` seconds) and leaves our entries and `UpdateTimeDefault` alone, so **there is currently no timer conflict with SVM**. If another mod deliberately overrides the entry for the same trader ID or the whole list, the entry actually present in `UpdateTime` at startup decides; this mod does not add interoperability code or hot-reload.
- This mod has no separate refresh-interval option. To change the cadence globally, change SPT's global `TraderConfig.UpdateTimeDefault` or use a mod that deliberately overrides `UpdateTime`. Other SVM trader options (price or quantity multipliers, etc.) can still affect this mod's offers; that is a separate compatibility surface and has not been specifically tested in game.

## Requirements

- SPT 4.1.6 (EFT 0.16.9.5.40743, BepInEx 5.4.23.5)
- Server project: `net10.0` (built locally with .NET SDK 11.0.100-preview.7)
- Client project: `netstandard2.1`
- Default paths: game `E:\Escape From Takov`, server runtime `E:\Escape From Takov\SPT_Runtime`

## Installation

Build output is in `bin\Release\`. Back up any existing mod directory with the same name before installing.

1. **Server**: copy `bin\Release\FurinaTrader.Server.dll` and the whole `bin\Release\Data\` directory into `E:\Escape From Takov\SPT_Runtime\user\mods\Furina-Trader\`. It should look like:

   ```text
   SPT_Runtime\user\mods\Furina-Trader\
   ├─ FurinaTrader.Server.dll
   └─ Data\
      ├─ avatars\
      │  ├─ rossi.jpg
      │  ├─ furina.jpg
      │  ├─ kei.jpg
      │  └─ ceobo.jpg
      ├─ traders\
      │  ├─ rossi.json
      │  ├─ furina.json
      │  ├─ kei.json
      │  └─ ceobo.json
      ├─ catalog.json
      ├─ config.jsonc
      └─ sicc-keys.json
   ```

2. **Client**: copy `bin\Release\FurinaTrader.Client.dll` into `E:\Escape From Takov\BepInEx\plugins\Furina-Trader\`.
3. Keep `enabled` as `true` in `Data\config.jsonc` before starting the game. To use the live scan, set `enable_mode_items` to `true`. The server reads config only at startup; restart the server after editing it.
4. This mod neither depends on nor modifies `BlueheadsAIOTrader`. If you are migrating from the old all-items trader, handle that directory yourself as planned. Running both side by side has not been specifically tested; duplicate offers are expected if you do.

**Do not** copy any game DLL into the mod directory, and do not commit `.env`, `bin/` or `obj/`.

### Uninstallation

- Delete `SPT_Runtime\user\mods\Furina-Trader\` and `BepInEx\plugins\Furina-Trader\`.
- The mod does not modify `items.json`, player profiles or global config files, and writes no persistent data. If you edited `Data\config.jsonc`, it goes away with the mod directory.

## Configuration

File: `SPT_Runtime\user\mods\Furina-Trader\Data\config.jsonc`. Keep your edits when reinstalling/rebuilding. The file accepts `//` and `/* */` comments and trailing commas. Shipped defaults:

```jsonc
{
  // Master switch for all four traders. false disables the mod completely:
  // no SICC template, no traders, no offers and no unpack handler are installed.
  "enabled": true,

  // false: sell the bundled SPT 4.1.6 baseline catalogue and baseline prices.
  // true: rebuild the catalogue and prices from the live templates, default
  //       presets and price tables after other mods have loaded. The All-Keys
  //       SICC still grants the fixed baseline set of 241 keys.
  "enable_mode_items": false,

  // Purchase price: base roubles for a node with no priceOverride and no
  // positive price-book/handbook price, applied before priceMultiplier.
  // Sell price: when a catalogue node (or the custom SICC) has no positive
  // handbook price in SPT's static price cache, this value fills that gap in
  // the sell-price response for our traders only. priceOverrides and
  // priceMultiplier never affect sell prices.
  "fallbackPrice": 30000,

  // Multiplies the summed purchase base price of a root item and all of its
  // children. Does not affect what traders pay when buying from the player.
  "priceMultiplier": 1.0,

  // Purchase base prices in roubles before priceMultiplier (template id ->
  // price). Not used for sell prices.
  "priceOverrides": {},

  // Finite root stock (template id -> positive integer). Without an entry a
  // root item is unlimited.
  "stockOverrides": {},

  // Root template ids to keep out of every trader's offers. Does not block
  // buying those templates back from the traders.
  "excludedTemplates": []
}
```

| Field | Meaning |
| --- | --- |
| `enabled` | Master switch for all four traders. When `false` the whole mod is not loaded: no trader, no SICC template, no unpack patch and no offers. |
| `enable_mode_items` | `false` (default) uses the bundled baseline snapshot and does not include runtime-added content; `true` scans the live template/preset/price tables at startup and rebuilds the catalogue. |
| `fallbackPrice` | Positive number, default `30000`. Purchasing: when a node has no positive value from `priceOverrides`, the applicable price book and the handbook, this is its node base price; it still goes through the multiplier, rounding and the 1-rouble minimum. Buyback: only when the template (or the custom SICC) has a missing or ≤ 0 handbook price in SPT's static price cache, this is the **buyback base price** filled into the price-response copy for our four traders; unaffected by `priceOverrides` / `priceMultiplier`. |
| `priceMultiplier` | Positive multiplier applied to each root offer's purchase base total (default `1.0`). **Affects purchase prices only, never buyback offers.** |
| `priceOverrides` | `template ID -> purchase base price`. Replaces that template's unit price in every item tree before summing and applying the multiplier. Must be positive. Snapshot mode can only override templates present in the baseline snapshot; live mode accepts any template present in the live template table at scan time. **Affects purchase prices only, never buyback offers.** |
| `stockOverrides` | `template ID -> positive integer`. Overrides that root item's finite stock; absent means unlimited. |
| `excludedTemplates` | Root items **not to list** (applies to all four traders). Does not prevent that template from appearing as a child of another offer, nor does it block buying that template back from the traders. |

- Validation is strict: an invalid multiplier, unknown template ID, non-positive price or non-positive-integer stock produces a warning and is ignored. A non-positive/non-finite `priceMultiplier` or `fallbackPrice` prevents the mod from loading; a missing/unparsable config or `enabled=false` also prevents anything from being registered.
- For the All-Keys SICC, `priceOverrides` / `stockOverrides` look up the custom template ID `b6f0079070ece11c171acff9` first, then fall back to the original SICC ID `5d235bb686f77443f4331278`. To exclude the All-Keys SICC you must use its custom template ID; the original SICC is controlled separately by the original template ID.
- Startup logs explicitly print `Config loaded: enabled=true, enable_mode_items=true/false.` so you can confirm the JSON binding. Remove an override and restart the server to restore its default.

## Pricing, stock and catalogue rules

### The two catalogue modes

- **Baseline snapshot mode (`enable_mode_items=false`, default)**: the catalogue is generated at development time from the local SPT 4.1.6 baseline `items.json`, `prices.json`, `handbook.json` and `globals.json`, then shipped as `Data\catalog.json`. The server reads only that snapshot and does not scan other mods' content. At startup each node's template ID is still checked against the live template table; if a template required by a root was removed, that whole root is skipped and counted in `skippedMissingTemplate`.
- **Live scan mode (`enable_mode_items=true`)**: at the `OnLoadOrder.TraderRegistration + 99999` (`399999`) load moment the server scans the **current** `TemplateTable`, `PresetHelper.GetDefaultPresets()` (default weapon and equipment presets) and live price tables, then builds trees with the same rules and routes live roots with the same `TraderDefinitions.Classify` rules. It only reflects content registered up to the scan. If another mod registers templates, presets or prices after this mod's scan, the scan cannot see them. The catalogue is not rebuilt at runtime or hot-reloaded; restart the server after changing the mod set. Live mode is not a blanket compatibility guarantee, especially for mods that mutate baseline templates or presets at runtime.

### Item trees and pricing

1. **Base entries**: both modes include only templates with `_type == "Item"` and a non-empty `_props.Prefab.path`; `_type=Node` templates, Items with an empty prefab path, and this mod's own All-Keys SICC (generated separately, outside the catalogue, routed to Rossi) are excluded. The baseline snapshot has 4469 root candidates: among 4553 Items, 84 have an empty prefab path; 120 templates are Nodes.
2. **Default presets and completion**: guns use default weapon presets with `_encyclopedia`; armour/helmets use default equipment presets with `_encyclopedia`. Everything else becomes a single-root offer; among them, armour/helmets without a default preset receive the built-in plate exposed by each slot's first `locked=true` filter (7 roots and 20 child nodes in the baseline), and ammo packs receive the first default cartridge from their first stack slot's first filter, with `StackObjectsCount` set to the full stack (213 roots and 213 child nodes in the baseline). In live mode, presets come from the live `PresetHelper` and completion from the live template slots/filters. If a default preset is malformed or references a missing template, a warning is logged and that root falls back to a single-root item (with any applicable completion). The baseline catalogue has 4469 root candidates and 6340 records.
3. **Effective base price of a node** (first usable value wins):
   - `priceOverrides[template ID]` (must be positive);
   - **baseline mode**: the node's `basePrice` in `catalog.json` (at generation time: baseline `prices.json`, then a `handbook.json` price above 0);
   - **live mode**: a positive price in the live `TemplateTable.Prices` (flea price book), then a positive price in live `TemplateTable.Handbook.Items`;
   - `fallbackPrice` (default `30000`) if none of the above exists.
4. **Root offer price** = sum of the effective base prices of **all nodes** in the tree × `priceMultiplier`, rounded to an integer rouble with `AwayFromZero`, minimum 1 rouble. No root is skipped for a missing price.
5. **Stock**: roots default to `UnlimitedCount=true` and `StackObjectsCount=9999999`. A root in `stockOverrides` gets `UnlimitedCount=false` and `StackObjectsCount=N`. Stock overrides apply to the root's template ID; stock is refreshed with SPT's trader reset according to the `UpdateTime` entry described in "Refresh timer and compatibility".
6. **Other**: no per-player purchase limit field; currency is roubles; all four `loyaltyLevels` in each `traders\*.json` have zero requirements and every offer uses loyalty level 1, so everything is available from the start. Each trader writes its own `UpdateTime` entry (3600–3600 s by default; see "Refresh timer and compatibility").

> The rules above are the trader-to-player purchase price rules. Eligibility, price source and limits for player-to-trader sales are in "Selling items to the traders (buyback)".

With the baseline data every one of the 4469 candidates is offered: 4113 roots have prices for all nodes; the other 356 roots (354 single-root candidates plus 2 composite presets that are missing 5 child-template prices in total, i.e. 359 nodes) use `fallbackPrice`. So the default is **4469 item root offers + 1 All-Keys SICC = 4470 root offers**, containing **6341 item records**. To avoid the fallback on a node, supply a `priceOverrides` entry for it; the five currently unpriced child templates are `67446fdd752be02c220f27b3`, `68c2d8a05a62f5af2d095fe7`, `68c2de2248616dad9e081d00`, `68c2e040f5b74996770e140c` and `68c2e074f9ad4682dd0d5c1d`.

## All-Keys SICC details

- Custom template ID: `b6f0079070ece11c171acff9`. Its parent is set to the baseline node `62f109593b54472778797866` (`RandomLootContainer`), which makes the client construct it as `SingleUseContainer` and show the native "Unpack" button. It has no 5×5 grid and no "Open" option. Appearance comes from cloning the original SICC template `5d235bb686f77443f4331278`.
- The server registers the template and locale transformers at the `OnLoadOrder.TraderRegistration + 99999` (`399999`) load moment; no game data files are modified. This is after other mods' Preload/GameCallbacks registrations and still before SPT loads player saves (`SaveCallbacks`).
- A Harmony prefix intercepts `InventoryController.OpenRandomLootContainer`. Only requests whose root item is the custom SICC enter this mod's logic; all other containers are passed to SPT untouched.
- Flow: validate → `InventoryHelper.CanPlaceItemsInInventory` pre-checks stash space → `AddItemsToStash` (`FoundInRaid=false`, `UseSortingTable=false`) adds the 241 keys → confirm no warnings and that count/template sets match exactly → `RemoveItem` consumes the SICC.
- Not enough stash space: no items are added, an error is returned and the SICC is kept. On warnings or failed verification, items added in this attempt are rolled back from the profile and from the response's `NewItems`; the SICC is kept.
- On the client the Unpack action is intercepted only for the custom SICC: outside a raid a confirmation window explains the 241 keys, non-FiR, no de-duplication, SICC consumption and the all-or-nothing space rule. Cancelling sends no request. Confirming calls the original `ItemUiContext.UnpackItem`; a server error result is shown in a second message window. The client also has a Harmony transpiler on `TradingGridView.ApplyFilter` that pins the custom SICC to the front of the final offer list when present; if the current filter result does not contain it, the order is untouched.
- The 241 keys come from the packaged `Data\sicc-keys.json` (a 4.1.6 baseline snapshot of Key-class descendants) and do not change with the `enable_mode_items=true` live catalogue scan.
- "Non-raid only" is enforced by the client entry point; the server does not separately check raid state. Normal UI cannot trigger it in a raid. Do not send this event from a modified client while in a raid.
- Only one confirmation/request can run at a time; the gate is released on success, failure and exception.

## Edge cases and FAQ

- **Are items added by other mods included?** Not in the default baseline mode: it reads only the packaged 4.1.6 `catalog.json` and does not scan, merge or hot-reload. With `enable_mode_items=true`, during startup at order `399999` the server reads the template table, default presets and price tables **as they exist then**, and rebuilds the catalogue. Templates already registered at that moment with `_type=Item` and a non-empty prefab path are included, along with their default weapon/equipment presets, slot plates, ammo-pack completion and prices. Mod content registered after that scan is not seen, and later runtime changes to templates, presets or prices do not trigger a rebuild. This mode only affects this mod's own offers and never modifies other mods; full compatibility depends on each mod's load timing and data and has not been verified in game. Live-added roots are also routed to one of the four traders by parent chain; roots with no matching specific chain go to Ceobo.
- **How are unpriced items handled?** For each node the order is `priceOverrides` (must be positive) → applicable price book (the snapshot `basePrice` in baseline mode; live `Prices` → positive live `Handbook` price in live mode) → `fallbackPrice` (default 30000 roubles). No root is skipped for missing price, and there is no 0- or 1-rouble placeholder. With baseline data, 359 nodes (354 single-root candidates plus 5 child templates in 2 composite presets) use the fallback. `priceOverrides` replaces that node's effective base price by template ID; pricing still uses `(sum of effective node base prices) × priceMultiplier`, rounded to whole roubles with a minimum of 1. Invalid overrides produce a warning per entry and are ignored. Overriding only a root template replaces only the root node's unit price in its tree.
- **How are flea-banned items handled?** `CanSellOnRagfair=false` is neither a filter nor a pricing rule. Such items are offered like any other item as long as they are `_type=Item` and have a non-empty prefab path, then routed by parent chain. Pricing follows the same formula; there is no flea-ban markup, discount or separate category. The four trader IDs are registered in `RagfairConfig.Traders`, so SPT treats them as flea-market sellers and generates trader flea offers from their assortments (the local SPT config has `dynamic.blacklist.traderItems=false`, so `CanSellOnRagfair` does not filter those trader offers again; this mod does not edit `ragfair.json`). The 120 `_type=Node` templates and 84 Item templates whose `_props.Prefab.path` is empty do not enter the catalogue, regardless of price or flea status, and overrides cannot add them back. The original SICC goes to Rossi. The All-Keys SICC is a hand-written offer outside the catalogue and flea filtering: it reuses the original appearance and is set up as a single-use container. Its base price is the original SICC's baseline `1,759,720` roubles in baseline mode; in live mode it is the original SICC's positive live price (or `fallbackPrice` if none). `priceOverrides` checks the custom ID first, then the original SICC ID, then the price is multiplied by `priceMultiplier`, rounded and clamped to at least 1 rouble. It is not filtered out by flea-ban flags and is also offered on the flea market as a trader offer under Rossi's assortment.
- **Will offers appear on more than one trader?** Each catalogue root goes to exactly one trader; the custom SICC appears only on Rossi. The original SICC also goes to Rossi and follows the normal catalogue rules for `excludedTemplates` and price overrides. Each trader's `nextResupply` and SPT `UpdateTime` follow the startup `UpdateTimeDefault` (3600 s by default); see "Refresh timer and compatibility".
- **What if a Harmony patch is incompatible?** Both client and server record the full signature of each patch target. If a target is missing or changed, only the feature that depends on it is degraded (SICC first-offer pinning, confirmation, SICC unpacking or buyback fallback prices); the four traders and normal offers still load. The `Patch status:` startup log shows the result for each patch.

## Building from source

Requires .NET SDK 11.0.100-preview.7 (or a compatible SDK for `net10.0` / `netstandard2.1`) and the game runtime DLLs described above. References to local DLLs use `Private=false`; game DLLs are never copied to the output directory.

```powershell
cd 'I:\Git Repository\SPT-AllItemsTrader'
dotnet build .\FurinaTrader.Server.csproj -c Release
dotnet build .\FurinaTrader.Client.csproj -c Release
dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release
```

- Server default `SptDir=E:\Escape From Takov\SPT_Runtime`; client default `GameDir=E:\Escape From Takov`. Override with `-p:SptDir=...` / `-p:GameDir=...`.
- Output goes to `bin\Release\` (`AppendTargetFrameworkToOutputPath=false`): both mod DLLs, symbol files and the server `Data\` directory. `bin/` and `obj/` are git-ignored.
- Regenerating the baseline data (only when local 4.1.6 `items.json`, `prices.json`, `handbook.json` and `globals.json` exist):

  ```powershell
  python .\tools\generate_catalog.py
  ```

  The script uses only the standard library and overwrites `Server\Data\catalog.json` and `Server\Data\sicc-keys.json`. Current template/trader IDs are fixed in `Shared\FurinaConstants.cs`, `Server\TraderDefinitions.cs` and `sicc-keys.json`. If a different baseline changes the 241-key count, re-evaluate the validation constants in code. The script does not generate `config.jsonc` or `traders/*.json` and does not change the live-scan logic. Run `python .\tools\check_catalog.py` afterwards for a read-only reproducibility check: it regenerates into a temporary directory and compares parsed JSON with the committed files without touching `Server\Data`.

## Verified vs. not verified

### Offline checks performed

- `dotnet build .\FurinaTrader.Server.csproj -c Release`: succeeded with 0 warnings, 0 errors.
- `dotnet build .\FurinaTrader.Client.csproj -c Release`: succeeded with 0 warnings, 0 errors.
- A Python check compared `Server\Data\catalog.json` against the local 4.1.6 baseline data:
  - the 4469 root candidates exactly match items whose `_type=Item` and prefab path is non-empty;
  - every node template exists, parent indices are topologically ordered, and every node's `basePrice` follows the baseline price rules;
  - 4113 roots have complete baseline prices and contain 5979 records; all 4469 roots contain 6340 records; 354 single-root candidates and 5 child nodes of composite presets lack a baseline price (after applying `fallbackPrice` all 4469 roots / 6340 records can be offered; with the SICC that is 4470 root offers and 6341 item records);
  - all 233 nodes added for the 7 armour roots (20 locked plates) and 213 ammo packs (213 cartridges) have a baseline price, with correct parent indices and slots;
  - 241 keys are unique and equal the Key-class descendant set; the custom SICC/trader IDs do not collide with baseline data; all four trader IDs are unique;
  - after parent-chain routing, baseline roots / item records are: Rossi 243 / 243, Furina 2169 / 3215, Kei 413 / 626, Ceobo 1645 / 2257.
- Using the built `FurinaTrader.Server.dll` to call `JsonSerializer.Deserialize<ModConfig>` offline: the repository's shipped `config.jsonc` parses as `enable_mode_items=False`; the copy in the local install directory, already set to `true`, parses as `enable_mode_items=True`. This verifies the `[JsonPropertyName("enable_mode_items")]` fix (the old code lacked the attribute, so the field never bound and the log kept printing false).
- Client IL check: `TradingGridView.ApplyFilter` calls `ItemSorter.Sort(IEnumerable<Item>)` and immediately stores the result with `stloc.0`; the call to `PinSiccFirst(List<Item>)` inserted by the transpiler preserves stack balance. Even if the old `TraderDealScreen.PrepareTraderGrid` postfix changed that method's return value, the second `ItemSorter.Sort` inside `ApplyFilter` would overwrite it; it has therefore been replaced by the pin inside `ApplyFilter`.
- **Buyback coverage (added this round)**: a node-by-node check of the baseline catalogue confirms that, after adding `CompoundItem` and `Flyer`, every node of all 4469 root offers matches the four traders' `items_buy.category` (previously 4304 / 4469). The custom All-Keys SICC's chain `RandomLootContainer → SearchableItem → CompoundItem → Item` is also covered. All four `traders\*.json` files have 38 unique categories, an empty `items_buy_prohibited`, and `buy_price_coef = 50` on all four loyalty levels.
- **Buyback supply-price patch (added this round)**: `TraderController.GetItemPrices` assigns the shared `GetAllStaticPrices()` dictionary directly to the response's `Prices`, so the postfix fills only a copied dictionary and leaves the shared cache and `CurrencyCourses` untouched. It applies only to the four custom trader IDs, fills only missing or ≤ 0 entries, and never uses `priceOverrides` / `priceMultiplier`. The baseline data has 359 catalogue nodes with a missing/zero handbook price; the patch's candidate set covers every catalogue node plus the custom SICC.
- **Flea-market seller registration (added this round)**: verified against SPT 4.1.6 `RagfairHelper.GetDisplayableAssorts`, `RagfairServer.RefreshTraderOffers` and `RagfairOfferGenerator.GenerateFleaOffersForTrader` that the flea market only handles traders registered in `RagfairConfig.Traders`. This mod loads at `OnLoadOrder.TraderRegistration + 99999` (399999), before `RagfairCallbacks` (`TypePriority = 900000`, `OnLoadAsync → ragfairServer.Load()`); adding the four IDs after trader registration therefore lets SPT generate trader flea offers at startup and resupply. `ragfair.json` is not modified; see the user-side record below.
- No game DLL is copied; default `bin\Release\` contains only self-built artifacts and `Data\`.

### Not yet verified (you must confirm in game)

- The mod author did not start the game, launcher or SPT server for runtime testing, and has not performed an in-game purchase, unpack or stash check.
- User-side run record (local time, 2026-12-19): after fixing the casing of the `QuestAssort` keys, the single-trader version started successfully; the log shows the client requesting its avatar and the offer list `getTraderAssort/50a657066b26143f24f86f09`. Purchase, unpack and stash checks are still unverified.
- User-side run record (local time, 2026-12-20 early morning, four-trader build `51ba686`): the user confirmed that all four traders appear and open normally, and that the All-Keys SICC is the first entry in Rossi's default offer list.
- User-side run record (local time, 2026-12-20 afternoon, flea-seller build `b325054`): the user confirmed that the modded items that could not be found before, such as the BlackDivison night-vision device, now appear on the flea market. A read-only check of the local 15:52 server startup log by the mod author showed `Catalogue mode: runtime`, the four trader registrations, `Flea market: registered 4 traders as sellers via RagfairConfig.Traders`, and no `ragfair`/`flea`-related warning or error. **The flea offers from each trader, flea-banned items and the All-Keys SICC have not each been confirmed yet, and delivery after a flea purchase has not been verified.**
- The 38-category buyback coverage, the supply-price fallback patch, the baseline/live switch of `enable_mode_items`, the `enabled` master switch, `fallbackPrice` and the overrides still need item-by-item in-game checks from the checklist below; the mod author has only checked offline data, logs and code paths.
- Comment/trailing-comma tolerance in `config.jsonc` has been verified by offline deserialization; the running game's parser can still be confirmed from the new log (`enable_mode_items=true` and `Catalogue mode: runtime`).
- Other client Harmony interactions (confirmation UI, cancel, error fallback message, UI refresh after the SICC is consumed) have not yet been confirmed in game; the `TradingGridView.ApplyFilter` first-position ordering was confirmed by the user on the four-trader build.
- Full runtime coexistence with the server/client and `BlueheadsAIOTrader` is unverified; user-side logs show both loading in the same startup in the old version, but the four-trader version and interactions such as buying and unpacking have not been specifically tested.
- Loading/scrolling performance of 4470 root offers in the trader UI under load was not measured.
- Keeping an existing `RagfairConfig.Traders` entry while logging a warning on a duplicate ID, listing all four IDs in the success log, and the README's flea-market prerequisite note are wrap-up changes from 2026-12-20. These logging and documentation adjustments have not been re-tested in game; the registration logic itself is unchanged.

## In-game acceptance checklist (for you to run)

1. Before launching, confirm backups and install paths. After launch search the server log for `[Furina-Trader]`: expect `Config loaded: enabled=true, enable_mode_items=true` (the installed config has live mode enabled), `Catalogue mode: runtime`, an `Assort summary (runtime)` line, four `Registered trader <key>` lines, `Registered traders=4` and `perTrader=[rossi=…, furina=…, kei=…, ceobo=…]`. There should be no `Fatal error`. The BepInEx log should show the plugin loading.
2. The trader list should show four new traders — "洛茜 (Rossi)", "芙宁娜 (Furina)", "凯伊 (Kei)", "刻俄柏 (Ceobo)" — each with its own name and avatar, and descriptions by locale. In baseline mode expect about 243 / 2169 / 413 / 1645 roots; in live mode the counts follow the mods loaded at startup.
3. Open 洛茜 (Rossi): keys, the original SICC and the custom "All-Keys SICC" should be there; the All-Keys SICC should be the first item in the default list (if you search/filter inside the trader UI and the result contains it, it should still be pinned to the front). Check that the original SICC is on Rossi and does not appear on Ceobo.
4. Spot-check 芙宁娜 (Furina): a gun with attachments and ammo in its magazine. Spot-check 凯伊 (Kei): an ammo pack (for example `ammo_box_556x45_xx_m193ball` should contain its full ammo stack) and a single bullet item. Spot-check 刻俄柏 (Ceobo): armour/helmet with plates (for example the completed `item_equipment_helmet_6b47covered_winter`) and the previously unpriced `endlessBackpack` (now priced using `fallbackPrice`).
5. Verify live scan: the log should show `Catalogue mode: runtime`, and `Assort summary (runtime)`'s `perTrader` counts and roots should reflect the mods loaded. Check whether items registered by other mods before the scan appear under the appropriate category trader; roots with no matching chain go to Ceobo. This item verifies that `enable_mode_items=true` now actually takes effect.
6. **Buyback test (added this round)**: open any trader and sell, through the native sell flow, a `CompoundItem` or flyer item that previously could not be sold (for example any container/box or a `Flyer` descendant). Then try an item with no positive handbook price, such as `endlessBackpack` (`56e294cdd2720b603a8b4575`) or a purchased All-Keys SICC. A quote should appear and the sale should pay `floor(fallbackPrice × 50%)` (15000 roubles by default; the same for the All-Keys SICC); items with a positive handbook price still use handbook × 50%. Changing `priceOverrides` / `priceMultiplier` must not change sell prices; depleted-durability items and containers holding loose items must still be rejected. The server log should contain `Sell-price fallback patch installed: ...`.
7. Buy Rossi's All-Keys SICC with enough roubles (1,759,720 roubles at the default multiplier 1.0). In the stash its right-click menu should offer "Unpack" and no "Open"; it should not offer Unpack in a raid. Click Unpack: a confirmation dialog should appear. Cancel and verify the SICC is still there with no new keys.
8. Confirm with enough free stash space: you should receive 241 keys (including 3 quest keys, 14 keycards and the 1×2 `item_key_labyrinth_torch`), all non-FiR, duplicates of keys you already own included, and the SICC is gone.
9. Fill the stash, buy another SICC and try to unpack: expect a not-enough-space message, no new keys and the SICC kept. Free space and retry successfully.
10. Change `Data\config.jsonc` to test `fallbackPrice` (for example 12345), `priceOverrides`, `stockOverrides` and `excludedTemplates`; restart and confirm they take effect with matching log stats. Set `enable_mode_items` to `false` and confirm the log shows bundled mode; set `enabled` to `false` and confirm the four traders and the SICC are gone. Restore your desired config afterwards.
11. Uninstall test: remove both installed directories and restart; the temporary template and the four traders should be gone (profiles and baseline data are untouched).
12. **Flea-market verification (added this round)**: first confirm that `dynamic.blacklist.traderItems` in SPT's `ragfair.json` is `false` (this mod relies on that value; when it is `true`, SPT may skip some trader offers according to `CanSellOnRagfair`). After entering the Hideout, search by item for the BlackDivison night-vision device that could not be found before, or other modded/vanilla items; trader offers from the matching seller should appear. You can also spot-check offers from each trader, and — with `dynamic.blacklist.traderItems=false` — flea-banned items and the All-Keys SICC. The server log should contain `Flea market: seller IDs active in RagfairConfig.Traders:` followed on the same line by `rossi=…`, `furina=…`, `kei=…` and `ceobo=…`. Try buying one offer to confirm delivery. If an item does not appear, first check that switch and whether the log contains `ragfair-no_trader_assorts_cant_generate_flea_offers` or any warning containing `flea`.

## Special thanks

- **When developing built-in plate and ammo-pack child completion**: we referenced the `InsertLockedPlate` and `InsertAmmoPack` implementations in **[@bluehead24 (bluehead)'s AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT)**. The logic for adding the locked plate exposed by the first `locked=true` filter of a single-root armour item, and for adding an ammo pack's default cartridge stack from its first stack slot with the matching `StackObjectsCount`, was adapted and independently implemented in this repository's [generate_catalog.py](tools/generate_catalog.py) and live catalogue builder. No source code, trader/template/item IDs, data tables or avatar assets were copied. The original project is MIT licensed (Copyright (c) 2025 bluehead); the verbatim licence text is in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- **Dual-mode catalogue (baseline snapshot and live startup scan)**: the idea of generating offers from the live template table at startup was inspired by Blueheads AIOTrader. This project's baseline snapshot mode, live scan timing, price fallback and config validation are independently implemented and reuse none of its DLLs, source code or data files.
- **When developing SPT 4.1.6 custom-trader registration**: @bluehead24 (bluehead)'s AIOTrader-For-SPT was referenced for custom-trader API usage and data formats (`TradersTable`, `TraderConfig`, `ImageRouter`, `LocaleTable` transformers, `TraderBase` and offer fields). Registration, localisation and offer generation in this project are independently implemented and do not depend on its DLLs or installation directory.
- **Flea-market seller registration (added this round)**: we referenced the approach in **[@bluehead24 (bluehead)'s AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT)** where `AddCustomTraderHelper.RegisterCustomTrader` adds a custom trader ID to `RagfairConfig.Traders` so SPT's original flea market generates offers for it. This project implements it independently in `Server\ModEntry.cs` without copying its source code or assets.

### Other references

- **The SPT team and Escape from Tarkov / Battlestate Games**: the local SPT 4.1.6 runtime DLLs (`SPTarkov.Server.Core.dll`, `Assembly-CSharp.dll`, etc.) and baseline database were used to verify 4.1.6 APIs. No game/SPT DLLs or raw data files are bundled or redistributed. Thanks to the SPT community.
- **Read-only decompilation of the local SPT 4.1.6 DLLs**: used to check the actual signatures and behaviour of `CustomItemService`, `InventoryHelper`, `InventoryController.OpenRandomLootContainer`, and the client's `SingleUseContainer` / `BaseItemContextInteractions` / `ItemUiContext` / `TradingGridView` / `ItemSorter`; only for interface verification.

## License

[MIT License](LICENSE) © 2026 白丝小猫娘
