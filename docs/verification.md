# 验证与验收

> 本文档记录已完成的离线检查、核心规则自动化测试、尚未在游戏内验证的项目，以及需要由你本人执行的游戏内验收清单。
>
> 相关文档：[配置与商品规则](configuration.md) · [兼容性](compatibility.md) · [主 README](../README.md)

[English](en/verification.md)

## 已做的离线检查

- `dotnet build .\FurinaTrader.Server.csproj -c Release`：成功，0 警告 0 错误。
- `dotnet build .\FurinaTrader.Client.csproj -c Release`：成功，0 警告 0 错误。
- `dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release`：12 项核心规则测试通过（配置解析与 `enable_mode_items` 绑定、定价回退与四舍五入、四类商人归类、`catalog.json` 拓扑完整性、241 把钥匙唯一性、SICC 回滚条件，以及 `feat/first-contact` 新增的 First Contact 触发边界与目标/奖励两项；后者覆盖 12 个 Boss 角色名单、`bossGluhar` 角色大小写不敏感且不按名字兜底、随从/同名非 Boss 不解锁、`IsFirearmTemplate` 对 `Item` 类型与 `WeapClass` 的判定等；再加 `feat/trust-takes-time` 的 4 项 Trust Takes Time 测试，覆盖确定性 ID、来源差分触发边界、手交资格及已交数量上限、`AllowHandover` 的 FiR 净来源证明边界）。
- `python .\tools\check_catalog.py`：通过；在临时目录重新生成 `catalog.json` / `sicc-keys.json`，与 `Server\Data` 中的提交版本做 JSON 语义比较，不覆盖工作区数据。
- 用 Python 将 `Server\Data\catalog.json` 与本机 4.1.6 的基准数据逐项核对：
  - 4469 个候选根商品与「`_type=Item` 且 prefab 路径非空」集合完全一致；
  - 每个节点模板存在、父子索引拓扑正确、节点 `basePrice` 与基准价格回退规则一致；
  - 4113 个原本可完整定价的根商品含 5979 条记录；全部 4469 个根商品含 6340 条记录；354 个单根候选和 5 个复合预设子件节点缺价（应用 `fallbackPrice` 后全部 4469 个根、6340 条记录可上架，加 SICC 后共 4470 个根商品、6341 条物品记录）；
  - 7 个护甲根补入的 20 个锁定插板子件与 213 个弹药包补入的 213 个弹药子件（共 233 个节点）全部有基准价，父索引与槽位正确；
  - 241 把钥匙无重复且与 Key 类后代集合一致；自定义 SICC 模板 ID、四位商人 ID 与基准数据无冲突；四个商人 ID 唯一；
  - 按父链归类后，基准根报价 / 物品记录分别为：洛茜 243 / 243、芙宁娜 2169 / 3215、陈千语（技术键 `kei`）413 / 626、刻俄柏 1645 / 2257。
