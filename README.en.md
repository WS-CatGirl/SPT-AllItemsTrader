# SPT-Otherworld-Homecoming

> A dual-side SPT 4.1.6 mod. The repository has been renamed from `SPT-AllItemsTrader` to `SPT-Otherworld-Homecoming`; `main` now contains **Furina-Trader**'s four traders, the All-Keys SICC, mainline quest 01 “First Contact”, the first-unlock private message, Chen Qianyu's display-profile migration and mainline quest 02 “Trust Takes Time - 01”; these changes were merged into `main` through PR #6 on 2026-12-23T16:50:23Z (merge commit `4441d9a`). **At 21:56 on 2026-12-23, with authorization, stopped processes and a backup, the `18a5953` server Release build was installed locally (including the `bigmap` fix from `b766790`); the user then completed in-game acceptance: mainline quests 01 and 02, real Customs FiR provenance, normal and rejected handover paths, the native Chen Qianyu unlock and the flea-market lock boundary all passed, with no Skipper skips in the critical native flows.** The current new-save unlock chain reaches only Furina → Chen Qianyu; unlock quests for Rossi and Ceobo are not implemented. The installed build is still `18a5953`; the later server-string, test, documentation and `.gitignore` commits on `main` have not been rebuilt or redeployed, and there is no formal Release. See [Verification and acceptance](docs/en/verification.md).
>
> **Status note**: mainline quest 01 “First Contact” and mainline quest 02 “Trust Takes Time - 01” were merged into `main` through PR #6 on 2026-12-23T16:50:23Z (merge commit `4441d9a`) and passed the user's in-game acceptance; the acceptance build was `18a5953`, not a build of the latest commit on `main`. There is no formal Release yet, and new saves currently unlock only Furina and Chen Qianyu; later unlock quests for Rossi and Ceobo are not implemented. See “Current status (merged into `main`, not released)”, both quest specifications and [Verification and acceptance](docs/en/verification.md).
>
> **New on the evening of 2026-12-22 and verified (now included in the deployed `18a5953` build)**: after the first Reserve Glukhar kill and successful extraction unlock Furina, SPT's native NPC messaging sends one localized private reminder to come see Furina and accept “First Contact” in person. It has no attachments or rewards, does not auto-accept the quest, and is attempted only once for that first unlock. The user confirmed in game that the message appears and is not sent a second time. See [the message section of the Mainline 01 specification](docs/design/first-contact.md#35-首次解锁私信2026-12-22-确认).

