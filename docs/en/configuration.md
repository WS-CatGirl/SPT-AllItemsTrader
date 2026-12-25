# Configuration and pricing rules

> This document describes `Data\config.jsonc` fields and validation, catalogue and item-tree generation, pricing and stock, buyback, All-Keys SICC details and configuration/pricing FAQ.
>
> Related docs: [Compatibility](compatibility.md) · [Verification and acceptance](verification.md) · [Main README](../../README.en.md)

[中文](../configuration.md)

## Configuration

File: `SPT_Runtime\user\mods\Furina-Trader\Data\config.jsonc`. Keep your edits when reinstalling/rebuilding. The file accepts `//` and `/* */` comments and trailing commas. Shipped defaults:

```jsonc
{
  // Master switch for all four traders. false disables the mod completely:
  // no SICC template, no traders, no offers and no unpack handler are installed.
  "enabled": true,

  // false: sell the bundled SPT 5.0.0 baseline catalogue and baseline prices.
  // true: rebuild the catalogue and prices from the live templates, default
  //       presets and price tables after other mods have loaded. The All-Keys
  //       SICC still grants the fixed baseline set of 268 keys.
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
| `enable_mode_items` | `false` (default) uses the bundled baseline snapshot and does not include runtime-added content; `true` scans the live template/preset/price tables at startup and rebuilds the catalogue. See [Compatibility → Catalogue modes and mod load timing](compatibility.md#catalogue-modes-and-mod-load-timing). |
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

- **Baseline snapshot mode (`enable_mode_items=false`, default)**: the catalogue is generated at development time from the local SPT 5.0.0 baseline `items.json`, `prices.json`, `handbook.json` and `globals.json`, then shipped as `Data\catalog.json`. The server reads only that snapshot and does not scan other mods' content. At startup each node's template ID is still checked against the live template table; if a template required by a root was removed, that whole root is skipped and counted in `skippedMissingTemplate`.
- **Live scan mode (`enable_mode_items=true`)**: at the `OnLoadOrder.TraderRegistration + 99999` (`399999`) load moment the server scans the **current** `TemplateTable`, `PresetHelper.GetDefaultPresets()` (default weapon and equipment presets) and live price tables, then builds trees with the same rules and routes live roots with the same `TraderDefinitions.Classify` rules.
- For live-scan coverage limits, interaction with other mods' load timing and the no-hot-reload behaviour, see [Compatibility → Catalogue modes and mod load timing](compatibility.md#catalogue-modes-and-mod-load-timing).

### Item trees and pricing

1. **Base entries**: both modes include only templates with `_type == "Item"` and a non-empty `_props.Prefab.path`; `_type=Node` templates, Items with an empty prefab path, and this mod's own All-Keys SICC (generated separately, outside the catalogue, routed to Rossi) are excluded. The baseline snapshot has 5797 root candidates: among 5902 Items, 105 have an empty prefab path; 158 templates are Nodes.
2. **Default presets and completion**: guns use default weapon presets with `_encyclopedia`; armour/helmets use default equipment presets with `_encyclopedia`. Everything else becomes a single-root offer; among them, armour/helmets without a default preset receive the built-in plate exposed by each slot's first `locked=true` filter (8 roots and 27 child nodes in the baseline), and ammo packs receive the first default cartridge from their first stack slot's first filter, with `StackObjectsCount` set to the full stack (229 roots and 229 child nodes in the baseline). In live mode, presets come from the live `PresetHelper` and completion from the live template slots/filters. If a default preset is malformed or references a missing template, a warning is logged and that root falls back to a single-root item (with any applicable completion). The baseline catalogue has 5797 root candidates and 8089 records.
3. **Effective base price of a node** (first usable value wins):
   - `priceOverrides[template ID]` (must be positive);
   - **baseline mode**: the node's `basePrice` in `catalog.json` (at generation time: baseline `prices.json`, then a `handbook.json` price above 0);
   - **live mode**: a positive price in the live `TemplateTable.Prices` (flea price book), then a positive price in live `TemplateTable.Handbook.Items`;
   - `fallbackPrice` (default `30000`) if none of the above exists.
4. **Root offer price** = sum of the effective base prices of **all nodes** in the tree × `priceMultiplier`, rounded to an integer rouble with `AwayFromZero`, minimum 1 rouble. No root is skipped for a missing price.
5. **Stock**: roots default to `UnlimitedCount=true` and `StackObjectsCount=9999999`. A root in `stockOverrides` gets `UnlimitedCount=false` and `StackObjectsCount=N`. Stock overrides apply to the root's template ID; stock is refreshed with SPT's trader reset according to the `UpdateTime` entry described in [Refresh timer and compatibility](compatibility.md#refresh-timer-and-compatibility).
6. **Other**: no per-player purchase limit field; currency is roubles; all four `loyaltyLevels` in each `traders\*.json` have zero requirements and every offer uses loyalty level 1, so everything is available from the start. Each trader writes its own `UpdateTime` entry (3600–3600 s by default; see [Refresh timer and compatibility](compatibility.md#refresh-timer-and-compatibility)).

> The rules above are the trader-to-player purchase price rules. Eligibility, price source and limits for player-to-trader sales are in [Buyback rules (prices and eligibility)](#buyback-rules-prices-and-eligibility) below.

With the baseline data every one of the 5797 candidates is offered: 5115 roots have prices for all nodes; the other 682 roots (680 single-root candidates plus 2 composite presets) are missing prices on 682 nodes in total and use `fallbackPrice`. So the default is **5797 item root offers + 1 All-Keys SICC = 5798 root offers**, containing **8090 item records**. To avoid the fallback on a node, supply a `priceOverrides` entry for it; the only currently unpriced child template is `67446fdd752be02c220f27b3`.

## Buyback rules (prices and eligibility)

- All four traders buy items back. Each trader's `items_buy.category` now has **43 base classes**: the previous 38 (including `CompoundItem` (`566162e44bdc2d3f298b4573`) and `Flyer` (`6759673c76e93d8eb20b2080`)) plus the 5.0.0 node types `QuestItem` (`6a96adbd3d3dd4f0d102a724`), `Notes` (`67a27459e3515dec4105927b`), `Tapes` (`6516b0f21e733a595c1016fb`), `SecretExit` (`6aa06bf4e9b836a3a30e7616`) and `DialogItem` (`684070bd2f743ae53b0b80ec`); `items_buy_prohibited` remains empty. Under the 4.1.6 client's `TraderInfo.CanBuyItem` ancestor-category rule, offline evaluation of the 5.0.0 baseline catalogue gives **5797 / 5797 catalogue root offers** (all nodes) eligible for buyback. The custom All-Keys SICC's parent chain still ends at `CompoundItem` and is sellable; the 5.0.0 client's actual buyback check has not been verified and there is no in-game verification.
- Eligibility comes from the client's `items_buy` / `items_buy_prohibited` check: the root and **all** of its children must match the categories and must not be prohibited. `sell_category` / `items_sell` are not used by this client path. `excludedTemplates` only suppresses offers; it does not block buyback of that template.
- Buyback uses the stock client formula `floor(static base price × (1 − buy_price_coef / 100))`. All four loyalty levels of all four traders have `buy_price_coef = 50`, i.e. **50% of the base price, rounded down**, paid in roubles. `priceOverrides`, `priceMultiplier` and this mod's purchase pricing rules **do not affect** sell prices.
- The static base price comes from SPT's handbook price cache (`RagfairPriceService.GetAllStaticPrices()`). A server-side Harmony postfix on `TraderController.GetItemPrices` fills, for our four traders' responses only, **missing or ≤ 0** `prices` entries of catalogue nodes and the custom SICC with `fallbackPrice` (default 30000). The postfix copies the response's price dictionary before filling it, leaves the shared cache, the handbook and other traders' responses untouched, and never reads `priceOverrides`. The baseline data has 682 catalogue nodes with a missing/zero handbook price, plus the custom SICC; with `enable_mode_items=true` the same fallback covers scanned nodes that lack a positive handbook price.
- The stock client `PriceCalculator` restrictions still apply: items below or past their durability threshold, medical/food items with insufficient resources, containers holding loose (non-slot) items, and other abnormal-state items cannot be sold. This mod does not patch that client logic and does not add abnormal-state buyback.
- Example: with the default `fallbackPrice=30000`, an ordinary catalogue node without a handbook price sells for `floor(30000 × 50%) = 15000` roubles. Items with a positive handbook price use that static handbook price, not `prices.json`, `priceOverrides` or our purchase offers. The All-Keys SICC uses `fallbackPrice → 50%` as well.

## All-Keys SICC details

- Custom template ID: `b6f0079070ece11c171acff9`. Its parent is set to the baseline node `62f109593b54472778797866` (`RandomLootContainer`), which makes the client construct it as `SingleUseContainer` and show the native "Unpack" button. It has no 5×5 grid and no "Open" option. Appearance comes from cloning the original SICC template `5d235bb686f77443f4331278`.
- The server registers the template and locale transformers at the `OnLoadOrder.TraderRegistration + 99999` (`399999`) load moment; no game data files are modified. This is after other mods' Preload/GameCallbacks registrations and still before SPT loads player saves (`SaveCallbacks`).
- A Harmony prefix intercepts `InventoryController.OpenRandomLootContainer`. Only requests whose root item is the custom SICC enter this mod's logic; all other containers are passed to SPT untouched.
- Flow: validate → `InventoryHelper.CanPlaceItemsInInventory` pre-checks stash space → `AddItemsToStash` (`FoundInRaid=false`, `UseSortingTable=false`) adds the 268 keys → confirm no warnings and that count/template sets match exactly → `RemoveItem` consumes the SICC.
- Not enough stash space: no items are added, an error is returned and the SICC is kept. On warnings or failed verification, items added in this attempt are rolled back from the profile and from the response's `NewItems`; the SICC is kept.
- On the client the Unpack action is intercepted only for the custom SICC: outside a raid a confirmation window still shows the unmigrated 4.1.6 text (241 keys, non-FiR, no de-duplication, SICC consumption and the all-or-nothing space rule; the client phase must sync it to 268 keys, including 30 keycards, pending confirmation on the three old `item_quest_key_*` keys that are now `QuestItem` descendants). Cancelling sends no request. Confirming calls the original `ItemUiContext.UnpackItem`; a server error result is shown in a second message window. The client also has a Harmony transpiler on `TradingGridView.ApplyFilter` that pins the custom SICC to the front of the final offer list when present; if the current filter result does not contain it, the order is untouched.
- The 268 keys come from the packaged `Data\sicc-keys.json` (a 5.0.0 baseline snapshot of Key-class descendants; the three old `item_quest_key_*` keys are now `QuestItem` descendants and another former Key descendant moved to `Jewelry`, so none of them is in this snapshot yet — whether to add them is pending confirmation) and do not change with the `enable_mode_items=true` live catalogue scan.
- "Non-raid only" is enforced by the client entry point; the server does not separately check raid state. Normal UI cannot trigger it in a raid. Do not send this event from a modified client while in a raid.
- Only one confirmation/request can run at a time; the gate is released on success, failure and exception.

## Configuration and pricing FAQ

- **How are unpriced items handled?** For each node the order is `priceOverrides` (must be positive) → applicable price book (the snapshot `basePrice` in baseline mode; live `Prices` → positive live `Handbook` price in live mode) → `fallbackPrice` (default 30000 roubles). No root is skipped for missing price, and there is no 0- or 1-rouble placeholder. With baseline data, 682 nodes (680 single-root candidates plus 2 composite presets) use the fallback. `priceOverrides` replaces that node's effective base price by template ID; pricing still uses `(sum of effective node base prices) × priceMultiplier`, rounded to whole roubles with a minimum of 1. Invalid overrides produce a warning per entry and are ignored. Overriding only a root template replaces only the root node's unit price in its tree.
- **Will offers appear on more than one trader?** Each catalogue root goes to exactly one trader; the custom SICC appears only on Rossi. The original SICC also goes to Rossi and follows the normal catalogue rules for `excludedTemplates` and price overrides. Each trader's `nextResupply` and SPT `UpdateTime` follow the startup `UpdateTimeDefault` (3600 s by default); see [Refresh timer and compatibility](compatibility.md#refresh-timer-and-compatibility).
- **How are flea-banned items handled?** `CanSellOnRagfair=false` is neither a filter nor a pricing rule. Such items are offered like any other item as long as they are `_type=Item` and have a non-empty prefab path, then routed by parent chain. Pricing follows the same formula; there is no flea-ban markup, discount or separate category. The four trader IDs are registered in `RagfairConfig.Traders`, so SPT treats them as flea-market sellers and generates trader flea offers from their assortments (the local SPT config has `dynamic.blacklist.traderItems=false`, so `CanSellOnRagfair` does not filter those trader offers again; this mod does not edit `ragfair.json`; see [Flea-market sellers and prerequisites](compatibility.md#flea-market-sellers-and-prerequisites)). The 158 `_type=Node` templates and 105 Item templates whose `_props.Prefab.path` is empty do not enter the catalogue, regardless of price or flea status, and overrides cannot add them back. The original SICC goes to Rossi. The All-Keys SICC is a hand-written offer outside the catalogue and flea filtering: it reuses the original appearance and is set up as a single-use container. Its base price is the original SICC's baseline `1,372,137` roubles in baseline mode; in live mode it is the original SICC's positive live price (or `fallbackPrice` if none). `priceOverrides` checks the custom ID first, then the original SICC ID, then the price is multiplied by `priceMultiplier`, rounded and clamped to at least 1 rouble. It is not filtered out by flea-ban flags and is also offered on the flea market as a trader offer under Rossi's assortment.