- 使用构建出的 `FurinaTrader.Server.dll` 离线调用 `JsonSerializer.Deserialize<ModConfig>`：仓库随包 `config.jsonc` 解析为 `enable_mode_items=False`；本机安装目录中已改为 `true` 的配置解析为 `enable_mode_items=True`。这验证了 `[JsonPropertyName("enable_mode_items")]` 的修复（旧代码没有该 attribute，导致该字段从未绑定，日志仍会打印 false）。
- 客户端 IL 核对：`TradingGridView.ApplyFilter` 在调用 `ItemSorter.Sort(IEnumerable<Item>)` 后紧接 `stloc.0`；Transpiler 在调用后插入的 `PinSiccFirst(List<Item>)` 调用保持栈平衡。旧的 `TraderDealScreen.PrepareTraderGrid` Postfix 即使改变了该方法的返回值，也会被 `ApplyFilter` 里的二次 `ItemSorter.Sort` 覆盖，因此已改为在 `ApplyFilter` 内固定。
- **回购覆盖（本轮新增）**：对基准目录逐节点验证，加入 `CompoundItem` 与 `Flyer` 后，4469 个根报价的全部节点均命中四位商人的 `items_buy.category`（此前 4304 / 4469）；自定义全钥匙 SICC 的父链 `RandomLootContainer → SearchableItem → CompoundItem → Item` 也在类别内。四个 `traders\*.json` 的 `items_buy.category` 均为 38 个且无重复，`items_buy_prohibited` 为空，四级 `buy_price_coef` 均为 50。
- **回购供给价补丁（本轮新增）**：核对 `TraderController.GetItemPrices` 把共享的 `GetAllStaticPrices()` 字典直接赋给响应的 `Prices`，所以后置补丁只在复制出的字典里补值，不修改共享缓存或 `CurrencyCourses`；只对四个自定义商人 ID 生效，只填缺失或 ≤ 0 的条目，且不使用 `priceOverrides` / `priceMultiplier`。基准数据有 359 个目录节点的 handbook 价缺失/为 0，补丁候选集合覆盖目录全部节点和自定义 SICC。
- **跳蚤市场卖家注册（本轮新增）**：核对 SPT 4.1.6 的 `RagfairHelper.GetDisplayableAssorts`、`RagfairServer.RefreshTraderOffers` 与 `RagfairOfferGenerator.GenerateFleaOffersForTrader`，跳蚤市场只处理 `RagfairConfig.Traders` 中登记的商人。本模组加载时机为 `OnLoadOrder.TraderRegistration + 99999`（399999），早于 `RagfairCallbacks` 的 `TypePriority = 900000`（`OnLoadAsync → ragfairServer.Load()`）；因此在四位商人注册完成后写入其 ID 即可让 SPT 在启动和补货时生成交易商跳蚤报价。未修改 `ragfair.json`；用户侧实机确认见下。
- **First Contact 独立审查（`feat/first-contact`，离线，未实机）**：审查者用 ilspycmd 反编译本机 SPT 4.1.6 服务端与客户端 `Assembly-CSharp.dll`，逐项核对：
  - 触发签名：`LocationLifecycleService.HandlePostRaidPmc(MongoId, SptProfile, PmcData, bool, bool, bool, EndLocalRaidRequestData, string)` 的 8 个参数与 `FirstContactTriggerPatch` 的 `__args[0]/[1]/[6]/[7]` 对应一致；PMC 路径调用后才执行 `SaveProfileAsync`，因此后缀里的解锁会随本次结算写入存档。`ExitStatus` 枚举为 `SURVIVED=0, KILLED=1, LEFT=2, RUNNER=3, MISSINGINACTION=4, TRANSIT=5`，规则里的 0/3/5 与已批准口径一致。
  - 可见性：`QuestHelper.GetClientQuests` 只检查 `pmcProfile.TradersInfo.ContainsKey(quest.TraderId)`，并不检查 `TraderInfo.Unlocked`；所以 `FirstContactVisibilityPatch` 的 `ref __result` 过滤是必需的，且只过滤四位自建商人在未解锁时的任务。`QuestHelper.CompleteQuest` 内部也会调用 `GetClientQuests`，此时芙宁娜已解锁，后缀无副作用。
  - 解锁与奖励：`TraderHelper.ResetTrader` 以 `trader.Base.UnlockedByDefault` 初始化 `TraderInfo.Unlocked`（缺失条目时先创建），`SetTraderUnlockedState` 只改 `Unlocked`；`RewardHelper.ApplyRewards` 的 `TraderUnlock` 分支同样调用 `SetTraderUnlockedState(reward.Target, true, profileId)`，`Experience`/`TraderStanding` 走原生 `AddExperienceToPmc`、`AddStandingToTrader`。`UnlockedByDefault=false` 只影响新档或缺失条目，旧档已有的 `Unlocked=true` 不会被重置（因此需要新档）。**后续修订后，《初次联系》成功奖励中已不再包含 `TraderUnlock`；这里的原生分支仅用于说明 SPT 机制。**
  - 任务结构：客户端 `ConditionCounterCreator` 从 `counter.conditions` 反序列化子条件；`ConditionKills : ConditionHit` 的 `target`、`savageRole`、`weapon` 等缺省字段在 `ConditionHitProgressChecker.Test` 中全部有空引用保护（空则跳过该项过滤），因此 Kills 条件省略空数组不会导致异常；`weapon` 语义是武器模板 ID 集合（与 `FirstContactService.CollectFirearms` 扫描 `_type=Item` 且 `WeapClass` 非空的模板一致），`savageRole` 对应受害者 `Role`。
  - Boss 角色：客户端 `VictimStats.Role` 为 `WildSpawnType` 枚举，成员名与规则里的 12 个角色一致（`bossGluhar` 等，另可见 `bossTagillaAgro`/`bossKillaAgro` 活动变体不在已批准名单内）；SPT 的 `Victims` 仅用于原生 `SendVictimResponse`，服务端随后以 `request.Results.Profile.Stats.Eft` 整体覆盖 `pmcData.Stats.Eft`。
  - 审查中提出的边界：`FirstContactRules.IsGlukhar` 初版按 `Role` 或 `Name`（`Glukhar`/`格鲁哈尔`）兜底匹配，理论上同名非 Boss 受害者可能在成功撤离时误解锁；已由队长改为只认 `Role=bossGluhar` 并补了同名非 Boss 用例，本记录基于修改后的最新字节复跑。
