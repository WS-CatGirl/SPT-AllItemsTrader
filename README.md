# Furina-Trader（芙宁娜商人）

> SPT 4.1.6 双端模组：出售游戏内全部可用物品的商人，以及一个可以拆出全部 241 把钥匙的「全钥匙 SICC」。

[English README](README.en.md) · [MIT License](LICENSE) · [第三方声明](THIRD_PARTY_NOTICES.md) · 作者：白丝小猫娘

## 功能概览

- **自定义商人「芙宁娜 / Furina」**
  - 常驻藏身处，使用卢布结算，初始即全部解锁、无任务/对话/语音内容。
  - 默认无限库存，沿用 SPT 的 3600 秒商人刷新节奏；不上架跳蚤市场。
  - 头像与文案支持中英双语：游戏语言为 `ch` 时显示中文，其余语言显示英文。
- **全物品目录（按本机 4.1.6 基准数据生成）**
  - 默认上架 **4114 个根商品**：4113 个基准物品 + 1 个自定义全钥匙 SICC，共 **5980 条物品记录**。
  - 枪械、护甲/头盔使用默认 **整枪/整套预设**，子配件、插板、弹匣内弹药随根物品一并发货；未进默认装备预设的 7 件护甲另补 20 个内置锁定插板，213 个弹药包另补整组默认弹药。同时每个符合条件的分项模板也都可以单独购买。
  - 不按「任务物品」「不可购买」「不可出售」「限制丢弃」「跳蚤禁售」等标记过滤商品。
  - 不包含内容模组在运行时新增的物品，只使用随模组分发的基准 `catalog.json`。
- **全钥匙 SICC**
  - **排在商人报价列表第一位**（物品列表第一项）；若在配置中排除或价格无效导致未上架，则后续商品依次前移。
  - 沿用原版 SICC 的图标、模型与 2×1 外廓，名称与描述为独立本地化文案。
  - 不能像普通 SICC 那样打开：它被做成一次性礼包容器，只用于「拆开」。
  - 非战局时右键显示「拆开」；先弹出二次确认，确认后把基准数据库里全部 **241 把钥匙**（含 3 把任务钥匙、14 张钥匙卡，以及 1 把 1×2 的 `item_key_labyrinth_torch`）一次性放入仓库。
  - 241 把钥匙**全部不标记为 FiR**、**不去重**（已拥有的钥匙也照发）、**不随机**。
  - 拆开成功后 SICC **被消耗**。仓库空间不足时整单取消并保留 SICC；若发放过程中出现 warning 或数量/模板校验失败，会回滚本次新加入的物品并保留 SICC。

> 默认数量是基于本机 SPT 4.1.6 基准数据算出的；更新游戏或更换数据后数字可能变化，以日志里的 `Assort summary` 为准。

## 环境

- SPT 4.1.6（EFT 0.16.9.5.40743，BepInEx 5.4.23.5）
- 服务端工程：`net10.0`（本机 .NET SDK 11.0.100-preview.7）
- 客户端工程：`netstandard2.1`
- 默认路径：游戏 `E:\Escape From Takov`，服务端运行时 `E:\Escape From Takov\SPT_Runtime`

## 安装

