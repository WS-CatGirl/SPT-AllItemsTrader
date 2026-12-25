# 主线任务 03 规格：《信任是需要时间的-02》 / Trust Takes Time - 02

> **状态：实现、离线验证与用户实机验收完成（PR #9 的功能提交 `e017e8b`，2026-12-24；已部署到当前 SPT 4.1.6 测试环境，仅替换服务端与客户端两个 DLL，保留 SHA-256 记录，未创建正式 Release；用户实机验收反馈全部验证通过、无需修改）。** 本规格记录 2026-12-24 用户确认的方向、数值与文案。当前实现口径：完成本任务以及主线 02 均不解锁任何商人；新档只由《初次联系》解锁芙宁娜，陈千语解锁路径尚未实现/已调整，旧档已解锁陈千语不回锁；SPT 4.1.x 停止继续开发，后续转向 SPT 5.0.0（服务端阶段 1 已完成，客户端尚未迁移，详见 README）。历史 `18a5953` 验收记录与当前 `e017e8b` 验收见 [验证与验收](../verification.md)。任务、条件、计数器与奖励 ID 固定为确定性 24 位十六进制；中英文文案见 `Server/TrustTakesTime02Texts.cs`。

## 1. 定位与前置

- 定位：芙宁娜发布的第三段主线，承接《信任是需要时间的-01》。主题是**信任进阶**：她开始愿意把后背交给玩家，但仍保留嘴硬与不安；任务从搜集与耐心检验转为更高强度的纯战斗考验。
- 发布商人：芙宁娜（Furina，`50a657066b26143f24f86f09`）。
- 前置：已完成主线 02《信任是需要时间的-01》（`f1c057a1c7e14b679a0b0002`，原生 `Success` 状态）。要求主动接取，不自动接取；不设时限与失败条件。
- 本章不设物资目标，也没有观察者剧情；她只是想确认玩家能否替她解决两个连她都嫌麻烦的对手。
- **解锁边界**：完成本任务不解锁陈千语、洛茜或刻俄柏，也不新增任何 `TraderUnlock`。PR #9 的功能提交 `e017e8b` 同时移除了主线 02 首次奖励中的陈千语 `TraderUnlock` 并调整其成功文案；当前新档只由《初次联系》解锁芙宁娜，完成主线 02、03 均不解锁任何商人；陈千语、洛茜、刻俄柏的解锁路径尚未实现/已调整；旧档已解锁陈千语不回锁。

## 2. 已确认的任务内容

| 项目 | 内容 |
| --- | --- |
| 任务 ID | `f1c057a1c7e14b679a0b0003` |
| 中文名 | 信任是需要时间的-02 |
| 英文名 | Trust Takes Time - 02 |
| 类型 | `Elimination` 纯战斗；无物资与手交目标 |
| 地图 | **不限制地图**，不添加 `Location` 条件；任意地点、任意来源的合规击杀均计入 |
| 接取后统计 | 接取前、未接取时的击杀不计；可跨战局累计 |
| Boss 口径 | 只认 `bossKilla`、`bossTagilla`；不含 `bossKillaAgro`、`bossTagillaAgro` 等活动变体 |

### 2.1 击杀目标

接取任务后累计完成：

| 目标 | 数量 | 原生条件口径 |
| --- | ---: | --- |
| Scav | 40 | `Kills`：`Target=Savage`；`Weapon` 为启动时扫描得到的任意带 `WeapClass` 的枪械模板集合 |
| PMC | 30 | `Kills`：`Target=AnyPmc`；`Weapon` 同上，仅任意枪械 |
| Killa | 3 | `Kills`：`Target=Savage`，`SavageRole=[bossKilla]`；`Weapon` 为 `null`（不限武器与方式） |
| Tagilla | 3 | `Kills`：`Target=Savage`，`SavageRole=[bossTagilla]`；`Weapon` 为 `null`（不限武器与方式） |

