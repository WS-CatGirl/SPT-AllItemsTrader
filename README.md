# SPT-Otherworld-Homecoming

> SPT 模组。SPT 4.1.6 为历史双端验收基线，SPT 5.0.0 迁移进行中：服务端阶段 1 已完成（5.0.0 API 离线构建通过、5.0.0 基准目录与规则测试基线已迁移，5797 个物品根 + 1 个全钥匙 SICC = 5798 个根报价 / 8090 条物品记录，268 把钥匙）；客户端尚未迁移，未部署、未实机验证。仓库已由 `SPT-AllItemsTrader` 更名为 `SPT-Otherworld-Homecoming`；`main` 包含 **Furina-Trader** 的四位商人、全钥匙 SICC，以及通过 PR #6 于 2026-12-23T16:50:23Z 合入 `main` 的主线任务 01《初次联系》、首次解锁私信、陈千语显示资料迁移和主线任务 02《信任是需要时间的-01》（merge commit `4441d9a`）。**PR #9 的功能提交 `e017e8b` 包含主线任务 03《信任是需要时间的-02》与主线任务 02 的奖励/成功文案调整**：主线 02 首次奖励中的陈千语 `TraderUnlock` 已移除，成功文案改为预告《信任是需要时间的-02》；`feat/trust-takes-time-02` 分支对应主线任务 03《信任是需要时间的-02》。**该构建已部署到本机 SPT 4.1.6 测试环境（仅替换服务端与客户端两个 DLL，保留 SHA-256 记录，未创建正式 Release），用户已完成对应构建的实机验收并确认全部通过；历史 `18a5953` 实机验收边界仍单独保留。** 当前新档仅由《初次联系》解锁芙宁娜；陈千语的解锁路径尚未实现/已调整，洛茜与刻俄柏的解锁任务尚未实现；旧档已解锁的陈千语不会被回收。SPT 4.1.x 线后续不再继续开发，后续转向 SPT 5.0.0（服务端阶段 1 已开始，客户端尚未迁移）。详见 [验证与验收](docs/verification.md)。
>
> **状态说明**：主线任务 01《初次联系》与主线任务 02《信任是需要时间的-01》已通过 PR #6 于 2026-12-23T16:50:23Z 合入 `main`（merge commit `4441d9a`），并在 `18a5953` 构建上完成历史实机验收。**PR #9 的功能提交 `e017e8b` 包含主线任务 03《信任是需要时间的-02》与主线任务 02 的奖励/成功文案调整；`e017e8b` 已部署到 SPT 4.1.6 测试环境（仅替换两个 DLL，保留本次 SHA-256 记录，未创建正式 Release），实机验收按 PR 评论结论通过。** 当前新档只由《初次联系》解锁芙宁娜；陈千语的解锁路径尚未实现/已调整，洛茜与刻俄柏的解锁任务尚未实现；旧档已解锁的陈千语不会被回收。SPT 4.1.x 线后续不再继续开发，后续转向 SPT 5.0.0（服务端阶段 1 已开始，客户端尚未迁移）。历史 `18a5953` 实机验收边界仍单独保留。详见下方「当前状态（测试环境已部署，未发布）」、任务规格与 [验证与验收](docs/verification.md)。
>
> **2026-12-22 晚间新增并已验证（现含在 `18a5953` 部署构建中）**：首次在储备站击杀格鲁哈尔并成功撤离、解锁芙宁娜后，会通过 SPT 原生 NPC 消息发送一封本地化私信提醒玩家主动接取《初次联系》；消息不带附件和奖励，不自动接取，仅在首次解锁时尝试发送一次。用户实机确认私信正常出现且没有二次发送。详见 [主线 01 规格的私信一节](docs/design/first-contact.md#35-首次解锁私信2026-12-22-确认)。

[English README](README.en.md) · [GitHub 仓库](https://github.com/WS-CatGirl/SPT-Otherworld-Homecoming) · [MIT License](LICENSE) · [第三方声明](THIRD_PARTY_NOTICES.md) · 作者：WS-CatGirl（路边一只萝莉控芙芙）

> 署名说明：白丝小猫娘与 WS-CatGirl（路边一只萝莉控芙芙）为同一作者，仅更新了显示名。

## 当前状态（测试环境已部署，未发布）

> **尚无正式 Release，也没有对应的已发布安装版本。** 主线任务 01《初次联系》、芙宁娜解锁、首次解锁私信、陈千语显示资料迁移和主线任务 02《信任是需要时间的-01》已通过 PR #6 合入 `main`（merge commit `4441d9a`，2026-12-23T16:50:23Z，合并人 WS-CatGirl；PR #7 随后合入），并在历史 `18a5953` 构建上完成用户实机验收（关键原生流程未使用 Skipper；更早的 Skipper 跳步测试只作辅助记录，不计为原生验收）。**PR #9 的功能提交 `e017e8b` 包含主线任务 03《信任是需要时间的-02》与主线任务 02 的奖励/成功文案调整；该提交已部署到本机 SPT 4.1.6 测试环境（仅替换服务端与客户端两个 DLL，保留 SHA-256 记录，未创建正式 Release），用户已完成实机验收并确认全部通过。** 当前新档仅由《初次联系》解锁芙宁娜；陈千语的解锁路径尚未实现/已调整，完成主线 02、03 均不解锁任何商人；旧档已解锁的陈千语不会被回收；洛茜与刻俄柏的解锁任务尚未实现。**历史 `18a5953` 的实机验收结论与部署/回滚记录仍单独保留**（其新档解锁链为芙宁娜 → 陈千语，仅对应旧构建）。SPT 4.1.x 线后续不再继续开发，后续转向 SPT 5.0.0（服务端阶段 1 已开始，客户端尚未迁移）。开发者没有启动游戏或启动器；2026-12-22 仅单独启动过 SPT 服务端做只读接口核对；之后按用户明确授权用测试模板替换新档（未备份旧档，回滚备份仅覆盖安装目录），全部实机表现由用户本人反馈。其余世界观、其他角色调整与后续任务仍在准备中。

- **更名范围**：目前更新的是仓库名称与文档；模组运行名、安装目录、GUID、程序集/命名空间和商人 ID 仍沿用 `Furina-Trader` 系列标识，下方安装路径因此继续有效。源码示例中的本地工作目录已更新为新仓库名。
- **世界观背景与角色替换**：故事围绕四位角色来到塔科夫、各自寻找归乡之路展开。现有凯伊记录的游戏内显示名、简介与头像已迁移为陈千语 (Chen Qianyu)：她来自终末地，早已与洛茜、刻俄柏相识，如今在这里经营弹药生意并寻找带大家回家的路。商人 ID（`60cbe772fe891e0c2ad159c7`）、数据键与文件名（如 `kei`、`kei.jpg`）以及配置结构保持不变。计划解锁顺序为芙宁娜 → 陈千语 → 洛茜 → 刻俄柏；其他三位商人的名称、背景与头像是否调整仍待后续确认。
- **任务与解锁**：主线 01《初次联系》实现「新档四位商人锁定 → 击杀储备站格鲁哈尔并成功撤离后解锁芙宁娜 → 完成任务仅发放奖励，不解锁新商人」。主线 02《信任是需要时间的-01》在通关《初次联系》后可接取：在海关带出指定 FiR 物资并在储备站用枪械累计击杀；历史 `18a5953` 首次完成时通过原生 `TraderUnlock` 解锁陈千语记录（数据键仍为 `kei`），PR #9 的功能提交 `e017e8b` 已移除该奖励，完成主线 02 不再解锁陈千语。主线 03《信任是需要时间的-02》在完成《信任是需要时间的-01》后可接取：不限地图，累计击杀 40 名 Scav、30 名 PMC（仅限任意枪械）以及各 3 名 Killa、Tagilla（不限武器与方式），首次完成发放奖励且不解锁任何商人。当前新档只由《初次联系》解锁芙宁娜；陈千语的解锁路径尚未实现/已调整，洛茜与刻俄柏的解锁任务尚未实现；旧档已解锁的陈千语不会被回收，其余主线与个人委托也尚未设计完成。
- **存档与现有功能**：剧情与解锁功能仅面向新存档，不迁移也不保证旧存档兼容（旧档里四位商人的 `Unlocked` 已是 `true`，不会被重新锁定；旧档中已解锁的陈千语不会被回收）。现有的全物品目录、全钥匙 SICC、回购与跳蚤市场行为不变。

以下为当前已实现的基线功能说明，验证记录见 [验证与验收](docs/verification.md)。

## 四位商人

四位商人共用「芙宁娜 (Furina)」系列的模组名，但各自是独立商人；所有商品只归属其中一位。基准目录下共 **5798 个根报价 / 8090 条物品记录**。

| 显示名（所有语言一致） | 模板/商人 ID | 默认基准下出售 | 根报价 | 物品记录 |
| --- | --- | --- | ---: | ---: |
| 洛茜 (Rossi) | `bae2ba4b12f0eb254c80af7e` | 全部 268 把钥匙、原版 SICC、自定义全钥匙 SICC | 270 | 270 |
| 芙宁娜 (Furina) | `50a657066b26143f24f86f09` | 枪械（Weapon 后代）与武器配件（WeaponMod 后代）；整枪按默认预设出售 | 2517 | 3723 |
| 陈千语 (Chen Qianyu) | `60cbe772fe891e0c2ad159c7` | 子弹类弹药（Ammo 后代）与弹药盒/弹药包（AmmoBox 后代） | 442 | 671 |
| 刻俄柏 (Ceobo) | `964f0c4187f5d341b97fe368` | 其余所有可用根商品（护甲/头盔、容器、医疗、食物、杂物、手雷等） | 2569 | 3426 |
| **合计** | | | **5798** | **8090** |

- 四位商人均常驻藏身处，使用卢布结算，初始即满足四级忠诚的全部条件；新档开局四位商人全部锁定；芙宁娜提供主线任务《初次联系》《信任是需要时间的-01》与《信任是需要时间的-02》，陈千语显示资料已迁移；对话与语音仍未实现。默认无限库存，刷新间隔沿用 SPT 启动时读取的全局 `TraderConfig.UpdateTimeDefault`（基准 3600 秒，非正或读不到时回退 3600 秒），四位商人各自写入 `UpdateTime` 条目；四位商人均已注册为跳蚤市场卖家，名下全部交易商报价会由 SPT 一并生成到跳蚤市场。详见 [刷新计时与兼容性](docs/compatibility.md#刷新计时与兼容性) 与 [跳蚤市场卖家与前置条件](docs/compatibility.md#跳蚤市场卖家与前置条件)。
- 商人显示名在游戏与文档中统一为「中文名 (English)」；`ch` 语言使用中文简介，其余语言使用英文简介。芙宁娜与陈千语已使用叙事简介，洛茜与刻俄柏仍为类别占位介绍。陈千语沿用既有内部枚举 `TraderKind.Kei`、数据键 `kei` 与头像文件名 `kei.jpg`，仅公开显示资料与头像内容已迁移。
- 商品归类按实际模板父链判断（整枪/预设以根物品的父链为准）：见下表。归类只决定由哪位商人出售，不改变价格与子物品。

| 判断顺序 | 父链条件 | 归属 |
| --- | --- | --- |
| 1 | 模板是自定义全钥匙 SICC 或原版 SICC `5d235bb686f77443f4331278` | 洛茜 |
| 2 | 后代包含 Key `543be5e94bdc2df1348b4568` | 洛茜 |
| 3 | 后代包含 Ammo `5485a8684bdc2da71d8b4567` 或 AmmoBox `543be5cb4bdc2deb348b4568` | 陈千语 |
| 4 | 后代包含 Weapon `5422acb9af1c889c16000029` 或 WeaponMod `5448fe124bdc2da5018b4567` | 芙宁娜 |
| 5 | 其他可用根商品 | 刻俄柏 |

> 基准数量由本机 SPT 5.0.0 基准数据算出；实时扫描模式的数量取决于启动时实际加载的模组与数据。请以日志里的 `Assort summary` 为准。

## 全物品目录（基准快照 / 实时扫描双模式）

- 默认 `enable_mode_items=false`（基准快照）：使用随模组分发的 5.0.0 基准 `catalog.json`。5797 个基准根候选全部可上架（缺价节点用 `fallbackPrice` 兜底）；加上 1 个自定义全钥匙 SICC，共 **5798 个根报价 / 8090 条物品记录**。
- `enable_mode_items=true`（实时扫描）：服务端启动时读取**当时已经加载**的实时模板表、默认武器/装备预设与价格表重建目录，因此可以收录其它模组在本模组扫描前注册的物品。全钥匙 SICC 的 268 把钥匙仍是固定基准集合。
- 枪械、护甲/头盔使用默认 **整枪/整套预设**，子配件、插板、弹匣内弹药随根物品一并发货；同时每个符合条件的分项模板也都可以单独购买。不按 `QuestItem`、`IsUnbuyable`、`IsUnsaleable`、`DiscardingBlock`、`CanSellOnRagfair=false` 等标记过滤商品。
- 四位商人的 ID 会确保登记在 SPT 的 `RagfairConfig.Traders`（已有条目保留原值并写 warning），SPT 启动与补货时据此生成交易商跳蚤报价。跳蚤报价能否显示还取决于 `ragfair.json` 的 `dynamic.blacklist.traderItems`（本机默认 `false`），详见 [兼容性 → 跳蚤市场卖家与前置条件](docs/compatibility.md#跳蚤市场卖家与前置条件)。
- 两种模式都排除 `_type=Node` 模板与 prefab 路径为空的 Item，也排除本模组自己的全钥匙 SICC（它单独生成，并固定归洛茜）。完整的商品树、默认预设补全与定价规则见 [配置与商品规则](docs/configuration.md#价格库存与商品生成规则)。

## 全钥匙 SICC

- 只在洛茜处出售；服务端将其放在洛茜报价列表最前，客户端在 `TradingGridView.ApplyFilter` 的最终排序后再次把它置顶（仅在当前过滤结果包含它时）。若它被配置排除或价格无效未上架，则后续商品依次前移。
- 沿用原版 SICC 的图标、模型与 2×1 外廓，名称与描述为独立本地化文案；不能像普通 SICC 那样打开，而是做成一次性礼包容器，只用于「拆开」。
- 非战局时右键显示「拆开」，先弹出二次确认；确认后把随包快照里的全部 **268 把钥匙**（含 30 张 keycard，以及 1 把 1×2 的 `item_key_labyrinth_torch`；旧版 3 把 `item_quest_key_*` 在 5.0.0 数据中已归入 `QuestItem`，是否补入待确认）一次性放入仓库。全部不标记 FiR、不去重（已拥有的钥匙也照发）、不随机。
- 拆开成功后 SICC 被消耗；仓库空间不足时整单取消并保留 SICC；若发放过程中出现 warning 或数量/模板校验失败，会回滚本次新加入的物品并保留 SICC。
- 完整的模板定义、加载时机、拆包与回滚流程见 [配置与商品规则 → 全钥匙 SICC 细节](docs/configuration.md#全钥匙-sicc-细节)。

## 向商人出售物品（回购）

- 四位商人都可以回购，每位商人的 `items_buy.category` 有 **43 个基础类**（原有 38 个，含 `CompoundItem` 与 `Flyer`，另加 5.0.0 新增的 `QuestItem`、`Notes`、`Tapes`、`SecretExit`、`DialogItem`），按 4.1.6 客户端 `TraderInfo.CanBuyItem` 的祖先类别规则对 5.0.0 基准目录离线统计，**5797 / 5797 个目录根报价的全部节点**命中，已无未覆盖的根。自定义全钥匙 SICC 的父链仍落在 `CompoundItem`，同样可卖；5.0.0 客户端的实际回购判定尚未核对、未实机验证。
- 报价使用客户端原版公式 `floor(静态基础价 × (1 − buy_price_coef / 100))`；四位商人的四个忠诚等级 `buy_price_coef` 均为 `50`，即基准价的 **50% 向下取整**，卢布结算。`priceOverrides`、`priceMultiplier` 及本模组的买入价规则**不影响**卖价。
- 静态基础价来自 SPT handbook 价格缓存；服务端后置补丁仅对四位商人的价格响应，把缺失或 ≤ 0 的目录节点与自定义 SICC 填为 `fallbackPrice`（默认 30000），不修改共享缓存、handbook 或其它商人。原版客户端对耐久、资源、异常状态物品的限制仍然适用。
- 完整资格判定、补丁逻辑与示例见 [配置与商品规则 → 回购规则（价格与资格）](docs/configuration.md#回购规则价格与资格)。

## 主线任务《初次联系》（First Contact）

> 状态：实现与离线验证完成，并已包含在用户实机验收通过的 `18a5953` 构建中（2026-12-23 21:56 按授权部署到本机）。**用户 2026-12-23 实机验收通过**：新档四位锁定、首次解锁时私信正常且无二次发送、出现后可手动接取、任务面板配图与中英文文案正常、工厂/储备站/实验室等 5 张地图的不同 Boss 与玩家 Scav 击杀目标可正常计数并完成、完成弹窗信息与时机正确、奖励正确且未解锁其他商人、负面边界及防重复发奖/持久化均通过；关键原生流程未使用 Skipper（更早用 Skipper 跳步推进的测试仅作辅助，不计为原生验收）。规格见 [主线任务 01 规格](docs/design/first-contact.md)，证据与未单独复测项见 [验证与验收](docs/verification.md)。

- **新档锁定与解锁边界**：四位商人的 `UnlockedByDefault` 改为 `false`，新档开局全部锁定；SPT 仍返回商人基础信息，未解锁商人的任务在 `QuestHelper.GetClientQuests` 返回前被过滤，完成主线 01 后洛茜与刻俄柏保持锁定（历史 `18a5953` 中主线 02 首次完成曾解锁陈千语；PR #9 的功能提交 `e017e8b` 已移除该 `TraderUnlock`，完成主线 01、02、03 均不解锁陈千语；陈千语的解锁路径尚未实现/已调整，旧档已解锁的陈千语不会被回收）。跳蚤市场方面，服务端没有按 `Unlocked` 过滤交易商报价；**用户 2026-12-23 在新档的最终实测**：搜索中不显示锁定商人（如洛茜、刻俄柏）的交易商报价，也无法购买，未出现绕过锁定的可见报价。更早的旧构建截图曾显示带「未解锁」标记的报价可见但不可购买；已验证的结论是不能绕过锁定购买，不应表述为服务端过滤。没有新增或修改 `config.jsonc` 字段，商人 ID 与商品行为不变。
- **解锁芙宁娜**：同一次战局在储备站（`RezervBase`）击杀格鲁哈尔（受害者 `Role` 为 `bossGluhar`，不按名字兜底，随从不计），且该次结算为 `SURVIVED`、`RUNNER`（跑离）或 `TRANSIT`（转场）时，在原生战后结算末尾、写入存档之前把芙宁娜的 `TraderInfo.Unlocked` 置为 `true`。阵亡、失踪（MIA）与 `LEFT` 不算；解锁不会自动接取任务，也不会重复触发。
- **任务目标**：解锁后芙宁娜提供主线任务《初次联系》（`Elimination`，任意地图，不自动接取）。接取后累计 10 名 Scav、10 名 PMC、1 名 Boss 的击杀并全部完成；其中 Boss 只认 12 个常规 Boss 角色（`bossBully`、`bossGluhar`、`bossKilla`、`bossKojaniy`、`bossSanitar`、`bossTagilla`、`bossKnight`、`bossZryachiy`、`bossBoar`、`bossBoarSniper`、`bossKolontay`、`bossPartisan`），不含护卫、Rogue、邪教徒与 `bossTagillaAgro` / `bossKillaAgro` 等活动变体。三类击杀都只统计用带 `WeapClass` 的 `Item` 武器造成的击杀（启动时扫描本机运行时模板表得到 164 个模板，含发射器与特殊武器类模板；手雷、近战、拳头等无 `WeapClass` 的击杀不计）。
- **首通奖励**：150,000 卢布、2500 经验、芙宁娜声望 +0.02、AFAK ×3、Propital ×3；**不含 `TraderUnlock`，完成本任务不解锁任何新商人**，陈千语、洛茜与刻俄柏继续锁定。芙宁娜的解锁仍由撤离结算触发，与本任务完成状态无关。奖励与进度全部走原生任务/档案结构，无模组自建存档字段。AFAK 与 Propital 不可堆叠，因此各以 3 条独立物品奖励发放，原生奖励栏会显示多个同类图标。
- **本地化与任务面板**：任务名、描述、备注，接取、开始、成功/完成、拒绝、变更与失败提示，以及任务面板显示的 Level 门槛与三个击杀目标条件，均写入中英文两套文本（`ch` 使用中文，其余语言使用英文）。任务配图使用原生 `/files/quest/icon/default.jpg`，不再为空。
- **降级约定**：两个 Harmony 后缀补丁（`QuestHelper.GetClientQuests` 与 `LocationLifecycleService.HandlePostRaidPmc`）安装前都会校验目标方法签名；任一失败只写 warning 并跳过 First Contact，不阻断商人与报价加载；任务模板 ID 冲突或扫描不到枪械时也只告警不注册。
- **迁移警告**：旧存档不迁移、不保证兼容。旧档中四位商人的 `TradersInfo.Unlocked` 已是 `true`，升级后不会重新锁定，任务可能开局即可见可接；请用**新存档**体验这些任务，并保留原存档备份。

## 主线任务《信任是需要时间的-01》 / Trust Takes Time - 01

> 状态：实现与离线验证完成，已通过 PR #6 合入 `main`；本任务在历史 `18a5953` 构建（2026-12-23 21:56 按授权部署到本机；含 `b766790` 的 `bigmap` 修复与之后的审查跟进）上通过用户实机验收（关键原生流程未使用 Skipper，详见下方历史结果）。**PR #9 的功能提交 `e017e8b` 调整了本任务的奖励与成功文案：移除首次奖励中的陈千语 `TraderUnlock`，成功文案改为预告《信任是需要时间的-02》；`e017e8b` 已部署到 SPT 4.1.6 测试环境（仅替换两个 DLL，未创建正式 Release）并完成用户实机验收，全部通过。** 完成后不再解锁陈千语或任何其他商人；陈千语的解锁路径尚未实现/已调整，旧档中已由 `18a5953` 解锁的陈千语不会被回收。规格与已确认口径见 [主线任务 02 规格](docs/design/trust-takes-time.md)，证据见 [验证与验收](docs/verification.md)。

- **前置与叙事**：芙宁娜发布的第二段主线；玩家需已完成《初次联系》（原生 `Quest` 前置条件，`Success`）。玩家需主动接取，不自动接取。芙宁娜仍需要玩家展示诚意，但已经愿意开始考虑依靠玩家；她察觉暗处似乎有人在观察，却不知道是谁。观察者不在本任务登场，也不揭晓身份。
- **目标一：海关物资**：接取后，在**海关**亲自找到并带出 FiR（战局中找到）的 **0.6L 瓶装水 ×3、一包糖 ×3、炼乳罐头 ×2**，可跨多个海关战局累计并分批交付。购买来的、接取前已有的或非 FiR 的物品不计入来源进度。来源按成功海关撤离后的 FiR 净增量统计：若带入已有 FiR 物资却没有带回，同时找到同数量的新物资，该次可能少计，但不会多计。合格额度是按模板累计的数量账本，不与具体物品实例绑定：已计入的物资之后即使被卖掉、丢弃或消耗，额度也不会回退；此后库存中任何同模板的 FiR 物品（即使是市场购买来的）都可能在库存数量和剩余额度都足够时通过手交守卫。购买来的物品本身不计入来源进度，但也不会消除已累计的额度。这是手交流程的来源约束，不是反作弊。
- **目标二：储备站击杀**：接取后，仅在**储备站（RezervBase）**使用任意带 `WeapClass` 的枪械累计击杀 **20 名 Scav、15 名 PMC、2 次 Glukhar**；其他地图、其他武器、接取前的击杀不计。任务的中英文文本都使用英文 Boss 名 `Glukhar`，对应到储备站的 `bossGluhar`。
- **首次奖励**：**300,000 卢布、4,000 经验、芙宁娜声望 +0.03、Grizzly 急救包 ×2、eTG-change 再生兴奋剂 ×2**。历史 `18a5953` 构建曾额外包含原生 `TraderUnlock` 奖励并在首次完成时解锁陈千语记录（`60cbe772fe891e0c2ad159c7`）；**PR #9 的功能提交 `e017e8b` 已移除该奖励，完成本任务不解锁陈千语或任何其他商人**（她的解锁路径尚未实现/已调整；旧档已解锁的陈千语不会被回收）。《初次联系》自身的完成奖励没有 `TraderUnlock`，同样不会解锁任何商人。
- **原生计数与本地化**：击杀使用原生 `CounterCreator → Elimination → Kills`，每类目标都带 `Location=RezervBase` 与 Scav/PMC/Glukhar 对应过滤；任务与条件 ID 固定为确定性 24 位十六进制，重启与重载后保持稳定。任务名、描述、备注、前置/击杀/手交条件文案及原生任务面板提示提供中文与英文，任务配图复用原生默认图，不新增独立对话界面或语音。Grizzly 与 eTG 不可堆叠，各以 2 条独立物品奖励发放。
- **来源侧车**：原生手交本身不校验 FiR 与地图来源，因此三个 `HandoverItem` 条件设有 `OnlyFoundInRaid=true`，并由 `QuestController.HandoverQuest` 的前缀守卫检查模板、数量、`SpawnedInSession` 与累计合格数量。合格 FiR 数量按角色记录在服务端程序目录（`AppContext.BaseDirectory`，通常为 `SPT_Runtime`）下的 `user\profileData\<profileId>\furina-trader-trust-takes-time.json`，不依赖进程工作目录；这是新增的、与玩家 `profile` 分离的模组侧车数据，不修改 `items.json` 或全局配置，也不跨存档共用。卸载模组不会自动删除侧车文件，见下方安装/卸载说明。
- **降级约定**：任务可见性（`QuestHelper.GetClientQuests` 后缀）、手交守卫（`QuestController.HandoverQuest` 前缀）与战局来源记录（`LocationLifecycleService.HandlePostRaidPmc` 前缀/后缀）分别校验目标签名；战局来源补丁还按名称校验 `HandlePostRaidPmc` 的全部八个 SPT 5.0.0 参数（`sessionId, fullServerProfile, scavProfile, isDead, isSurvived, isTransfer, request, locationName`），避免 Harmony 按位置绑定后读错布尔参数。任一校验不可用时只写 warning 并跳过任务 02，不阻断《初次联系》、四位商人、全钥匙 SICC、回购与跳蚤市场。运行时异常只告警，不接管原生结算。
- **游戏内验证结果（历史 `18a5953` 构建）**：**用户 2026-12-23 在 `18a5953` 构建（15 项规则测试；服务端 Release 0 warning / 0 error）上完成实机验收并通过**：重启加载新 DLL 后手动接取、任务面板默认图与中英文条件文案、储备站击杀计数、`Glukhar` 枪械过滤与 Scav/PMC 目标、真实海关 FiR 来源追踪、分批手交与拒绝路径、重载后进度、首次奖励与陈千语原生解锁均正常，重复发奖/持久化/负面边界通过。关键原生流程未使用 Skipper；更早用 Skipper 跳过步骤的结果不计作原生验收。开发者没有启动游戏或启动器；仅做离线构建、只读检查，以及按用户授权在进程停止后执行部署（2026-12-23 21:56 服务端 DLL SHA-256 `406CB8BDF5701D9B1091D72407D9034F7EAA698F3C7340D3482ADAA0BC7C3675`；当时客户端源码未变，沿用 2026-12-22 的构建）。PR #9 的功能提交 `e017e8b` 的奖励调整、成功文案变化及主线 03 已另行部署并完成实机验收：服务端 DLL 178,688 字节，SHA-256 `06A4BEC2E9368026C3748214078F0510765F688C33CF85DF48B519132F76D20A`；客户端 DLL 18,944 字节，SHA-256 `8828BF592B74CAD0D8AD788318861D5E6D9FCBE1E42DCD15C339FAC15E66CF2D`；部署仅替换两个 DLL，未创建正式 Release。具体证据与未单独复测项见 [验证与验收](docs/verification.md)。

## 主线任务《信任是需要时间的-02》 / Trust Takes Time - 02

> 状态：实现、离线验证与用户实机验收完成（PR #9 的功能提交 `e017e8b`；服务端/客户端 Release 0 warning / 0 error，规则测试 18 passed / 0 failed，目录校验通过）。**该提交已部署到 SPT 4.1.6 测试环境（仅替换服务端与客户端两个 DLL，保留 SHA-256 记录，未创建正式 Release），实机验收按 PR #9 评论结论通过。** 本任务由芙宁娜发布，需要先完成《信任是需要时间的-01》；完成本任务不解锁任何商人。分支名 `feat/trust-takes-time-02` 对应本任务（主线任务 03）《信任是需要时间的-02》。已确认口径与设计见 [主线任务 03 规格](docs/design/trust-takes-time-02.md)。

- **前置与叙事**：芙宁娜在上一章后已经愿意依靠玩家，但仍对未来有些不安。完成《信任是需要时间的-01》后可手动接取；本章没有物资目标，是纯战斗任务，不再解锁商人。
- **目标**：**不限制地图**，接取后累计击杀 **40 名 Scav、30 名 PMC**（仅统计任意带 `WeapClass` 的枪械击杀），以及 **各 3 名 Killa、Tagilla**（只认角色 `bossKilla`、`bossTagilla`，不限定地图，也**不限制武器与击杀方式**，对应原生击杀条件的 `Weapon` 为空；`bossKillaAgro`、`bossTagillaAgro` 等变体不计）。接取前的击杀与其它来源均不计。Scav 与 Boss 等重叠归属的计数行为沿用 SPT 原生规则。
- **首次奖励**：**900,000 卢布、12,000 经验、芙宁娜声望 +0.09、海报 ×1、Killa 玩偶 ×1、Tagilla 玩偶 ×1、Grizzly 急救包 ×3、eTG-change 再生兴奋剂 ×3**；不含 `TraderUnlock`，首次完成只发奖一次，不解锁陈千语、洛茜或刻俄柏。
- **原生计数与本地化**：使用原生 `CounterCreator → Elimination → Kills`；任务、条件、计数器与奖励 ID 为确定性 24 位十六进制。中英文任务名、描述、备注、条件与提示均已提供，配图沿用原生默认图。任务可见性限定为《信任是需要时间的-01》原生 `Success` 之后。
- **降级约定**：可见性补丁安装前校验 `QuestHelper.GetClientQuests` 签名；冲突或扫描不到枪械时仅告警并跳过本任务，不阻断既有任务、四位商人、全钥匙 SICC、回购与跳蚤市场。

## 文档

| 文档 | 内容 |
| --- | --- |
| [配置与商品规则](docs/configuration.md) | `config.jsonc` 字段与校验、两种目录模式、商品树与定价、库存、回购、全钥匙 SICC 细节、配置与定价 FAQ |
| [兼容性](docs/compatibility.md) | 模组加载时机与实时扫描边界、跳蚤市场卖家与前置条件、刷新计时与 SVM/UpdateTime、Harmony 补丁降级、模组共存 |
| [验证与验收](docs/verification.md) | 离线检查、自动化测试、已部署构建、用户实机验收结果、证据边界与回滚 |
| [主线任务《初次联系》规格](docs/design/first-contact.md) | 首版任务的文案、目标口径、触发与奖励规则、实现核对项与当前状态 |
| [主线任务 02 规格](docs/design/trust-takes-time.md) | 《信任是需要时间的-01》的已确认文案、目标口径、奖励、来源侧车、实现核对与当前状态（中文） |
| [主线任务 03 规格](docs/design/trust-takes-time-02.md) | 《信任是需要时间的-02》的已确认方向、目标口径、奖励、兼容边界与离线/实机验收状态（中文） |

英文文档位于 [`docs/en/`](docs/en/)：[Configuration and pricing rules](docs/en/configuration.md) · [Compatibility](docs/en/compatibility.md) · [Verification and acceptance](docs/en/verification.md)。

## 快速开始

### 环境

- SPT 5.0.0（EFT 1.3.5.48982，BepInEx 6 IL2CPP，.NET 10 运行时；当前迁移目标）
- SPT 4.1.6（EFT 0.16.9.5.40743，BepInEx 5.4.23.5；历史版本）
- 服务端工程：`net10.0`（本机 .NET SDK 11.0.100-preview.7）
- 客户端工程：`netstandard2.1`（仍指向 4.1.6 引用，尚未迁移）
- 默认路径：游戏 `E:\Escape From Takov`，服务端运行时 `E:\Escape From Takov\SPT_Runtime`

### 安装

构建产物在 `bin\Release\`。安装前请自行备份原有的同名目录。

1. **服务端**：把 `bin\Release\FurinaTrader.Server.dll` 和整个 `bin\Release\Data\` 目录放到
   `E:\Escape From Takov\SPT_Runtime\user\mods\Furina-Trader\`。目录结构应类似：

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

2. **客户端**：把 `bin\Release\FurinaTrader.Client.dll` 放到
   `E:\Escape From Takov\BepInEx\plugins\Furina-Trader\`。
3. 启动游戏前把 `Data\config.jsonc` 的 `enabled` 保持为 `true`。要启用实时扫描，请把 `enable_mode_items` 改成 `true`。配置只在服务端启动时读取，修改后重启生效。
4. 本模组不依赖也不修改 `BlueheadsAIOTrader`。若要从旧全物品商人切换，请**由你本人**处理该目录；两者同时启用的共存情况未经专门测试（商品重复属于预期）。

**不要**复制任何游戏 DLL 到模组目录，也不要把 `.env`、构建产生的 `bin/`、`obj/` 提交到仓库。

### 卸载

- 删除 `SPT_Runtime\user\mods\Furina-Trader\` 与 `BepInEx\plugins\Furina-Trader\` 两个目录即可。
- 本模组不修改 `items.json`、玩家 profile 或全局配置文件。基础商人与《初次联系》不写独立数据；任务 02 的合格物资来源数量另存于服务端程序目录（通常为 `SPT_Runtime`）下的 `user\profileData\<profileId>\furina-trader-trust-takes-time.json`（每位角色一份）。卸载模组不会自动删除该侧车文件，可在备份后手动清理。若曾改动 `Data\config.jsonc`，随模组目录一起移除即可。

## 从源码构建

需要 .NET SDK 11.0.100-preview.7（或能够构建 `net10.0` / `netstandard2.1` 的兼容 SDK），并保证本机有上文的游戏运行时 DLL。工程引用本机 DLL 时都设置 `Private=false`，不会复制游戏 DLL 到输出目录。

```powershell
cd 'I:\Git Repository\SPT-Otherworld-Homecoming'
dotnet build .\FurinaTrader.Server.csproj -c Release
dotnet build .\FurinaTrader.Client.csproj -c Release
dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release
```

- 服务端默认 `SptDir=E:\Escape From Takov\SPT_Runtime`；客户端默认 `GameDir=E:\Escape From Takov`。可用 `-p:SptDir=...` / `-p:GameDir=...` 覆盖。
- 构建输出统一到 `bin\Release\`（`AppendTargetFrameworkToOutputPath=false`），其中包含两个模组 DLL、符号文件与服务端 `Data\`。`bin/`、`obj/` 均被 `.gitignore` 忽略。
- 自动化测试位于 `tests\FurinaTrader.Tests`，覆盖配置解析与 `enable_mode_items` 绑定、定价回退、四类商人归类、`catalog.json` 拓扑完整性、268 把钥匙唯一性、SICC 回滚条件、First Contact 触发边界与目标/奖励规则，以及 Trust Takes Time 的确定性 ID、前置/可见性规则、两类目标口径、手交来源校验与负例；测试结果与离线核对记录见 [验证与验收](docs/verification.md)。
- 重新生成基准数据（只有在本机 5.0.0 基准 `items.json` / `prices.json` / `handbook.json` / `globals.json` 存在时）：

  ```powershell
  python .\tools\generate_catalog.py
  ```

  脚本用标准库读取上述本机文件并覆盖 `Server\Data\catalog.json` 与 `Server\Data\sicc-keys.json`。当前模板 ID、四位商人 ID 是固定在 `Shared\FurinaConstants.cs`、`Server\TraderDefinitions.cs` 与 `sicc-keys.json` 的稳定标识；若基准数据改变导致 268 把钥匙数量变化，需要同步评估代码中的校验常量。脚本不会生成 `config.jsonc` 或 `traders/*.json`，也不改变实时扫描模式的逻辑。重新生成后可用 `python .\tools\check_catalog.py` 做只读校验：它会在临时目录重新生成并与提交版本做 JSON 语义比较，不覆盖 `Server\Data`。

## 特别鸣谢

- **开发到护甲内嵌插板与弹药包子物品补全时**：我们参考了 **@bluehead24（bluehead）** 的 **[AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT)** 中 `InsertLockedPlate` 与 `InsertAmmoPack` 的实现。其中“**单节点护甲根按槽位首个 `locked=true` 过滤补上锁定插板**”以及“**弹药包按首个堆叠槽补上默认弹药栈，并写入对应的 `StackObjectsCount`**”的逻辑被改编并独立实现在本项目的 [generate_catalog.py](tools/generate_catalog.py) 与实时目录构建代码中。没有复制其源代码、商人/模板/物品 ID、数据表或头像等资源。原项目采用 MIT License（Copyright (c) 2025 bluehead），许可证原文见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。
- **双模式目录（基准快照与启动时实时扫描）**：灵感来自 Blueheads AIOTrader 在启动时从实时模板表生成报价的做法；本项目的基准快照模式、实时扫描时机、定价回退与配置校验为独立实现，不复用其 DLL、代码或数据文件。
- **开发 SPT 4.1.6 自定义商人注册时**：参考了 @bluehead24（bluehead）的 AIOTrader-For-SPT 中自定义商人的接口用法与数据格式（`TradersTable`、`TraderConfig`、`ImageRouter`、`LocaleTable` 的 transformer、`TraderBase` 与报价表字段）；本项目的注册、本地化与报价生成逻辑为独立实现，不依赖它的 DLL 或安装目录。
- **跳蚤市场卖家注册（本轮新增）**：参考了 @bluehead24（bluehead）的 [AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT) 中 `AddCustomTraderHelper.RegisterCustomTrader` 把自定义商人 ID 加入 `RagfairConfig.Traders` 的做法，使 SPT 原版跳蚤市场为自定义商人生成报价；本项目在 `Server\TraderRegistrar.cs` 独立实现，未复制其源代码或资源。
- **开发《初次联系》的原生任务模板与本地化时**：参考了 **@LycorisOni 的 [Lotus4.0](https://github.com/LycorisOni/Lotus4.0)**（作者 LunnayalunaLotus）。我们查看了其 `db/CustomQuests/6747208ef022cbbfc65c41bf/Quests/Lotus_quests.json` 中 `CounterCreator` → `Elimination` → `Kills` 的条件与武器筛选写法、`AvailableForStart` / `AvailableForFinish` 条件分组，以及 `Item` 奖励的 `items` 与 `upd.StackObjectsCount` 结构；并参考了 `Locales/en.json` 的 `{questId} name` / `{questId} description` 本地化键写法。`Lotus.cs` 与 `TraderHelper.cs` 仅作自定义商人接口的对照阅读。本项目的任务模板、条件、奖励、解锁与文本由 `Server/FirstContactService.cs` 与 `Server/FirstContactTexts.cs` 独立实现，运行时不依赖 Lotus4.0、旧版 SPT 或 WTT-CommonLib，未复制其源代码、数据表、任务文案或图片。原项目采用 MIT License（Copyright (c) 2026 LycorisOni），许可证原文见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。
- **实机测试的跳步辅助工具**：开发测试时使用了 **Terkoiz** 原作、**acidphantasm** 维护的 **[SPT-Skipper](https://github.com/acidphantasm/SPT-Skipper)**，用于在游戏内跳过任务步骤、推进测试场景。该插件仅作测试辅助，本项目的实现没有参考它的代码，也不将它作为运行时依赖或随项目分发；测试记录仍区分跳步推进与原生流程验证。原项目采用 NCSA Open Source License（Copyright (c) 2024 Terkoiz），许可证原文见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。

### 其他参考来源

- **SPT 团队与《逃离塔科夫》/ Battlestate Games**：本机 SPT 4.1.6 的 `SPTarkov.Server.Core.dll`、`Assembly-CSharp.dll` 等运行时 DLL 与基准数据库用于核验 4.1.6 的 API；模组不包含或再分发任何游戏/SPT DLL 或原始数据文件。感谢 SPT 社区。
- **SPT 4.1.6 本机 DLL 的只读反编译**：用于核对 `CustomItemService`、`InventoryHelper`、`InventoryController.OpenRandomLootContainer`、客户端 `SingleUseContainer` / `BaseItemContextInteractions` / `ItemUiContext` / `TradingGridView` / `ItemSorter` 的实际签名与行为；这些内容仅用于接口核验。

## 许可证

[MIT License](LICENSE) © 2026 WS-CatGirl（路边一只萝莉控芙芙）