- 未复制游戏 DLL；默认 `bin\Release\` 仅包含自建产物与 `Data\`。
- **陈千语显示资料迁移（本轮新增）**：核对 `Server/TraderDefinitions.cs` 的中英文显示名与 `Server/Data/traders/kei.json` 的 `name`/`surname`/`nickname` 均为 `陈千语 (Chen Qianyu)`；`Server/LocalizationTexts.cs` 为 `ch`/`zh` 提供中文叙事简介、其余语言提供英文简介，芙宁娜与陈千语使用叙事简介，洛茜与刻俄柏保留类别占位文本。头像由用户提供的 622×822 RGBA PNG 裁剪为上方 622×622 方形并缩放为 512×512 RGB JPEG（71,074 字节，SHA-256 `896181d9b8d6e170f14cadeda55f5750a9cfbbb9c0eb9bdb6fa185aa9340ed30`），覆盖 `Server/Data/avatars/kei.jpg`，来源与授权记录在 `THIRD_PARTY_NOTICES.md`。商人 ID `60cbe772fe891e0c2ad159c7`、内部枚举 `TraderKind.Kei`、数据键与文件名 `kei`、展示名格式、配置字段、目录/定价/库存/回购规则均未改动；该迁移本身不改变任务奖励目标，随后按用户新要求取消《初次联系》完成时的新商人解锁，成功奖励中的 `TraderUnlock` 已移除。
- **本地部署记录（本轮新增，2026-12-21）**：取得用户明确授权后，先为 `E:\Escape From Takov\SPT_Runtime\user\mods\Furina-Trader` 与 `E:\Escape From Takov\BepInEx\plugins\Furina-Trader` 的 13 个文件逐一计算 SHA-256 并备份到 `E:\Escape From Takov\work\backup\Furina-Trader-first-contact-chen-20261221-122901`（附 `backup-manifest.sha256`）。仅复制 Release 的 `FurinaTrader.Server.dll`、`Data/avatars/kei.jpg`、`Data/traders/kei.json` 与 `FurinaTrader.Client.dll` 四个文件；复制后源/目标哈希一致，其余已安装文件未变，安装目录 `Data/config.jsonc` 的哈希保持不变，仍为 `enabled=true`、`enable_mode_items=true`（没有用仓库默认配置覆盖用户运行配置）。部署后开发者没有启动游戏或服务端；实际结果仍由用户按下方清单反馈。**该记录对应移除完成解锁之前的旧构建；2026-12-21 取消完成解锁的修订只做了离线验证，尚未重新部署。**
- **主线 01 取消完成解锁（2026-12-21 修订）**：按用户要求，`Server/FirstContactService.cs` 已从成功奖励中移除 `TraderUnlock`（原奖励 ID 230）以及不再使用的陈千语商人 ID 字段，并同步成功注册日志（明确写出 `success rewards include no TraderUnlock; completing it unlocks no other trader`）与 README/规格/验收文档。成功奖励仍为 150,000 卢布、2500 EXP、芙宁娜声望 +0.02、AFAK ×3、Propital ×3；芙宁娜的触发解锁不变。复核结果：`git diff --check` 通过；`dotnet build .\FurinaTrader.Server.csproj -c Release` 为 0 warning / 0 error，`dotnet build .\FurinaTrader.Client.csproj -c Release` 为 0 warning / 0 error；`dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release` 为 8 passed / 0 failed；`python .\tools\check_catalog.py` 通过；源码检索确认 `Server/FirstContactService.cs` 中已无 `TraderUnlock` 奖励构造或 `ChenId` 引用。该修订尚未部署到本机游戏目录，未做实机验证。
- **主线 02《信任是需要时间的-01》离线实现与独立复核（`feat/trust-takes-time` 分支，2026-12-21）**：实现 `Server/TrustTakesTimeRules.cs`、`TrustTakesTimeTexts.cs`、`TrustTakesTimeStore.cs`、`TrustTakesTimeService.cs`、`TrustTakesTimePatches.cs`，并扩展启动/补丁加载。离线测试 12 passed / 0 failed，服务端与客户端 Release 构建均 0 warning / 0 error，`python .\tools\check_catalog.py` 通过。独立离线复核确认：任务与条件/计数器/奖励 ID 是确定性 24 位 hex，重启后稳定；前置为《初次联系》原生 `Success`；任务 02 仅由可见性补丁在主线 01 完成后返回；来源侧车位于 `SPT_Runtime\user\profileData\<profileId>\furina-trader-trust-takes-time.json`，批量写入使用临时文件与移动且只在该次结算的异常保护内写入；手交前校验模板、库存、堆叠、FiR、累计来源与已交上限，只允许原生 `HandoverQuest` 在 `cumulativeQualified - alreadyHanded >= requested` 时继续；成功撤离/跑离/转场后的海关 FiR 净增量才累加；三个 Harmony 目标签名与本机 SPT 4.1.6 一致，每个钩子单独 try/catch，补丁失败则跳过任务 02 注册且不影响既有功能。审查曾指出拒绝响应仅含 `Warnings`、可能缺少原生 `profileChanges`；已改为通过 `EventOutputHolder.GetOutput` 与 `HttpResponseUtil.AppendErrorToOutput` 构造错误响应并复跑服务端验证。该分支尚未部署、未开启服务端或客户端、未做实机验证。

## 尚未验证（必须由你本人在游戏内确认）

- 开发者没有启动游戏、启动器或 SPT 服务端做运行时测试，也没有做过游戏内购买、拆开、仓库检查。
- 用户侧运行记录（2026-12-19 本地时间）：修复 `QuestAssort` 键大小写后，单商人版本服务端启动成功；日志显示客户端已请求该商人的头像与报价 `getTraderAssort/50a657066b26143f24f86f09`。购买、拆开、仓库检查仍未验证。
- 用户侧运行记录（2026-12-20 凌晨，四商人构建 `51ba686`）：用户已确认四位商人出现、可正常打开，且全钥匙 SICC 位于洛茜默认报价列表首位。
- 用户侧运行记录（2026-12-20 下午，跳蚤卖家构建 `b325054`）：用户确认跳蚤市场已出现此前找不到的 BlackDivison 夜视仪等模组物品。开发者只读核对了本地 15:52 的服务端启动日志：`Catalogue mode: runtime`、四位商人注册、`Flea market: registered 4 traders as sellers via RagfairConfig.Traders`，且没有 `ragfair`/`flea` 相关 warning 或 error。**尚未逐项确认每位商人、跳蚤禁售品与全钥匙 SICC 的跳蚤报价，也未验证跳蚤购买后的发货。**
- 38 类回购覆盖、供给价回退补丁、`enable_mode_items` 的基准/实时切换、`enabled` 总开关、`fallbackPrice` 与各类 overrides 仍需要按下方清单在游戏内逐项验证；开发者只做了离线/日志/代码路径核对。
- `config.jsonc` 的注释/尾随逗号容错已在离线反序列化中验证；游戏运行时是否使用同一解析器仍可由实机日志确认（新日志应出现 `enable_mode_items=true` 且 `Catalogue mode: runtime`）。
- 客户端 Harmony 补丁的其它交互（确认窗口、取消、错误后回退的提示、SICC 被消耗后的 UI 更新）尚未收到实机确认；`TradingGridView.ApplyFilter` 的首位排序已由用户在四商人构建上确认。
- 与服务端、客户端和 `BlueheadsAIOTrader` 的完整运行时共存未验证；用户侧旧版日志显示两者在同一次启动中均加载成功，但四商人版本与购买/拆开等交互未专门测试。
- 高负载下 4470 个根商品的商人界面加载/滚动性能未测试。
- `RagfairConfig.Traders` 已有相同 ID 时只写 warning 并保留原值、成功日志列出四个 ID，以及跳蚤前提说明，属于 2026-12-20 的收尾改动；这些日志与文档调整尚未在游戏内重测，注册逻辑本身未改。
- **First Contact 全部运行时行为均未游戏内验证**：新档四位商人实际显示为锁定、`QuestHelper.GetClientQuests` 过滤后客户端不报错、跳蚤市场/直接交易对锁定商人的表现、储备站击杀格鲁哈尔后 `SURVIVED`/`RUNNER`/`TRANSIT` 是否解锁而阵亡/MIA/`LEFT` 不解锁、`Victims` 是否为当次战局列表（审查中未能从客户端反编译确认它是否跨战局累积；若累积，旧战局里的 `bossGluhar` 可能在之后的成功撤离中被再次计入）、12 个 Boss 角色与 164 个枪械模板是否与客户端实际命中/击杀统计口径一致、10 Scav/10 PMC/1 Boss 三段进度是否正常累加并在完成时自动发奖、**完成《初次联系》后只应发奖且不解锁任何新商人**、中英文文本在任务面板的实际显示、完成/重载后的持久化，以及陈千语新显示名、叙事简介和裁剪头像在商人/任务界面中的实际显示和资源加载，都需要用户本人实机确认。
- **《信任是需要时间的-01》全部运行时行为均未游戏内验证**：三个 Trust Takes Time 补丁是否实际安装并生效；《初次联系》完成前任务 02 是否隐藏、完成后是否出现且不自动接取；海关 FiR 净增量是否在 `SURVIVED`/`RUNNER`/`TRANSIT` 后写入侧车并在重登、重启后保留；带入已有 FiR 物资未带回、或堆叠/拆分是否导致少计；原生任务面板是否接受该嵌套击杀条件并正确累计 Scav 20、PMC 15、Glukhar 2（仅储备站、仅枪械、接取后）；分批手交与拒绝（数量不足、非 FiR、模板不符、来源不足）时客户端提示与物品保留（尤其新改的原生错误响应形状）；首次奖励仅发一次、陈千语解锁生效、主线 01 仍不解锁任何新商人；服务端实际 CWD 下侧车相对路径与写权限。

## 游戏内验收清单（由你本人操作）

1. 启动前确认备份和安装路径正确。启动游戏后，在服务端日志里搜索 `[Furina-Trader]`：应看到 `Config loaded: enabled=true, enable_mode_items=true`（安装配置已启用实时模式）、`Catalogue mode: runtime`、`Assort summary (runtime)`、四条 `Registered trader <key>` 和 `Registered traders=4`，以及 `perTrader=[rossi=…, furina=…, kei=…, ceobo=…]`。不应出现 `Fatal error`。BepInEx 日志里应有插件加载信息。
2. 打开商人列表，应看到四位新商人「洛茜 (Rossi)」「芙宁娜 (Furina)」「陈千语 (Chen Qianyu)」「刻俄柏 (Ceobo)」（显示名与头像各自独立，简介按语言显示；陈千语沿用 `kei` 记录但应显示新名称、新头像与叙事简介）。默认情况下基准四商人根报价约为 243 / 2169 / 413 / 1645（实时模式会随已加载模组变化）。
3. 打开「洛茜 (Rossi)」：应看到钥匙、原版 SICC 和自定义「全钥匙 SICC」；默认列表首项应是全钥匙 SICC（若使用游戏内搜索/筛选，结果中包含它时仍应置顶）。检查原版 SICC 也在洛茜处，而刻俄柏处不出现它。
4. 抽查「芙宁娜 (Furina)」：一把带配件的枪（应有配件与弹匣内弹药）。抽查「陈千语 (Chen Qianyu)」：弹药包（例如 `ammo_box_556x45_xx_m193ball` 应含整组弹药）与单种子弹，并核对头像与中英文简介。抽查「刻俄柏 (Ceobo)」：带插板的护甲或头盔（例如补全插板的 `item_equipment_helmet_6b47covered_winter`）以及以前缺价的 `endlessBackpack`（现在按 `fallbackPrice` 参与定价）。
5. 验证实时扫描：确认日志显示 `Catalogue mode: runtime`，`Assort summary (runtime)` 的 `perTrader` 与根数已随已加载模组变化；检查其他模组在扫描前注册的物品是否出现在对应类别商人处（不能归类到特定父链的会归刻俄柏）。之前 `enable_mode_items=true` 没有生效的问题应由本条验证。
6. **回购验证（本轮新增）**：打开任意一位商人，用原生出售流程把一个以前不能卖的 `CompoundItem` 或传单类物品（例如任意容器/箱子或 `Flyer` 后代）卖出；再试一个没有 handbook 正价的物品，如 `endlessBackpack`（`56e294cdd2720b603a8b4575`）或买来的全钥匙 SICC。应看到报价并按 `floor(fallbackPrice × 50%)` 成交（默认 15000 卢布；全钥匙 SICC 同）；有 handbook 正价的物品仍按 handbook × 50% 报价。改 `priceOverrides` / `priceMultiplier` 不应改变卖价；耐久耗尽或带散件的容器仍不能卖。服务端日志应出现 `Sell-price fallback patch installed: ...`。
7. 用足够卢布购买洛茜的全钥匙 SICC（默认倍率 1.0 时为 1,759,720 卢布）；进入仓库后右键应出现「拆开」且没有「打开」。战局内不应出现拆开选项。点击「拆开」→ 应弹出二次确认；取消后 SICC 仍在、没有新增钥匙。
8. 在仓库有足够空间时确认：应收到 241 把钥匙（包括 3 把任务钥匙与 14 张钥匙卡，以及 1×2 的 `item_key_labyrinth_torch`）；所有钥匙均非 FiR；重复已有的钥匙也会补发；SICC 消失。
9. 占满仓库后再买一个 SICC 并尝试拆开：应提示空间不足，没有新增任何钥匙，SICC 仍在；腾出空间后可再次成功拆开。
10. 修改 `Data\config.jsonc` 测试 `fallbackPrice`（例如改成 12345）、`priceOverrides`、`stockOverrides`、`excludedTemplates`；重启后确认生效、日志有统计。把 `enable_mode_items` 改为 `false` 确认日志显示 bundled 模式；把 `enabled` 改为 `false` 后确认四位商人与 SICC 都不再出现。最后恢复期望配置。
11. 卸载测试：移走两个安装目录后重启，确认临时模板与四位商人不再存在（不会改玩家存档或基准数据）。
12. **跳蚤市场验证（本轮新增）**：先确认 SPT 的 `ragfair.json` 中 `dynamic.blacklist.traderItems` 为 `false`（本模组依赖此值；若为 `true`，SPT 会按 `CanSellOnRagfair` 暂不生成部分交易商报价）。进入藏身处后按物品搜索此前找不到的 BlackDivison 夜视仪或其他模组 / 原版物品，应看到对应卖家的交易商报价；可再抽查各商人的商品，以及在 `dynamic.blacklist.traderItems=false` 的前提下跳蚤禁售品与全钥匙 SICC 的报价。服务端日志应出现 `Flea market: seller IDs active in RagfairConfig.Traders:`，并在同一行列出 `rossi=…`、`furina=…`、`kei=…`、`ceobo=…`。试着购买一笔报价确认能正常发货；若某种商品未出现，先检查该开关以及日志里是否有 `ragfair-no_trader_assorts_cant_generate_flea_offers` 或含 `flea` 的 warning。

### 主线任务 02《信任是需要时间的-01》实机验收（`feat/trust-takes-time`，最新构建尚未部署；由你本人操作）

1. 取得部署授权并备份后，把 `feat/trust-takes-time` 最新 Release 构建部署到本机；启动后服务端日志应有任务 02 注册与三个 Trust Takes Time 补丁安装成功记录。若任一补丁降级，任务 02 应跳过，但既有商人、报价与 First Contact 仍可继续加载；请把日志交给开发者。开发者未启动游戏或服务端。
2. 用**新档**（不要复用旧档；测试后可按你的测试模板重置）完成主线 01，确认只有芙宁娜解锁、陈千语仍锁定；此时芙宁娜应出现任务 02 可接取且不会自动接取。主线 01 未完成时任务 02 不应出现。
3. 接取后，在**储备站**用任意 `WeapClass` 枪械击杀 Scav 20、PMC 15、Glukhar 2。检查跨多个战局、重登后进度保留；手雷/近战/拳头、其他地图、接取前及 Scav 阵营进入的击杀不应计入；Glukhar 仅限常规 `bossGluhar`。
4. 在**海关**亲自找到并成功带出 FiR 的 0.6L 瓶装水 ×3、一包糖 ×3、炼乳罐头 ×2。购买的、非 FiR 的、接取前已有且带入未带回的，均不应凭空带来来源进度；来源按每次成功结算后的 FiR 净增量统计，可能因带入旧 FiR 未带回而少计，但不应多计。跨战局与重登后应保留已确认的合格数量。
5. 尝试分批交付（例如先交 1 瓶水）并确认剩余数量、原生任务条件计数与重登后状态；再尝试少交/多交、非 FiR、错误模板或来源不足的交付，应收到可读的错误提示，物品不被消耗，条件进度不增加。之后交齐物资并完成击杀目标；若游戏内条件未走到可完成，请记录任务面板、`Furina-Trader` 日志和 `profileData\<profileId>\furina-trader-trust-takes-time.json` 内容（只读，不要公开或上传整个存档）。
6. 首次交付/完成应一次性发放 **300,000 卢布、4,000 EXP、芙宁娜声望 +0.03、Grizzly 急救包 ×2、eTG-change 注射器 ×2**，并解锁陈千语记录（显示名、简介、头像沿用以迁移资料）；退出重进后确认奖励不重复且陈千语可正常打开。记录任何不符项。

### First Contact 与陈千语显示迁移实机验收（取消完成解锁的最新修订尚未重新部署；需先取得部署授权并更新本机构建，再用新档并备份旧档）

1. 上轮构建已备份并替换两个模组安装目录中的四个文件，但**没有操作玩家存档**；本轮取消完成解锁的修订尚未重新部署。待用户明确授权并部署最新构建后，请自行确认已保留 `profile` 备份，仅用**新建**的 PMC 档案进入藏身处。服务端日志应出现 First Contact 模板注册成功以及两条补丁安装成功（相关日志名含 `first-contact raid trigger patch` 与 `first-contact visibility patch`）的记录，不应出现 `Fatal error`。若看到补丁降级 warning 或未注册 warning，则对应部分的 First Contact 不会生效，需把日志交给开发者。
2. 新档打开商人列表：四位商人（洛茜、芙宁娜、陈千语、刻俄柏）应处于锁定/不可交易状态，不显示可接任务；用旧档测试时应记录旧档四位商人仍解锁这一预期行为（旧档可直接查看陈千语的新显示名、简介与头像，因为显示资料迁移不按存档区分），不要据此判断新档逻辑。
3. 在储备站击杀格鲁哈尔（`bossGluhar`）后阵亡或 MIA：芙宁娜应保持锁定、`《初次联系》`不可见。再尝试在其它地图击杀格鲁哈尔并成功撤离：同样不解锁。
4. 在储备站击杀格鲁哈尔并正常撤离（可再分别验证跑离与转场）：回到藏身处后芙宁娜应解锁并可打开，任务栏出现可接取的《初次联系》，不会自动接取。仅击杀格鲁哈尔的随从（`followerGluhar*`）不应解锁。
5. 接取任务后核对目标：击杀 10 名 Scav、10 名 PMC、1 名常规 Boss（仅枪械类武器计数；手雷/近战击杀与 Boss 活动变体不计，随从/邪教徒不计入 Boss 目标）。确认三段进度随击杀增长，且未接取任务的击杀不计入。
6. 完成并交付《初次联系》：应只发放一次奖励——150,000 卢布、2500 经验、芙宁娜声望 +0.02、3 个 AFAK、3 个 Propital，**且不解锁陈千语或任何其他新商人**（陈千语、刻俄柏、洛茜仍锁定）。核对陈千语显示新名称、叙事简介与 512×512 新头像，任务中英文文本显示正常；退出重进后任务完成状态与奖励仍保留。若某档曾在旧构建完成任务并解锁了陈千语，那是旧构建的历史状态，不用于判断最新修订。
7. 若某一步与预期不符，请记录当时服务端日志相关行、受害者角色与武器，并保留存档副本；当前版本没有自建调试存档字段，排查以服务端日志和原生存档为准。
