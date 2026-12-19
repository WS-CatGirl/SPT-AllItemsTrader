# Furina-Trader（四位商人与全钥匙 SICC）

> SPT 4.1.6 双端模组：四位按类别分工的商人，以及只在洛茜处出售、可以拆出全部 241 把钥匙的「全钥匙 SICC」。

[English README](README.en.md) · [MIT License](LICENSE) · [第三方声明](THIRD_PARTY_NOTICES.md) · 作者：白丝小猫娘

## 四位商人

四位商人共用「芙宁娜 (Furina)」系列的模组名，但各自是独立商人；所有商品只归属其中一位。基准目录下共 **4470 个根报价 / 6341 条物品记录**。

| 显示名（所有语言一致） | 模板/商人 ID | 默认基准下出售 | 根报价 | 物品记录 |
| --- | --- | --- | ---: | ---: |
| 洛茜 (Rossi) | `bae2ba4b12f0eb254c80af7e` | 全部 241 把钥匙、原版 SICC、自定义全钥匙 SICC | 243 | 243 |
| 芙宁娜 (Furina) | `50a657066b26143f24f86f09` | 枪械（Weapon 后代）与武器配件（WeaponMod 后代）；整枪按默认预设出售 | 2169 | 3215 |
| 凯伊 (Kei) | `60cbe772fe891e0c2ad159c7` | 子弹类弹药（Ammo 后代）与弹药盒/弹药包（AmmoBox 后代） | 413 | 626 |
| 刻俄柏 (Ceobo) | `964f0c4187f5d341b97fe368` | 其余所有可用根商品（护甲/头盔、容器、医疗、食物、杂物、手雷等） | 1645 | 2257 |
| **合计** | | | **4470** | **6341** |

- 四位商人均常驻藏身处，使用卢布结算，初始即满足四级忠诚的全部条件；没有任务、对话或语音内容。默认无限库存，沿用 SPT 的 3600 秒商人刷新节奏，不上架跳蚤市场。
- 商人显示名在游戏与文档中统一为「中文名 (English)」；`ch` 语言使用中文简介，其余语言使用英文简介。四段简介目前只是按类别写的占位介绍。
- 商品归类按实际模板父链判断（整枪/预设以根物品的父链为准）：见下表。归类只决定由哪位商人出售，不改变价格与子物品。

| 判断顺序 | 父链条件 | 归属 |
| --- | --- | --- |
| 1 | 模板是自定义全钥匙 SICC 或原版 SICC `5d235bb686f77443f4331278` | 洛茜 |
| 2 | 后代包含 Key `543be5e94bdc2df1348b4568` | 洛茜 |
| 3 | 后代包含 Ammo `5485a8684bdc2da71d8b4567` 或 AmmoBox `543be5cb4bdc2deb348b4568` | 凯伊 |
| 4 | 后代包含 Weapon `5422acb9af1c889c16000029` 或 WeaponMod `5448fe124bdc2da5018b4567` | 芙宁娜 |
| 5 | 其他可用根商品 | 刻俄柏 |

> 基准数量由本机 SPT 4.1.6 基准数据算出；实时扫描模式的数量取决于启动时实际加载的模组与数据。请以日志里的 `Assort summary` 为准。

## 全物品目录（基准快照 / 实时扫描双模式）

- 默认 `enable_mode_items=false`（基准快照）：使用随模组分发的 4.1.6 基准 `catalog.json`。4469 个基准根候选全部可上架（缺价节点用 `fallbackPrice` 兜底）；加上 1 个自定义全钥匙 SICC，共 **4470 个根报价 / 6341 条物品记录**。
- `enable_mode_items=true`（实时扫描）：服务端启动时读取**当时已经加载**的实时模板表、默认武器/装备预设与价格表重建目录，因此可以收录其它模组在本模组扫描前注册的物品。全钥匙 SICC 的 241 把钥匙仍是固定基准集合。
- 枪械、护甲/头盔使用默认 **整枪/整套预设**，子配件、插板、弹匣内弹药随根物品一并发货；未进默认装备预设的护甲按槽位补上内置锁定插板，弹药包补上整组默认弹药。同时每个符合条件的分项模板也都可以单独购买。
- 不按 `QuestItem`、`IsUnbuyable`、`IsUnsaleable`、`DiscardingBlock`、`CanSellOnRagfair=false` 等标记过滤商品。
- 两种模式都排除 `_type=Node` 模板与 prefab 路径为空的 Item，也排除本模组自己的全钥匙 SICC（它单独生成，并固定归洛茜）。

