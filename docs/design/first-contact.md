# 主线任务 01 规格：《初次联系》 / First Contact

> **状态：主线 01 的实现、离线验证与历史用户实机验收完成（2026-12-23，`18a5953` 构建；关键原生流程未使用 Skipper）。** 规格已由用户确认；`feat/first-contact` 已包含任务注册、芙宁娜触发解锁、陈千语显示资料迁移与离线规则测试。较早构建暴露的配图空白、原始目标 ID、错误解锁奖励、空条件桶导致未接取即显示“进行中”等问题均已修复。`18a5953` 包含服务端与客户端 Release 的离线验证（均 0 warning / 0 error，规则测试 15 passed / 0 failed）以及主线 02 的 `bigmap` 修复；用户已完成新档实机验收：触发、私信只发一次、手动接取、面板显示、击杀计数、奖励、负面边界、防重复发奖、重登持久化与跳蚤市场锁定边界均通过。PR #6 已于 2026-12-23T16:50:23Z 合入 `main`（merge commit `4441d9a`）。**后续 PR #9 的功能提交 `e017e8b` 新增主线 03、调整主线 02（移除陈千语 `TraderUnlock`、成功文案预告主线 03），已部署到当前 SPT 4.1.6 测试环境（仅替换服务端与客户端两个 DLL，保留 SHA-256 记录，无正式 Release）并通过用户 2026-12-24 实机验收（用户反馈全部验证通过、无需修改）；新档现在只由本任务解锁芙宁娜，完成主线 02、03 均不解锁任何商人，陈千语解锁路径尚未实现/已调整，旧档已解锁陈千语不回锁。** SPT 4.1.x 停止继续开发，后续转向 SPT 5.0.0（服务端阶段 1 已完成，客户端尚未迁移，详见 README）；历史 `18a5953` 的部署与验收边界单独保留。开发者没有启动游戏或启动器；2026-12-22 仅单独启动服务端做只读接口核对；之后按授权用测试模板替换新档，游戏内结果由用户本人反馈。详见 [验证与验收](../verification.md)。

## 1. 本轮已确认的规格

| 项目 | 已确认内容 |
| --- | --- |
| 定位 | 第一波主线任务，任务 01；玩家完成的第一次“试炼”，也是芙宁娜首次联系玩家 |
| 触发 | 玩家在**储备站（Reserve）**第一次击杀 Boss **格鲁哈尔（Glukhar）**并成功撤离 |
| 发布商人 | 芙宁娜（Furina） |
| 任务目标 | 在任意地图使用任意枪械，分别击杀 **10 名 Scav、10 名 PMC、1 名 Boss** |
| 任务奖励 | 150,000 卢布、2,500 EXP、芙宁娜好感 `+0.02`、AFAK 血包 3 个、Propital 注射器 3 根 |
| 人物关系 | 芙宁娜谁也不认识；她需要玩家，却要先看到玩家的诚意 |
| 首版文本 | 简体中文与英文；仅使用原生任务面板文本与完成提示，不做独立对话或语音 |
| 后续衔接 | 完成本任务不解锁任何新商人；历史 `18a5953` 中主线 02 曾解锁陈千语（仅属旧构建）。PR #9 的功能提交 `e017e8b` 已移除主线 02 的 `TraderUnlock` 并调整成功文案，完成主线 02、03 均不解锁任何商人；陈千语、洛茜与刻俄柏的解锁路径尚未实现/已调整，旧档已解锁陈千语不回锁；新档仅由本任务解锁芙宁娜 |

本任务只处理芙宁娜与《初次联系》。它不把四位商人的完整剧情、陈千语个人委托或全部世界观补完塞进同一个交付批次。陈千语的游戏内显示名、简介与头像迁移属于同分支的独立配套改动，不改变本任务的范围。

## 2. 人物与叙事口径