构建产物在 `bin\Release\`。安装前请自行备份原有的同名目录。

1. **服务端**：把 `bin\Release\FurinaTrader.Server.dll` 和整个 `bin\Release\Data\` 目录放到
   `E:\Escape From Takov\SPT_Runtime\user\mods\Furina-Trader\`。
   目录内容应类似：

   ```text
   SPT_Runtime\user\mods\Furina-Trader\
   ├─ FurinaTrader.Server.dll
   └─ Data\
      ├─ avatar.jpg
      ├─ catalog.json
      ├─ config.json
      ├─ sicc-keys.json
      └─ trader.json
   ```

2. **客户端**：把 `bin\Release\FurinaTrader.Client.dll` 放到
   `E:\Escape From Takov\BepInEx\plugins\Furina-Trader\`。
3. 启动游戏前把 `Data\config.json` 的 `enabled` 保持为 `true`。配置只在服务端启动时读取，修改后重启生效。
4. 本模组不依赖也不修改 `BlueheadsAIOTrader`。按你的计划，若要从旧全物品商人切换，请**由你本人**处理该目录；两者同时启用的共存情况未经专门测试（商品重复属于预期）。

**不要**复制任何游戏 DLL 到模组目录，也不要把 `.env`、构建产生的 `bin/`、`obj/` 提交到仓库。

### 卸载

- 删除 `SPT_Runtime\user\mods\Furina-Trader\` 与 `BepInEx\plugins\Furina-Trader\` 两个目录即可。
- 本模组不修改 `items.json`、玩家 profile 或全局配置文件；不写入持久化数据。若曾改动 `Data\config.json`，随模组目录一起移除即可。

## 配置

配置文件：`SPT_Runtime\user\mods\Furina-Trader\Data\config.json`。重建或重新安装时请保留你的修改。

```json
{
  "enabled": true,
  "priceMultiplier": 1.0,
  "priceOverrides": {},
  "stockOverrides": {},
  "excludedTemplates": []
}
```

| 字段 | 说明 |
| --- | --- |
| `enabled` | 商人总开关。`false` 时整个模组不加载，不注册商人、不添加 SICC 模板。 |
| `priceMultiplier` | 正数，乘到每个根商品的基准总价上（默认 `1.0`）。 |
| `priceOverrides` | `模板 ID -> 基准价`，基准价会先替换该模板在所有商品树里的单价，再参与总价与倍率计算。值必须为正数。 |
| `stockOverrides` | `模板 ID -> 正整数`，覆盖该根商品的有限库存数量；不填为无限库存。 |
| `excludedTemplates` | 不上架的**根商品**模板 ID 列表；不会阻止它作为其他商品的子物品出现。 |

- 配置为严格校验：无效的倍率、未知模板 ID、非正数价格或非正整数库存都会写 warning 并忽略对应项。`enabled=false` 或配置文件缺失/无法解析时不会注册商人。
- 全钥匙 SICC 的 `priceOverrides` / `stockOverrides` 先查自定义模板 ID `b6f0079070ece11c171acff9`；没有时回退查原版 SICC 模板 ID `5d235bb686f77443f4331278`。排除全钥匙 SICC 必须写自定义模板 ID；原版 SICC 是否上架由原版模板 ID 控制，两者互不影响。
- 要恢复默认值，删除对应覆盖项并重启服务端即可。

## 价格、库存与商品生成规则

1. **基础目录**：从本机 SPT 4.1.6 基准 `items.json` 生成，只收录 `_type == "Item"` 且 `_props.Prefab.path` 非空的模板（4469 个）。被排除的是 120 个 `_type=Node` 模板和 84 个 prefab 路径为空的 Item。
2. **默认预设与补全**：武器按 `globals.json → ItemPresets` 中有 `_encyclopedia` 的默认武器预设生成整枪树；护甲/头盔按带 `_encyclopedia` 的默认装备预设生成整套树。其余普通物品按模板生成单个根商品；其中没有默认预设的护甲/头盔，按槽位首个过滤器补上 `locked=true` 的内置插板（7 个根、20 个子件）；弹药包按第一个堆叠槽的默认弹种补上整组数量（213 个根、213 个子件）。目录共 4469 个根候选，其中 4113 个在默认价格下能组成完整价格。
3. **单个模板的基准价**（按顺序取第一个非空值）：
   - `priceOverrides[模板 ID]`；
   - 基准 `prices.json`（跳蚤价表）的值；
   - `handbook.json` 中大于 0 的价格。
4. **根商品总价** = 该商品树中**所有节点**的基准价之和 × `priceMultiplier`，使用四舍五入（`AwayFromZero`）到整数卢布，最低 1 卢布。树中任何一个节点缺价时，该根商品默认不上架，直到用 `priceOverrides` 为缺价模板补价。
5. **库存**：默认根物品 `UnlimitedCount=true`、`StackObjectsCount=9999999`；写了 `stockOverrides` 的根物品改为 `UnlimitedCount=false`、`StackObjectsCount=N`。库存覆盖按根商品模板 ID 生效；商人每 3600 秒（或 `trader.json` 配置的默认刷新间隔）随 SPT 重置补满。
6. **其它**：无按玩家限购字段；货币为卢布；`loyaltyLevels` 的四级要求均为 0，所有报价的忠诚等级为 1，四个等级初始即满足。

默认数据下，354 个候选根商品完全没有完整价格，另 2 个复合预设因缺少 5 个子模板价格被跳过，因此默认是 **4113 个物品根商品**。按模板覆盖补价后，原先被跳过的根商品会自动出现。

## 全钥匙 SICC 细节

- 自定义模板 ID：`b6f0079070ece11c171acff9`；父模板设为 SPT 基准里的 `62f109593b54472778797866`（`RandomLootContainer` 节点）。客户端因此用 `SingleUseContainer` 类构造它，右键菜单才会出现原版「拆开」按钮；它没有普通 SICC 的 5×5 格子，也没有「打开」选项。外观资源仍通过克隆自原版 SICC（`5d235bb686f77443f4331278`）的模板引用。
- 服务端在 `OnLoadOrder.Preload` 注册自定义模板并改写本地化；未修改任何游戏数据文件。
- 服务端 Harmony 前缀接管 `InventoryController.OpenRandomLootContainer`：仅当请求根物品是自定义 SICC 时走本模组逻辑，其他容器原样交回 SPT。
- 流程：校验 → 用 `InventoryHelper.CanPlaceItemsInInventory` 预检仓库空间 → `AddItemsToStash`（`FoundInRaid=false`、`UseSortingTable=false`）逐把加入 241 把钥匙 → 确认无 warning 且新增数量、模板集合完全匹配 → `RemoveItem` 消耗 SICC。
- 若仓库空间不足：不会调用加物品逻辑，返回错误并保留 SICC。若加入过程中出现 warning 或校验失败：按新增物品 ID 差集回滚仓库及响应里的 `NewItems`，保留 SICC。
- 客户端仅对自定义 SICC 拦截「拆开」：非战局中先显示确认窗口（原文说明 241 把钥匙、全部不 FiR、不去重、SICC 会被消耗、空间不足会整单取消）；取消则不发送请求。确认后调用原版 `ItemUiContext.UnpackItem`，服务端返回失败时再显示错误窗口。
- 「只在非战局可拆」由客户端入口判断，服务端没有单独校验战局状态；正常界面无法在战局内发起。不要用修改过的客户端在战局中发送该事件。
- 同一时刻只允许一次拆开确认/请求；成功、失败或异常后都会释放该占位。

## 边界情况与常见问题

- **其他模组新增的物品会加入吗？** 不会。目录在开发时由本机 4.1.6 基准数据生成并随模组打包；服务端只读取随模组分发的 `Data\catalog.json`，不会扫描、合并或自动检测内容模组（WTT 等）在运行时新增的物品、预设或报价。其他模组若在运行时修改基准模板的价格、预设或属性，也不会触发本模组重新生成商品树或价格快照。启动时只对目录内每个节点的模板 ID 在当前模板表做存在性检查：模板仍存在就按打包的树和价格生成；某根商品所需的模板已被移除时整根跳过并计入 `skippedMissingTemplate`。对其他模组的模板填 `priceOverrides` 只可能通过语法校验，不会凭空新增报价；该覆盖只替换 `catalog.json` 中已存在的模板的基准价。不在运行时模板表中的未知 ID 会被忽略并写入 warning。`stockOverrides` 与 `excludedTemplates` 同样不会为目录外的模板创建报价。
- **无价物品如何跳过？有兜底吗？** 没有兜底。每个节点按 `priceOverrides`（必须为正数）→ `prices.json` → `handbook.json` 中大于 0 的价格依次取基准价；都取不到（或 handbook 价格为 0）就是缺价。任意一个节点缺价，整根商品不上架，不会按 1 卢布或 0 卢布占位。默认目录有 354 个单根候选缺价，另有 2 个默认预设因 5 个子模板缺价被跳过。`priceOverrides` 在启动时按模板 ID 替换基准价：给缺价的单根模板补价即可；对复合预设必须补齐该预设所有缺价子模板（仅覆盖根模板不够）。当前 5 个缺价子模板是 `67446fdd752be02c220f27b3`、`68c2d8a05a62f5af2d095fe7`、`68c2de2248616dad9e081d00`、`68c2e040f5b74996770e140c`、`68c2e074f9ad4682dd0d5c1d`。无需重新生成 catalog，改配置并重启服务端后生效；价格仍按 `(各节点基准价之和，含覆盖值) × priceMultiplier` 四舍五入到整数卢布，最低 1 卢布。无价根被跳过只在 `[Furina-Trader] Assort summary` 的 `skippedNoPrice` 中汇总计数，不会逐个物品写日志；非法的覆盖项会逐条写 warning 并忽略。
- **跳蚤禁售品如何处理？** `CanSellOnRagfair=false` 不是过滤或调价条件；这类物品只要属于 `_type=Item`、prefab 路径非空且整棵树基准价齐全，就和普通物品一样上架。价格遵循同一公式（`priceOverrides` → 基准 `prices.json` → handbook 大于 0 的价格，再乘倍率），没有针对跳蚤禁售的加价、减价或单独分类。本模组商人本身不上架跳蚤市场。`_type=Node` 的 120 条模板和 84 个 `_props.Prefab.path` 为空的 Item 在生成目录时就被排除（与是否有价、是否跳蚤禁售无关），无法通过覆盖项重新上架。原版 SICC 仍作为普通基准商品正常出现。全钥匙 SICC 是手工条目，不走全物品目录或跳蚤筛选：它复用原版外观并设置为一次性容器；价格为原版 SICC 的基准价 `1,759,720` 卢布（`priceOverrides` 先查自定义 ID，再查原版 SICC ID），随后乘 `priceMultiplier` 并四舍五入、最低 1 卢布；它固定排在报价首位，不因跳蚤禁售标志被过滤，也不会作为跳蚤商品上架。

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

  脚本用标准库读取上述本机文件并覆盖 `Server\Data\catalog.json` 与 `Server\Data\sicc-keys.json`。当前模板 ID、商人 ID 是固定在 `Shared\FurinaConstants.cs` 与 `sicc-keys.json` 的稳定标识；若基准数据改变导致 241 把钥匙数量变化，需要同步评估代码中的校验常量。

## 已验证与未验证

### 已做的离线检查

- `dotnet build .\FurinaTrader.Server.csproj -c Release`：成功，0 警告 0 错误；`FurinaTrader.Server.dll` 约 43.5 KiB。
- `dotnet build .\FurinaTrader.Client.csproj -c Release`：成功，0 警告 0 错误；`FurinaTrader.Client.dll` 约 14 KiB。
- 用 Python 将 `Server\Data\catalog.json` 与本机 4.1.6 的 `items.json`、`prices.json`、`handbook.json` 逐项核对：
  - 4469 个候选根商品与「`_type=Item` 且 prefab 路径非空」集合完全一致；
  - 每个节点模板存在、父子索引拓扑正确、节点 `basePrice` 与回退规则一致；
  - 可完整定价的 4113 个根商品共 5979 条物品记录；全部 4469 个根商品共 6340 条记录；354 个无价根、5 个无价子件；
  - 7 个护甲根补入的 20 个锁定插板子件与 213 个弹药包补入的 213 个弹药子件（共 233 个节点）全部有基准价，父索引与槽位正确；
  - 241 把钥匙无重复且与 Key 类后代集合一致；自定义 SICC 模板 ID、商人 ID 与基准数据无冲突；
  - `trader.json` 的 4 个忠诚等级和刷新时间、头像路径等字段已检查。
- 未复制游戏 DLL；默认 `bin\Release\` 仅包含自建产物与 `Data\`。

### 尚未验证（必须由你本人在游戏内确认）

- 开发者没有启动游戏、启动器或 SPT 服务端做运行时测试，也没有做过游戏内购买、拆开、仓库检查。
- 用户侧运行记录（2026-12-19 本地时间）：修复 `QuestAssort` 键大小写后，服务端启动成功；日志显示客户端已请求芙宁娜的头像 `/files/trader/avatar/furina_trader.jpg` 与报价 `getTraderAssort/50a657066b26143f24f86f09`。购买、拆开、仓库检查仍未验证。
- 客户端 Harmony 补丁在 4.1.6 的实际表现（确认窗口、取消、错误后回退的提示、SICC 被消耗后 UI 更新）尚未实机验证。
- 与服务端、客户端和 `BlueheadsAIOTrader` 的完整运行时共存未验证；用户侧日志显示两者在同一次启动中均成功加载，但购买/拆开等交互未专门测试。
- 内容模组（WTT 等）新增的物品不在基准目录内，这是按需求确定的范围。
- 高负载下 4114 个根商品的商人界面加载/滚动性能未测试。

## 游戏内验收清单（由你本人操作）

1. 启动前确认备份和安装路径正确；启动游戏后，在服务端日志里搜索 `[Furina-Trader]`，应看到 `Registered trader 50a657066b26143f24f86f09` 和 `root offers` 统计，不应出现 `Fatal error`。BepInEx 日志里应有插件加载信息。
2. 打开商人列表，应看到「芙宁娜」（英文界面为「Furina」）、自定义头像和简介；打开后商品列表能加载。默认应约 4114 个根报价（可能随你改过的配置变化）。
3. 抽查：一把带配件的枪（应有配件与弹匣内弹药）、一件带插板的护甲或头盔（可特别看 `item_equipment_helmet_6b47covered_winter` 等 7 件补全插板的护甲）、一个弹药包（如 `ammo_box_556x45_xx_m193ball`，应有整组弹药）、原版 SICC、自定义「全钥匙 SICC」、任务钥匙（如 `Quest Drugs Key`）。
4. 用足够卢布购买全钥匙 SICC；默认倍率 1.0 时价格为 1,759,720 卢布。它进入仓库后右键应出现「拆开」，且没有「打开」；战局内不应出现拆开选项。
5. 点击「拆开」→ 应弹出二次确认；取消后 SICC 仍在、没有新增钥匙。
6. 在仓库有足够空间时确认：应收到 241 把钥匙（包括 3 把任务钥匙与 14 张钥匙卡，以及 1×2 的 `item_key_labyrinth_torch`）；所有钥匙均非 FiR；重复已有的钥匙也会补发；SICC 消失。
7. 占满仓库后再买一个 SICC 并尝试拆开：应提示空间不足，没有新增任何钥匙，SICC 仍在；腾出空间后可再次成功拆开。
8. 修改 `Data\config.json` 测试 `priceOverrides`（例：给一把默认因缺价未上架的物品补价）、`stockOverrides`、`excludedTemplates`，重启后确认生效、日志有统计；把 `enabled` 改为 `false` 后确认商人与 SICC 都不再出现。最后恢复默认配置。
9. 卸载测试：移走两个安装目录后重启，确认临时模板与商人不再存在（不会改玩家存档或基准数据）。

## 特别鸣谢

- **开发到护甲内嵌插板与弹药包子物品补全时**：我们参考了 **@bluehead24（bluehead）** 的 **[AIOTrader-For-SPT](https://github.com/bluehead24/AIOTrader-For-SPT)** 中 `InsertLockedPlate` 与 `InsertAmmoPack` 的实现。其中“**单节点护甲根按槽位首个 `locked=true` 过滤补上锁定插板**”以及“**弹药包按首个堆叠槽补上默认弹药栈，并写入对应的 `StackObjectsCount`**”的逻辑被改编并独立实现在本项目的 [generate_catalog.py](tools/generate_catalog.py) 中。没有复制其源代码、商人/模板/物品 ID、数据表或头像等资源。原项目采用 MIT License（Copyright (c) 2025 bluehead），许可证原文见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。
- **开发 SPT 4.1.6 自定义商人注册时**：参考了 @bluehead24（bluehead）的 AIOTrader-For-SPT 中自定义商人的接口用法与数据格式（`TradersTable`、`TraderConfig`、`ImageRouter`、`LocaleTable` 的 transformer、`TraderBase` 与报价表字段）；本项目的注册、本地化与报价生成逻辑为独立实现，不依赖它的 DLL 或安装目录。

### 其他参考来源

- **SPT 团队与《逃离塔科夫》/ Battlestate Games**：本机 SPT 4.1.6 的 `SPTarkov.Server.Core.dll`、`Assembly-CSharp.dll` 等运行时 DLL 与基准数据库用于核验 4.1.6 的 API；模组不包含或再分发任何游戏/SPT DLL 或原始数据文件。感谢 SPT 社区。
- **SPT 4.1.6 本机 DLL 的只读反编译**：用于核对 `CustomItemService`、`InventoryHelper`、`InventoryController.OpenRandomLootContainer`、客户端 `SingleUseContainer` / `BaseItemContextInteractions` / `ItemUiContext` 的实际签名与行为；这些内容仅用于接口核验。

## 许可证

[MIT License](LICENSE) © 2026 白丝小猫娘