## 全钥匙 SICC

- **默认报价视图首项**：服务端先把它放到洛茜 `Items` 列表最前；在客户端，`TradingGridView.ApplyFilter` 会对过滤后的列表再次调用 `ItemSorter.Sort`，因此客户端用 Harmony Transpiler 在**这次最终排序之后**把自定义 SICC 移到结果列表首位（仅在当前过滤结果包含它时）。若它被配置排除或价格无效未上架，则后续商品依次前移。
- 沿用原版 SICC 的图标、模型与 2×1 外廓，名称与描述为独立本地化文案；只由洛茜出售，原版 SICC 也在洛茜处。
- 不能像普通 SICC 那样打开：它被做成一次性礼包容器，只用于「拆开」。
- 非战局时右键显示「拆开」；先弹出二次确认，确认后把随包快照里的全部 **241 把钥匙**（含 3 把任务钥匙、14 张钥匙卡，以及 1 把 1×2 的 `item_key_labyrinth_torch`）一次性放入仓库。
- 241 把钥匙**全部不标记为 FiR**、**不去重**（已拥有的钥匙也照发）、**不随机**。
- 拆开成功后 SICC **被消耗**。仓库空间不足时整单取消并保留 SICC；若发放过程中出现 warning 或数量/模板校验失败，会回滚本次新加入的物品并保留 SICC。

## 环境

- SPT 4.1.6（EFT 0.16.9.5.40743，BepInEx 5.4.23.5）
- 服务端工程：`net10.0`（本机 .NET SDK 11.0.100-preview.7）
- 客户端工程：`netstandard2.1`
- 默认路径：游戏 `E:\Escape From Takov`，服务端运行时 `E:\Escape From Takov\SPT_Runtime`

## 安装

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
4. 本模组不依赖也不修改 `BlueheadsAIOTrader`。按你的计划，若要从旧全物品商人切换，请**由你本人**处理该目录；两者同时启用的共存情况未经专门测试（商品重复属于预期）。

**不要**复制任何游戏 DLL 到模组目录，也不要把 `.env`、构建产生的 `bin/`、`obj/` 提交到仓库。

### 卸载

- 删除 `SPT_Runtime\user\mods\Furina-Trader\` 与 `BepInEx\plugins\Furina-Trader\` 两个目录即可。
- 本模组不修改 `items.json`、玩家 profile 或全局配置文件；不写入持久化数据。若曾改动 `Data\config.jsonc`，随模组目录一起移除即可。

## 配置

配置文件：`SPT_Runtime\user\mods\Furina-Trader\Data\config.jsonc`。重建或重新安装时请保留你的修改。文件支持 `//`、`/* */` 注释与尾随逗号，随包默认内容如下：

```jsonc
{
  // Master switch for all four traders.
  "enabled": true,

  // false: bundled 4.1.6 baseline snapshot and baseline prices.
  // true: rebuild the catalogue and prices from live templates, default
  //       presets and price tables after other mods have loaded.
  "enable_mode_items": false,

  // Roubles for a node without override, price-book price or positive handbook price.
  "fallbackPrice": 30000,

  "priceMultiplier": 1.0,
  "priceOverrides": {},
  "stockOverrides": {},
  "excludedTemplates": []
}
```