芙宁娜来自提瓦特的枫丹，曾是欧庇克莱歌剧院最耀眼的明星。她突然来到塔科夫，孤身一人，既没有观众，也没有能依靠的熟人。她仍然习惯用华丽的措辞、舞台式的自信和一点小骄傲把自己包起来，但这一次不是她在施舍追随者，而是她想确认：眼前这个从枪声里活下来的人，是否值得自己托付信任。

她在储备站看见了玩家击倒格鲁哈尔并离开的那一幕。让她在意的不是“又有一个强者”，而是有人能在最不讲道理的战斗里活下来。她不想把求助说成求助，于是把它包装成一场试演：先交给你三份答卷，证明你足够可靠，之后才愿意谈接下来的合作。

因此，这份文案尽量避免两种写法：

- 不把芙宁娜写成无所不知的引路人。她此时不知道陈千语、洛茜或刻俄柏在这里，也不提供三人的情报。
- 不把她写成只会哭泣、完全依附玩家的角色。她需要人，也有想活下去、想回去的理由；但她的认真藏在舞台腔后面。

“回去”是四位商人共同的长线目标。这一封初次来信只负责开场，不急着解释所有人穿越的谜底。

## 3. 玩家可见文案（中 / EN）

### 3.1 任务名

| 语言 | 文案 |
| --- | --- |
| 简体中文 | 初次联系 |
| English | First Contact |

### 3.2 任务描述：芙宁娜发来的信

**简体中文**

> 陌生的枪声停下之后，我一直在想——那个从储备站活着走出来的人，究竟值不值得我把手伸出去。
>
> 别误会，我不是在夸你。只是这片陌生的土地不会为任何人鼓掌，我总得为自己找一位还靠得住的搭档。这里没有我认识的人，也没有谁会无缘无故相信一位突然跌进枪声里的大明星。
>
> 所以，先让我看到你的诚意吧。用你手里的枪，交给我三份像样的答卷：十名 Scav、十名 PMC，再加一名 Boss。地图随你选，枪也随你选。
>
> 等你做到了，我们再谈下一幕。至于报酬，我已经一枚不少地替你留好了。
>
> ——芙宁娜

**English**

> Ever since the gunfire at Reserve fell silent, I have been asking myself one question: is the one who walked out alive truly worth offering my hand to?
>
> Do not mistake this for flattery. This unfamiliar land will not applaud anyone, so I need a partner I can still count on. I know no one here, and no one is going to trust a brilliant star who has tumbled into a world of gunfire out of nowhere.
>
> So show me a little sincerity first. Take whatever gun suits you and bring me three proper answers: ten Scavs, ten PMCs, and a Boss. Any map will do.
>
> Once you have done that, we shall discuss the next act. As for your payment, I have already set aside every last rouble.
>
> — Furina

### 3.3 任务背景：档案页 / 叙事备注

**简体中文**

> 芙宁娜来自提瓦特的枫丹，曾是欧庇克莱歌剧院里最耀眼的明星。某个无法解释的时刻，她离开了熟悉的舞台，孤身跌入这片被战争撕开的陌生土地。这里没有她认识的人，没有掌声，也没有人在等她的下一场演出。她最先学会的，是在枪声响起时先躲到掩体后面。
>
> 在储备站，她看见一个人击倒了格鲁哈尔，又活着离开了那里。那是她来到此地后第一次看见希望的模样：也许这个人能成为她的听众，成为她的搭档，成为她在陌生的世界里可以依靠的人。
>
> 可她是芙宁娜。哪怕需要帮助，也要把话说得体面；哪怕心里没底，也要先把幕布拉开。于是，她把求助写成了一份试炼：先证明你足够可靠，再谈今后的合作。至于藏在华丽辞藻背后的那一点不安，只能等下一幕开场时再说了。

**English**

