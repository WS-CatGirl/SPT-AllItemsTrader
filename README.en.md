# Furina-Trader

> A dual-side SPT 4.1.6 mod: a trader that sells every usable item in Tarkov, plus an "All-Keys SICC" that releases all 241 keys at once.

[中文 README](README.md) · [MIT License](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md) · Author: 白丝小猫娘

## Features

- **Custom trader "Furina"**
  - Lives in the Hideout, trades in roubles, and is fully unlocked from the start. No quests, dialogue or voice content.
  - Unlimited stock by default and the default SPT trader resupply cadence (3600 s). Not listed on the flea market.
  - Avatar and texts are bilingual: Chinese for the `ch` game locale, English for every other locale.
- **All-items catalogue (generated from the local 4.1.6 baseline data)**
  - **4114 root offers** by default: 4113 baseline items + 1 custom All-Keys SICC, made of **5980 item records**.
  - Guns and armour/helmets use the default **complete weapon/equipment presets**, including attachments, armour plates and ammo in magazines. Outside those presets, 7 armour roots also receive 20 locked built-in plates and 213 ammo packs receive a full default ammo stack. Every eligible template is also offered as its own root item.
  - No filtering by `QuestItem`, `IsUnbuyable`, `IsUnsaleable`, `DiscardingBlock` or `CanSellOnRagfair=false`.
  - Items added at runtime by content mods are not included; only the baseline `catalog.json` shipped with the mod is used.
- **All-Keys SICC**
  - **First offer in the trader's list** (first item record). If it is excluded or its price is invalid, the following offers shift up in order.
  - Reuses the original SICC icon, model and 2×1 size; name and description are separate localized strings.
  - It cannot be opened as an ordinary container. It is a one-shot gift container used only through "Unpack".
  - Outside a raid, the right-click menu shows "Unpack". A second confirmation describes what will happen; confirming places all **241 baseline keys** into the stash at once — including 3 quest keys, 14 keycards and one 1×2 key (`item_key_labyrinth_torch`).
  - All 241 keys are **not FiR**, **not de-duplicated** (keys you already own are granted again) and **not random**.
  - The SICC is **consumed** on success. If the stash lacks space the whole action is cancelled and the SICC is kept. If a warning appears or the count/template check fails, newly added items are rolled back and the SICC is kept.

