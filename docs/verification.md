# 验证与验收

> 本文档记录已完成的离线检查、核心规则自动化测试、尚未在游戏内验证的项目，以及需要由你本人执行的游戏内验收清单。
>
> 相关文档：[配置与商品规则](configuration.md) · [兼容性](compatibility.md) · [主 README](../README.md)

[English](en/verification.md)

## 已做的离线检查

- `dotnet build .\FurinaTrader.Server.csproj -c Release`：成功，0 警告 0 错误。
- `dotnet build .\FurinaTrader.Client.csproj -c Release`：成功，0 警告 0 错误。
- `dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release`：6 项核心规则测试通过（配置解析与 `enable_mode_items` 绑定、定价回退与四舍五入、四类商人归类、`catalog.json` 拓扑完整性、241 把钥匙唯一性、SICC 回滚条件）。
- `python .\tools\check_catalog.py`：通过；在临时目录重新生成 `catalog.json` / `sicc-keys.json`，与 `Server\Data` 中的提交版本做 JSON 语义比较，不覆盖工作区数据。
- 用 Python 将 `Server\Data\catalog.json` 与本机 4.1.6 的基准数据逐项核对：
  - 4469 个候选根商品与「`_type=Item` 且 prefab 路径非空」集合完全一致；
  - 每个节点模板存在、父子索引拓扑正确、节点 `basePrice` 与基准价格回退规则一致；
  - 4113 个原本可完整定价的根商品含 5979 条记录；全部 4469 个根商品含 6340 条记录；354 个单根候选和 5 个复合预设子件节点缺价（应用 `fallbackPrice` 后全部 4469 个根、6340 条记录可上架，加 SICC 后共 4470 个根商品、6341 条物品记录）；
  - 7 个护甲根补入的 20 个锁定插板子件与 213 个弹药包补入的 213 个弹药子件（共 233 个节点）全部有基准价，父索引与槽位正确；
  - 241 把钥匙无重复且与 Key 类后代集合一致；自定义 SICC 模板 ID、四位商人 ID 与基准数据无冲突；四个商人 ID 唯一；
  - 按父链归类后，基准根报价 / 物品记录分别为：洛茜 243 / 243、芙宁娜 2169 / 3215、凯伊 413 / 626、刻俄柏 1645 / 2257。
