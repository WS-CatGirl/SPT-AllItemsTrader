# 验证与验收

> 本文记录**离线验证**、**已部署构建**与**用户本人实机验收**。三者不是同一件事：构建和自动化规则测试可以由开发者离线重复；游戏内结果来自用户在 `18a5953` 构建上的实际反馈。开发者没有启动游戏、启动器或 SPT-start-check，也没有代替用户做游戏内验收。
>
> English: [docs/en/verification.md](en/verification.md)

## 1. 当前状态

- 验收对象：**`18a5953059ce66dced8de4d04206215f235e8cbb`**（`feat/first-contact` 分支上的提交）。它包含已通过 PR #5 合入的 `feat/trust-takes-time` 工作（`b766790` 的 `bigmap` 修复以及此前的主线 02、私信和审查跟进）。PR #6 已于 2026-12-23T16:50:23Z 合并入 `main`（merge commit `4441d9adae1f9c2ed1db4a8967b5419a83d6d12e`，合并人 WS-CatGirl；PR #7 随后合入）。`main` 在 `18a5953` 之后还有服务端文案、测试与文档的审查跟进提交，尚未重新部署，也没有它们的新构建实机验收记录；本文件第 3 节的实机结果仍对应 `18a5953`。**当前 `feat/trust-takes-time-02` 分支（未合并、未部署、未实机验收）新增主线 03《信任是需要时间的-02》并移除主线 02 的陈千语 `TraderUnlock`；本分支只有离线验证结果（见第 2 节），不改变下面 `18a5953` 的历史验收结论。**
- 2026-12-23 21:56（UTC+8），在用户授权、停止进程并完成备份后，将 `18a5953` 的服务端 Release 构建部署到本机：服务端 DLL 154,624 字节，SHA-256 `406CB8BDF5701D9B1091D72407D9034F7EAA698F3C7340D3482ADAA0BC7C3675`。客户端源码自 2026-12-22 的构建以来未改动，继续使用当时安装的 DLL（SHA-256 `79740AF03984E81E423417C58170DAAD630597C0A28F8FB0F2ECB76316043943`）。运行时 `Data/config.jsonc` 保持 `B069310ABC501FFFB5AFD1FCC297D6E631CDF18436E562659891607BBBF9DF53`，未被仓库默认配置覆盖。
- 部署备份：`E:\Escape From Takov\work\backup\trust-takes-time-bigmap-18a5953-20261223-215642`。
- **用户实机验收结论：通过。** 2026-12-23，用户在新档上确认主线 01、主线 02、陈千语原生解锁与跳蚤市场锁定边界均通过；**关键原生流程没有使用 Skipper 跳过**。更早使用 Skipper 推进测试的记录仅作辅助，不计为原生流程验收。
- 已安装的 `18a5953` 构建中，新档解锁链为 **芙宁娜 → 陈千语**（历史验收对象）；当前 `feat/trust-takes-time-02` 分支的新档只由《初次联系》解锁芙宁娜，完成主线 02、03 均不解锁任何商人，陈千语、洛茜与刻俄柏的解锁任务尚未实现。

## 2. 离线验证（当前分支 `feat/trust-takes-time-02`，2026-12-24）

- `dotnet build .\FurinaTrader.Server.csproj -c Release`：通过，0 warning / 0 error。
- `dotnet build .\FurinaTrader.Client.csproj -c Release`：通过，0 warning / 0 error。
- `dotnet run --project .\tests\FurinaTrader.Tests\FurinaTrader.Tests.csproj -c Release`：**18 passed / 0 failed**。覆盖任务模板、空条件桶回归、奖励与解锁边界、Boss/枪械判定、`bigmap`/大小写/储备站隔离、手交来源校验、侧车默认根目录，以及主线 03 的击杀数值、`Weapon` 语义、Boss 角色精确匹配、奖励清单、中英文文案与主线 02 移除 `TraderUnlock` 等回归。
- `python .\tools\check_catalog.py`：通过。
- `git diff --check`：通过（仅有 LF/CRLF 换行提示，没有空白错误）。
- 早前的只读 SPT 元数据核对确认 `HandlePostRaidPmc` 第 4 个参数（索引 3）名称是 `isDead`，第 5、6 个是 `isSurvived`、`isTransfer`；来源补丁安装前会按名称校验这 8 个参数，失败时只禁用任务 02，不阻断其他功能。

## 3. 用户实机验收结果（2026-12-23，`18a5953` 构建）

### 3.1 主线 01《初次联系》

- 新档四位商人初始锁定，旧档不重新锁定、不迁移。
- 在储备站击杀常规格鲁哈尔（用户报告的实际目标为 `bossGluhar`）并成功撤离后，首次解锁芙宁娜；首次解锁的 NPC 私信正常出现，**没有第二次发送**。更早的负面边界（死亡、MIA、LEFT 不合格等）测试通过。
- 解锁后任务正常出现，**手动接取**，不会自动接取或错误显示“进行中”；任务面板默认配图和简体中文/英文条件文案正确。
- 在工厂、储备站、实验室等 5 张地图用枪械实测不同 Boss、Scav 与玩家 Scav 的击杀计数正确，任务可正常完成；完成弹窗信息与时机正确。
- 首次奖励正确：150,000 卢布、2,500 EXP、芙宁娜声望 +0.02、AFAK ×3、Propital ×3。完成主线 01 不会解锁任何新商人。
- 负面边界、防重复发奖与重新登录后的持久化测试均通过。