> Furina comes from Fontaine on Teyvat, once the most radiant star of the Opera Epiclese. In a way no one can explain, she left the familiar stage behind and fell alone into a land torn open by war. She knows no one here. There is no applause, no audience, no one waiting for her next performance. The first thing this land taught her was to find cover when the shooting starts.
>
> At Reserve, she saw someone defeat Glukhar and walk away alive. For the first time since arriving, she caught a glimpse of hope: perhaps this person could be her audience, her partner, someone she could rely on in an unfamiliar world.
>
> But she is Furina. Even when she needs help, she must keep her dignity intact; even when she is uncertain, she must raise the curtain first. So she turns her plea into a trial: prove yourself reliable, and only then shall we speak of what comes next. Whatever unease hides beneath all that flourish will have to wait until the next act begins.

### 3.4 接取与完成提示（纳入首版）

| 字段 | 简体中文 | English |
| --- | --- | --- |
| 接取提示 | 很好，契约成立。别让我等太久，亲爱的搭档。 | Excellent. The contract is sealed. Do not keep me waiting too long, my dear partner. |
| 成功提示 | 十名 Scav，十名 PMC，还有一名 Boss……三份答卷，一份不少。哈，你果然没让我失望。拿着吧，这是你应得的：卢布、药，还有一位大明星难得的谢意。别太谦虚——你交上来的战绩，我可看得清清楚楚。至于我为什么偏偏找上你……下次见面，再告诉你。 | Ten Scavs, ten PMCs, and a Boss... Three answers, not one missing. Ha—you really did not disappoint me. Take this. You have earned every bit of it: roubles, medicine, and a rare word of thanks from a star. And do not be so modest—I have seen your record with my own eyes. As for why I chose you... I will tell you the next time we meet. |

当前拟只在任务面板和结算节点展示正文与提示；不新增独立对话树、语音、过场动画或专门界面。成功提示刻意不报出陈千语的名字，也不宣称芙宁娜认识她，以免和“谁也不认识”的设定冲突。陈千语如何登场，留给下一段主线设计。

### 3.5 首次解锁私信（2026-12-22 确认）

用户确认：玩家在储备站击杀格鲁哈尔并成功撤离后，打开游戏消息面板时，由芙宁娜发来一条未读私信，提醒玩家“来见我、主动接取任务”。消息只是通知，**不包含奖励或附件，不自动接取任务**。实现通过 SPT 原生 `MailSendService.SendLocalisedNpcMessageToPlayer` 向当前玩家发送一条芙宁娜对话消息，消息文本走正常本地化；在首次解锁成功之后尝试发送一次，已解锁的旧档或补发请求不会重复发信。消息发送失败仅写 warning，不影响解锁与战局结算。

**简体中文**

> 哦？你居然真的从储备站活着走出来了。Glukhar 倒下的动静，我在这儿都听得一清二楚——别误会，这可不是在夸你。只是……这片陌生的土地不会为任何人鼓掌，我总得为自己找一位还靠得住的搭档。而你的表现，勉强值得我把下一句话说完。
>
> 我替你留了一份试炼，叫《初次联系》。它可不会自己开场——我可没有替你点头。若你愿意赴约，就亲自来我面前，把这份约定亲口应下。
>
> 在你开口之前，这场试炼不会揭幕，你之后的表现也一笔都不会算数。别让我等太久呀，我亲爱的候选人。至于报酬……只要你把这场戏演好，一枚卢布都不会少。

**English**

> Oh? So you really did walk out of Reserve alive. I heard Glukhar fall from all the way over here—do not mistake that for praise. It is simply that this unfamiliar land will not applaud anyone, and I need a partner I can still count on. Your performance was... just barely enough to earn my next sentence.
>
> I have left a trial for you: First Contact. It will not begin on its own—and I certainly will not answer for you. If you intend to come, come to me in person and give me your word.
>
> Until I hear it from your own lips, the curtain stays down, and none of what you do afterward will count. Do not keep me waiting too long, my dear prospective partner. As for your reward... play your part well, and not a single rouble will be missing.

## 4. 已确认的玩法流程

本节描述用户确认的目标行为；对应实现已在 `18a5953` 中通过离线验证和用户实机验收（关键原生流程未使用 Skipper），详见 [验证与验收](../verification.md)。