| 字段 | 说明 |
| --- | --- |
| `enabled` | 四位商人的总开关。`false` 时整个模组不加载：不注册任何商人、不添加 SICC 模板、不安装拆开补丁，也不生成报价。 |
| `enable_mode_items` | `false`（默认）使用随包的基准快照，不收录运行期新增内容；`true` 在启动时扫描实时模板/预设/价格表重建目录。详见下文。 |
| `fallbackPrice` | 正数，默认 `30000`。某节点在 `priceOverrides`、适用价格表与 handbook 中都没有有效正价时，以它作为该节点的基准价；仍参与倍率、四舍五入和最低 1 卢布的限制。 |
| `priceMultiplier` | 正数，乘到每个根商品的基准总价上（默认 `1.0`）。 |
| `priceOverrides` | `模板 ID -> 基准价`，基准价会先替换该模板在所有商品树里的单价，再参与总价与倍率计算。值必须为正数。基准快照模式只能覆盖基准快照中的模板；实时模式可覆盖扫描时实时模板表中存在的模板。 |
| `stockOverrides` | `模板 ID -> 正整数`，覆盖该根商品的有限库存数量；不填为无限库存。 |
| `excludedTemplates` | 不上架的**根商品**模板 ID 列表（对四位商人都生效）；不会阻止它作为其他商品的子物品出现。 |

- 配置为严格校验：无效的倍率、未知模板 ID、非正数价格或非正整数库存都会写 warning 并忽略对应项。`priceMultiplier` 或 `fallbackPrice` 非正/非有限时整个模组不加载；`enabled=false` 或配置文件缺失/无法解析时也不会注册任何内容。
- 全钥匙 SICC 的 `priceOverrides` / `stockOverrides` 先查自定义模板 ID `b6f0079070ece11c171acff9`；没有时回退查原版 SICC 模板 ID `5d235bb686f77443f4331278`。排除全钥匙 SICC 必须写自定义模板 ID；原版 SICC 是否上架由原版模板 ID 控制，两者互不影响。
- 启动日志会明确打印 `Config loaded: enabled=true, enable_mode_items=true/false.`，便于确认 JSON 绑定是否生效。要恢复默认值，删除对应覆盖项并重启服务端即可。

## 价格、库存与商品生成规则

### 两种目录模式

- **基准快照模式（`enable_mode_items=false`，默认）**：目录由开发时的脚本按本机 SPT 4.1.6 基准 `items.json`、`prices.json`、`handbook.json`、`globals.json` 生成并随包分发。服务端只读 `Data\catalog.json`，不会扫描其他模组的内容。启动时仍会检查目录内每个节点的模板 ID 是否存在于当前模板表；某根商品所需的模板已被移除时整根跳过并计入 `skippedMissingTemplate`。
- **实时扫描模式（`enable_mode_items=true`）**：服务端在 `OnLoadOrder.TraderRegistration + 99999`（`399999`）的加载时机扫描**当下的** `TemplateTable`、`PresetHelper.GetDefaultPresets()`（默认武器 + 默认装备预设）与实时价格表，然后按相同规则生成商品树，并用同一套 `TraderDefinitions.Classify` 规则把实时根商品分到四位商人。它只反映扫描时已经注册的内容；其它模组若在本模组之后才注册模板、预设或价格，不会被本次扫描看到。目录不会热更新或按需重建；改变模组组合后请重启服务端。实时模式不是对所有模组的兼容性保证，尤其是会改动基准模板/预设在运行期保持可变的内容模组。

### 商品树与价格

