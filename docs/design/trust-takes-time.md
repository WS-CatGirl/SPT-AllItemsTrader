# 主线任务 02 规格：《信任是需要时间的-01》 / Trust Takes Time - 01

> **状态：首版实现与离线验证完成，已提交并推送到 `feat/trust-takes-time`，尚未合入 `main`。** 本机当前部署的是 2026-12-22 22:43 按授权备份后安装的 `d9fbafe` 构建（服务端 Release 与按未改客户端源码重新构建的客户端 DLL；规则测试 15 passed / 0 failed，含空条件桶修复、私信与第一次审查跟进）。**PR #5 的 Request Changes 指出任务 02 的海关地点规则误用显示名 `Customs`，必须匹配 SPT 4.1.6 `HandlePostRaidPmc` 实际收到的地点 ID `bigmap`；该修复已离线验证并提交、推送到 `feat/trust-takes-time`，但尚未部署、尚未实机验证，因此当前已部署构建的真实海关 FiR 净增量不会进入侧车。** 本规格记录 2026-12-21 用户确认的方向与口径；游戏内行为只以用户本人实际反馈为准。

## 1. 定位与前置

- 定位：芙宁娜的第二段主线，承接《初次联系》；玩家已证明自己强大，接下来要证明自己可靠、有耐心。
- 发布商人：芙宁娜（Furina）。
- 前置：已完成主线 01《初次联系》（`f1c057a1c7e14b679a0b0001`，原生 `Success` 状态）。
- 玩家需要主动接取；不可重复接取，不设时限与失败条件（原生任务面板文案仍提供拒绝、变更与失败提示）。
- 叙事：芙宁娜开始考虑依靠玩家，但还没有完全信任，于是安排了新的考验。她察觉暗处有人在看着玩家和自己，却不知道是谁；观察者不在本任务中登场，也不揭晓身份。

## 2. 已确认的任务内容

| 项目 | 内容 |
| --- | --- |
| 任务 ID | `f1c057a1c7e14b679a0b0002` |
| 中文名 | 信任是需要时间的-01 |
| 英文名 | Trust Takes Time - 01 |
| 地图分工 | 海关（Customs，SPT 地点 ID `bigmap`）负责搜集并带出物资；储备站（Reserve / `RezervBase`）负责击杀 |
| 最低战局 | 至少跨海关与储备站两张地图；两处目标分别计算 |
| Boss 名称 | 中英文文本均使用英文 `Glukhar`；只击杀储备站常规 Boss `bossGluhar` |

### 2.1 目标一：海关物资

接取任务后，亲自在**海关**找到并以 **FiR（Found in Raid / 战局中找到）** 状态带出以下物资：

| 物品 | 模板 ID | 数量 |
| --- | --- | ---: |
| 0.6升瓶装水 | `5448fee04bdc2dbc018b4567` | 3 |
| 一包糖 | `59e3577886f774176a362503` | 3 |
| 炼乳罐头 | `5734773724597737fd047c14` | 2 |

- 从市场或商人购买、接取前已拥有的同类物品不计入来源进度。
- 允许多个海关战局累计搜集、分批交付；每次交付的物品必须仍在库存中、模板匹配且保持 `SpawnedInSession=true`（FiR）。
- 已成功带出的物资供后续交付；如果玩家自行卖掉、丢弃或带入下一局后消耗，原生物品不再存在，不能凭空交付。
- 物资的来源进度按每模板的**合格数量**记录；原生服务端并不自动校验 FiR 或来源地图，因此本模组在 `QuestController.HandoverQuest` 前增加来源守卫。

### 2.2 目标二：储备站击杀

接取任务后，在**仅限储备站**的地图内使用任意枪械（扫描带 `WeapClass` 的 `Item` 模板）累计击杀：

| 目标 | 数量 | 原生条件口径 |
| --- | ---: | --- |
| Scav | 20 | `Kills`：`Target=Savage`，不限定 `SavageRole` |
| PMC | 15 | `Kills`：`Target=AnyPmc` |
| Glukhar | 2 | `Kills`：`Target=Savage`，`SavageRole=[bossGluhar]` |