[中文 README](README.md) · [GitHub repository](https://github.com/WS-CatGirl/SPT-Otherworld-Homecoming) · [MIT License](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md) · Author: WS-CatGirl (路边一只萝莉控芙芙)

> Attribution note: 白丝小猫娘 and WS-CatGirl (路边一只萝莉控芙芙) are the same author; only the display name was updated.

## Current status (merged into `main`, not released)

> **The features below are merged into `main`, but there is no formal Release and no published installable build of them.** Mainline quest 01 “First Contact”, the Furina unlock, the first-unlock private message, Chen Qianyu's display-profile migration and mainline quest 02 “Trust Takes Time - 01” were merged into `main` through PR #6 (merge commit `4441d9a`, 2026-12-23T16:50:23Z, merged by WS-CatGirl; PR #7 followed). **New saves currently support only the unlocks of Furina and Chen Qianyu, and unlock quests for Rossi and Ceobo are not implemented.** **At 21:56 on 2026-12-23, after authorization and a backup, the `18a5953` server build (the acceptance build, including the `bigmap` fix from `b766790`) was installed locally; the user then completed in-game acceptance of mainline quests 01/02, the private message, real Customs FiR provenance, normal and rejected handover paths, rewards and the native Chen Qianyu unlock without Skipper skips in critical native flows (earlier Skipper-stepped tests are auxiliary records only and are not counted as native-flow acceptance).** After `18a5953`, `main` received further server-string, test, documentation and `.gitignore` commits; those later changes have not been redeployed, and there is no record of a build of the latest `main` passing in-game acceptance. The developer has not started the game or launcher; the SPT server alone was started for read-only endpoint checks on 2026-12-22. Later, with the user's explicit authorization, the new-save profile was replaced with the test template (no old-profile backup was taken; the rollback backup covers only the install directories), and all in-game behaviour is reported by the user. The rest of the worldbuilding, other character updates and later quests are still in preparation.

- **Scope of the rename**: so far only the repository name and documentation have changed; the runtime mod name, installation directories, GUIDs, assembly names/namespaces and trader IDs still use `Furina-Trader` identifiers, so the installation paths below remain valid. The local working directory in the source example has been updated to the new repository name.
- **Worldbuilding and character replacement**: the story follows four characters who arrive in Tarkov and each seek a way home. The existing Kei record's in-game display name, description and avatar have been migrated to Chen Qianyu (陈千语): she is a warrior from Endfield who already knew Rossi and Ceobo, now runs an ammunition business here and keeps looking for a way to bring everyone home. Her trader ID (`60cbe772fe891e0c2ad159c7`), data key and file names (such as `kei`, `kei.jpg`) and configuration structure remain unchanged. The planned unlock order is Furina → Chen Qianyu → Rossi → Ceobo; whether the other three traders' names, backgrounds and avatars will change is still subject to later confirmation.
- **Quests and unlocking**: mainline quest 01, “First Contact”, implements the flow “all four traders locked in a new save → kill Glukhar on Reserve and extract successfully to unlock Furina → finish the quest for its rewards only, with no new trader unlocked”. Mainline quest 02, “Trust Takes Time - 01”, is acceptable after completing “First Contact”: it requires bringing FiR supplies out of Customs and accumulating firearm kills on Reserve, and on first completion grants the native `TraderUnlock` reward for the Chen Qianyu record (technical key `kei`). All four traders start locked in a new save. The current new-save unlock chain ends at Chen Qianyu; other mainline and personal commissions and unlock quests for Rossi and Ceobo are not implemented yet.
- **Saves and existing features**: the story and unlock feature is for new saves only; old saves are not migrated or supported (their four traders already have `Unlocked = true` and will not be locked again). Existing all-items catalogue, All-Keys SICC, buyback and flea-market behaviour remain as documented.

The rest of this README documents the currently implemented baseline; see [Verification and acceptance](docs/en/verification.md) for test records.

## The four traders

All four traders share the Furina-Trader mod name but are independent traders; every offer belongs to exactly one of them. The baseline catalogue contains **4470 root offers / 6341 item records** in total.

| Display name (same in every language) | Trader ID | Baseline offers | Root offers | Item records |
| --- | --- | --- | ---: | ---: |
| 洛茜 (Rossi) | `bae2ba4b12f0eb254c80af7e` | all 241 keys, the original SICC, the custom All-Keys SICC | 243 | 243 |
| 芙宁娜 (Furina) | `50a657066b26143f24f86f09` | firearms (Weapon descendants) and weapon attachments (WeaponMod descendants); guns use default presets | 2169 | 3215 |
| 陈千语 (Chen Qianyu) | `60cbe772fe891e0c2ad159c7` | bullet-type ammunition (Ammo descendants) and ammo boxes/packs (AmmoBox descendants) | 413 | 626 |
| 刻俄柏 (Ceobo) | `964f0c4187f5d341b97fe368` | every other available root (armour/helmets, containers, medical, food, misc, grenades, etc.) | 1645 | 2257 |
| **Total** | | | **4470** | **6341** |

- All four live in the Hideout, trade in roubles, and satisfy every requirement of all four loyalty levels from the start. All four traders start locked in a new save; Furina offers the mainline quests “First Contact” and “Trust Takes Time - 01”, and Chen Qianyu's display profile has been migrated; dialogue and voice remain unimplemented. Stock is unlimited by default. Each trader receives its own `UpdateTime` entry whose interval comes from the global `TraderConfig.UpdateTimeDefault` read at startup (benchmark 3600 s; falls back to 3600 s if missing or non-positive). All four are registered as flea-market sellers, so SPT also generates trader flea offers from their assortments. See [Refresh timer and compatibility](docs/en/compatibility.md#refresh-timer-and-compatibility) and [Flea-market sellers and prerequisites](docs/en/compatibility.md#flea-market-sellers-and-prerequisites).
- Display names are always "中文名 (English)" in game and in the docs; descriptions are Chinese for the `ch` locale and English for every other locale. Furina and Chen Qianyu now have narrative descriptions, while Rossi and Ceobo still use category-level placeholders. Chen Qianyu keeps the existing internal `TraderKind.Kei`, data key `kei` and avatar filename `kei.jpg`; only the public display profile and avatar content were migrated.
- A root is routed to one trader by walking its real template parent chain (for weapon/equipment presets, the root template's chain decides). Routing affects only which trader sells it, never prices or children.

| Order | Parent-chain rule | Trader |
| --- | --- | --- |
| 1 | custom All-Keys SICC or the original SICC `5d235bb686f77443f4331278` | Rossi |
| 2 | descends from Key `543be5e94bdc2df1348b4568` | Rossi |
| 3 | descends from Ammo `5485a8684bdc2da71d8b4567` or AmmoBox `543be5cb4bdc2deb348b4568` | Chen Qianyu |
| 4 | descends from Weapon `5422acb9af1c889c16000029` or WeaponMod `5448fe124bdc2da5018b4567` | Furina |
| 5 | any other eligible root | Ceobo |

> Baseline counts come from the local SPT 4.1.6 baseline. Live-scan counts depend on the mods and data actually loaded at startup; check the `Assort summary` line in the server log.

## All-items catalogue (bundled baseline snapshot or live startup scan)

- With the default `enable_mode_items=false` (bundled baseline snapshot), the packaged 4.1.6 `catalog.json` is used. All 4469 baseline root candidates are offered (missing prices fall back to `fallbackPrice`); with the custom All-Keys SICC there are **4470 root offers** and **6341 item records**.
- With `enable_mode_items=true` (live scan), the server rebuilds the catalogue at startup from the live template table, default weapon/equipment presets and price tables **as loaded at that moment**. Items registered by other mods before this mod's scan are therefore included. The All-Keys SICC still grants the fixed baseline set of 241 keys.
- Guns and armour/helmets use the default **complete weapon/equipment presets**, including attachments, armour plates and ammo in magazines. Every eligible template is also offered as its own root item. No filtering by `QuestItem`, `IsUnbuyable`, `IsUnsaleable`, `DiscardingBlock` or `CanSellOnRagfair=false`.
- The four trader IDs are ensured in SPT's `RagfairConfig.Traders` (existing entries keep their value and a warning is logged); SPT generates trader flea offers from them at startup and resupply. Whether those offers appear also depends on `dynamic.blacklist.traderItems` in `ragfair.json` (default `false` locally); see [Compatibility → Flea-market sellers and prerequisites](docs/en/compatibility.md#flea-market-sellers-and-prerequisites).
- Both modes exclude `_type=Node` templates, Item templates with an empty prefab path, and this mod's own All-Keys SICC (generated separately and always routed to Rossi). Full item-tree, preset completion and pricing rules are in [Configuration and pricing rules](docs/en/configuration.md#pricing-stock-and-catalogue-rules).

## The All-Keys SICC

- Sold only by Rossi. The server adds it to Rossi's offer list first; on the client a Harmony transpiler pins it to the front of `TradingGridView.ApplyFilter`'s final sorted result (only when that filtered result contains it). If it is excluded by config or has an invalid price, the following offers shift up.
- Reuses the original SICC icon, model and 2×1 size; name and description are separate localized strings. It cannot be opened as an ordinary container; it is a one-shot gift container used only through "Unpack".
- Outside a raid, the right-click menu shows "Unpack" with a second confirmation. Confirming places all **241 snapshot keys** into the stash at once — including 3 quest keys, 14 keycards and one 1×2 key (`item_key_labyrinth_torch`). All keys are **not FiR**, **not de-duplicated** and **not random**.
- The SICC is **consumed** on success. If the stash lacks space the whole action is cancelled and the SICC is kept; if a warning appears or the count/template check fails, newly added items are rolled back and the SICC is kept.
- Full template definition, load timing, unpack and rollback flow are in [Configuration and pricing rules → All-Keys SICC details](docs/en/configuration.md#all-keys-sicc-details).

## Selling items to the traders (buyback)

- All four traders buy items back. Each trader's `items_buy.category` has **38 base classes** (including `CompoundItem` and `Flyer`), covering **every node of all 4469 / 4469 catalogue root offers**; the custom All-Keys SICC is sellable too.
- Buyback uses the stock client formula `floor(static base price × (1 − buy_price_coef / 100))`; all four loyalty levels have `buy_price_coef = 50`, i.e. **50% of the base price, rounded down**, paid in roubles. `priceOverrides`, `priceMultiplier` and this mod's purchase rules **do not affect** sell prices.
- The static base price comes from SPT's handbook price cache; a server-side postfix fills missing or ≤ 0 entries of catalogue nodes and the custom SICC with `fallbackPrice` (default 30000) for our four traders' responses only, leaving the shared cache, handbook and other traders untouched. Stock client restrictions on durability, resources and abnormal-state items still apply.
- Full eligibility rules, patch details and examples are in [Configuration and pricing rules → Buyback rules (prices and eligibility)](docs/en/configuration.md#buyback-rules-prices-and-eligibility).

## Mainline quest “First Contact”

> Status: implementation and offline verification complete; included in the `18a5953` build that passed the user's in-game acceptance (deployed locally at 21:56 on 2026-12-23 with authorization). **The user's in-game acceptance passed on 2026-12-23**: all four traders start locked; the first-unlock private message appears once and is not sent again; the quest appears and can be accepted manually; the quest image and Chinese/English strings are correct; kill objectives across five maps (including Factory, Reserve and Labs) count correctly for different bosses and player Scavs and the quest completes normally; completion popup text and timing are correct; rewards are correct and unlock no other trader; negative-boundary, duplicate-reward and persistence tests pass. Critical native flows used no Skipper (earlier Skipper-stepped runs were auxiliary only and are not counted as native-flow acceptance). See [Mainline quest 01 specification](docs/design/first-contact.md) (Chinese) and [Verification and acceptance](docs/en/verification.md).

- **New-save locking and unlock boundaries**: all four traders now have `UnlockedByDefault = false`, so a new save starts with all of them locked. SPT still returns the trader base data; locked traders' quests are filtered out before `QuestHelper.GetClientQuests` returns, and Rossi and Ceobo remain locked after “First Contact” (Chen Qianyu is unlocked by quest 02's first completion). For the flea market, the server does not filter trader offers by `Unlocked`; **the user's final in-game check on a new save on 2026-12-23** reported that locked traders' offers (such as Rossi's and Ceobo's) do not appear in search results and cannot be bought, with no visible offer bypassing the lock. An earlier build's screenshot had shown offers marked “locked” as visible but not purchasable; the verified conclusion is that a locked trader cannot be bought from, not that the server filters the offers. No `config.jsonc` field is added or changed, and trader IDs and item behaviour stay the same.
- **Unlocking Furina**: when the same raid kills Glukhar on Reserve (`RezervBase`) — the victim's `Role` is `bossGluhar`, names are not used as a fallback and guards do not count — and that raid resolves as `SURVIVED`, `RUNNER` or `TRANSIT`, Furina's `TraderInfo.Unlocked` is set to `true` at the end of the native post-raid settlement and before the profile is saved. Death, MIA and `LEFT` do not count. The unlock never accepts the quest automatically and never triggers twice.
- **Objectives**: after unlocking, Furina offers the mainline quest “First Contact” (`Elimination`, any map, not auto-accepted). Once accepted it tracks kills of 10 Scavs, 10 PMCs and 1 Boss, and all three objectives must be completed. The Boss objective only recognises the 12 conventional boss roles (`bossBully`, `bossGluhar`, `bossKilla`, `bossKojaniy`, `bossSanitar`, `bossTagilla`, `bossKnight`, `bossZryachiy`, `bossBoar`, `bossBoarSniper`, `bossKolontay`, `bossPartisan`); guards, Rogues, cultists and event variants such as `bossTagillaAgro` / `bossKillaAgro` do not count. All three objectives only count kills made with an `Item` weapon that has a `WeapClass` (the local runtime template table is scanned at startup and yields 164 templates, including launcher and special-weapon classes; kills with grenades, melee, fists and other items without a `WeapClass` do not count).
- **First-clear rewards**: 150,000 roubles, 2,500 EXP, +0.02 Furina standing, AFAK ×3 and Propital ×3; there is **no `TraderUnlock` reward, and completing this quest unlocks no new trader** — Chen Qianyu, Rossi and Ceobo remain locked. Furina's unlock is still triggered by the extraction settlement and is independent of this quest's completion state. Rewards and progress all use native quest/profile structures; the mod adds no save fields of its own. AFAK and Propital do not stack, so each is granted as three separate item rewards; the native rewards row shows multiple icons of the same item.
- **Localisation and quest panel**: the quest name, description and note, the accept, started, success/complete, decline, change and fail messages, and the Level requirement and three kill objectives shown in the quest panel are written in Chinese and English (`ch` uses Chinese, all other languages use English). The quest uses the native image `/files/quest/icon/default.jpg` instead of an empty path.
- **Fail-soft convention**: both Harmony postfixes (`QuestHelper.GetClientQuests` and `LocationLifecycleService.HandlePostRaidPmc`) validate the target signature before installing. If either fails, a warning is logged and First Contact is skipped without blocking traders or offers; a quest template ID collision or an empty firearm scan also only logs a warning and skips registration.
- **Migration warning**: old saves are not migrated and compatibility is not guaranteed. In old saves all four traders' `TradersInfo.Unlocked` is already `true`, so they will not be locked again and the quest may be visible and acceptable immediately. Use a **new save** for these quests and keep a backup of your old one.

## Mainline quest “Trust Takes Time - 01”

> Status: implementation and offline verification complete; included in the `18a5953` build that passed the user's in-game acceptance (deployed locally at 21:56 on 2026-12-23 with authorization; includes the `bigmap` fix from `b766790` and later review follow-ups). **The user's in-game acceptance passed on 2026-12-23 (no Skipper skips in critical native flows)**: quest 02 appears after “First Contact” and can be accepted manually; real successful Customs extraction with FiR supplies produces a positive sidecar delta; normal handover provenance checks and insufficient-stash/ledger rejections work without consuming items; Reserve-only firearm kill counters work and the quest can be completed; first-clear rewards and the native `TraderUnlock` for Chen Qianyu are granted correctly and only once; duplicate-reward and negative-boundary tests pass. The code was merged into `main` through PR #6 (merged on 2026-12-23T16:50:23Z); acceptance was performed on the deployed `18a5953` build, not on a new build of the later commits on `main`. See [Mainline quest 02 specification](docs/design/trust-takes-time.md) (Chinese) and [Verification and acceptance](docs/en/verification.md).

- **Prerequisite and story**: the second mainline quest from Furina. The player must have completed “First Contact” (native `Quest` prerequisite with `Success`), and must accept this quest manually. Furina still wants the player to prove their sincerity, but is now willing to consider relying on them. She senses someone watching from the shadows but does not know who; the observer neither appears in this quest nor has their identity revealed.
- **Objective one — Customs supplies**: after accepting, personally find and bring out FiR (Found in Raid) **0.6L Water bottle ×3, Sugar ×3 and Condensed milk ×2** from **Customs** (SPT location ID `bigmap`). Progress carries across Customs raids, and items may be handed in in batches. Bought items, items owned before accepting, and non-FiR items do not count as qualified provenance. Provenance is counted as the net increase in FiR totals after a successful Customs raid: bringing existing FiR supplies in and failing to extract them while finding the same number of new supplies can under-count that raid, but it never over-counts. The credit is a per-template quantity ledger, not a link to specific item instances: if credited supplies are later sold, lost or consumed, the credit stays; another FiR item of the same template (even one bought on the flea market) may then satisfy a handover when the stash and remaining credit cover it. This guards the ordinary handover flow and is not anti-cheat.
- **Objective two — Reserve kills**: after accepting, use any firearm with a non-empty `WeapClass` on **Reserve (`RezervBase`) only** to accumulate **20 Scavs, 15 PMCs and 2 Glukhar kills**. Kills on other maps, with other weapon classes, or before accepting do not count. Both language versions use the English boss name `Glukhar`, matched to `bossGluhar` on Reserve.
- **First-clear rewards**: **300,000 roubles, 4,000 EXP, +0.03 Furina standing, Grizzly ×2 and eTG-change ×2**, plus the native `TraderUnlock` reward that unlocks the Chen Qianyu record on first completion (`60cbe772fe891e0c2ad159c7`, later displaying as Chen Qianyu). “First Contact” itself still has no `TraderUnlock` reward and does not unlock Chen Qianyu early.
- **Native counters and localisation**: kills use native `CounterCreator → Elimination → Kills`; every objective includes a sibling `Location=RezervBase` condition and the Scav/PMC/Glukhar filter. Quest, condition, counter and reward IDs are deterministic 24-hex strings so progress survives restarts and reloads. Quest name, description, note, prerequisite/kill/handover condition strings and native quest-panel messages are provided in Chinese and English. The quest reuses the native default image; there is no separate dialogue UI or voice. Grizzly and eTG do not stack and are each granted as two separate item rewards.
- **Provenance sidecar**: native handover does not validate FiR status or map origin by itself, so the three `HandoverItem` conditions set `OnlyFoundInRaid=true`, and a prefix guard on `QuestController.HandoverQuest` verifies templates, quantity, `SpawnedInSession` and cumulative qualified count. Counts of qualified FiR supplies are stored per profile in `user\profileData\<profileId>\furina-trader-trust-takes-time.json` relative to the server binary directory (`AppContext.BaseDirectory`, normally `SPT_Runtime`), independent of the process working directory; this is new mod-owned sidecar data separate from the player profile, not shared across saves, and it does not modify `items.json` or global config. Uninstalling the mod does not automatically delete the sidecar; see the installation/uninstallation notes below.
- **Fail-soft convention**: the visibility postfix (`QuestHelper.GetClientQuests`), handover prefix (`QuestController.HandoverQuest`) and in-raid provenance hooks (`LocationLifecycleService.HandlePostRaidPmc` prefix/postfix) each validate their target signature before installing; the raid hook also checks all eight SPT 4.1.6 parameter names so boolean arguments such as `isDead` cannot be bound in the wrong order. If any is unavailable, a warning is logged and quest 02 is skipped without blocking “First Contact”, traders, the All-Keys SICC, buyback or the flea market. Runtime exceptions only log warnings and never replace native settlement.
- **In-game verification results**: **the user passed in-game acceptance on the `18a5953` build on 2026-12-23 (15 rule tests; server Release 0 warnings / 0 errors)**: after restarting with the new DLL, manual acceptance, the default quest image and Chinese/English objective strings, Reserve kill counters, the `Glukhar` firearm filter and Scav/PMC targets, real Customs FiR provenance tracking, split handovers and rejection paths, progress after reload and once-only rewards and the native Chen Qianyu unlock all worked, including duplicate-reward, persistence and negative-boundary checks. Critical native flows used no Skipper; earlier runs that skipped steps with Skipper are not counted as native-flow acceptance. The developer has not started the game or launcher; only offline builds, read-only checks and, after the user stopped the processes, an authorized deployment were performed (server DLL deployed at 21:56 on 2026-12-23, SHA-256 `406CB8BDF5701D9B1091D72407D9034F7EAA698F3C7340D3482ADAA0BC7C3675`; client source is unchanged and the 2026-12-22 build remains installed). See [Verification and acceptance](docs/en/verification.md) for details and items not separately retested.

## Documentation

| Document | Contents |
| --- | --- |
| [Configuration and pricing rules](docs/en/configuration.md) | `config.jsonc` fields and validation, catalogue modes, item trees and pricing, stock, buyback, All-Keys SICC details, configuration/pricing FAQ |
| [Compatibility](docs/en/compatibility.md) | Mod load timing and live-scan limits, flea-market sellers and prerequisites, refresh timer and SVM/UpdateTime, Harmony patch degradation, coexistence with other mods |
| [Verification and acceptance](docs/en/verification.md) | Offline checks, automated tests, deployed build, user in-game acceptance results, evidence limits and rollback |
| [Mainline quest “First Contact” specification](docs/design/first-contact.md) | Chinese only: text, objective definitions, trigger and reward rules, implementation checklist and current status |
| [Mainline quest 02 specification](docs/design/trust-takes-time.md) | Chinese only: approved text, objectives, rewards, provenance sidecar, implementation checks and current status of “Trust Takes Time - 01” |

Chinese documentation is available under [`docs/`](docs/): [配置与商品规则](docs/configuration.md) · [兼容性](docs/compatibility.md) · [验证与验收](docs/verification.md).

## Quick start

### Requirements

- SPT 4.1.6 (EFT 0.16.9.5.40743, BepInEx 5.4.23.5)
- Server project: `net10.0` (built locally with .NET SDK 11.0.100-preview.7)
- Client project: `netstandard2.1`
- Default paths: game `E:\Escape From Takov`, server runtime `E:\Escape From Takov\SPT_Runtime`

### Installation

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
- The mod does not modify `items.json`, player profiles or global config files. The baseline traders and “First Contact” write no separate mod data; quest 02's cumulative qualified-supply counts are stored under the server binary directory (normally `SPT_Runtime`) at `user\profileData\<profileId>\furina-trader-trust-takes-time.json` (one per profile). Uninstalling the mod does not automatically delete that sidecar; you can remove it manually after taking a backup. If you edited `Data\config.jsonc`, it goes away with the mod directory.

## Building from source

Requires .NET SDK 11.0.100-preview.7 (or a compatible SDK for `net10.0` / `netstandard2.1`) and the game runtime DLLs described above. References to local DLLs use `Private=false`; game DLLs are never copied to the output directory.

```powershell
cd 'I:\Git Repository\SPT-Otherworld-Homecoming'
dotnet build .\FurinaTrader.Server.csproj -c Release
dotnet build .\FurinaTrader.Client.csproj -c Release
dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release
```

- Server default `SptDir=E:\Escape From Takov\SPT_Runtime`; client default `GameDir=E:\Escape From Takov`. Override with `-p:SptDir=...` / `-p:GameDir=...`.
- Output goes to `bin\Release\` (`AppendTargetFrameworkToOutputPath=false`): both mod DLLs, symbol files and the server `Data\` directory. `bin/` and `obj/` are git-ignored.
- Automated tests live in `tests\FurinaTrader.Tests` and cover config parsing and `enable_mode_items` binding, pricing fallback, four-trader classification, `catalog.json` topology integrity, 241-key uniqueness, SICC rollback conditions, the First Contact trigger boundaries and objective/reward rules, and the Trust Takes Time deterministic IDs, prerequisite/visibility rules, objective definitions, handover provenance validation and negative cases; see [Verification and acceptance](docs/en/verification.md) for test results and offline records.
- Regenerating the baseline data (only when local 4.1.6 `items.json`, `prices.json`, `handbook.json` and `globals.json` exist):

  ```powershell
  python .\tools\generate_catalog.py
  ```

  The script uses only the standard library and overwrites `Server\Data\catalog.json` and `Server\Data\sicc-keys.json`. Current template/trader IDs are fixed in `Shared\FurinaConstants.cs`, `Server\TraderDefinitions.cs` and `sicc-keys.json`. If a different baseline changes the 241-key count, re-evaluate the validation constants in code. The script does not generate `config.jsonc` or `traders/*.json` and does not change the live-scan logic. Run `python .\tools\check_catalog.py` afterwards for a read-only reproducibility check: it regenerates into a temporary directory and compares parsed JSON with the committed files without touching `Server\Data`.

## Special thanks

- **When developing built-in plate and ammo-pack child completion**: we referenced the `InsertLockedPlate` and `InsertAmmoPack` implementations in **[@bluehead24 (bluehead)'s AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT)**. The logic for adding the locked plate exposed by the first `locked=true` filter of a single-root armour item, and for adding an ammo pack's default cartridge stack from its first stack slot with the matching `StackObjectsCount`, was adapted and independently implemented in this repository's [generate_catalog.py](tools/generate_catalog.py) and live catalogue builder. No source code, trader/template/item IDs, data tables or avatar assets were copied. The original project is MIT licensed (Copyright (c) 2025 bluehead); the verbatim licence text is in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- **Dual-mode catalogue (baseline snapshot and live startup scan)**: the idea of generating offers from the live template table at startup was inspired by Blueheads AIOTrader. This project's baseline snapshot mode, live scan timing, price fallback and config validation are independently implemented and reuse none of its DLLs, source code or data files.
- **When developing SPT 4.1.6 custom-trader registration**: @bluehead24 (bluehead)'s AIOTrader-For-SPT was referenced for custom-trader API usage and data formats (`TradersTable`, `TraderConfig`, `ImageRouter`, `LocaleTable` transformers, `TraderBase` and offer fields). Registration, localisation and offer generation in this project are independently implemented and do not depend on its DLLs or installation directory.
- **Flea-market seller registration (added this round)**: we referenced the approach in **[@bluehead24 (bluehead)'s AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT)** where `AddCustomTraderHelper.RegisterCustomTrader` adds a custom trader ID to `RagfairConfig.Traders` so SPT's original flea market generates offers for it. This project implements it independently in `Server\TraderRegistrar.cs` without copying its source code or assets.
- **When building the native quest template and localisation for "First Contact"**: we referenced **[@LycorisOni's Lotus4.0](https://github.com/LycorisOni/Lotus4.0)** (author: LunnayalunaLotus). We studied the `CounterCreator` → `Elimination` → `Kills` condition and weapon-filter shape and the `AvailableForStart` / `AvailableForFinish` condition buckets in its `db/CustomQuests/6747208ef022cbbfc65c41bf/Quests/Lotus_quests.json`, as well as the `items` / `upd.StackObjectsCount` structure of item rewards and the `{questId} name` / `{questId} description` locale-key convention in `Locales/en.json`. `Lotus.cs` and `TraderHelper.cs` were read only as an API comparison for custom traders. The quest template, conditions, rewards, unlock handling and text in this project are independently implemented in `Server/FirstContactService.cs` and `Server/FirstContactTexts.cs`; it does not depend on Lotus4.0, an older SPT version or WTT-CommonLib at runtime, and we copied none of its source code, data tables, quest text or images. The original project is MIT licensed (Copyright (c) 2026 LycorisOni); see [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) for the verbatim licence text.
- **Test-only quest-skip helper**: during in-game development testing we used **[SPT-Skipper](https://github.com/acidphantasm/SPT-Skipper)**, originally by **Terkoiz** and maintained by **acidphantasm**, to skip quest steps and move test scenarios forward. It was used only as a testing aid; this project's implementation was not based on its code, and it is not a runtime dependency or redistributed here. Testing records still distinguish stepped-through checks from native-flow verification. The original project is licensed under the NCSA Open Source License (Copyright (c) 2024 Terkoiz); see [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) for the verbatim licence text.

### Other references

- **The SPT team and Escape from Tarkov / Battlestate Games**: the local SPT 4.1.6 runtime DLLs (`SPTarkov.Server.Core.dll`, `Assembly-CSharp.dll`, etc.) and baseline database were used to verify 4.1.6 APIs. No game/SPT DLLs or raw data files are bundled or redistributed. Thanks to the SPT community.
- **Read-only decompilation of the local SPT 4.1.6 DLLs**: used to check the actual signatures and behaviour of `CustomItemService`, `InventoryHelper`, `InventoryController.OpenRandomLootContainer`, and the client's `SingleUseContainer` / `BaseItemContextInteractions` / `ItemUiContext` / `TradingGridView` / `ItemSorter`; only for interface verification.

## License

[MIT License](LICENSE) © 2026 WS-CatGirl (路边一只萝莉控芙芙)