1. **新档开场**：四位商人处于锁定状态；芙宁娜尚不认识玩家，也没有可接任务。
2. **埋下联系**：玩家在储备站击杀格鲁哈尔，并在该次行动中成功撤离。只有“击杀事实 + 本局撤离成功”同时成立，才记录首次联系触发；仅在其他地图击杀格鲁哈尔、或击杀后阵亡／失踪／主动放弃，都不触发。正常撤离、跑离（Run Through）与转场撤离（Transit）都算成功撤离；此前在其他地图或行动中击杀过格鲁哈尔不否决本次触发。
3. **芙宁娜出现**：战局结算后把芙宁娜设为已解锁，并用原生 NPC 私信向玩家发送 3.5 的提醒（不是奖励、不带附件）。玩家打开消息面板能看到来自芙宁娜的未读来信；回到藏身处能看见她，并获得可接取的《初次联系》。由玩家**主动接取**；接取任务之后才开始统计任务进度。
4. **完成试炼**：玩家在任意地图用任意枪械击杀目标敌人。三个目标都完成后，在任务面板交付。
5. **一次性结算**：发放 150,000 卢布、2,500 EXP、芙宁娜好感 `+0.02`、AFAK 3 个、Propital 3 根，并显示完成提示。
6. **推进主线**：首次完成只发放本任务奖励，**不解锁陈千语、洛茜、刻俄柏或任何其他新商人**；她们不会因为击杀数或本任务完成而出现。后续解锁由之后的主线任务设计决定；本任务奖励仍然只在首次正确交付时发放一次。

触发状态、任务进度、领奖记录与商人解锁都应持久化到玩家档案。优先使用 SPT 4.1.6 原生任务与档案机制；若“只在储备站计数的首次触发”无法仅凭原生可观察状态可靠恢复，需要新增持久化字段，则在实际操作玩家档案或游戏目录前说明字段、写入时机、备份与回滚方案，并按护栏取得对应授权。

## 5. 已确认的细节口径

以下规则已由用户确认；“实施时核对”只说明代码验证方式，不再重新开放规则选择。

### 5.1 “第一次击杀并成功撤离”怎么算？

只看**同一次战局**中是否在储备站击杀格鲁哈尔且最终结算为成功撤离。此前在其他地图或行动中击杀过格鲁哈尔不影响本次触发；在储备站击杀后阵亡、失踪或主动放弃都不算，下一次成功完成仍可触发。正常撤离、跑离（Run Through）与转场撤离（Transit）都算成功撤离；阵亡与失踪不计入。实现时需在 Runtime 中核对跑离和转场的结算状态，不能只凭枚举名称猜测。

### 5.2 三类击杀如何计数？

全部在**接取任务之后**、任意地图、由**任意枪械**造成击杀时计数；三类分别累计，单个 Boss 不重复算作 Scav。已确认口径为：

- **Scav**：普通 Scav。玩家以 Scav 身份进入战局不计入本任务的 Scav 目标，也不计其他目标。
- **PMC**：USEC 与 BEAR 阵营敌人；Rogues 计入 PMC。
- **Boss**：任意常规 Boss，包含格鲁哈尔及储备站以外的 Boss；每名只计一次 Boss 进度。

“任意枪械”按玩家实际用枪造成击杀来理解，不使用手雷、近战或环境伤害凑数。具体阵营、Boss 识别与武器类型必须对照真实 Runtime 的击杀/任务计数器口径实现并验证；若原生计数器会多算或漏算，需要在模组的计数层修正，而不是把这些偏差当成设计。

### 5.3 解锁后要自动接任务吗？

玩家撤离回到藏身处后，芙宁娜出现且《初次联系》处于可接取状态，由玩家主动点击接受。接取前不统计任务进度。

### 5.4 文案是否按此版落地？