- 每个击杀目标是一个 `CounterCreator`（`Type=Elimination`），其 `counter.conditions` 中同时包含 `Kills` 与 `Location`（`target=["RezervBase"]`）；`OneSessionOnly=false`、`ResetOnSessionEnd=false`，允许跨局累计。
- 枪械以外的武器（手雷、近战、拳头等）不计；其他地图的击杀、接取前的击杀、以 Scav 身份进入战局的击杀均不计。
- 不使用自建击杀扫描，避免与原生计数器重复累加；服务端信任正常客户端提交的进度，这与 SPT 的原生任务路径一致。

## 3. 奖励

首次完成时通过原生任务奖励发放一次：

- 卢布 **300,000**；
- 经验值 **4,000 EXP**；
- 芙宁娜声望 **+0.03**；
- **Grizzly 急救包 ×2**（`590c657e86f77412b013051d`）；
- **eTG-change 再生兴奋剂注射器 ×2**（`5c0e534186f7747fa1419867`）；
- 原生 `TraderUnlock`：解锁陈千语记录（`60cbe772fe891e0c2ad159c7`，数据键仍为 `kei`）。
- 主线 01《初次联系》的成功奖励仍不含 `TraderUnlock`，完成它不会解锁任何新商人。

## 4. 实现要点

- **任务注册**：`TrustTakesTimeService.Register` 向 `TemplateTable.Quests` 注入固定 ID 的中英文任务模板；所有条件、计数器和奖励 ID 使用确定性 24 位十六进制 ID，重启或重载后保持稳定，以匹配原生存档中的计数器键。
- **可见性**：`TrustTakesTimeVisibilityPatch`（`QuestHelper.GetClientQuests` 后缀）额外确保任务 02 只有在主线 01 状态为 `Success` 时才返回给客户端；原生 `Quest` 前置条件也写在 `AvailableForStart` 中。
- **原生手交**：三个 `HandoverItem` 条件设置 `OnlyFoundInRaid=true`，但 SPT 4.1.6 的 `QuestController.HandoverQuest` 本身不校验 FiR 与来源；`TrustTakesTimeHandoverPatch` 在调用前检查条件、物品存在性、模板、`SpawnedInSession`、已交数量与合格数量，不通过时返回带 `Warning` 的错误响应且不放行原方法，物品不会被消耗。
- **来源侧车**：`TrustTakesTimeStore` 把 `QualifiedCounts` 按 `profileId` 写入独立的 `user/profileData/{profileId}/furina-trader-trust-takes-time.json`；默认根目录以 `AppContext.BaseDirectory`（服务端程序所在目录，通常为 `SPT_Runtime`）为基准，不依赖进程工作目录。它不写全局文件、不修改原生 profile 结构，也不会跨存档共用。`Save` 使用临时文件后替换，I/O 异常由 `ApplyAfterRaid` 的异常保护兜底，最多丢失该次结算的增量，不阻断原生结算。
- **战局差分**：`TrustTakesTimeRaidPatch` 在 `LocationLifecycleService.HandlePostRaidPmc` 的 Prefix 中记录 PMC 战前三种模板的 FiR 总数量；Postfix 仅在任务处于 `Started`/`AvailableForFinish`、地图为 `bigmap`（海关的 SPT 地点 ID；`Customs` 只是显示名，规则不匹配该显示名）、`Results.Result` 为 `SURVIVED`/`RUNNER`/`TRANSIT` 且非死亡时，对比战后库存中的 FiR 总数量，把正增量累加到侧车并立即落盘。通过“战前数量差”排除接取前已有或带入场内的 FiR 物品，且不依赖可能因堆叠合并而变化的物品 ID。
- **降级约定**：可见性、手交守卫与战局来源三个补丁分别校验目标签名；战局来源补丁在安装前还会按 SPT 4.1.6 的参数名校验 `HandlePostRaidPmc`（`sessionId, fullServerProfile, scavProfile, isDead, isSurvived, isTransfer, request, locationName`，索引 3 即 `isDead`），避免 Harmony 按位置绑定后把布尔参数读错。任一校验不可用时只跳过任务 02，不阻断《初次联系》、四位商人、全钥匙 SICC、回购与报价加载。每个运行时钩子捕获并记录自己的异常。
- **无额外依赖**：未新增 NuGet 包，未复制第三方代码或资源，未新增客户端补丁。游戏内任务按钮、原生中文/英文文本与原生完成奖励仍由 SPT 任务系统处理。