> Counts above are for the local SPT 4.1.6 baseline. After a game/data update they may change; check the `Assort summary` line in the server log.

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
      ├─ avatar.jpg
      ├─ catalog.json
      ├─ config.json
      ├─ sicc-keys.json
      └─ trader.json
   ```

2. **Client**: copy `bin\Release\FurinaTrader.Client.dll` into `E:\Escape From Takov\BepInEx\plugins\Furina-Trader\`.
3. Keep `enabled` as `true` in `Data\config.json` before starting the game. The server reads config only at startup; restart the server after editing it.
4. This mod neither depends on nor modifies `BlueheadsAIOTrader`. If you are migrating from the old all-items trader, handle that directory yourself as planned. Running both side by side has not been specifically tested; duplicate offers are expected if you do.

**Do not** copy any game DLL into the mod directory, and do not commit `.env`, `bin/` or `obj/`.

### Uninstallation

- Delete `SPT_Runtime\user\mods\Furina-Trader\` and `BepInEx\plugins\Furina-Trader\`.
- The mod does not modify `items.json`, player profiles or global config files, and writes no persistent data. If you edited `Data\config.json`, it goes away with the mod directory.

## Configuration

File: `SPT_Runtime\user\mods\Furina-Trader\Data\config.json`. Keep your edits when reinstalling/rebuilding.

```json
{
  "enabled": true,
  "priceMultiplier": 1.0,
  "priceOverrides": {},
  "stockOverrides": {},
  "excludedTemplates": []
}
```

| Field | Meaning |
| --- | --- |
| `enabled` | Master switch. When `false` the mod does not load: no trader, no SICC template. |
| `priceMultiplier` | Positive multiplier applied to each root offer's base total (default `1.0`). |
| `priceOverrides` | `template ID -> base price`. Replaces that template's unit price in every item tree before summing and applying the multiplier. Must be positive. |
| `stockOverrides` | `template ID -> positive integer`. Overrides that root item's finite stock; absent means unlimited. |
| `excludedTemplates` | Root items **not to list**. Does not prevent that template from appearing as a child of another offer. |

- Validation is strict: an invalid multiplier, unknown template ID, non-positive price or non-positive-integer stock produces a warning and is ignored. A missing/unparsable config or `enabled=false` prevents the trader from being registered.
- For the All-Keys SICC, `priceOverrides` / `stockOverrides` look up the custom template ID `b6f0079070ece11c171acff9` first, then fall back to the original SICC ID `5d235bb686f77443f4331278`. To exclude the All-Keys SICC you must use its custom template ID; the original SICC is controlled separately by the original template ID.
- Remove an override and restart the server to restore its default.

## Pricing, stock and catalogue rules

1. **Base catalogue**: generated from the local SPT 4.1.6 baseline `items.json`. It contains templates with `_type == "Item"` and a non-empty `_props.Prefab.path` (4469). Excluded: 120 `_type=Node` templates and 84 Item templates with an empty prefab path.
2. **Default presets and completion**: guns use the default weapon presets with `_encyclopedia` in `globals.json → ItemPresets`; armour/helmets use the default equipment presets with `_encyclopedia`. Everything else becomes a single-root offer; among those, armour/helmets without a default preset receive the built-in plates exposed by each slot's first `locked=true` filter (7 roots, 20 child nodes), and ammo packs receive the first full stack allowed by their first stack slot (213 roots, 213 child nodes). There are 4469 root candidates, of which 4113 can be fully priced by default.
3. **Unit base price for a template** (first available wins): `priceOverrides[template ID]` → baseline `prices.json` → `handbook.json` price if greater than 0.
4. **Root offer price** = sum of base prices of **all nodes** in the tree × `priceMultiplier`, rounded to an integer rouble with `AwayFromZero`, minimum 1 rouble. If any node has no price, the root is skipped until `priceOverrides` supplies one.
5. **Stock**: roots default to `UnlimitedCount=true` and `StackObjectsCount=9999999`. A root in `stockOverrides` gets `UnlimitedCount=false` and `StackObjectsCount=N`. Stock overrides apply to the root's template ID; stock is refreshed with SPT's trader reset every 3600 s (the default configured refresh interval).
6. **Other**: no per-player purchase limit field; currency is roubles; all four `loyaltyLevels` have zero requirements and every offer uses loyalty level 1, so everything is available from the start.

With default data, 354 root candidates have no complete price and 2 composite presets lack 5 child-template prices, leaving **4113 item root offers**. Add template overrides for the missing nodes and those listings appear automatically.

## All-Keys SICC details

- Custom template ID: `b6f0079070ece11c171acff9`. Its parent is set to the baseline node `62f109593b54472778797866` (`RandomLootContainer`), which makes the client construct it as `SingleUseContainer` and show the native "Unpack" button. It has no 5×5 grid and no "Open" option. Appearance comes from cloning the original SICC template `5d235bb686f77443f4331278`.
- The server registers the template and locale transformers during `OnLoadOrder.Preload`; no game data files are modified.
- A Harmony prefix intercepts `InventoryController.OpenRandomLootContainer`. Only requests whose root item is the custom SICC enter this mod's logic; all other containers are passed to SPT untouched.
- Flow: validate → `InventoryHelper.CanPlaceItemsInInventory` pre-checks stash space → `AddItemsToStash` (`FoundInRaid=false`, `UseSortingTable=false`) adds the 241 keys → confirm no warnings and that count/template sets match exactly → `RemoveItem` consumes the SICC.
- Not enough stash space: no items are added, an error is returned and the SICC is kept. On warnings or failed verification, items added in this attempt are rolled back from the profile and from the response's `NewItems`; the SICC is kept.
- On the client the Unpack action is intercepted only for the custom SICC: outside a raid a confirmation window explains the 241 keys, non-FiR, no de-duplication, SICC consumption and the all-or-nothing space rule. Cancelling sends no request. Confirming calls the original `ItemUiContext.UnpackItem`; a server error result is shown in a second message window.
- "Non-raid only" is enforced by the client entry point; the server does not separately check raid state. Normal UI cannot trigger it in a raid. Do not send this event from a modified client while in a raid.
- Only one confirmation/request can run at a time; the gate is released on success, failure and exception.

## Edge cases and FAQ

- **Are items added by other mods included?** No. The catalogue is generated at development time from the local 4.1.6 baseline data and shipped with the mod; the server only reads the bundled `Data\catalog.json`. It does not scan, merge or auto-detect items, presets or offers registered at runtime by content mods (WTT etc.). If another mod changes baseline template prices, presets or properties at runtime, the generated trees and price snapshot are not rebuilt. At startup each node's template ID is checked for existence in the live template table: if the template still exists the bundled tree and prices are used; if a template required by a root has been removed, that whole root is skipped and counted in `skippedMissingTemplate`. A `priceOverrides` entry for another mod's template can pass syntax validation but cannot create an offer; overrides only replace the base price of templates already present in `catalog.json`. Unknown IDs that are not in the live template table are ignored with a warning. `stockOverrides` and `excludedTemplates` likewise never create offers for templates outside the catalogue.
- **How are unpriced items skipped, and is there a fallback?** There is no fallback. Each node takes its base price from `priceOverrides` (must be positive) → `prices.json` → a `handbook.json` price greater than 0, in that order. If none is available (or the handbook price is 0), the node is unpriced. If any node is unpriced, the whole root is not offered; there is no 1-rouble or 0-rouble placeholder. By default 354 single-root candidates are unpriced, and 2 default presets are skipped because 5 child templates are unpriced. `priceOverrides` replaces base prices by template ID at startup: add a price for an unpriced single-root template, or for a composite preset add prices for every unpriced child template (overriding only the root is not enough). The five currently unpriced child templates are `67446fdd752be02c220f27b3`, `68c2d8a05a62f5af2d095fe7`, `68c2de2248616dad9e081d00`, `68c2e040f5b74996770e140c` and `68c2e074f9ad4682dd0d5c1d`. No regeneration is needed; edit the config and restart the server. Pricing remains `(sum of all node base prices, including overrides) × priceMultiplier`, rounded to whole roubles with a minimum of 1. Skipped unpriced roots are only counted in `skippedNoPrice` on the `[Furina-Trader] Assort summary` log line, not logged item by item; invalid overrides produce one warning per entry and are ignored.
- **How are flea-banned items handled?** `CanSellOnRagfair=false` is neither a filter nor a pricing rule. Such items are offered like any other item as long as they are `_type=Item`, have a non-empty prefab path and a fully priced tree. Pricing follows the same formula (`priceOverrides` → baseline `prices.json` → a handbook price above 0, then the multiplier); there is no flea-ban markup, discount or separate category. The trader itself is not listed on the flea market. The 120 `_type=Node` templates and 84 Item templates whose `_props.Prefab.path` is empty are excluded when the catalogue is generated, regardless of price or flea status, and overrides cannot add them back. The original SICC remains available as a normal baseline item. The All-Keys SICC is a hand-written offer outside the catalogue and flea filtering: it reuses the original appearance and is set up as a single-use container. Its base price is the original SICC's baseline `1,759,720` roubles (`priceOverrides` checks the custom ID first, then the original SICC ID), then it is multiplied by `priceMultiplier`, rounded and clamped to at least 1 rouble. It is always the first offer; it is neither filtered out by flea-ban flags nor listed as an item on the flea market.

## Building from source

Requires .NET SDK 11.0.100-preview.7 (or a compatible SDK for `net10.0` / `netstandard2.1`) and the game runtime DLLs described above. References to local DLLs use `Private=false`; game DLLs are never copied to the output directory.

```powershell
cd 'I:\Git Repository\SPT-AllItemsTrader'
dotnet build .\FurinaTrader.Server.csproj -c Release
dotnet build .\FurinaTrader.Client.csproj -c Release
```

- Server default `SptDir=E:\Escape From Takov\SPT_Runtime`; client default `GameDir=E:\Escape From Takov`. Override with `-p:SptDir=...` / `-p:GameDir=...`.
- Output goes to `bin\Release\` (`AppendTargetFrameworkToOutputPath=false`): both mod DLLs, symbol files and the server `Data\` directory. `bin/` and `obj/` are git-ignored.
- Regenerating the baseline data (only when local 4.1.6 `items.json`, `prices.json`, `handbook.json` and `globals.json` exist):

  ```powershell
  python .\tools\generate_catalog.py
  ```

  The script uses only the standard library and overwrites `Server\Data\catalog.json` and `Server\Data\sicc-keys.json`. The current template/trader IDs are fixed in `Shared\FurinaConstants.cs` and `sicc-keys.json`. If a different baseline changes the 241-key count, re-evaluate the validation constants in code.

## Verified vs. not verified

### Offline checks performed

- `dotnet build .\FurinaTrader.Server.csproj -c Release`: succeeded with 0 warnings, 0 errors; `FurinaTrader.Server.dll` ≈ 43.5 KiB.
- `dotnet build .\FurinaTrader.Client.csproj -c Release`: succeeded with 0 warnings, 0 errors; `FurinaTrader.Client.dll` ≈ 14 KiB.
- A Python check compared `Server\Data\catalog.json` against the local 4.1.6 `items.json`, `prices.json` and `handbook.json`:
  - the 4469 root candidates exactly match items whose `_type=Item` and prefab path is non-empty;
  - every node template exists, parent indices are topologically ordered, and every node's `basePrice` follows the fallback rules;
  - 4113 fully priced roots contain 5979 item records; all 4469 roots contain 6340 records; 354 unpriced roots and 5 unpriced children;
  - all 233 nodes added for the 7 armour roots (20 locked plates) and 213 ammo packs (213 cartridges) have a baseline price, with correct parent indices and slots;
  - 241 keys are unique and equal the Key-class descendant set; custom SICC/trader IDs do not collide with baseline data;
  - `trader.json` has 4 loyalty levels, the expected resupply value and avatar path.
- No game DLL is copied; default `bin\Release\` contains only self-built artifacts and `Data\`.

### Not yet verified (you must confirm in game)

- The mod author did not start the game, launcher or SPT server for runtime testing, and has not performed an in-game purchase, unpack or stash check.
- User-side run record (local time, 2026-12-19): after fixing the casing of the `QuestAssort` keys, the server started successfully; the log shows the client requesting Furina's avatar `/files/trader/avatar/furina_trader.jpg` and the offer list `getTraderAssort/50a657066b26143f24f86f09`. Purchase, unpack and stash checks are still unverified.
- The client Harmony patch has not been tried in 4.1.6 in practice (confirmation UI, cancel, error/rollback messages, UI refresh after the SICC is consumed).
- Full runtime coexistence with the server/client and `BlueheadsAIOTrader` is unverified; user-side logs show both loading in the same startup, but interactions such as buying and unpacking have not been specifically tested.
- Items added by content mods (WTT etc.) are not in the baseline catalogue by design.
- Loading/scrolling performance of 4114 root offers in the trader UI under load was not measured.

## In-game acceptance checklist (for you to run)

1. Before launching, confirm backups and install paths. After launch search the server log for `[Furina-Trader]`: expect `Registered trader 50a657066b26143f24f86f09` and root-offer stats, with no `Fatal error`. The BepInEx log should show the plugin loading.
2. The trader list should show "Furina" (Chinese UI: "芙宁娜") with the custom avatar and description; opening it should load the offers (around 4114 roots by default, unless you changed config).
3. Spot-check: a gun with attachments and ammo in its magazine, armour/helmet with plates (in particular one of the 7 fixed ones such as `item_equipment_helmet_6b47covered_winter`), an ammo pack (e.g. `ammo_box_556x45_xx_m193ball`, which should contain its full ammo stack), the original SICC, the custom All-Keys SICC and a quest key (e.g. `Quest Drugs Key`).
4. Buy the All-Keys SICC with enough roubles (1,759,720 roubles at the default multiplier 1.0). In the stash its right-click menu should offer "Unpack" and no "Open"; it should not offer Unpack in a raid.
5. Click Unpack: a confirmation dialog should appear. Cancel and verify the SICC is still there with no new keys.
6. Confirm with enough free stash space: you should receive 241 keys (including 3 quest keys, 14 keycards and the 1×2 `item_key_labyrinth_torch`), all non-FiR, duplicates of keys you already own included, and the SICC is gone.
7. Fill the stash, buy another SICC and try to unpack: expect a not-enough-space message, no new keys and the SICC kept. Free space and retry successfully.
8. Change `Data\config.json` to test `priceOverrides` (for example, give a price to an item skipped for missing price), `stockOverrides` and `excludedTemplates`; restart and confirm they take effect with matching log stats. Set `enabled` to `false` and confirm the trader and SICC disappear. Restore defaults at the end.
9. Uninstall test: remove both installed directories and restart; the temporary template and trader should be gone (profiles and baseline data are untouched).

## Special thanks

- **When developing built-in plate and ammo-pack child completion**: we referenced the `InsertLockedPlate` and `InsertAmmoPack` implementations in **[@bluehead24 (bluehead)'s AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT)**. The logic for adding the locked plate exposed by the first `locked=true` filter of a single-root armour item, and for adding an ammo pack's default cartridge stack from its first stack slot with the matching `StackObjectsCount`, was adapted and independently implemented in this repository's [generate_catalog.py](tools/generate_catalog.py). No source code, trader/template/item IDs, data tables or avatar assets were copied. The original project is MIT licensed (Copyright (c) 2025 bluehead); the verbatim licence text is in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- **When developing SPT 4.1.6 custom-trader registration**: @bluehead24 (bluehead)'s AIOTrader-For-SPT was referenced for custom-trader API usage and data formats (`TradersTable`, `TraderConfig`, `ImageRouter`, `LocaleTable` transformers, `TraderBase` and offer fields). Registration, localisation and offer generation in this project are independently implemented and do not depend on its DLLs or installation directory.

### Other references

- **The SPT team and Escape from Tarkov / Battlestate Games**: the local SPT 4.1.6 runtime DLLs (`SPTarkov.Server.Core.dll`, `Assembly-CSharp.dll`, etc.) and baseline database were used to verify 4.1.6 APIs. No game/SPT DLLs or raw data files are bundled or redistributed. Thanks to the SPT community.
- **Read-only decompilation of the local SPT 4.1.6 DLLs**: used to check the actual signatures and behaviour of `CustomItemService`, `InventoryHelper`, `InventoryController.OpenRandomLootContainer`, and the client's `SingleUseContainer` / `BaseItemContextInteractions` / `ItemUiContext`; only for interface verification.

## License

[MIT License](LICENSE) © 2026 白丝小猫娘