- 每个击杀目标是一个 `CounterCreator`（`Type=Elimination`），`OneSessionOnly=false`、`ResetOnSessionEnd=false`，可跨局累计。**不添加 `Location` 条件**：设计上不依赖原版刷新点，允许其它模组调整 Boss 刷新位置，也允许玩家在任意地图用任意方式击杀 Killa / Tagilla。
- Scav 与 PMC 只统计任意带 `WeapClass` 的 `Item` 枪械击杀（与《初次联系》《信任是需要时间的-01》共用启动时扫描的 164 个模板）；手雷、近战、拳头等不计。Killa / Tagilla 则不限武器与击杀方式（`Weapon=null` 时 SPT 原生 `EliminationQuestGenerator` 不添加武器过滤；已反编译核对）。
- 以 Scav 身份进入战局的击杀、随从与其他角色不计入 Boss；Scav / PMC 与 Killa、Tagilla 在 SPT 原生目标分类下可能重叠（例如 `Target=Savage` 覆盖 SavageRole），重叠时按原生计数规则处理，不额外去重。该边界未单独逐项复测/报告；用户 2026-12-24 在 `e017e8b` 构建上的实机验收整体通过。
- 不使用自建击杀扫描，信任正常客户端提交的原生计数进度，与 SPT 原生任务路径一致。
- 角色识别只按 `Role`，不按显示名称做兜底；Boss 名称在中英文文本中均直接写作 `Killa`、`Tagilla`。

## 3. 奖励

首次完成时通过原生任务奖励发放一次：

- 卢布 **900,000**（`5449016a4bdc2d6f028b456f`）；
- 经验值 **12,000 EXP**；
- 芙宁娜声望 **+0.09**；
- **海报 ×1**（`675a04fdb8913ff13e0496bb`）；
- **Killa 玩偶 ×1**（`66572c82ad599021091c6118`）；
- **Tagilla 玩偶 ×1**（`66572cbdad599021091c611a`）；
- **Grizzly 急救包 ×3**（`590c657e86f77412b013051d`）；
- **eTG-change 再生兴奋剂注射器 ×3**（`5c0e534186f7747fa1419867`）。

奖励口径与用户确认稿一致：固定奖励按前一章的三倍放大（900,000 卢布、12,000 EXP、+0.09 声望）；物品组合采用用户选定的 **B 方案**（两件 Boss 主题玩偶 + 海报，外加 Grizzly ×3、eTG-change ×3）。海报与两件玩偶各发放 1 件；Grizzly 与 eTG-change 不可堆叠，按约定数量各拆为 3 条独立物品奖励；各模板 ID 已与运行时目录核对。**不含 `TraderUnlock`，首次完成只发奖一次，不解锁任何商人；奖励不影响前置任务和现有库存。**

## 4. 已确认文案（摘要）

完整中英文文案在 `Server/TrustTakesTime02Texts.cs`，包括任务名、描述、备注、接取/开始/成功/完成/拒绝/变更/失败提示与 5 条条件文本。

- 备注：`任意地图：用枪械击杀 Scav ×40、PMC ×30。击败 Killa ×3、Tagilla ×3；不限地图、武器与方式。接取后开始统计，可多局累计。`
- 目标文本：`使用任意枪械击杀 40 名 Scav（不限地图）`、`使用任意枪械击杀 30 名 PMC（不限地图）`、`击杀 Killa ×3（不限地图、武器与方式）`、`击杀 Tagilla ×3（不限地图、武器与方式）`，以及前置 `完成《信任是需要时间的-01》`。
- 叙事口径：玩家上章带回来的水、糖、炼乳与干净战绩都被她看在眼里；这次不需要带东西回来，只要用枪解决四十名 Scav、三十名 PMC，再各自解决三次 Killa 与 Tagilla——怎么打随玩家。她嘴上说才不是非玩家不可，但也承认这一次确实需要一个信得过的人站在身边。
- 成功文本提到“把后背交给你”“茶会”以及“等这一切结束，我们一起回家”；这是当前章节的叙事收束，不代表后续任务或结局已经设计完成。

## 5. 实现要点

