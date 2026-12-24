# Verification and acceptance

> This document distinguishes **offline verification**, the **deployed build**, and **in-game acceptance by the user**. Offline builds and automated rule tests can be repeated by the developer; in-game results come from the user's actual feedback on the `18a5953` build. The developer did not start the game, the launcher, or SPT-start-check, and did not perform in-game acceptance on the user's behalf.
>
> 中文: [docs/verification.md](../verification.md)

## 1. Current status

- Acceptance target: **`18a5953059ce66dced8de4d04206215f235e8cbb`** (a commit on `feat/first-contact`). It includes the `feat/trust-takes-time` work merged through PR #5 (the `bigmap` fix in `b766790`, mainline quest 02, the private message, and earlier review follow-ups). PR #6 was merged into `main` on 2026-12-23T16:50:23Z (merge commit `4441d9adae1f9c2ed1db4a8967b5419a83d6d12e`, merged by WS-CatGirl; PR #7 followed). After `18a5953`, `main` received further server-string, test and documentation review follow-ups that have not been redeployed, and there is no record of their new build passing in-game acceptance; the in-game results in section 3 still refer to `18a5953`. **The current `feat/trust-takes-time-02` branch (not merged, not deployed, not accepted in game) adds mainline quest 03 “Trust Takes Time - 02” and removes quest 02's Chen Qianyu `TraderUnlock`. Only the offline results in section 2 belong to this branch; the historical `18a5953` acceptance below is unchanged.**
- At 21:56 on 2026-12-23 (UTC+8), with the user's authorization, after stopped processes and a backup, the `18a5953` server Release build was deployed locally: server DLL 154,624 bytes, SHA-256 `406CB8BDF5701D9B1091D72407D9034F7EAA698F3C7340D3482ADAA0BC7C3675`. Client source has not changed since the 2026-12-22 build; the installed client DLL remains in use (SHA-256 `79740AF03984E81E423417C58170DAAD630597C0A28F8FB0F2ECB76316043943`). Runtime `Data/config.jsonc` remains `B069310ABC501FFFB5AFD1FCC297D6E631CDF18436E562659891607BBBF9DF53` and was not overwritten with the repository default.
- Deployment backup: `E:\Escape From Takov\work\backup\trust-takes-time-bigmap-18a5953-20261223-215642`.
- **User in-game acceptance: passed.** On 2026-12-23 the user confirmed on a new save that mainline quests 01 and 02, the native Chen Qianyu unlock, and the flea-market lock boundary passed. **No step of the critical native flows was skipped with Skipper.** Earlier runs that used Skipper to advance testing are auxiliary records only, not native-flow acceptance.
- In the installed `18a5953` build, the new-save unlock chain is **Furina → Chen Qianyu** (the historical acceptance target). On the current `feat/trust-takes-time-02` branch, 《初次联系》 unlocks only Furina; completing quests 02 or 03 unlocks no trader, and unlock quests for Chen Qianyu, Rossi and Ceobo are not implemented yet.

## 2. Offline verification (current `feat/trust-takes-time-02` branch, 2026-12-24)

- `dotnet build .\FurinaTrader.Server.csproj -c Release`: passed, 0 warnings / 0 errors.
- `dotnet build .\FurinaTrader.Client.csproj -c Release`: passed, 0 warnings / 0 errors.
- `dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release`: **18 passed / 0 failed**. Covers quest templates, the empty-condition-bucket regression, reward and unlock boundaries, boss/firearm matching, `bigmap`/casing/Reserve isolation, handover provenance checks, the sidecar default root, plus quest 03 kill counts, `Weapon` semantics, exact boss-role matching, reward list, Chinese/English texts and the removal of quest 02's `TraderUnlock`.
- `python .\tools\check_catalog.py`: passed.
- `git diff --check`: passed (LF/CRLF notices only; no whitespace errors).
- Earlier read-only inspection of SPT metadata confirmed that the 4th parameter (index 3) of `HandlePostRaidPmc` is named `isDead`, followed by `isSurvived` and `isTransfer`; the provenance hooks validate all eight parameter names before installation and skip only quest 02 on failure without blocking other features.

## 3. User in-game acceptance (2026-12-23, `18a5953` build)

### 3.1 Mainline quest 01, “First Contact”

- A new save starts with all four traders locked; old saves are not relocked or migrated.
- Killing the regular Glukhar on Reserve (the user reported the actual target as `bossGluhar`) and extracting successfully unlocks Furina for the first time; the first-unlock NPC message appears normally and **is not sent a second time**. Earlier negative-boundary tests (death, MIA, LEFT not qualifying, and so on) passed.
- After unlocking, the quest appears and is **accepted manually**; it is not auto-accepted and does not incorrectly show “in progress” before acceptance. The default quest-panel image and the Simplified Chinese/English objective strings are correct.
- Firearm kill counters for different bosses, Scavs, and player Scavs were verified across five maps including Factory, Reserve, and Labs; the quest can be completed, and the completion popup content and timing are correct.
- First-clear rewards are correct: 150,000 roubles, 2,500 EXP, +0.02 Furina standing, AFAK ×3, and Propital ×3. Completing “First Contact” unlocks no new trader.
- Negative-boundary tests, duplicate-reward protection, and persistence after relogging all passed.