中英文任务名、3.2 的书信、3.3 的背景、3.4 的接取与完成提示已获确认并采用。背景文案按游戏内可见的 `note`／档案页呈现；“亲爱的搭档”保留。文案中的“储备站”和“格鲁哈尔”对应任务触发地点与目标；完成提示刻意不提前说出陈千语的名字。

### 5.5 其他边界

本任务没有时限、没有失败条件；玩家即使阵亡也不清空已累计的有效击杀进度。任务不接受主动放弃（不可放弃），也不提供重置或重接入口。本任务以击杀进度为交付依据，不要求额外上交物品。

## 6. 奖励对照

| 奖励 | 数量 | 核对结果 |
| --- | --- | --- |
| 卢布 | 150,000 | 原生卢布货币，单格堆叠上限足够 |
| 经验 | 2,500 EXP | 通过原生 Experience 奖励结算 |
| 芙宁娜好感 | `+0.02` | 指向芙宁娜的 TraderStanding 奖励；不承诺直接升级忠诚等级 |
| AFAK | 3 个 | SPT 4.1.6 基线数据：1×1，单格堆叠上限 1 |
| Propital | 3 根 | SPT 4.1.6 基线数据：1×1，单格堆叠上限 1 |

奖励只在首次正确交付时发放一次，已由用户实机确认；奖励数量与未重复发放均通过。只读核对的 SPT 4.1.6 物品模板为：卢布 `5449016a4bdc2d6f028b456f`、AFAK `60098ad7c2240c0fe85c570a`、Propital `5c0e530286f7747fa1419862`。

## 7. 第一波验收标准（2026-12-23 实机验收通过，关键原生流程未使用 Skipper）

- 新档进入：四位商人仍锁定，芙宁娜没有可接任务；未触发前不会误看到《初次联系》。
- 触发边界：仅当次在储备站击杀格鲁哈尔并成功撤离，才触发芙宁娜解锁；其他地图击杀、同局阵亡或失踪不触发；同一次触发只记一次。
- 开关边界：玩家重新进入游戏后，若已完成触发，则解锁与任务状态仍保留，不会退回。
- 任务计数：接取后能分别识别任意地图、任意枪械造成的 10 名普通 Scav、10 名 PMC（含 Rogues）、1 名 Boss；三类按确认口径计数，不提前完成；玩家以 Scav 身份进入战局不计数。
- 奖励：交付一次准确得到 150,000 卢布、2,500 EXP、芙宁娜 `+0.02`、AFAK ×3、Propital ×3；重登、重复交付尝试不透支奖励。
- 连锁解锁边界：首次完成《初次联系》后只发奖，**不解锁任何新商人**；陈千语、洛茜与刻俄柏仍然锁定；不会出现额外的 `TraderUnlock` 效果。
- 文本：中文客户端与英文客户端均无占位 key，任务说明、背景与提示语意一致。
- 私信提醒：储备站击杀格鲁哈尔并成功撤离后，返回主菜单/消息面板应看到芙宁娜的未读私信，内容与 3.5 一致；中文与英文客户端分别显示对应语言，不含附件、不代玩家接取任务。未触发或失败撤离不应发信；该次首次解锁只发一次，重登、重启、切回藏身处和再次结算不应补发/重发，已解锁旧档也不应收到；发信异常不影响解锁与结算。
- 回归：四人全部解锁后，原有全物品目录、全钥匙 SICC、回购、跳蚤市场、价格与库存行为保持不变；原有服务端回退约定不被破坏。

以上验收项已由用户在 2026-12-23 的 `18a5953` 构建上完成实机验收并报告通过；开发者未启动游戏或启动器，仅记录用户反馈。更早用 Skipper 跳步推进的测试只作辅助，不计为原生流程验收。

## 8. 实现核对项