1. **基础条目**：两种模式都只收录 `_type == "Item"` 且 `_props.Prefab.path` 非空的模板；排除 `_type=Node` 模板、prefab 路径为空的 Item，以及本模组自己的全钥匙 SICC（它在目录外单独生成，归洛茜）。基准快照有 4469 个候选根：全部 4553 个 Item 中，84 个 prefab 路径为空，120 个模板是 Node。
2. **默认预设与补全**：武器使用带 `_encyclopedia` 的默认武器预设；护甲/头盔使用带 `_encyclopedia` 的默认装备预设。其余普通物品按模板生成单个根商品；其中没有默认预设的护甲/头盔，按槽位首个 `locked=true` 过滤器的 `Plate` 补上内置锁定插板（基准数据里 7 个根、20 个子件）；弹药包按第一个堆叠槽的首个过滤器补上整组默认弹种并写入 `StackObjectsCount`（基准数据里 213 个根、213 个子件）。实时模式下，预设来自实时 `PresetHelper`，补全依据实时模板的槽位/过滤器；若某个默认预设结构损坏或引用了不存在的模板，会写 warning 并把该根退回为单根商品（仍会应用可用的补全）。基准目录共 4469 个根候选、6340 条目录记录。
3. **单个节点的有效基准价**（依次取第一个可用值）：
   - `priceOverrides[模板 ID]`（必须为正数）；
   - **基准模式**：`catalog.json` 中该节点的 `basePrice`（生成时按基准 `prices.json` → `handbook.json` 中大于 0 的价格取值）；
   - **实时模式**：实时 `TemplateTable.Prices`（跳蚤价表）中的正价 → 实时 `TemplateTable.Handbook.Items` 中大于 0 的价格；
   - 以上都没有时使用 `fallbackPrice`（默认 `30000`）。
4. **根商品总价** = 该商品树中**所有节点**的有效基准价之和 × `priceMultiplier`，使用四舍五入（`AwayFromZero`）到整数卢布，最低 1 卢布。不会因为缺价而跳过根商品。
5. **库存**：默认根物品 `UnlimitedCount=true`、`StackObjectsCount=9999999`；写了 `stockOverrides` 的根物品改为 `UnlimitedCount=false`、`StackObjectsCount=N`。库存覆盖按根商品模板 ID 生效；商人每 3600 秒（或各 `Data\traders\*.json` 的默认刷新值）随 SPT 重置补满。
6. **其它**：无按玩家限购字段；货币为卢布；每个 `traders\*.json` 的四个 `loyaltyLevels` 要求均为 0，所有报价的忠诚等级为 1，四个等级初始即满足；它们共用同一套 `UpdateTime`（3600–3600 秒）。

基准数据下，所有 4469 个候选根都能上架：4113 个根的全部节点原本就有正价；另有 356 个根（354 个单根候选 + 2 个复合预设）共 359 个节点缺价，使用 `fallbackPrice`。因此默认是 **4469 个物品根商品 + 1 个全钥匙 SICC = 4470 个根商品**，共 **6341 条物品记录**。想避免某些节点使用兜底价，用 `priceOverrides` 为它们补价即可；当前 5 个缺价子模板是 `67446fdd752be02c220f27b3`、`68c2d8a05a62f5af2d095fe7`、`68c2de2248616dad9e081d00`、`68c2e040f5b74996770e140c`、`68c2e074f9ad4682dd0d5c1d`。

## 全钥匙 SICC 细节

- 自定义模板 ID：`b6f0079070ece11c171acff9`；父模板设为 SPT 基准里的 `62f109593b54472778797866`（`RandomLootContainer` 节点）。客户端因此用 `SingleUseContainer` 类构造它，右键菜单才会出现原版「拆开」按钮；它没有普通 SICC 的 5×5 格子，也没有「打开」选项。外观资源仍通过克隆自原版 SICC（`5d235bb686f77443f4331278`）的模板引用。
- 服务端在 `OnLoadOrder.TraderRegistration + 99999`（`399999`）的加载时机注册自定义模板并改写本地化；未修改任何游戏数据文件。该时机可看到其它模组在 Preload/GameCallbacks 阶段注册的内容，且仍早于 SPT 载入玩家存档（`SaveCallbacks`）。
- 服务端 Harmony 前缀接管 `InventoryController.OpenRandomLootContainer`：仅当请求根物品是自定义 SICC 时走本模组逻辑，其他容器原样交回 SPT。
- 流程：校验 → 用 `InventoryHelper.CanPlaceItemsInInventory` 预检仓库空间 → `AddItemsToStash`（`FoundInRaid=false`、`UseSortingTable=false`）逐把加入 241 把钥匙 → 确认无 warning 且新增数量、模板集合完全匹配 → `RemoveItem` 消耗 SICC。
- 若仓库空间不足：不会调用加物品逻辑，返回错误并保留 SICC。若加入过程中出现 warning 或校验失败：按新增物品 ID 差集回滚仓库及响应里的 `NewItems`，保留 SICC。
- 客户端仅对自定义 SICC 拦截「拆开」：非战局中先显示确认窗口（原文说明 241 把钥匙、全部不 FiR、不去重、SICC 会被消耗、空间不足会整单取消）；取消则不发送请求。确认后调用原版 `ItemUiContext.UnpackItem`，服务端返回失败时再显示错误窗口。客户端还通过 `TradingGridView.ApplyFilter` 的 Transpiler 在最终排序后把自定义 SICC 固定到默认报价视图首位；当前过滤结果里没有它时不改动顺序。
- 241 把钥匙来自随包的 `Data\sicc-keys.json`（4.1.6 基准 Key 类后代快照），不随 `enable_mode_items=true` 的实时目录扫描改变。
- 「只在非战局可拆」由客户端入口判断，服务端没有单独校验战局状态；正常界面无法在战局内发起。不要用修改过的客户端在战局中发送该事件。
- 同一时刻只允许一次拆开确认/请求；成功、失败或异常后都会释放该占位。

