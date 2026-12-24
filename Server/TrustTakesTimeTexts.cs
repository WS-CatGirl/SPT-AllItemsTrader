using System.Collections.Generic;

namespace FurinaTrader.Server;

/// <summary>
/// Localized texts for the second main quest, "Trust Takes Time - 01".
/// The boss name is kept as "Glukhar" in both languages, as confirmed by the user.
/// </summary>
internal static class TrustTakesTimeTexts
{
    private const string ZhQuestName = "信任是需要时间的-01";
    private const string EnQuestName = "Trust Takes Time - 01";

    private const string ZhDescription = """
我承认，这一次是我低估了你。

那份答卷，我原本以为够难了，没想到你竟然这么轻松就交了上来。厉害得让我有点不服气，也有一点……安心。可一次漂亮的胜利还不够。舞台上的明星最清楚，喝彩可以来得很快，真正愿意留下来的人却很少。

所以，接下来是一点需要耐心的功课。先去海关，为我找来三瓶水、三包糖和两罐炼乳。它们必须是在你接下这次考验之后，亲手从海关战局里带出来的东西；随便买来的，我可不收。

然后，把你的战场放到储备站。用你手里的枪，打出二十名 Scav、十五名 PMC 和两次 Glukhar 的战绩。枪不限。

别想只靠一张地图就说服我。海关与储备站，两边都必须有你的认真。至于这些东西要拿来做什么……就当我在筹备一场很重要的茶会吧。

还有，最近我总觉得有人在暗处看着我们。我不知道那是谁。先别管它——只是，别让我觉得相信你是一个错误的决定。

——芙宁娜
""";

    private const string EnDescription = """
I admit it—I underestimated you this time.

That answer sheet looked difficult enough to me, yet you handed it back so easily. Impressively so, and just a little... reassuring. But one brilliant victory is not enough. A star of the stage knows better than anyone: applause can come quickly, but those willing to stay are rare.

So next comes a lesson in patience. First, go to Customs and find me three bottles of water, three packs of sugar, and two cans of condensed milk. They must be brought out of Customs raids by your own hand after you accept this trial; I will not take anything simply bought.

Then turn your battlefield to Reserve. With whatever gun you choose, leave a record of twenty Scavs, fifteen PMCs, and two Glukhar kills.

Do not think you can win me over with a single map. Customs and Reserve—I expect your earnest effort on both. As for what these things are for... let us say I am preparing a very important tea party.

Also, lately I keep feeling someone watching us from the shadows. I do not know who. Never mind that for now—only, do not make me regret deciding to trust you.

— Furina
""";

    private const string ZhNote = """
芙宁娜还在观察你。

储备站：仅用枪械击败 Scav ×20、PMC ×15、Glukhar ×2。接取后开始统计，可多局累计。
海关：接取后亲自找到并带出 FiR 状态的 0.6升瓶装水 ×3、一包糖 ×3、炼乳罐头 ×2，再交给芙宁娜；购买或接取前已拥有的不算。

她总觉得暗处有人在看着你们，却不知道是谁。
""";

    private const string EnNote = """
Furina is still watching you.

Reserve: using only firearms, defeat Scavs ×20, PMCs ×15, and Glukhar ×2. Progress starts when you accept the quest and carries across raids.
Customs: after accepting, find these items yourself and bring them out in Found in Raid status, then hand them to Furina: 0.6L Water bottle ×3, Sugar ×3, Condensed milk ×2. Bought items or items owned before accepting do not count.

She keeps feeling someone watching the two of you from the shadows, but does not know who.
""";

    private const string ZhAccept = "很好，这次可别让我等太久。去海关把水、糖和炼乳亲手带回来；再去储备站，用枪证明你能击败二十名 Scav、十五名 PMC，还有两次 Glukhar。两张地图，哪一边都别想偷懒。去吧，亲爱的搭档——记得，我会看着的。";
    private const string EnAccept = "Very well. Do not keep me waiting too long this time. Go to Customs and bring back the water, sugar and condensed milk with your own hands. Then head to Reserve and prove with your guns that you can defeat twenty Scavs, fifteen PMCs, and Glukhar twice. Both maps—do not think you can be lazy on either. Off you go, my dear partner. Remember, I will be watching.";

    private const string ZhSuccess = """
三瓶水、三包糖、两罐炼乳，一样不少。还有储备站里的二十名 Scav、十五名 PMC，和两次 Glukhar……两张地图，你都没有让我失望。更难得的是，你居然真的愿意为我跑这么远，还让我等了足够久。

哈，这下我总算可以承认了：你比我预想的更值得依靠。收下吧，这是你应得的。卢布、药，还有一位大明星认真的谢意。别太得意——只是距离完全相信你，又近了一步而已。

不过……先别急着放松。下一场可没有茶会这么轻松了。有两个连我都觉得扎手的硬骨头。别误会，我才不是非你不可——只是……这一次，我确实需要一个信得过的搭档。回来之后再来找我，我把委托亲口交给你。可别让我等太久，亲爱的搭档。
""";