- 在 SPT 4.1.6 Runtime 中确认：击杀格鲁哈尔并成功撤离的触发点、主客机间结算时序、可持久保存“已触发”的位置，以及如何不依赖客户端 UI 状态。
- 核对任意 Boss、Scav 子类、PMC、枪械击杀的原生条件字段与真实统计口径；不在没有验证时把设计口径直接当作已验证的运行时事实。
- 核对芙宁娜解锁的可见时点，确保其余三人不提前出现，锁定商人的跳蚤市场与报价路径不泄漏。
- 核对新任务 ID、TaskConditionCounters、QuestAssort（全小写 `started` / `success` / `fail`）、本地化 key 与奖励发放可以共存，且不影响原有全钥匙 SICC 的补丁失败降级约定。
- 如需新的玩家档案持久化字段或向服务器写入状态，在实际操作玩家档案或游戏目录前说明字段、写入时机、备份、回滚方案，并按护栏取得对应授权；设计确认与代码实现不等于授权改动现有 profile 或安装副本。

## 9. 当前状态与后续

用户已于 2026-12-21 确认全部口径并授权在 `feat/first-contact` 分支实现；随后确认并授权将原凯伊记录的游戏内显示资料迁移为陈千语、裁剪用户提供的头像，并在备份后部署到本机游戏目录供新档测试。首版实现、配套迁移、独立审查与离线复跑均已完成，代码经 PR #5 合入 `feat/first-contact`，随后经 PR #6 于 2026-12-23T16:50:23Z 合并入 `main`（merge commit `4441d9a`；历史实机验收构建为 `18a5953`）。用户再次确认：**完成《初次联系》不再解锁任何新商人**；代码已移除成功奖励中的 `TraderUnlock`，文档同步更新。用户发来的旧构建截图暴露的配图、条件 ID、旧奖励、空条件桶问题均已修复。**2026-12-23 21:56 已按授权备份并把 `18a5953` 构建部署到本机；用户随后完成实机验收：本任务、主线 02 与陈千语原生解锁均通过，关键原生流程未使用 Skipper。** 后续 PR #9 的功能提交 `e017e8b` 已移至当前测试环境（2026-12-24 仅替换两个 DLL 并经用户实机验收全部通过）；主线 02 不再解锁陈千语，完成主线 02、03 均不解锁任何商人；新档仅由本任务解锁芙宁娜，陈千语解锁路径尚未实现/已调整，旧档已解锁陈千语不回锁。

已落地的首版：

- 任务模板 ID 为 `f1c057a1c7e14b679a0b0001`；在服务端 `TemplateTable.Quests` 注入原生 `Elimination` 任务，目标为 10 名 Scav、10 名 PMC、1 名常规 Boss，并限定使用运行时扫描到的枪械根模板。
- 原生任务奖励：150,000 卢布、2500 EXP、芙宁娜好感 +0.02、AFAK ×3、Propital ×3；**不再包含 `TraderUnlock` 或其他指向新商人的奖励**，完成本任务不会解锁任何新商人。芙宁娜的解锁仍由撤离结算触发。
- 四位商人的新的开局运行时 `UnlockedByDefault=false`；`QuestHelper.GetClientQuests` 的修正只隐藏四位商人未解锁时的任务。原生配置文件与商人稳定 ID 未改。
- 撤离结算观察 `HandlePostRaidPmc` 的当次 `Results.Profile.Stats.Eft.Victims` 与 `Results.Result`；仅同局 `RezervBase`、击杀 `bossGluhar`（只认受害者 `Role=bossGluhar`，不按名字兜底；不把随从或玩家 Scav 计入）且 `SURVIVED` / `RUNNER` / `TRANSIT` 时解锁芙宁娜。解锁状态使用 SPT 原生 `TraderInfo.Unlocked`，无模组自建存档。
- 两项新 Harmony 补丁都遵循 fail-soft：任一安装失败只跳过 First Contact，不阻断商人与普通报价加载。
- 离线验证：`18a5953` 的服务端与客户端 Release 构建均 0 warning / 0 error；规则测试 15 passed / 0 failed（含同名非 Boss 不按名字解锁、Boss 角色名单、枪械模板判定、图片与条件本地化键稳定性、空条件桶、奖励/解锁、`bigmap` 与来源侧车根目录等）；目录复现校验与 `git diff --check` 通过。独立审查曾反编译核对触发签名、可见性、解锁/奖励与客户端条件结构。**用户 2026-12-23 在 `18a5953` 上完成实机验收：新档锁定、触发解锁、私信只发一次、手动接取、默认配图、中英文文案、5 张地图的枪械击杀计数、奖励、负面边界、防重复发奖与重登持久化均通过。**