- **任务注册**：`TrustTakesTime02Service.Register` 向 `TemplateTable.Quests` 注入任务模板；前置条件为 `TrustTakesTimeRules.QuestId` 且需要 `Success`；`TrustTakesTime02VisibilityPatch` 在 `QuestHelper.GetClientQuests` 返回前再次按该前置状态过滤。仅保留 `AvailableForStart`、`AvailableForFinish`、`Fail` 条件桶，不初始化空 `Started`/`Success` 条件桶，避免未接取任务显示“进行中”。
- **枪械扫描**：`FirearmTemplateScanner.Collect` 与 `FirstContactService` / `TrustTakesTimeService` 共用同一扫描结果（带非空 `WeapClass` 的 `Item` 模板）；扫描不到枪械时仅告警并跳过本任务，不影响既有任务。
- **文案与本地化**：`TrustTakesTime02Texts.Apply` 注册中英文全部任务字段与 5 条条件文本；`TraderRegistrar.RegisterLocaleTexts` 同步调用。任务配图复用原生默认图。
- **降级约定**：`TrustTakesTime02VisibilityPatch`、`TrustTakesTime02Service` 的错误路径均 fail-soft；注册冲突、扫描为空或补丁签名不匹配时只写 warning 并跳过本任务，不阻断《初次联系》《信任是需要时间的-01》、四位商人、全钥匙 SICC、回购与跳蚤市场。主线 02 的 `TraderUnlock` 移除及成功文案更新不改变其目标、来源计数或手交校验。
- **ID 稳定性**：任务、条件、计数器与奖励 ID 由 `TrustTakesTime02Rules.LocalId(...)` 固定前缀 `f1c057a1c7e14b679a0b` 加 `D4` 后缀生成，重启、重载与后续重构不得改变。
- **无新增依赖**：没有新增 NuGet 包、第三方代码、资源、客户端补丁、配置字段或新存档字段；任务进度保存在原生存档结构中。

## 6. 兼容与既有任务变更

- **主线 02 奖励**：`Server/TrustTakesTimeRules.cs` 不再包含陈千语 `TraderUnlock` 奖励；`TrustTakesTimeService` 的奖励条目只保留卢布、经验、声望、Grizzly ×2 与 eTG-change ×2。历史 `18a5953` 实机验收对应旧奖励表；PR #9 的功能提交 `e017e8b` 已移除该奖励并部署到当前 SPT 4.1.6 测试环境，用户 2026-12-24 实机验收整体通过（反馈全部验证通过、无需修改）。
- **主线 02 成功文案**：`Server/TrustTakesTimeTexts.cs` 的中英文成功文本第三段改为预告下一场硬仗（《信任是需要时间的-02》）；手交与来源逻辑不变。
- **主线 01**：《初次联系》及首次解锁私信不变，仍只解锁芙宁娜；完成《初次联系》不会解锁其他商人，也不会自动接取主线 02。
- **旧存档**：不迁移、不追溯回锁；已由历史 `18a5953` 解锁陈千语的旧档不会被重新锁定。新任务只对完成主线 02 的存档可见。
- **跳蚤市场、全钥匙 SICC、商城与回购**：未改动。

## 7. 离线验证与未验证边界

- 离线验证（`e017e8b`，2026-12-24）：服务端/客户端 Release 构建 0 warning / 0 error；规则测试 **18 passed / 0 failed**；目录校验通过；`git diff --check` 无空白错误（仅有行尾提示）。
- 自动化测试覆盖：任务 ID / 前置关系与可见性规则、四类击杀目标数量与 `Weapon` 语义（Scav/PMC 为枪械集合，Killa/Tagilla 为 `null`）、Boss Role 精确匹配与活动变体排除、奖励清单（固定 ×3、B 方案物品、无 `TraderUnlock`）、确定性 ID、中英文文案完整、主线 02 不再含 `TraderUnlock` 且成功文案指向任务 03、空条件桶静态回归、补丁降级校验等。
- **实机验收**：用户 2026-12-24 在部署的 `e017e8b` 构建上完成实机测试并反馈“本次测试新的提交已全部验证，无需修改，全部通过”；开发者未参与游戏内操作，用户未另行提供逐项截图/日志，因此不将功能范围写成逐项独立复测记录。合并现状以 GitHub PR #9 页面为准。
- 开发者没有启动游戏、启动器或 SPT-start-check；仅在用户授权、确认进程已停并备份后，部署了 `e017e8b` 的服务端与客户端两个 DLL 到 SPT 4.1.6 测试环境（当前安装为该构建；历史 `18a5953` 部署与验收记录单独保留）。