## 边界情况与常见问题

- **其他模组新增的物品会加入吗？** 默认基准模式不会：只读随包的 4.1.6 基准 `catalog.json`，不扫描、不合并、不热更新。`enable_mode_items=true` 时，服务端在启动的 `399999` 时机读取**当时**的模板表、默认预设与价格表并重建目录：届时已经注册且满足「`_type=Item` 且 prefab 路径非空」的模板会进入目录；其默认武器/装备预设、槽位插板、弹药包补全与价格也随之读取实时数据。扫描之后才注册的模组内容不会被看到，运行时对模板/预设/价格的后续修改也不会触发重建。该模式只影响本模组自己的报价，不会修改其他模组；完整兼容性取决于各模组的加载时机与数据，尚未实机验证。实时新增的根商品同样按厂商父链归入四位商人；不属于任何特定父链的归刻俄柏。
- **无价物品如何定价？** 每个节点按 `priceOverrides`（必须为正数）→ 适用价格表（基准快照的 `basePrice`，或实时模式的实时 `Prices` → 大于 0 的实时 `Handbook` 价格）→ `fallbackPrice`（默认 30000 卢布）依次取值。因此不再有因为缺价被跳过的根商品，也没有 0 或 1 卢布的占位。基准数据默认有 359 个节点使用兜底价。`priceOverrides` 按模板 ID 替换该节点的有效基准价；价格仍按 `(各节点有效基准价之和) × priceMultiplier` 四舍五入到整数卢布，最低 1 卢布。非法覆盖项会逐条写 warning 并忽略；若覆盖的是根模板，只替换该根节点在树中的单价。
- **跳蚤禁售品如何处理？** `CanSellOnRagfair=false` 不是过滤或调价条件；这类物品只要属于 `_type=Item`、prefab 路径非空，就和普通物品一样上架并由四位商人按父链分流。价格遵循同一套公式，没有针对跳蚤禁售的加价、减价或单独分类。本模组商人本身不上架跳蚤市场。`_type=Node` 的 120 条模板和 84 个 `_props.Prefab.path` 为空的 Item 不进入目录（与是否有价、是否跳蚤禁售无关），无法通过覆盖项重新上架。原版 SICC 归洛茜。全钥匙 SICC 是手工条目，不走全物品目录或跳蚤筛选：它复用原版外观并设置为一次性容器；基准模式下价格为原版 SICC 的基准价 `1,759,720` 卢布，实时模式下取原版 SICC 的实时正价（无则 `fallbackPrice`）；`priceOverrides` 先查自定义 ID，再查原版 SICC ID，随后乘 `priceMultiplier` 并四舍五入、最低 1 卢布。它不因跳蚤禁售标志被过滤，也不会作为跳蚤商品上架。
- **四位商人的报价会重复吗？** 每个目录根只归一位商人；自定义 SICC 只在洛茜处出现。原版 SICC 也归洛茜，并按其普通目录规则参与 `excludedTemplates` 与价格覆盖。四位商人的 `nextResupply` 与 SPT `UpdateTime` 都是 3600 秒。