配套的显示资料迁移：

- 显示名统一为 `陈千语 (Chen Qianyu)`（`Server/TraderDefinitions.cs` 与 `Server/Data/traders/kei.json`）；中英文简介按世界观改写，内容为来自终末地、与洛茜和刻俄柏早已相识、在塔科夫经营弹药生意并寻找带大家回家的路。芙宁娜的名称不变，中英文简介由类别占位介绍改为叙事介绍；洛茜与刻俄柏的名称不变，简介仍为类别占位介绍。
- 头像为用户于 2026-12-21 提供的本地 622×822 PNG，经授权取上方 622×622 方形区域（保留双角与面部），缩放到 512×512 RGB JPEG（质量 92、优化、渐进式）覆盖 `Server/Data/avatars/kei.jpg`；文件路径、技术键及头像路由不变，来源与授权记录在 `THIRD_PARTY_NOTICES.md`。
- 陈千语的显示资料迁移本身未改商人 ID、内部枚举 `TraderKind.Kei`、数据键与文件名 `kei`、商品路由、目录、价格、库存、配置字段和回滚路径；仅改公开显示资料、头像内容与对应文案/日志/文档/测试。随后按用户新要求取消《初次联系》完成时的新商人解锁，成功奖励中的 `TraderUnlock` 已移除，相关文档已同步。

**历史验收状态（2026-12-23，`18a5953` 构建）：** `18a5953`（含主线 02 的 `bigmap` 修复与后续审查跟进）已于 2026-12-23 21:56 在授权、停进程和备份后部署；用户已在新档完成实机验收并报告通过，覆盖初始四位锁定、击杀计数、触发时点、只发奖不解锁新商人、默认配图与中英文文案、陈千语显示资料、跳蚤市场锁定边界、旧档行为与重载持久化。关键原生流程未使用 Skipper；更早用 Skipper 跳步推进的测试仅作辅助，不计为原生验收。后续 PR #9 的功能提交 `e017e8b` 已部署到当前 SPT 4.1.6 测试环境并通过用户 2026-12-24 实机验收（反馈全部验证通过、无需修改）；新档仅由本任务解锁芙宁娜，完成主线 02、03 均不解锁任何商人；陈千语解锁路径尚未实现/已调整，旧档已解锁陈千语不回锁。README 与验证记录已同步。模组自身不修改现有 profile 或运行配置；2026-12-22 经用户明确授权用测试模板替换新档存档（未备份旧档，安装备份仅覆盖安装目录），证据与未单独复测项以 [验证与验收](../verification.md) 为准。

2026-12-22 晚间新增首次解锁私信（现含在 `18a5953` 部署构建中，已在游戏内验证）：`FirstContactService` 在首次解锁芙宁娜成功后通过原生 `MailSendService` 发送 3.5 的消息；本地化在 `FirstContactTexts` 中，不添加附件、不自动接取、不改变奖励；发送路径单独 try/catch，失败只告警。用户实机确认消息正常出现且没有二次发送。
审查跟进已全部包含在 `18a5953` 中：`TrustTakesTimeStore` 默认根锚定到 `AppContext.BaseDirectory` 下 `user\profileData` 并移除未使用的 `AddQualifiedCount`；安装来源补丁前按名称校验全部 8 个 `HandlePostRaidPmc` 参数；`TrustTakesTimeRules.CustomsLocation` 使用实际地点 ID `bigmap` 并补充大小写和 `RezervBase` 隔离回归；文案小修（`LEFT`/`MISSINGINACTION` 测试提示、中文“一包糖”多余空格）已随最终提交更新。
