# 配置与商品规则

> 本文档说明 `Data\config.jsonc` 的字段与校验、目录与商品树生成、定价与库存、回购、全钥匙 SICC 细节，以及配置与定价相关的常见问题。
>
> 相关文档：[兼容性](compatibility.md) · [验证与验收](verification.md) · [主 README](../README.md)

[English](en/configuration.md)

## 配置

配置文件：`SPT_Runtime\user\mods\Furina-Trader\Data\config.jsonc`。重建或重新安装时请保留你的修改。文件支持 `//`、`/* */` 注释与尾随逗号，随包默认内容如下：

```jsonc
{
  // Master switch for all four traders. false disables the mod completely:
  // no SICC template, no traders, no offers and no unpack handler are installed.
  "enabled": true,

  // false: sell the bundled SPT 5.0.0 baseline catalogue and baseline prices.
  // true: rebuild the catalogue and prices from the live templates, default
  //       presets and price tables after other mods have loaded. The All-Keys
  //       SICC still grants the fixed baseline set of 268 keys.
  "enable_mode_items": false,

  // Purchase price: base roubles for a node with no priceOverride and no
  // positive price-book/handbook price, applied before priceMultiplier.
  // Sell price: when a catalogue node (or the custom SICC) has no positive
  // handbook price in SPT's static price cache, this value fills that gap in
  // the sell-price response for our traders only. priceOverrides and
  // priceMultiplier never affect sell prices.
  "fallbackPrice": 30000,

  // Multiplies the summed purchase base price of a root item and all of its
  // children. Does not affect what traders pay when buying from the player.
  "priceMultiplier": 1.0,

  // Purchase base prices in roubles before priceMultiplier (template id ->
  // price). Not used for sell prices.
  "priceOverrides": {},

  // Finite root stock (template id -> positive integer). Without an entry a
  // root item is unlimited.
  "stockOverrides": {},

  // Root template ids to keep out of every trader's offers. Does not block
  // buying those templates back from the traders.
  "excludedTemplates": []
}
```