- 使用构建出的 `FurinaTrader.Server.dll` 离线调用 `JsonSerializer.Deserialize<ModConfig>`：仓库随包 `config.jsonc` 解析为 `enable_mode_items=False`；本机安装目录中已改为 `true` 的配置解析为 `enable_mode_items=True`。这验证了 `[JsonPropertyName("enable_mode_items")]` 的修复（旧代码没有该 attribute，导致该字段从未绑定，日志仍会打印 false）。
- 客户端 IL 核对：`TradingGridView.ApplyFilter` 在调用 `ItemSorter.Sort(IEnumerable<Item>)` 后紧接 `stloc.0`；Transpiler 在调用后插入的 `PinSiccFirst(List<Item>)` 调用保持栈平衡。旧的 `TraderDealScreen.PrepareTraderGrid` Postfix 即使改变了该方法的返回值，也会被 `ApplyFilter` 里的二次 `ItemSorter.Sort` 覆盖，因此已改为在 `ApplyFilter` 内固定。
- **回购覆盖（本轮新增）**：对基准目录逐节点验证，加入 `CompoundItem` 与 `Flyer` 后，4469 个根报价的全部节点均命中四位商人的 `items_buy.category`（此前 4304 / 4469）；自定义全钥匙 SICC 的父链 `RandomLootContainer → SearchableItem → CompoundItem → Item` 也在类别内。四个 `traders\*.json` 的 `items_buy.category` 均为 38 个且无重复，`items_buy_prohibited` 为空，四级 `buy_price_coef` 均为 50。
- **回购供给价补丁（本轮新增）**：核对 `TraderController.GetItemPrices` 把共享的 `GetAllStaticPrices()` 字典直接赋给响应的 `Prices`，所以后置补丁只在复制出的字典里补值，不修改共享缓存或 `CurrencyCourses`；只对四个自定义商人 ID 生效，只填缺失或 ≤ 0 的条目，且不使用 `priceOverrides` / `priceMultiplier`。基准数据有 359 个目录节点的 handbook 价缺失/为 0，补丁候选集合覆盖目录全部节点和自定义 SICC。
- **跳蚤市场卖家注册（本轮新增）**：核对 SPT 4.1.6 的 `RagfairHelper.GetDisplayableAssorts`、`RagfairServer.RefreshTraderOffers` 与 `RagfairOfferGenerator.GenerateFleaOffersForTrader`，跳蚤市场只处理 `RagfairConfig.Traders` 中登记的商人。本模组加载时机为 `OnLoadOrder.TraderRegistration + 99999`（399999），早于 `RagfairCallbacks` 的 `TypePriority = 900000`（`OnLoadAsync → ragfairServer.Load()`）；因此在四位商人注册完成后写入其 ID 即可让 SPT 在启动和补货时生成交易商跳蚤报价。未修改 `ragfair.json`；用户侧实机确认见下。
- 未复制游戏 DLL；默认 `bin\Release\` 仅包含自建产物与 `Data\`。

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

## 游戏内验收清单（由你本人操作）

1. 启动前确认备份和安装路径正确。启动游戏后，在服务端日志里搜索 `[Furina-Trader]`：应看到 `Config loaded: enabled=true, enable_mode_items=true`（安装配置已启用实时模式）、`Catalogue mode: runtime`、`Assort summary (runtime)`、四条 `Registered trader <key>` 和 `Registered traders=4`，以及 `perTrader=[rossi=…, furina=…, kei=…, ceobo=…]`。不应出现 `Fatal error`。BepInEx 日志里应有插件加载信息。
2. 打开商人列表，应看到四位新商人「洛茜 (Rossi)」「芙宁娜 (Furina)」「凯伊 (Kei)」「刻俄柏 (Ceobo)」（显示名与头像各自独立，简介按语言显示）。默认情况下基准四商人根报价约为 243 / 2169 / 413 / 1645（实时模式会随已加载模组变化）。
3. 打开「洛茜 (Rossi)」：应看到钥匙、原版 SICC 和自定义「全钥匙 SICC」；默认列表首项应是全钥匙 SICC（若使用游戏内搜索/筛选，结果中包含它时仍应置顶）。检查原版 SICC 也在洛茜处，而刻俄柏处不出现它。
4. 抽查「芙宁娜 (Furina)」：一把带配件的枪（应有配件与弹匣内弹药）。抽查「凯伊 (Kei)」：弹药包（例如 `ammo_box_556x45_xx_m193ball` 应含整组弹药）与单种子弹。抽查「刻俄柏 (Ceobo)」：带插板的护甲或头盔（例如补全插板的 `item_equipment_helmet_6b47covered_winter`）以及以前缺价的 `endlessBackpack`（现在按 `fallbackPrice` 参与定价）。
5. 验证实时扫描：确认日志显示 `Catalogue mode: runtime`，`Assort summary (runtime)` 的 `perTrader` 与根数已随已加载模组变化；检查其他模组在扫描前注册的物品是否出现在对应类别商人处（不能归类到特定父链的会归刻俄柏）。之前 `enable_mode_items=true` 没有生效的问题应由本条验证。
6. **回购验证（本轮新增）**：打开任意一位商人，用原生出售流程把一个以前不能卖的 `CompoundItem` 或传单类物品（例如任意容器/箱子或 `Flyer` 后代）卖出；再试一个没有 handbook 正价的物品，如 `endlessBackpack`（`56e294cdd2720b603a8b4575`）或买来的全钥匙 SICC。应看到报价并按 `floor(fallbackPrice × 50%)` 成交（默认 15000 卢布；全钥匙 SICC 同）；有 handbook 正价的物品仍按 handbook × 50% 报价。改 `priceOverrides` / `priceMultiplier` 不应改变卖价；耐久耗尽或带散件的容器仍不能卖。服务端日志应出现 `Sell-price fallback patch installed: ...`。
7. 用足够卢布购买洛茜的全钥匙 SICC（默认倍率 1.0 时为 1,759,720 卢布）；进入仓库后右键应出现「拆开」且没有「打开」。战局内不应出现拆开选项。点击「拆开」→ 应弹出二次确认；取消后 SICC 仍在、没有新增钥匙。
8. 在仓库有足够空间时确认：应收到 241 把钥匙（包括 3 把任务钥匙与 14 张钥匙卡，以及 1×2 的 `item_key_labyrinth_torch`）；所有钥匙均非 FiR；重复已有的钥匙也会补发；SICC 消失。
9. 占满仓库后再买一个 SICC 并尝试拆开：应提示空间不足，没有新增任何钥匙，SICC 仍在；腾出空间后可再次成功拆开。
10. 修改 `Data\config.jsonc` 测试 `fallbackPrice`（例如改成 12345）、`priceOverrides`、`stockOverrides`、`excludedTemplates`；重启后确认生效、日志有统计。把 `enable_mode_items` 改为 `false` 确认日志显示 bundled 模式；把 `enabled` 改为 `false` 后确认四位商人与 SICC 都不再出现。最后恢复期望配置。
11. 卸载测试：移走两个安装目录后重启，确认临时模板与四位商人不再存在（不会改玩家存档或基准数据）。
12. **跳蚤市场验证（本轮新增）**：先确认 SPT 的 `ragfair.json` 中 `dynamic.blacklist.traderItems` 为 `false`（本模组依赖此值；若为 `true`，SPT 会按 `CanSellOnRagfair` 暂不生成部分交易商报价）。进入藏身处后按物品搜索此前找不到的 BlackDivison 夜视仪或其他模组 / 原版物品，应看到对应卖家的交易商报价；可再抽查各商人的商品，以及在 `dynamic.blacklist.traderItems=false` 的前提下跳蚤禁售品与全钥匙 SICC 的报价。服务端日志应出现 `Flea market: seller IDs active in RagfairConfig.Traders:`，并在同一行列出 `rossi=…`、`furina=…`、`kei=…`、`ceobo=…`。试着购买一笔报价确认能正常发货；若某种商品未出现，先检查该开关以及日志里是否有 `ragfair-no_trader_assorts_cant_generate_flea_offers` 或含 `flea` 的 warning。
