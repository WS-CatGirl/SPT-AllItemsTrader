# Verification and acceptance

> This document distinguishes **offline verification**, the **deployed build**, and **in-game acceptance by the user**. Offline builds and automated rule tests can be repeated by the developer; in-game results come from the user's own feedback. The developer did not start the game, the launcher, or SPT-start-check, and did not perform in-game acceptance on the user's behalf.
>
> 中文: [docs/verification.md](../verification.md)

## 1. Current status

### 1.1 Current test-environment build and acceptance target (`e017e8b`)

- Current functional commit: **`e017e8bc9f295d6bd5e6c7f7325a69df5dd8b862`** (PR #9's functional commit on branch `feat/trust-takes-time-02`, based on `main` at `ab7d79f`). It adds mainline quest 03 “Trust Takes Time - 02” and adjusts mainline quest 02: the first-clear Chen Qianyu `TraderUnlock` is removed, and the success text previews mainline quest 03. Merge status is shown on the GitHub PR #9 page; later docs-sync commits that only change Markdown do not alter the functional build under test.
- On 2026-12-24, with the user's authorization, after the game/server processes were confirmed stopped and a backup was taken, the Release build of `e017e8b` was deployed to the local test environment. **Only the server and client mod DLLs were replaced**:
  - server DLL: 178,688 bytes, SHA-256 `06A4BEC2E9368026C3748214078F0510765F688C33CF85DF48B519132F76D20A`;
  - client DLL: 18,944 bytes, SHA-256 `8828BF592B74CAD0D8AD788318861D5E6D9FCBE1E42DCD15C339FAC15E66CF2D`.
- Deployment backup: `E:\Escape From Takov\work\backup\trust-takes-time-02-e017e8b-20261224-215132` (contains only old install-directory files and a manifest, not the player profile or template). Runtime `Data/config.jsonc` remains `B069310ABC501FFFB5AFD1FCC297D6E631CDF18436E562659891607BBBF9DF53` and was not overwritten with the repository default. The player profile, test template and other mods' files were not modified. No formal Release was created for this deployment.
- **User in-game acceptance: passed.** On 2026-12-24, after in-game testing on the new build, the user explicitly reported: “本次测试新的提交已全部验证，无需修改，全部通过” (“all changes in this round have been verified in game; no modifications are needed; everything passed”). The developer did not perform any in-game operation; per-item screenshots and logs were not separately supplied with that summary. See section 3.
- Current new-save unlock boundary: **only Furina is unlocked, by mainline quest 01 “First Contact”.** Completing quest 02 or quest 03 unlocks no trader; Chen Qianyu's unlock path is not implemented/adjusted, and unlock quests for Rossi and Ceobo are not implemented; a Chen Qianyu already unlocked in an old save is not relocked. Feature development on SPT 4.1.x ends here; work moves to SPT 5.0.0 (server-side stage 1 complete; client not migrated yet; see README).

### 1.2 Historical build and acceptance target (`18a5953`)

- Historical acceptance target: **`18a5953059ce66dced8de4d04206215f235e8cbb`** (a commit on `feat/first-contact`). PR #6 was merged into `main` on 2026-12-23T16:50:23Z (merge commit `4441d9adae1f9c2ed1db4a8967b5419a83d6d12e`, merged by WS-CatGirl; PR #7 followed). It includes the `feat/trust-takes-time` work merged through PR #5 (the `bigmap` fix in `b766790`, mainline quest 02, the private message, and earlier review follow-ups).
- At 21:56 on 2026-12-23 (UTC+8), with the user's authorization, after stopped processes and a backup, the `18a5953` server Release build was deployed locally: server DLL 154,624 bytes, SHA-256 `406CB8BDF5701D9B1091D72407D9034F7EAA698F3C7340D3482ADAA0BC7C3675`. Client source had not changed since the 2026-12-22 build; the client DLL installed at that time remained in use (SHA-256 `79740AF03984E81E423417C58170DAAD630597C0A28F8FB0F2ECB76316043943`).
- Historical deployment backup: `E:\Escape From Takov\work\backup\trust-takes-time-bigmap-18a5953-20261223-215642`.
- **Historical user in-game acceptance: passed.** On 2026-12-23 the user confirmed on a new save that mainline quests 01 and 02, the native Chen Qianyu unlock, and the flea-market lock boundary passed. **No step of the critical native flows was skipped with Skipper.** Earlier runs that used Skipper to advance testing are auxiliary records only, not native-flow acceptance.
- In the historical `18a5953` build, the new-save unlock chain is **Furina → Chen Qianyu**; quest 02's first completion unlocked Chen Qianyu through the native `TraderUnlock`. That historical behaviour applies only to the older build, not to the current test environment.

## 2. Offline verification (current target `e017e8b`, 2026-12-24)

- `dotnet build .\FurinaTrader.Server.csproj -c Release`: passed, 0 warnings / 0 errors.
- `dotnet build .\FurinaTrader.Client.csproj -c Release`: passed, 0 warnings / 0 errors.
- `dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release`: **18 passed / 0 failed**. Covers quest templates, the empty-condition-bucket regression, reward and unlock boundaries, boss/firearm matching, `bigmap`/casing/Reserve isolation, handover provenance checks, the sidecar default root, plus quest 03 kill counts, `Weapon` semantics, exact boss-role matching, the reward list, Chinese/English texts and the removal of quest 02's `TraderUnlock`.
- `python .\tools\check_catalog.py`: passed.
- `git diff --check`: passed (LF/CRLF notices only; no whitespace errors).
- Earlier read-only inspection of SPT metadata confirmed that the 4th parameter (index 3) of `HandlePostRaidPmc` is named `isDead`, followed by `isSurvived` and `isTransfer`; the provenance hooks validate all eight parameter names before installation and skip only quest 02 on failure without blocking other features.
- The offline verification above was performed on the functional code of `e017e8b`; a later docs-sync commit that only changes Markdown does not change the functional offline result.

## 3. User in-game acceptance (2026-12-24, `e017e8b` build)

- After completing in-game testing on the new build, the user reported that **“本次测试新的提交已全部验证，无需修改，全部通过”** (“all changes in this round have been verified in game; no modifications are needed; everything passed”). No failing item or required fix was reported.
- Functional scope covered by this round of acceptance:
  - Mainline quest 03 “Trust Takes Time - 02” is implemented and included: it becomes available after completing mainline quest 02; kills on any map count (no map lock); objectives are 40 Scavs, 30 PMCs (firearms with `WeapClass` only), and Killa ×3 and Tagilla ×3 (any weapon or kill method); first-clear rewards are 900,000 roubles, 12,000 EXP, +0.09 Furina standing, B&T poster ×1, Killa plushie ×1, Tagilla plushie ×1, Grizzly ×3 and eTG-change ×3; there is no `TraderUnlock`.
  - Mainline quest 02's reward and success-text adjustments are included: the first-clear reward no longer includes Chen Qianyu's `TraderUnlock` (it still grants 300,000 roubles, 4,000 EXP, +0.03 Furina standing, Grizzly ×2 and eTG-change ×2), and its success text previews mainline quest 03; completing quest 02 or 03 unlocks no trader.
  - On a new save, only Furina is unlocked by “First Contact”; Chen Qianyu's, Rossi's and Ceobo's unlock paths are not implemented/adjusted; a Chen Qianyu already unlocked in an old save is not relocked.
- Evidence boundary: the above comes from the user's own summary report; the developer did not start the game or read full game logs, and the user did not separately provide per-item screenshots/logs. This section therefore does not present the functional scope as separately re-tested per-item records.

## 4. Historical in-game acceptance (2026-12-23, `18a5953` build)

### 4.1 Mainline quest 01, “First Contact”

- A new save starts with all four traders locked; old saves are not relocked or migrated.
- Killing the regular Glukhar on Reserve (the user reported the actual target as `bossGluhar`) and extracting successfully unlocks Furina for the first time; the first-unlock NPC message appears normally and **is not sent a second time**. Earlier negative-boundary tests (death, MIA, LEFT not qualifying, and so on) passed.
- After unlocking, the quest appears and is **accepted manually**; it is not auto-accepted and does not incorrectly show “in progress” before acceptance. The default quest-panel image and the Simplified Chinese/English objective strings are correct.
- Firearm kill counters for different bosses, Scavs, and player Scavs were verified across five maps including Factory, Reserve, and Labs; the quest can be completed, and the completion popup content and timing are correct.
- First-clear rewards are correct: 150,000 roubles, 2,500 EXP, +0.02 Furina standing, AFAK ×3, and Propital ×3. Completing “First Contact” unlocks no new trader.
- Negative-boundary tests, duplicate-reward protection, and persistence after relogging all passed.

### 4.2 Mainline quest 02, “Trust Takes Time - 01”

- The quest appears after completing “First Contact” and can be accepted manually.
- **Real Customs FiR provenance**: after the user extracted successfully from a real Customs raid with the required FiR supplies, `QualifiedCounts` in the provenance sidecar `SPT_Runtime\user\profileData\<profileId>\furina-trader-trust-takes-time.json` showed a positive delta. A read-only check of the test save's sidecar early on 2026-12-24 showed `Version = 1` and `QualifiedCounts["5448fee04bdc2dbc018b4567"] = 3` (0.6L water bottle ×3).
- A normal manual `HandoverQuest` passes the provenance guard; insufficient stash or qualified-count requests are rejected without consuming items.
- Reserve-only firearm kills (non-empty `WeapClass`) for Scavs, PMCs, and Glukhar count correctly, and the quest can be completed.
- First-clear rewards are correct: 300,000 roubles, 4,000 EXP, +0.03 Furina standing, Grizzly ×2, and eTG-change ×2. The native **`TraderUnlock`** for Chen Qianyu fired on first completion and only once (historical `18a5953` build result). Duplicate-reward and negative-boundary tests passed; progress survives relogging. **PR #9's functional commit `e017e8b` removes that `TraderUnlock` and adjusts the success text; that change has been deployed to the current test environment and passed user in-game acceptance (see section 3).**

### 4.3 Flea-market lock boundary

- **Final re-test (new save, `18a5953` build)**: locked traders' offers do not appear in flea-market search results and cannot be purchased; no visible offer bypassing the lock was found.
- Evidence boundary: the server does not filter `RagfairConfig.Traders` offers by `Trader.Unlocked`; what was verified is that a locked trader cannot be bought from through the flea market. **An earlier old-build screenshot showed offers marked “locked” as visible but not purchasable**; that historical record is kept separate from the final “not shown” result. The exact search keywords, per-item target traders, and raw screenshots were not included with the final test summary and are not invented here.

## 5. Not separately retested / evidence limits

- The historical `18a5953` acceptance is based on the user's own summaries in conversation/PR comments; the current `e017e8b` acceptance is based on the user's overall report that everything was verified in game and passed without modification. The developer did not operate the game or read complete game logs line by line.
- Skipper was used only in early development testing to skip steps and is not evidence of native-flow acceptance. “Native flow passed” is limited to the critical paths of the final acceptance not using Skipper.
- Provenance is a per-template cumulative **FiR net-increase ledger**, not item-instance tracking or anti-cheat. Bringing in old FiR supplies without bringing them back can under-count but never over-count; the credit is not bound to a specific item instance. Known boundaries remain in [Mainline quest 02 specification](../design/trust-takes-time.md).
- Old saves, languages other than `ch`/English, other map/weapon combinations, and extreme concurrent/IO failure cases were not separately retested item by item this round; the code keeps fail-soft and warning-only paths. Not relocking Chen Qianyu in old saves and not unlocking Chen Qianyu in new saves are confirmed boundaries covered by code regressions.
- Automated tests verify rule and template invariants and cannot replace a real game client; passing section 2 means offline checks only.

## 6. Historical fixes

- Empty `Started` / `Success` condition buckets made the client show an unaccepted quest as “in progress”; the empty buckets were removed and a regression test was added.
- An old build wrongly unlocked Chen Qianyu on completion of quest 01; quest 01 has no `TraderUnlock`. In the historical `18a5953` build, quest 02's first completion unlocked Chen Qianyu through the native `TraderUnlock`; **PR #9's functional commit `e017e8b` removes that reward**, so completing quest 02 or quest 03 unlocks no trader (Chen Qianyu's unlock path is not implemented/adjusted).
- The default quest image and Chinese/English objective texts were added. AFAK, Propital, Grizzly, and eTG-change do not stack, so each appears as separate reward entries; this is not duplicate granting.
- The provenance sidecar's default root is `AppContext.BaseDirectory\user\profileData`, relative to the server binaries rather than the process CWD; the provenance patch validates all eight `HandlePostRaidPmc` parameter names before installation.
- The Customs location condition uses SPT's real location ID `bigmap` (display name `Customs`), with casing and `RezervBase` isolation regressions.

## 7. Rollback

- **Current `e017e8b` build**: stop the game/server processes, then copy the backed-up server `FurinaTrader.Server.dll` and client `FurinaTrader.Client.dll` from `E:\Escape From Takov\work\backup\trust-takes-time-02-e017e8b-20261224-215132` back to `E:\Escape From Takov\SPT_Runtime\user\mods\Furina-Trader\` and `E:\Escape From Takov\BepInEx\plugins\Furina-Trader\` respectively. The install-directory backup does not contain the player profile or template; runtime config, player profile and save sidecars were not part of this deployment.
- **Historical `18a5953` build**: stop the processes and copy the backed-up old server `FurinaTrader.Server.dll` from `E:\Escape From Takov\work\backup\trust-takes-time-bigmap-18a5953-20261223-215642` back to `E:\Escape From Takov\SPT_Runtime\user\mods\Furina-Trader\`. The test profile was replaced with the template after the user's authorization; the old profile was not separately backed up, and the install-directory backup does not contain the player profile.