| 字段 | 说明 |
| --- | --- |
| `enabled` | 四位商人的总开关。`false` 时整个模组不加载：不注册任何商人、不添加 SICC 模板、不安装拆开补丁，也不生成报价。 |
| `enable_mode_items` | `false`（默认）使用随包的基准快照，不收录运行期新增内容；`true` 在启动时扫描实时模板/预设/价格表重建目录。详见 [兼容性 → 两种目录模式与模组加载时机](compatibility.md#两种目录模式与模组加载时机)。 |
| `fallbackPrice` | 正数，默认 `30000`。买入时：某节点在 `priceOverrides`、适用价格表与 handbook 中都没有有效正价时，以它作为该节点的基准价；仍参与倍率、四舍五入和最低 1 卢布的限制。回购时：仅当模板（或自定义 SICC）在 SPT 静态 handbook 价格缓存中缺失或 ≤ 0，才把它作为**回购基础价**填入我们四位商人的价格响应副本；不受 `priceOverrides` / `priceMultiplier` 影响。 |
| `priceMultiplier` | 正数，乘到每个根商品的买入基准总价上（默认 `1.0`）。**仅影响买入价，不影响回购报价。** |
| `priceOverrides` | `模板 ID -> 买入基准价`，会先替换该模板在所有商品树里的单价，再参与总价与倍率计算。值必须为正数。基准快照模式只能覆盖基准快照中的模板；实时模式可覆盖扫描时实时模板表中存在的模板。**仅影响买入价，不影响回购报价。** |
| `stockOverrides` | `模板 ID -> 正整数`，覆盖该根商品的有限库存数量；不填为无限库存。 |
| `excludedTemplates` | 不上架的**根商品**模板 ID 列表（对四位商人都生效）；不会阻止它作为其他商品的子物品出现，也不禁止回购该模板。 |

- 配置为严格校验：无效的倍率、未知模板 ID、非正数价格或非正整数库存都会写 warning 并忽略对应项。`priceMultiplier` 或 `fallbackPrice` 非正/非有限时整个模组不加载；`enabled=false` 或配置文件缺失/无法解析时也不会注册任何内容。
- 全钥匙 SICC 的 `priceOverrides` / `stockOverrides` 先查自定义模板 ID `b6f0079070ece11c171acff9`；没有时回退查原版 SICC 模板 ID `5d235bb686f77443f4331278`。排除全钥匙 SICC 必须写自定义模板 ID；原版 SICC 是否上架由原版模板 ID 控制，两者互不影响。
- 启动日志会明确打印 `Config loaded: enabled=true, enable_mode_items=true/false.`，便于确认 JSON 绑定是否生效。要恢复默认值，删除对应覆盖项并重启服务端即可。

## 价格、库存与商品生成规则

### 两种目录模式

- **基准快照模式（`enable_mode_items=false`，默认）**：目录由开发时的脚本按本机 SPT 5.0.0 基准 `items.json`、`prices.json`、`handbook.json`、`globals.json` 生成并随包分发。服务端只读 `Data\catalog.json`，不会扫描其他模组的内容。启动时仍会检查目录内每个节点的模板 ID 是否存在于当前模板表；某根商品所需的模板已被移除时整根跳过并计入 `skippedMissingTemplate`。
- **实时扫描模式（`enable_mode_items=true`）**：服务端在 `OnLoadOrder.TraderRegistration + 99999`（`399999`）的加载时机扫描**当下的** `TemplateTable`、`PresetHelper.GetDefaultPresets()`（默认武器 + 默认装备预设）与实时价格表，然后按相同规则生成商品树，并用同一套 `TraderDefinitions.Classify` 规则把实时根商品分到四位商人。
- 实时扫描的覆盖边界、与其他模组加载时机的交互以及不热更新的限制，见 [兼容性 → 两种目录模式与模组加载时机](compatibility.md#两种目录模式与模组加载时机)。

### 商品树与价格

1. **基础条目**：两种模式都只收录 `_type == "Item"` 且 `_props.Prefab.path` 非空的模板；排除 `_type=Node` 模板、prefab 路径为空的 Item，以及本模组自己的全钥匙 SICC（它在目录外单独生成，归洛茜）。基准快照有 5797 个候选根：全部 5902 个 Item 中，105 个 prefab 路径为空，158 个模板是 Node。
2. **默认预设与补全**：武器使用带 `_encyclopedia` 的默认武器预设；护甲/头盔使用带 `_encyclopedia` 的默认装备预设。其余普通物品按模板生成单个根商品；其中没有默认预设的护甲/头盔，按槽位首个 `locked=true` 过滤器的 `Plate` 补上内置锁定插板（基准数据里 8 个根、27 个子件）；弹药包按第一个堆叠槽的首个过滤器补上整组默认弹种并写入 `StackObjectsCount`（基准数据里 229 个根、229 个子件）。实时模式下，预设来自实时 `PresetHelper`，补全依据实时模板的槽位/过滤器；若某个默认预设结构损坏或引用了不存在的模板，会写 warning 并把该根退回为单根商品（仍会应用可用的补全）。基准目录共 5797 个根候选、8089 条目录记录。
3. **单个节点的有效基准价**（依次取第一个可用值）：
   - `priceOverrides[模板 ID]`（必须为正数）；
   - **基准模式**：`catalog.json` 中该节点的 `basePrice`（生成时按基准 `prices.json` → `handbook.json` 中大于 0 的价格取值）；
   - **实时模式**：实时 `TemplateTable.Prices`（跳蚤价表）中的正价 → 实时 `TemplateTable.Handbook.Items` 中大于 0 的价格；
   - 以上都没有时使用 `fallbackPrice`（默认 `30000`）。
4. **根商品总价** = 该商品树中**所有节点**的有效基准价之和 × `priceMultiplier`，使用四舍五入（`AwayFromZero`）到整数卢布，最低 1 卢布。不会因为缺价而跳过根商品。
5. **库存**：默认根物品 `UnlimitedCount=true`、`StackObjectsCount=9999999`；写了 `stockOverrides` 的根物品改为 `UnlimitedCount=false`、`StackObjectsCount=N`。库存覆盖按根商品模板 ID 生效；商人按 [刷新计时与兼容性](compatibility.md#刷新计时与兼容性) 中的 `UpdateTime` 条目随 SPT 重置补满。
6. **其它**：无按玩家限购字段；货币为卢布；每个 `traders\*.json` 的四个 `loyaltyLevels` 要求均为 0，所有报价的忠诚等级为 1，四个等级初始即满足；每位商人各自写入一条 `UpdateTime`（默认 3600–3600 秒，详见 [刷新计时与兼容性](compatibility.md#刷新计时与兼容性)）。

> 以上是商人→玩家的买入价规则。玩家→商人的回购资格、价格来源和边界见下文 [回购规则（价格与资格）](#回购规则价格与资格)。

基准数据下，所有 5797 个候选根都能上架：5115 个根的全部节点原本就有正价；另有 682 个根（680 个单根候选 + 2 个复合预设）共 682 个节点缺价，使用 `fallbackPrice`。因此默认是 **5797 个物品根商品 + 1 个全钥匙 SICC = 5798 个根商品**，共 **8090 条物品记录**。想避免某些节点使用兜底价，用 `priceOverrides` 为它们补价即可；当前仅 1 个缺价子模板 `67446fdd752be02c220f27b3`。

## 回购规则（价格与资格）

- 四位商人都可以回购。每位商人的 `items_buy.category` 现在有 **43 个基础类**：在原有 38 个（含 `CompoundItem`（`566162e44bdc2d3f298b4573`）和 `Flyer`（`6759673c76e93d8eb20b2080`））基础上，补充 5.0.0 新增的 `QuestItem`（`6a96adbd3d3dd4f0d102a724`）、`Notes`（`67a27459e3515dec4105927b`）、`Tapes`（`6516b0f21e733a595c1016fb`）、`SecretExit`（`6aa06bf4e9b836a3a30e7616`）、`DialogItem`（`684070bd2f743ae53b0b80ec`）；`items_buy_prohibited` 保持为空。按 4.1.6 客户端 `TraderInfo.CanBuyItem` 的祖先类别规则对 5.0.0 基准目录离线统计，**5797 / 5797 个目录根报价的全部节点**命中。自定义全钥匙 SICC 的父链最终也落在 `CompoundItem`，同样可卖；5.0.0 客户端实际判定尚未核对、未实机验证。
- 资格由客户端的 `items_buy` / `items_buy_prohibited` 判定：根物品及其**所有子物品**都必须命中，不能被禁止。`sell_category` / `items_sell` 不参与该客户端路径。`excludedTemplates` 只停止上架，不禁止回购对应模板。
- 回购报价使用客户端原版公式：`floor(静态基础价 × (1 − buy_price_coef / 100))`。四位商人的四个忠诚等级 `buy_price_coef` 都是 `50`，即基准价的 **50% 向下取整**，卢布结算。`priceOverrides`、`priceMultiplier` 及本模组的买入价规则**不影响**卖价。
- 静态基础价来自 SPT 的 handbook 价格缓存（`RagfairPriceService.GetAllStaticPrices()`）。服务端对 `TraderController.GetItemPrices` 安装 Harmony 后置补丁：只对四位商人的响应，将目录节点及自定义 SICC 在 `prices` 中**缺失或 ≤ 0** 的值填为 `fallbackPrice`（默认 30000）。补丁先复制响应里的价格字典再填值，不修改共享缓存、handbook 或其它商人的响应，也不读取 `priceOverrides`。基准数据有 682 个目录节点 handbook 价缺失/为 0，另加自定义 SICC；`enable_mode_items=true` 时同样处理没有 handbook 正价的扫描节点。
- 仍受原版客户端 `PriceCalculator` 的常规限制：耐久低于门槛或耗尽、医疗/食物等资源不足、以及内部装有非槽位散件的容器等异常状态物品不能出售。本模组没有修改客户端这一逻辑，不包含异常状态物品的回购。
- 例如：默认 `fallbackPrice=30000` 时，一个没有 handbook 价的普通目录节点卖价为 `floor(30000 × 50%) = 15000` 卢布；有 handbook 正价的物品用静态手册价计算，而不是 `prices.json`、`priceOverrides` 或我们的买入报价。全钥匙 SICC 也走 `fallbackPrice → 50%`。

## 全钥匙 SICC 细节

- 自定义模板 ID：`b6f0079070ece11c171acff9`；父模板设为 SPT 基准里的 `62f109593b54472778797866`（`RandomLootContainer` 节点）。客户端因此用 `SingleUseContainer` 类构造它，右键菜单才会出现原版「拆开」按钮；它没有普通 SICC 的 5×5 格子，也没有「打开」选项。外观资源仍通过克隆自原版 SICC（`5d235bb686f77443f4331278`）的模板引用。
- 服务端在 `OnLoadOrder.TraderRegistration + 99999`（`399999`）的加载时机注册自定义模板并改写本地化；未修改任何游戏数据文件。该时机可看到其它模组在 Preload/GameCallbacks 阶段注册的内容，且仍早于 SPT 载入玩家存档（`SaveCallbacks`）。
- 服务端 Harmony 前缀接管 `InventoryController.OpenRandomLootContainer`：仅当请求根物品是自定义 SICC 时走本模组逻辑，其他容器原样交回 SPT。
- 流程：校验 → 用 `InventoryHelper.CanPlaceItemsInInventory` 预检仓库空间 → `AddItemsToStash`（`FoundInRaid=false`、`UseSortingTable=false`）逐把加入 268 把钥匙 → 确认无 warning 且新增数量、模板集合完全匹配 → `RemoveItem` 消耗 SICC。
- 若仓库空间不足：不会调用加物品逻辑，返回错误并保留 SICC。若加入过程中出现 warning 或校验失败：按新增物品 ID 差集回滚仓库及响应里的 `NewItems`，保留 SICC。
- 客户端仅对自定义 SICC 拦截「拆开」：非战局中先显示确认窗口（当前客户端仍为未迁移的 4.1.6 文案，原文说明 241 把钥匙、全部不 FiR、不去重、SICC 会被消耗、空间不足会整单取消；阶段 3 客户端迁移时需同步为 268 把，含 30 张 keycard，旧任务钥匙归入 QuestItem 的口径待确认）；取消则不发送请求。确认后调用原版 `ItemUiContext.UnpackItem`，服务端返回失败时再显示错误窗口。客户端还通过 `TradingGridView.ApplyFilter` 的 Transpiler 在最终排序后把自定义 SICC 固定到默认报价视图首位；当前过滤结果里没有它时不改动顺序。
- 268 把钥匙来自随包的 `Data\sicc-keys.json`（5.0.0 基准 Key 类后代快照；旧版 3 把 `item_quest_key_*` 已归入 `QuestItem`、另 1 把原 Key 后代在 5.0.0 归入 `Jewelry`，均不在当前快照中，是否补入待确认），不随 `enable_mode_items=true` 的实时目录扫描改变。
- 「只在非战局可拆」由客户端入口判断，服务端没有单独校验战局状态；正常界面无法在战局内发起。不要用修改过的客户端在战局中发送该事件。
- 同一时刻只允许一次拆开确认/请求；成功、失败或异常后都会释放该占位。

## 配置与定价 FAQ

- **无价物品如何定价？** 每个节点按 `priceOverrides`（必须为正数）→ 适用价格表（基准快照的 `basePrice`，或实时模式的实时 `Prices` → 大于 0 的实时 `Handbook` 价格）→ `fallbackPrice`（默认 30000 卢布）依次取值。因此不再有因为缺价被跳过的根商品，也没有 0 或 1 卢布的占位。基准数据默认有 682 个节点使用兜底价。`priceOverrides` 按模板 ID 替换该节点的有效基准价；价格仍按 `(各节点有效基准价之和) × priceMultiplier` 四舍五入到整数卢布，最低 1 卢布。非法覆盖项会逐条写 warning 并忽略；若覆盖的是根模板，只替换该根节点在树中的单价。
- **四位商人的报价会重复吗？** 每个目录根只归一位商人；自定义 SICC 只在洛茜处出现。原版 SICC 也归洛茜，并按其普通目录规则参与 `excludedTemplates` 与价格覆盖。四位商人的 `nextResupply` 与 SPT `UpdateTime` 由启动时的 `UpdateTimeDefault` 决定（默认 3600 秒），详见 [刷新计时与兼容性](compatibility.md#刷新计时与兼容性)。
- **跳蚤禁售品如何处理？** `CanSellOnRagfair=false` 不是本模组的过滤或调价条件；这类物品只要属于 `_type=Item`、prefab 路径非空，就和普通物品一样上架并由四位商人按父链分流，价格遵循同一套公式，没有针对跳蚤禁售的加价、减价或单独分类。四位商人的 ID 已写入 `RagfairConfig.Traders`，SPT 会将它们作为卖家族并生成交易商跳蚤报价（本机 SPT 配置 `dynamic.blacklist.traderItems=false`，所以交易商报价不会按 `CanSellOnRagfair` 再过滤；本模组不修改 `ragfair.json`，详见 [跳蚤市场卖家与前置条件](compatibility.md#跳蚤市场卖家与前置条件)）。`_type=Node` 的 158 条模板和 105 个 `_props.Prefab.path` 为空的 Item 不进入目录（与是否有价、是否跳蚤禁售无关），无法通过覆盖项重新上架。原版 SICC 归洛茜。全钥匙 SICC 是手工条目，不走全物品目录或跳蚤筛选：它复用原版外观并设置为一次性容器；基准模式下价格为原版 SICC 的基准价 `1,372,137` 卢布，实时模式下取原版 SICC 的实时正价（无则 `fallbackPrice`）；`priceOverrides` 先查自定义 ID，再查原版 SICC ID，随后乘 `priceMultiplier` 并四舍五入、最低 1 卢布。它不因跳蚤禁售标志被过滤，并会随洛茜的 assort 作为跳蚤交易商报价上架。