### 3.2 主线 02《信任是需要时间的-01》

- 完成主线 01 后任务出现，可手动接取。
- **真实海关 FiR 来源**：用户在成功撤离的真实海关战局带出指定 FiR 物资后，来源侧车 `SPT_Runtime\user\profileData\<profileId>\furina-trader-trust-takes-time.json` 的 `QualifiedCounts` 出现正增量。2026-12-24 凌晨只读核对本机测试档侧的侧车：`Version = 1`，`QualifiedCounts["5448fee04bdc2dbc018b4567"] = 3`（0.6 升瓶装水 ×3）。
- 正常手动 `HandoverQuest` 通过来源校验；库存或合格数量不足时请求被拒绝，且不会吞掉物品。
- 储备站限定、带 `WeapClass` 枪械的 Scav / PMC / Glukhar 击杀目标计数正常，任务可以完成。
- 首次奖励正确：300,000 卢布、4,000 EXP、芙宁娜声望 +0.03、Grizzly ×2、eTG-change ×2；陈千语的**原生 `TraderUnlock`** 首次完成时正常触发且只触发一次（以上为 `18a5953` 历史构建结果）。重复发奖与负面边界测试通过；重登后进度保留。**当前分支已移除该 `TraderUnlock`，首次完成不再解锁陈千语；此变化尚未部署或实机验收。**

### 3.3 跳蚤市场锁定边界

- **最终复测（新档，`18a5953` 构建）**：锁定商人的交易商报价在跳蚤市场搜索结果中不显示，也不可购买；未发现能绕过锁定的可见报价。
- 证据边界：服务端没有按 `Trader.Unlocked` 过滤 `RagfairConfig.Traders` 的报价，已验证的是锁定商人不能通过跳蚤市场购买。**更早旧构建的截图中曾看到带「未解锁」标记的报价可见但不可购买**；该历史记录保留，不与最终复测的“不显示”混写。具体的搜索关键词、逐项目标商人和原始截图未随最终测试汇总提供，此处不编造。

## 4. 未单独复测 / 证据边界

- 本轮最终验收的结论来自用户本人口头/PR 汇总；开发者没有参与游戏内操作，也没有读取完整游戏日志逐条比对。上面只记录用户明确报告的结果。
- Skipper 仅在早期开发测试中用于跳步推进，不是原生流程验收依据；“原生流程通过”限定为最终验收的关键路径未使用 Skipper。
- 来源计数是每模板累计的 **FiR 净增量账本**，不是逐件来源追踪或反作弊。带入旧 FiR 未带回可能少计、不会多计；额度与具体物品实例解绑等已知边界仍见 [主线任务 02 规格](design/trust-takes-time.md)。
- 旧存档、非 `ch`/英文语言、其他地图/武器组合与极端并发/异常 I/O 没有在本轮逐项单独复测；代码保留 fail-soft 与异常告警路径。
- 自动化测试验证规则与模板不变量，不能替代真实游戏客户端；本文件第 2 节的通过只代表离线检查。

## 5. 历史修复摘要

- 空 `Started` / `Success` 条件桶曾使客户端把未接取任务显示为“进行中”；已移除空桶并新增回归。
- 旧构建曾在主线 01 完成后错误解锁陈千语；主线 01 奖励不含 `TraderUnlock`。历史 `18a5953` 构建中，主线 02 首次完成曾通过原生 `TraderUnlock` 解锁陈千语；当前 `feat/trust-takes-time-02` 分支已移除该奖励，完成主线 02 与新增的主线 03 均不解锁任何商人（陈千语的解锁任务尚未实现）。
- 任务面板默认图、中英文条件文案已补齐；AFAK/Propital/Grizzly/eTG-change 不可堆叠，因此各为多条独立奖励，不是重复发放。
- 来源侧车默认根使用 `AppContext.BaseDirectory\user\profileData`，相对服务端程序目录而不依赖进程 CWD；安装来源补丁前按名称校验 `HandlePostRaidPmc` 的 8 个参数。
- 海关地点条件使用真实 SPT 地点 ID `bigmap`（显示名 `Customs`），并覆盖大小写与 `RezervBase` 隔离回归。

## 6. 回滚

本次部署只覆盖服务端模组 DLL。回滚时停止进程，将 `E:\Escape From Takov\work\backup\trust-takes-time-bigmap-18a5953-20261223-215642` 中备份的旧服务端 `FurinaTrader.Server.dll` 复制回 `E:\Escape From Takov\SPT_Runtime\user\mods\Furina-Trader\`。玩家测试档是用户授权后用测试模板替换的，旧档未单独备份；安装目录备份不包含玩家 profile。