    private const string EnSuccess = """
Three bottles of water, three packs of sugar, two cans of condensed milk—not one missing. And in Reserve, twenty Scavs, fifteen PMCs, and two Glukhar kills... Neither map let me down. More precious still, you truly were willing to go that far for me, and let me wait long enough.

Ha, now at last I can admit it: you are more dependable than I expected. Take this; you have earned it. Roubles, medicine, and a star's sincere thanks. Do not get too proud—this only brings me a step closer to trusting you completely.

But... do not relax too soon. The next act will not be as easy as a tea party. There are two stubborn headaches even I find troublesome. Do not misunderstand—it is not as if I cannot do without you... It is just that, this time, I truly need a partner I can trust. Come back to me, and I will hand you the commission myself. Do not keep me waiting too long, my dear partner.
""";

    private const string ZhDecline = "没关系，信任本来就需要时间。我等你。";
    private const string EnDecline = "It is all right. Trust takes time. I will wait.";

    private const string ZhChange = "条件没有变化：在储备站击败二十名 Scav、十五名 PMC 和两次 Glukhar；在海关带回三瓶水、三包糖和两罐炼乳。一样都不能少。";
    private const string EnChange = "The terms have not changed: twenty Scavs, fifteen PMCs and two Glukhar kills on Reserve; three bottles of water, three packs of sugar and two cans of condensed milk from Customs. Not one item short.";

    private const string ZhFail = "信任一旦破碎，可没那么容易拼回去。";
    private const string EnFail = "Trust, once broken, is not so easily pieced back together.";

    private const string ZhPrerequisiteObjective = "完成《初次联系》";
    private const string EnPrerequisiteObjective = "Complete First Contact";
    private const string ZhScavObjective = "使用任意枪械在储备站击杀 20 名 Scav";
    private const string EnScavObjective = "Eliminate 20 Scavs on Reserve using any firearm";
    private const string ZhPmcObjective = "使用任意枪械在储备站击杀 15 名 PMC";
    private const string EnPmcObjective = "Eliminate 15 PMCs on Reserve using any firearm";
    private const string ZhGlukharObjective = "使用任意枪械在储备站击杀 2 次 Glukhar";
    private const string EnGlukharObjective = "Eliminate Glukhar 2 times on Reserve using any firearm";
    private const string ZhWaterObjective = "在海关找到并上交 0.6升瓶装水 ×3（需为战局内找到）";
    private const string EnWaterObjective = "Find and hand over Bottle of water (0.6L) ×3 from Customs (Found in Raid)";
    private const string ZhSugarObjective = "在海关找到并上交一包糖 ×3（需为战局内找到）";
    private const string EnSugarObjective = "Find and hand over Pack of sugar ×3 from Customs (Found in Raid)";
    private const string ZhMilkObjective = "在海关找到并上交 炼乳罐头 ×2（需为战局内找到）";
    private const string EnMilkObjective = "Find and hand over Can of condensed milk ×2 from Customs (Found in Raid)";

    public static string QuestName(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhQuestName : EnQuestName;

    public static string Description(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhDescription : EnDescription;

    public static string Note(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhNote : EnNote;

    public static string Accept(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhAccept : EnAccept;

    public static string Success(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhSuccess : EnSuccess;

    public static string Decline(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhDecline : EnDecline;

    public static string Change(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhChange : EnChange;

    public static string Fail(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhFail : EnFail;

    public static string PrerequisiteObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhPrerequisiteObjective : EnPrerequisiteObjective;

    public static string ScavObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhScavObjective : EnScavObjective;

    public static string PmcObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhPmcObjective : EnPmcObjective;

    public static string GlukharObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhGlukharObjective : EnGlukharObjective;

    public static string WaterObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhWaterObjective : EnWaterObjective;

    public static string SugarObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhSugarObjective : EnSugarObjective;

    public static string MilkObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhMilkObjective : EnMilkObjective;

    public static void Apply(IDictionary<string, string> data, string language)
    {
        var id = TrustTakesTimeRules.QuestId;
        data[$"{id} name"] = QuestName(language);
        data[$"{id} description"] = Description(language);
        data[$"{id} note"] = Note(language);
        data[$"{id} acceptPlayerMessage"] = Accept(language);
        data[$"{id} startedMessageText"] = Accept(language);
        data[$"{id} successMessageText"] = Success(language);
        data[$"{id} declinePlayerMessage"] = Decline(language);
        data[$"{id} completePlayerMessage"] = Success(language);
        data[$"{id} changeQuestMessageText"] = Change(language);
        data[$"{id} failMessageText"] = Fail(language);

        data[TrustTakesTimeRules.LocalId(100)] = PrerequisiteObjective(language);
        data[TrustTakesTimeRules.LocalId(110)] = ScavObjective(language);
        data[TrustTakesTimeRules.LocalId(120)] = PmcObjective(language);
        data[TrustTakesTimeRules.LocalId(130)] = GlukharObjective(language);
        data[TrustTakesTimeRules.WaterHandoverConditionId] = WaterObjective(language);
        data[TrustTakesTimeRules.SugarHandoverConditionId] = SugarObjective(language);
        data[TrustTakesTimeRules.MilkHandoverConditionId] = MilkObjective(language);
    }
}