## 从源码构建

需要 .NET SDK 11.0.100-preview.7（或能够构建 `net10.0` / `netstandard2.1` 的兼容 SDK），并保证本机有上文的游戏运行时 DLL。工程引用本机 DLL 时都设置 `Private=false`，不会复制游戏 DLL 到输出目录。

```powershell
cd 'I:\Git Repository\SPT-AllItemsTrader'
dotnet build .\FurinaTrader.Server.csproj -c Release
dotnet build .\FurinaTrader.Client.csproj -c Release
```

- 服务端默认 `SptDir=E:\Escape From Takov\SPT_Runtime`；客户端默认 `GameDir=E:\Escape From Takov`。可用 `-p:SptDir=...` / `-p:GameDir=...` 覆盖。
- 构建输出统一到 `bin\Release\`（`AppendTargetFrameworkToOutputPath=false`），其中包含两个模组 DLL、符号文件与服务端 `Data\`。`bin/`、`obj/` 均被 `.gitignore` 忽略。
- 重新生成基准数据（只有在本机 4.1.6 基准 `items.json` / `prices.json` / `handbook.json` / `globals.json` 存在时）：

  ```powershell
  python .\tools\generate_catalog.py
  ```

  脚本用标准库读取上述本机文件并覆盖 `Server\Data\catalog.json` 与 `Server\Data\sicc-keys.json`。当前模板 ID、四位商人 ID 是固定在 `Shared\FurinaConstants.cs`、`Server\TraderDefinitions.cs` 与 `sicc-keys.json` 的稳定标识；若基准数据改变导致 241 把钥匙数量变化，需要同步评估代码中的校验常量。脚本不会生成 `config.jsonc` 或 `traders/*.json`，也不改变实时扫描模式的逻辑。

## 已验证与未验证

### 已做的离线检查

- `dotnet build .\FurinaTrader.Server.csproj -c Release`：成功，0 警告 0 错误。
- `dotnet build .\FurinaTrader.Client.csproj -c Release`：成功，0 警告 0 错误。
- 用 Python 将 `Server\Data\catalog.json` 与本机 4.1.6 的基准数据逐项核对：
  - 4469 个候选根商品与「`_type=Item` 且 prefab 路径非空」集合完全一致；
  - 每个节点模板存在、父子索引拓扑正确、节点 `basePrice` 与基准价格回退规则一致；
  - 4113 个原本可完整定价的根商品含 5979 条记录；全部 4469 个根商品含 6340 条记录；354 个单根候选和 5 个复合预设子件节点缺价（应用 `fallbackPrice` 后全部 4469 个根、6340 条记录可上架，加 SICC 后共 4470 个根商品、6341 条物品记录）；
  - 7 个护甲根补入的 20 个锁定插板子件与 213 个弹药包补入的 213 个弹药子件（共 233 个节点）全部有基准价，父索引与槽位正确；
  - 241 把钥匙无重复且与 Key 类后代集合一致；自定义 SICC 模板 ID、四位商人 ID 与基准数据无冲突；四个商人 ID 唯一；
  - 按父链归类后，基准根报价 / 物品记录分别为：洛茜 243 / 243、芙宁娜 2169 / 3215、凯伊 413 / 626、刻俄柏 1645 / 2257。
- 使用构建出的 `FurinaTrader.Server.dll` 离线调用 `JsonSerializer.Deserialize<ModConfig>`：仓库随包 `config.jsonc` 解析为 `enable_mode_items=False`；本机安装目录中已改为 `true` 的配置解析为 `enable_mode_items=True`。这验证了 `[JsonPropertyName("enable_mode_items")]` 的修复（旧代码没有该 attribute，导致该字段从未绑定，日志仍会打印 false）。
- 客户端 IL 核对：`TradingGridView.ApplyFilter` 在调用 `ItemSorter.Sort(IEnumerable<Item>)` 后紧接 `stloc.0`；Transpiler 在调用后插入的 `PinSiccFirst(List<Item>)` 调用保持栈平衡。旧的 `TraderDealScreen.PrepareTraderGrid` Postfix 即使改变了该方法的返回值，也会被 `ApplyFilter` 里的二次 `ItemSorter.Sort` 覆盖，因此已改为在 `ApplyFilter` 内固定。
- 未复制游戏 DLL；默认 `bin\Release\` 仅包含自建产物与 `Data\`。

### 尚未验证（必须由你本人在游戏内确认）

- 开发者没有启动游戏、启动器或 SPT 服务端做运行时测试，也没有做过游戏内购买、拆开、仓库检查。
- 用户侧运行记录（2026-12-19 本地时间）：修复 `QuestAssort` 键大小写后，单商人版本服务端启动成功；日志显示客户端已请求该商人的头像与报价 `getTraderAssort/50a657066b26143f24f86f09`。购买、拆开、仓库检查仍未验证。
- 用户侧运行记录（2026-12-20 凌晨）：日志只有基准模式启动（`enable_mode_items=false`）的记录；当时即使安装配置写了 `true`，旧版仍记录基线模式，原因是上述 JSON 字段绑定缺陷。本次已修复并有离线反序列化证据，**但四商人版本、实时扫描路径、新排序补丁都还没有在游戏运行时验证**。
- `config.jsonc` 的注释/尾随逗号容错已在离线反序列化中验证；游戏运行时是否使用同一解析器仍需实机日志确认（新日志应出现 `enable_mode_items=true` 且 `Catalogue mode: runtime`）。
- 客户端 Harmony 补丁在 4.1.6 的实际表现（确认窗口、取消、错误后回退的提示、SICC 被消耗后 UI 更新、把全钥匙 SICC 固定在最终报价首位的 `TradingGridView.ApplyFilter` Transpiler）尚未实机验证。
- 与服务端、客户端和 `BlueheadsAIOTrader` 的完整运行时共存未验证；用户侧旧版日志显示两者在同一次启动中均加载成功，但四商人版本与购买/拆开等交互未专门测试。
- 高负载下 4470 个根商品的商人界面加载/滚动性能未测试。

## 游戏内验收清单（由你本人操作）

1. 启动前确认备份和安装路径正确。启动游戏后，在服务端日志里搜索 `[Furina-Trader]`：应看到 `Config loaded: enabled=true, enable_mode_items=true`（安装配置已启用实时模式）、`Catalogue mode: runtime`、`Assort summary (runtime)`、四条 `Registered trader <key>` 和 `Registered traders=4`，以及 `perTrader=[rossi=…, furina=…, kei=…, ceobo=…]`。不应出现 `Fatal error`。BepInEx 日志里应有插件加载信息。
2. 打开商人列表，应看到四位新商人「洛茜 (Rossi)」「芙宁娜 (Furina)」「凯伊 (Kei)」「刻俄柏 (Ceobo)」（显示名与头像各自独立，简介按语言显示）。默认情况下基准四商人根报价约为 243 / 2169 / 413 / 1645（实时模式会随已加载模组变化）。
3. 打开「洛茜 (Rossi)」：应看到钥匙、原版 SICC 和自定义「全钥匙 SICC」；默认列表首项应是全钥匙 SICC（若使用游戏内搜索/筛选，结果中包含它时仍应置顶）。检查原版 SICC 也在洛茜处，而刻俄柏处不出现它。
4. 抽查「芙宁娜 (Furina)」：一把带配件的枪（应有配件与弹匣内弹药）。抽查「凯伊 (Kei)」：弹药包（例如 `ammo_box_556x45_xx_m193ball` 应含整组弹药）与单种子弹。抽查「刻俄柏 (Ceobo)」：带插板的护甲或头盔（例如补全插板的 `item_equipment_helmet_6b47covered_winter`）以及以前缺价的 `endlessBackpack`（现在按 `fallbackPrice` 参与定价）。
5. 验证实时扫描：确认日志显示 `Catalogue mode: runtime`，`Assort summary (runtime)` 的 `perTrader` 与根数已随已加载模组变化；检查其他模组在扫描前注册的物品是否出现在对应类别商人处（不能归类到特定父链的会归刻俄柏）。之前 `enable_mode_items=true` 没有生效的问题应由本条验证。
6. 用足够卢布购买洛茜的全钥匙 SICC（默认倍率 1.0 时为 1,759,720 卢布）；进入仓库后右键应出现「拆开」且没有「打开」。战局内不应出现拆开选项。点击「拆开」→ 应弹出二次确认；取消后 SICC 仍在、没有新增钥匙。
7. 在仓库有足够空间时确认：应收到 241 把钥匙（包括 3 把任务钥匙与 14 张钥匙卡，以及 1×2 的 `item_key_labyrinth_torch`）；所有钥匙均非 FiR；重复已有的钥匙也会补发；SICC 消失。
8. 占满仓库后再买一个 SICC 并尝试拆开：应提示空间不足，没有新增任何钥匙，SICC 仍在；腾出空间后可再次成功拆开。
9. 修改 `Data\config.jsonc` 测试 `fallbackPrice`（例如改成 12345）、`priceOverrides`、`stockOverrides`、`excludedTemplates`；重启后确认生效、日志有统计。把 `enable_mode_items` 改为 `false` 确认日志显示 bundled 模式；把 `enabled` 改为 `false` 后确认四位商人与 SICC 都不再出现。最后恢复期望配置。
10. 卸载测试：移走两个安装目录后重启，确认临时模板与四位商人不再存在（不会改玩家存档或基准数据）。

## 特别鸣谢

- **开发到护甲内嵌插板与弹药包子物品补全时**：我们参考了 **@bluehead24（bluehead）** 的 **[AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT)** 中 `InsertLockedPlate` 与 `InsertAmmoPack` 的实现。其中“**单节点护甲根按槽位首个 `locked=true` 过滤补上锁定插板**”以及“**弹药包按首个堆叠槽补上默认弹药栈，并写入对应的 `StackObjectsCount`**”的逻辑被改编并独立实现在本项目的 [generate_catalog.py](tools/generate_catalog.py) 与实时目录构建代码中。没有复制其源代码、商人/模板/物品 ID、数据表或头像等资源。原项目采用 MIT License（Copyright (c) 2025 bluehead），许可证原文见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。
- **双模式目录（基准快照与启动时实时扫描）**：灵感来自 Blueheads AIOTrader 在启动时从实时模板表生成报价的做法；本项目的基准快照模式、实时扫描时机、定价回退与配置校验为独立实现，不复用其 DLL、代码或数据文件。
- **开发 SPT 4.1.6 自定义商人注册时**：参考了 @bluehead24（bluehead）的 AIOTrader-For-SPT 中自定义商人的接口用法与数据格式（`TradersTable`、`TraderConfig`、`ImageRouter`、`LocaleTable` 的 transformer、`TraderBase` 与报价表字段）；本项目的注册、本地化与报价生成逻辑为独立实现，不依赖它的 DLL 或安装目录。

### 其他参考来源

- **SPT 团队与《逃离塔科夫》/ Battlestate Games**：本机 SPT 4.1.6 的 `SPTarkov.Server.Core.dll`、`Assembly-CSharp.dll` 等运行时 DLL 与基准数据库用于核验 4.1.6 的 API；模组不包含或再分发任何游戏/SPT DLL 或原始数据文件。感谢 SPT 社区。
- **SPT 4.1.6 本机 DLL 的只读反编译**：用于核对 `CustomItemService`、`InventoryHelper`、`InventoryController.OpenRandomLootContainer`、客户端 `SingleUseContainer` / `BaseItemContextInteractions` / `ItemUiContext` / `TradingGridView` / `ItemSorter` 的实际签名与行为；这些内容仅用于接口核验。

## 许可证

[MIT License](LICENSE) © 2026 白丝小猫娘
