# SPT-Otherworld-Homecoming

> A dual-side SPT 4.1.6 mod. The repository has been renamed from `SPT-AllItemsTrader` to `SPT-Otherworld-Homecoming`; the runnable baseline on `main` is still **Furina-Trader**, with four traders and the All-Keys SICC. `feat/first-contact` has committed and pushed the first mainline quest “First Contact”, the Furina unlock, and the migration of the existing Kei record's in-game display profile to Chen Qianyu (陈千语); its latest revision removed the completion unlock from “First Contact” so that finishing it unlocks no new trader. The new `feat/trust-takes-time` branch adds the first version of mainline quest 02, “Trust Takes Time - 01”. **At 14:30 on 2026-12-22, after taking a backup, the server Release build fixing the quest templates' empty condition buckets was deployed to the local game directory: “First Contact” no longer enters “in progress” locally without being accepted. Both server and client Release builds completed with 0 warnings / 0 errors, rule tests reported 13 passed / 0 failed, and a read-only endpoint check confirmed that the quest template response no longer contains empty Started/Success buckets. The client source and installed client were not changed. This fix is committed and pushed on `feat/trust-takes-time`; nothing has been merged into `main`, and that deployed 14:30 build has not yet been verified in game; later branch commits have not been deployed.** Earlier first-contact builds were run in game by the user; their blank quest image, raw objective IDs and old unlock reward were addressed in an earlier server build, as recorded in [Verification and acceptance](docs/en/verification.md).
>
> **Development notice**: `feat/first-contact` has committed and pushed the first mainline quest, the Furina unlock flow, and Chen Qianyu's in-game display name, description and avatar migration; its latest revision removed the completion unlock reward from “First Contact”. `feat/trust-takes-time` adds the first version of mainline quest 02, “Trust Takes Time - 01”, on top; it has passed offline verification and has been committed and pushed to that branch. The server Release build deployed on 2026-12-22 at 14:30 — containing both quests, the completion-unlock removal, the display fixes and the manual-acceptance fix — was backed up and deployed to the local game directory with the user's authorization; it is not merged into `main` and that deployed build has not yet been verified in game. Later branch commits are not deployed. See “Development status (work in progress)”, “Mainline quest ‘First Contact’” and “Mainline quest ‘Trust Takes Time - 01’” below.
>
> **New on the evening of 2026-12-22 (committed and pushed, not deployed)**: as confirmed by the user, after the first Reserve Glukhar kill and successful extraction unlocks Furina, SPT's native NPC messaging sends a localized private reminder to come see Furina and accept “First Contact” in person. It has no attachments or rewards, does not auto-accept the quest, and is attempted only once for that first unlock. A 14th rule test was added (14 passed / 0 failed) and the Server Release build passed again; client source is unchanged. The review follow-ups add one regression test (15 passed / 0 failed), keep the Server Release build at 0 warnings / 0 errors, fix the English README links and deployment-status wording, clarify the quantity-ledger boundary, anchor the sidecar beside the server binaries and validate the raid hook's parameter names fail-soft. **These message and review changes are committed and pushed on `feat/trust-takes-time`, but not deployed or verified in game; the installed game directory still has the 2026-12-22 14:30 build.** See [Verification and acceptance](docs/en/verification.md) and [the message section of the Mainline 01 specification](docs/design/first-contact.md#35-第一次解锁私信2026-12-22-确认).

[中文 README](README.md) · [GitHub repository](https://github.com/WS-CatGirl/SPT-Otherworld-Homecoming) · [MIT License](LICENSE) · [Third-party notices](THIRD_PARTY_NOTICES.md) · Author: WS-CatGirl (路边一只萝莉控芙芙)

> Attribution note: 白丝小猫娘 and WS-CatGirl (路边一只萝莉控芙芙) are the same author; only the display name was updated.

## Development status (work in progress)

> **The new direction described below is not on `main` yet, and no released build ships it.** `feat/first-contact` has committed and pushed the first version of “First Contact”, the Furina unlock, and the migration of the existing Kei record's display profile to Chen Qianyu; its latest revision removed the completion unlock reward, so finishing “First Contact” no longer unlocks any new trader. `feat/trust-takes-time` adds the first version of mainline quest 02, “Trust Takes Time - 01”, and has committed and pushed it: offline builds and rule tests pass. **On 2026-12-22 at 14:30, the server Release build fixing the templates' empty condition buckets (so the quest cannot enter the local “in progress” state without being accepted) was backed up and deployed. Both server and client Release builds have 0 warnings / 0 errors, rule tests report 13 passed / 0 failed, and a read-only HTTP response check confirmed the template no longer contains empty Started/Success buckets; this fix is committed and pushed on `feat/trust-takes-time`, is not merged into `main`, and that deployed build has not yet been verified in game; later branch commits are not deployed.** Earlier first-contact builds were tested in game by the user and exposed the blank quest image, raw condition IDs and stale unlock reward. The developer has not started the game or launcher; on 2026-12-22 only the SPT server was started for read-only endpoint verification, with no save changes. The rest of the worldbuilding, other character updates and later quests are still in preparation; this section and the next one describe the branches' current state, not functionality delivered on `main`.

- **Scope of the rename**: so far only the repository name and documentation have changed; the runtime mod name, installation directories, GUIDs, assembly names/namespaces and trader IDs still use `Furina-Trader` identifiers, so the installation paths below remain valid. The local working directory in the source example has been updated to the new repository name.
- **Worldbuilding and character replacement**: the story follows four characters who arrive in Tarkov and each seek a way home. The existing Kei record's in-game display name, description and avatar have been migrated to Chen Qianyu (陈千语): she is a warrior from Endfield who already knew Rossi and Ceobo, now runs an ammunition business here and keeps looking for a way to bring everyone home. Her trader ID (`60cbe772fe891e0c2ad159c7`), data key and file names (such as `kei`, `kei.jpg`) and configuration structure remain unchanged. The planned unlock order is Furina → Chen Qianyu → Rossi → Ceobo; whether the other three traders' names, backgrounds and avatars will change is still subject to later confirmation.
- **Quests and unlocking**: `feat/first-contact` implements Chinese and English text for “First Contact” and the flow “all four traders locked in a new save → kill Glukhar on Reserve and extract successfully to unlock Furina → finish the quest for its rewards only, with no new trader unlocked”. `feat/trust-takes-time` adds “Trust Takes Time - 01”: it is acceptable after completing “First Contact”, requires bringing FiR supplies out of Customs and accumulating firearm kills on Reserve, and on first completion grants the native `TraderUnlock` reward for the Chen Qianyu record (technical key `kei`). Other mainline and personal commissions and later unlock paths for Rossi and Ceobo are not implemented yet. The `main` baseline still starts with all four traders unlocked and no quests.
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

- All four live in the Hideout, trade in roubles, and satisfy every requirement of all four loyalty levels from the start. The `main` baseline has no quests, dialogue or voice content. `feat/first-contact` adds “First Contact” for Furina and migrates Chen Qianyu's display profile, and `feat/trust-takes-time` adds “Trust Takes Time - 01”; dialogue and voice remain unimplemented. Stock is unlimited by default. Each trader receives its own `UpdateTime` entry whose interval comes from the global `TraderConfig.UpdateTimeDefault` read at startup (benchmark 3600 s; falls back to 3600 s if missing or non-positive). All four are registered as flea-market sellers, so SPT also generates trader flea offers from their assortments. See [Refresh timer and compatibility](docs/en/compatibility.md#refresh-timer-and-compatibility) and [Flea-market sellers and prerequisites](docs/en/compatibility.md#flea-market-sellers-and-prerequisites).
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

## Mainline quest “First Contact” (`feat/first-contact` branch)

> Status: first implementation and offline verification complete. An earlier build was tested locally by the user; their quest-panel screenshot showed Furina unlocked and “First Contact” in progress, and exposed an image still loading, raw condition IDs as objectives, and the old Chen Qianyu unlock reward. The 2026-12-21 23:15 build removed the completion unlock and fixed the image and condition strings. At 14:30 on 2026-12-22 another build was backed up and deployed to fix the empty `Started`/`Success` condition buckets that the client treated as already satisfied, causing the quest to show “in progress” locally without being accepted. Rule tests report 13 passed / 0 failed, and a read-only HTTP check confirmed the native condition-bucket structure is restored. It is **not merged into `main`, and no in-game results for this deployed build have been reported yet**. The specification is in [Mainline quest 01 specification](docs/design/first-contact.md) (Chinese), and the unverified items and acceptance steps are in [Verification and acceptance](docs/en/verification.md).

- **New-save locking**: all four traders now have `UnlockedByDefault = false`, so a new save starts with all of them locked. SPT still returns the trader base data; locked traders' quests are filtered out before `QuestHelper.GetClientQuests` returns, and the flea market does not show offers of locked traders. No `config.jsonc` field is added or changed, and trader IDs and item behaviour stay the same.
- **Unlocking Furina**: when the same raid kills Glukhar on Reserve (`RezervBase`) — the victim's `Role` is `bossGluhar`, names are not used as a fallback and guards do not count — and that raid resolves as `SURVIVED`, `RUNNER` or `TRANSIT`, Furina's `TraderInfo.Unlocked` is set to `true` at the end of the native post-raid settlement and before the profile is saved. Death, MIA and `LEFT` do not count. The unlock never accepts the quest automatically and never triggers twice.
- **Objectives**: after unlocking, Furina offers the mainline quest “First Contact” (`Elimination`, any map, not auto-accepted). Once accepted it tracks kills of 10 Scavs, 10 PMCs and 1 Boss, and all three objectives must be completed. The Boss objective only recognises the 12 conventional boss roles (`bossBully`, `bossGluhar`, `bossKilla`, `bossKojaniy`, `bossSanitar`, `bossTagilla`, `bossKnight`, `bossZryachiy`, `bossBoar`, `bossBoarSniper`, `bossKolontay`, `bossPartisan`); guards, Rogues, cultists and event variants such as `bossTagillaAgro` / `bossKillaAgro` do not count. All three objectives only count kills made with an `Item` weapon that has a `WeapClass` (the local runtime template table is scanned at startup and yields 164 templates, including launcher and special-weapon classes; kills with grenades, melee, fists and other items without a `WeapClass` do not count).
- **First-clear rewards**: 150,000 roubles, 2,500 EXP, +0.02 Furina standing, AFAK ×3 and Propital ×3; there is **no `TraderUnlock` reward, and completing this quest unlocks no new trader** — Chen Qianyu, Rossi and Ceobo remain locked. Furina's unlock is still triggered by the extraction settlement and is independent of this quest's completion state. Rewards and progress all use native quest/profile structures; the mod adds no save fields of its own. AFAK and Propital do not stack, so each is granted as three separate item rewards; the native rewards row shows multiple icons of the same item.
- **Localisation and quest panel**: the quest name, description and note, the accept, started, success/complete, decline, change and fail messages, and the Level requirement and three kill objectives shown in the quest panel are written in Chinese and English (`ch` uses Chinese, all other languages use English). The quest uses the native image `/files/quest/icon/default.jpg` instead of an empty path.
- **Fail-soft convention**: both Harmony postfixes (`QuestHelper.GetClientQuests` and `LocationLifecycleService.HandlePostRaidPmc`) validate the target signature before installing. If either fails, a warning is logged and First Contact is skipped without blocking traders or offers; a quest template ID collision or an empty firearm scan also only logs a warning and skips registration.
- **Migration warning**: old saves are not migrated and compatibility is not guaranteed. In old saves all four traders' `TradersInfo.Unlocked` is already `true`, so they will not be locked again and the quest may be visible and acceptable immediately. Use a **new save** for this branch and keep a backup of your old one.

## Mainline quest “Trust Takes Time - 01” (`feat/trust-takes-time` branch)

> Status: first implementation and offline verification complete; committed and pushed to `feat/trust-takes-time`. **On 2026-12-22 at 14:30, a server Release build including the empty condition-bucket fix was backed up and deployed (rule tests at that time: 13 passed / 0 failed; that build does not include later branch commits). It is not merged into `main`, the deployed build has not been verified in game, and later branch commits (including the private message and review follow-ups) are not deployed.** The confirmed specification is in [Mainline quest 02 specification](docs/design/trust-takes-time.md) (Chinese), and the in-game acceptance steps are in [Verification and acceptance](docs/en/verification.md).

- **Prerequisite and story**: the second mainline quest from Furina. The player must have completed “First Contact” (native `Quest` prerequisite with `Success`), and must accept this quest manually. Furina still wants the player to prove their sincerity, but is now willing to consider relying on them. She senses someone watching from the shadows but does not know who; the observer neither appears in this quest nor has their identity revealed.
- **Objective one — Customs supplies**: after accepting, personally find and bring out FiR (Found in Raid) **0.6L Water bottle ×3, Sugar ×3 and Condensed milk ×2** from **Customs**. Progress carries across Customs raids, and items may be handed in in batches. Bought items, items owned before accepting, and non-FiR items do not count as qualified provenance. Provenance is counted as the net increase in FiR totals after a successful Customs raid: bringing existing FiR supplies in and failing to extract them while finding the same number of new supplies can under-count that raid, but it never over-counts. The credit is a per-template quantity ledger, not a link to specific item instances: if credited supplies are later sold, lost or consumed, the credit stays; another FiR item of the same template (even one bought on the flea market) may then satisfy a handover when the stash and remaining credit cover it. This guards the ordinary handover flow and is not anti-cheat.
- **Objective two — Reserve kills**: after accepting, use any firearm with a non-empty `WeapClass` on **Reserve (`RezervBase`) only** to accumulate **20 Scavs, 15 PMCs and 2 Glukhar kills**. Kills on other maps, with other weapon classes, or before accepting do not count. Both language versions use the English boss name `Glukhar`, matched to `bossGluhar` on Reserve.
- **First-clear rewards**: **300,000 roubles, 4,000 EXP, +0.03 Furina standing, Grizzly ×2 and eTG-change ×2**, plus the native `TraderUnlock` reward that unlocks the Chen Qianyu record on first completion (`60cbe772fe891e0c2ad159c7`, later displaying as Chen Qianyu). “First Contact” itself still has no `TraderUnlock` reward and does not unlock Chen Qianyu early.
- **Native counters and localisation**: kills use native `CounterCreator → Elimination → Kills`; every objective includes a sibling `Location=RezervBase` condition and the Scav/PMC/Glukhar filter. Quest, condition, counter and reward IDs are deterministic 24-hex strings so progress survives restarts and reloads. Quest name, description, note, prerequisite/kill/handover condition strings and native quest-panel messages are provided in Chinese and English. The quest reuses the native default image; there is no separate dialogue UI or voice. Grizzly and eTG do not stack and are each granted as two separate item rewards.
- **Provenance sidecar**: native handover does not validate FiR status or map origin by itself, so the three `HandoverItem` conditions set `OnlyFoundInRaid=true`, and a prefix guard on `QuestController.HandoverQuest` verifies templates, quantity, `SpawnedInSession` and cumulative qualified count. Counts of qualified FiR supplies are stored per profile in `user\profileData\<profileId>\furina-trader-trust-takes-time.json` relative to the server binary directory (`AppContext.BaseDirectory`, normally `SPT_Runtime`), independent of the process working directory; this is new mod-owned sidecar data separate from the player profile, not shared across saves, and it does not modify `items.json` or global config. Uninstalling the mod does not automatically delete the sidecar; see the installation/uninstallation notes below.
- **Fail-soft convention**: the visibility postfix (`QuestHelper.GetClientQuests`), handover prefix (`QuestController.HandoverQuest`) and in-raid provenance hooks (`LocationLifecycleService.HandlePostRaidPmc` prefix/postfix) each validate their target signature before installing; the raid hook also checks all eight SPT 4.1.6 parameter names so boolean arguments such as `isDead` cannot be bound in the wrong order. If any is unavailable, a warning is logged and quest 02 is skipped without blocking “First Contact”, traders, the All-Keys SICC, buyback or the flea market. Runtime exceptions only log warnings and never replace native settlement.
- **In-game verification scope**: the developer has not started the game or launcher; on 2026-12-22 only the SPT server was started for read-only HTTP endpoint checks, with no save changes and no in-game testing. All runtime behaviour of the deployed 14:30 build and the later undeployed branch changes needs your own in-game confirmation, especially manual acceptance after restarting to load the new DLL, the default quest image and Chinese/English objective strings, Reserve kill counters, the `Glukhar` firearm filter and Scav/PMC targets, FiR provenance tracking, split handovers, persistence across reloads and the one-time reward grant.

## Documentation

| Document | Contents |
| --- | --- |
| [Configuration and pricing rules](docs/en/configuration.md) | `config.jsonc` fields and validation, catalogue modes, item trees and pricing, stock, buyback, All-Keys SICC details, configuration/pricing FAQ |
| [Compatibility](docs/en/compatibility.md) | Mod load timing and live-scan limits, flea-market sellers and prerequisites, refresh timer and SVM/UpdateTime, Harmony patch degradation, coexistence with other mods |
| [Verification and acceptance](docs/en/verification.md) | Offline checks performed, automated tests, not-yet-verified items, in-game acceptance checklist |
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

### Other references

- **The SPT team and Escape from Tarkov / Battlestate Games**: the local SPT 4.1.6 runtime DLLs (`SPTarkov.Server.Core.dll`, `Assembly-CSharp.dll`, etc.) and baseline database were used to verify 4.1.6 APIs. No game/SPT DLLs or raw data files are bundled or redistributed. Thanks to the SPT community.
- **Read-only decompilation of the local SPT 4.1.6 DLLs**: used to check the actual signatures and behaviour of `CustomItemService`, `InventoryHelper`, `InventoryController.OpenRandomLootContainer`, and the client's `SingleUseContainer` / `BaseItemContextInteractions` / `ItemUiContext` / `TradingGridView` / `ItemSorter`; only for interface verification.

## License

[MIT License](LICENSE) © 2026 WS-CatGirl (路边一只萝莉控芙芙)