## 5. 已知边界（离线阶段）

- 客户端是否按预期统计 `Location + Glukhar + Weapon` 组合、`AnyPmc` 是否覆盖 Rogues、跨局后原生 `TaskConditionCounters` 是否累计完整，必须由游戏内验证确认；离线只能核对模板字段与 SPT 数据类型。
- 来源追踪按成功海关结算后的 **FiR 净增量**累计（不是逐件标记来源），依赖服务器最终 PMC 库存中的 FiR 标记；因此带已有 FiR 物资入场却没有带回、同时找到同数量的新物资时可能少计，但不会多计。物品拆分、合并、带入后消耗等客户端行为可能影响数量差与 `SpawnedInSession`，应重点测试。
- **合格额度是每模板累计的数量账本，不与具体物品实例绑定**：`EvaluateHandover` 只校验库存与 `cumulativeQualified - alreadyHanded >= requested`，不追溯当前交付物是否就是当初计入的那一件。若已计入额度的物资之后被卖掉、丢弃或消耗，而额度仍保留，玩家之后在库存中持有任意同模板的 FiR 物品（例如市场购买来的 FiR 物品），在库存数量足够且剩余额度覆盖本次手交时仍可通过守卫。购买来的物品本身不计入来源进度，但也不会消除已累计的额度。因此这是手交流程的来源约束，不是反作弊，也不保证每件交付物都来自海关。
- SPT 服务端信任正常客户端上传的击杀进度与完成请求。本模组的手交前缀能阻止未满足来源/模板/FiR 的普通手交请求，但不以反作弊客户端为防护目标。
- 当前本机部署的是 2026-12-22 22:43 按用户授权备份后安装的 `d9fbafe` 构建（服务端 Release 与按未改客户端源码重新构建的客户端 DLL；规则测试 15 passed / 0 failed），供用户继续实机验收。**PR #5 的 Request Changes 已确认并修复**：`TrustTakesTimeRules.CustomsLocation` 之前误写为显示名 `Customs`，而 SPT 4.1.6 `EndLocalRaidAsync` 从 `ServerId` 截取并转小写后传给 `HandlePostRaidPmc` 的是实际地点 ID `bigmap`（本地 `bigmap/base.json`：`Id="bigmap"`, `Name="Customs"`）；已把常量改为 `bigmap`，保留大小写不敏感匹配，不依赖显示名别名，并在 `TestTrustTakesTimeQualification` 中改用 `bigmap`/`BigMap`/`BIGMAP`、增加显示名 `Customs` 不匹配的负向断言、保留 `RezervBase`/`rezervbase` 与海关的隔离断言。修复已离线验证（服务端与客户端 Release 0 warning / 0 error，15 passed / 0 failed，目录复现校验与 `git diff --check` 通过），已提交并推送到 `feat/trust-takes-time`，但**尚未部署、未实机验证**；需等用户结束当前任务 01 的实机测试并另行确认部署。最新离线结果以 `docs/verification.md` 为准。任务面板默认配图与前置/击杀/手交条件的中英文文案早已补齐；2026-12-22 另行移除了任务模板中的空 `Started`/`Success` 条件桶并补充回归。开发者没有启动游戏或启动器；2026-12-22 仅单独启动过服务端做只读接口核对，之后按用户明确授权用测试模板替换新档。实机验收清单见 [验证与验收](../verification.md)。