### 3.2 Mainline quest 02, “Trust Takes Time - 01”

- The quest appears after completing “First Contact” and can be accepted manually.
- **Real Customs FiR provenance**: after the user extracted successfully from a real Customs raid with the required FiR supplies, `QualifiedCounts` in the provenance sidecar `SPT_Runtime\user\profileData\<profileId>\furina-trader-trust-takes-time.json` showed a positive delta. A read-only check of the test save's sidecar early on 2026-12-24 showed `Version = 1` and `QualifiedCounts["5448fee04bdc2dbc018b4567"] = 3` (0.6L water bottle ×3).
- A normal manual `HandoverQuest` passes the provenance guard; insufficient stash or qualified-count requests are rejected without consuming items.
- Reserve-only firearm kills (non-empty `WeapClass`) for Scavs, PMCs, and Glukhar count correctly, and the quest can be completed.
- First-clear rewards are correct: 300,000 roubles, 4,000 EXP, +0.03 Furina standing, Grizzly ×2, and eTG-change ×2. The native **`TraderUnlock`** for Chen Qianyu fires on first completion and only once (historical `18a5953` build result). Duplicate-reward and negative-boundary tests passed; progress survives relogging. **The current branch removes that `TraderUnlock`; first completion no longer unlocks Chen Qianyu, and this change has not been deployed or accepted in game.**

### 3.3 Flea-market lock boundary

- **Final re-test (new save, `18a5953` build)**: locked traders' offers do not appear in flea-market search results and cannot be purchased; no visible offer bypassing the lock was found.
- Evidence boundary: the server does not filter `RagfairConfig.Traders` offers by `Trader.Unlocked`; what was verified is that a locked trader cannot be bought from through the flea market. **An earlier old-build screenshot showed offers marked “locked” as visible but not purchasable**; that historical record is kept separate from the final “not shown” result. The exact search keywords, per-item target traders, and raw screenshots were not included with the final test summary and are not invented here.

## 4. Not separately retested / evidence limits

- The final acceptance result is based on the user's own reports (in conversation and the PR summary). The developer did not operate the game or read complete game logs line by line; only the results explicitly reported by the user are recorded above.
- Skipper was used only in early development testing to skip steps and is not evidence of native-flow acceptance. “Native flow passed” is limited to the critical paths of the final acceptance not using Skipper.
- Provenance is a per-template cumulative **FiR net-increase ledger**, not item-instance tracking or anti-cheat. Bringing in old FiR supplies without bringing them back can under-count but never over-count; the credit is not bound to a specific item instance. Known boundaries remain in [Mainline quest 02 specification](../design/trust-takes-time.md).
- Old saves, languages other than `ch`/English, other map/weapon combinations, and extreme concurrent/IO failure cases were not separately retested this round; the code keeps fail-soft and warning-only paths.
- Automated tests verify rule and template invariants and cannot replace a real game client; passing section 2 means offline checks only.

## 5. Historical fixes

- Empty `Started` / `Success` condition buckets made the client show an unaccepted quest as “in progress”; the empty buckets were removed and a regression test was added.
- An old build wrongly unlocked Chen Qianyu on completion of quest 01; quest 01 has no `TraderUnlock`. In the historical `18a5953` build, quest 02's first completion unlocked Chen Qianyu through the native `TraderUnlock`; the current `feat/trust-takes-time-02` branch removes that reward, so completing quest 02 or the new quest 03 unlocks no trader (Chen Qianyu's unlock quest is not implemented yet).
- The default quest image and Chinese/English objective texts were added. AFAK, Propital, Grizzly, and eTG-change do not stack, so each appears as separate reward entries; this is not duplicate granting.
- The provenance sidecar's default root is `AppContext.BaseDirectory\user\profileData`, relative to the server binaries rather than the process CWD; the provenance patch validates all eight `HandlePostRaidPmc` parameter names before installation.
- The Customs location condition uses SPT's real location ID `bigmap` (display name `Customs`), with casing and `RezervBase` isolation regressions.

## 6. Rollback

This deployment replaced only the server mod DLL. To roll back, stop the process and copy the backed-up old server `FurinaTrader.Server.dll` from `E:\Escape From Takov\work\backup\trust-takes-time-bigmap-18a5953-20261223-215642` back to `E:\Escape From Takov\SPT_Runtime\user\mods\Furina-Trader\`. The test profile was replaced with the template after the user's authorization; the old profile was not separately backed up, and the install-directory backup does not contain the player profile.
