# 兼容性

> 本文档说明目录模式与模组加载时机、跳蚤市场卖家与前置条件、刷新计时、Harmony 补丁兼容与降级，以及与其他模组共存的注意事项。
>
> 相关文档：[配置与商品规则](configuration.md) · [验证与验收](verification.md) · [主 README](../README.md)

[English](en/compatibility.md)

## 刷新计时与兼容性

- 四位商人注册时各向 SPT 的 `TraderConfig.UpdateTime` 写入一条自己的条目，区间是 `[refresh, refresh]`；`refresh` 在启动时读取全局 `TraderConfig.UpdateTimeDefault`（基准为 3600），非正或读不到时回退到 3600。`Data\traders\*.json` 里的 `nextResupply` 不是最终决定值：`TraderController.Load()` 会调用 `TraderHelper.GetNextUpdateTimestamp()` → `GetTraderUpdateSeconds()`，取第一条 `TraderId` 匹配的 `UpdateTime` 条目；没有条目时才使用 `UpdateTimeDefault` 并补入一个条目。到期后由 `TraderAssortHelper.ResetExpiredTrader` 重置报价并重算 `Base.NextResupply`。
- 冲突规则就是“第一条匹配的 `UpdateTime` 条目生效”。安装的 SVM 只修改原版 Fence 的 `UpdateTime`（`StockTime × 60` 秒），不修改我们的条目或 `UpdateTimeDefault`，因此**目前与 SVM 没有计时冲突**。若其他模组有意覆盖同一商人 ID 的条目或整个列表，以启动后实际保存在 `UpdateTime` 中的条目为准；本模组不做额外互操作，也不热重载。
- 本模组没有单独的刷新间隔配置项；要整体改节奏，可以改 SPT 全局的 `TraderConfig.UpdateTimeDefault`，或由有意覆盖 `UpdateTime` 的模组来调整。SVM 的其它交易商选项（如价格或数量倍率）仍可能影响本模组的报价，这属于另一类兼容性范围，尚未专门实机验证。

## 两种目录模式与模组加载时机

- **基准快照模式（`enable_mode_items=false`，默认）**：目录由开发时的脚本按本机 SPT 4.1.6 基准 `items.json`、`prices.json`、`handbook.json`、`globals.json` 生成并随包分发。服务端只读 `Data\catalog.json`，不会扫描其他模组的内容。启动时仍会检查目录内每个节点的模板 ID 是否存在于当前模板表；某根商品所需的模板已被移除时整根跳过并计入 `skippedMissingTemplate`。
- **实时扫描模式（`enable_mode_items=true`）**：服务端在 `OnLoadOrder.TraderRegistration + 99999`（`399999`）的加载时机扫描**当下的** `TemplateTable`、`PresetHelper.GetDefaultPresets()`（默认武器 + 默认装备预设）与实时价格表，然后按相同规则生成商品树，并用同一套 `TraderDefinitions.Classify` 规则把实时根商品分到四位商人。它只反映扫描时已经注册的内容；其它模组若在本模组之后才注册模板、预设或价格，不会被本次扫描看到。目录不会热更新或按需重建；改变模组组合后请重启服务端。实时模式不是对所有模组的兼容性保证，尤其是会改动基准模板/预设在运行期保持可变的内容模组。

### 其他模组新增的物品会加入吗？

默认基准模式不会：只读随包的 4.1.6 基准 `catalog.json`，不扫描、不合并、不热更新。`enable_mode_items=true` 时，服务端在启动的 `399999` 时机读取**当时**的模板表、默认预设与价格表并重建目录：届时已经注册且满足「`_type=Item` 且 prefab 路径非空」的模板会进入目录；其默认武器/装备预设、槽位插板、弹药包补全与价格也随之读取实时数据。扫描之后才注册的模组内容不会被看到，运行时对模板/预设/价格的后续修改也不会触发重建。该模式只影响本模组自己的报价，不会修改其他模组；完整兼容性取决于各模组的加载时机与数据，尚未实机验证。实时新增的根商品同样按厂商父链归入四位商人；不属于任何特定父链的归刻俄柏。

## 跳蚤市场卖家与前置条件

- 四位商人在注册成功后会确保其 ID 存在于 `RagfairConfig.Traders`：表里没有才写入；已有相同 ID 时保留原值并写一条 warning，不覆盖其他模组的配置。成功日志会列出四个卖家 ID（`rossi=…, furina=…, kei=…, ceobo=…`）。
- SPT 的 `RagfairServer` 会在启动（`RagfairCallbacks.OnLoad`，晚于本模组的加载时点）和每次补货时从交易商报价生成跳蚤报价；因此 `enable_mode_items=true` 收录的模组物品同样可在跳蚤市场按物品搜索到。
- **跳蚤市场前置条件**：上述跳蚤报价能否出现还取决于 SPT 的 `ragfair.json`。本模组不修改该文件；本机 SPT 4.1.6 默认 `dynamic.blacklist.traderItems=false`，此时交易商报价不会按物品的 `CanSellOnRagfair` 标志再次过滤。若把它设为 `true`，SPT 的 `RagfairOfferGenerator.GenerateFleaOffersForTrader` 会跳过 `CanSellOnRagfair != true` 的交易商报价（本模组的跳蚤禁售品和全钥匙 SICC 就属于这类）；这不会影响商人的普通报价列表。排查跳蚤缺货前请先确认这个开关。
- 跳蚤禁售品（`CanSellOnRagfair=false`）不是本模组的过滤或调价条件：可用根商品仍会正常上架并按父链分流，定价见 [配置与定价 FAQ](configuration.md#配置与定价-faq)。
- 若某种商品未出现在跳蚤市场，先检查 `dynamic.blacklist.traderItems` 是否为 `false`，以及日志里是否有 `ragfair-no_trader_assorts_cant_generate_flea_offers` 或含 `flea` 的 warning。

## Harmony 补丁兼容与降级

- 客户端与服务端都会记录目标方法的完整签名；若某个目标缺失或签名变化，只降级依赖它的功能（SICC 置顶、二次确认、SICC 拆包或回购兜底价），四位商人与普通报价仍会加载。启动日志中的 `Patch status:` 可用于核对各补丁状态。
- 涉及的目标：客户端 `TradingGridView.ApplyFilter`（报价排序 Transpiler）与拆包确认流程；服务端 `InventoryController.OpenRandomLootContainer` 前缀与 `TraderController.GetItemPrices` 后置补丁。目标缺失或模式匹配失败时只降级对应功能，不会阻止四位商人注册。
- 实现位置：`Client/ClientPatchManager.cs`、`Server/ServerPatchManager.cs` 以及两端的 `PatchDiagnostics.cs`。

## 与其他模组共存

- 本模组不依赖也不修改 `BlueheadsAIOTrader`。两者同时启用的共存情况未经专门测试，商品重复属于预期。服务端、客户端与 `BlueheadsAIOTrader` 的完整运行时共存尚未验证（见 [验证与验收 → 尚未验证](verification.md#尚未验证必须由你本人在游戏内确认)）。
- SVM 只修改原版 Fence 的 `UpdateTime`，目前计时无冲突（见 [刷新计时与兼容性](#刷新计时与兼容性)）；SVM 的其它交易商选项（价格或数量倍率等）仍可能影响本模组报价，尚未专门实机验证。
- 其它新增或修改模板、预设、价格表的模组，受 [两种目录模式与模组加载时机](#两种目录模式与模组加载时机) 中的加载时机约束；实时扫描不是通用的兼容性保证。
