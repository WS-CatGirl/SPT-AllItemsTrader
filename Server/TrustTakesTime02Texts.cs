using System.Collections.Generic;

namespace FurinaTrader.Server;

/// <summary>
/// Localized texts for the third main quest, "Trust Takes Time - 02".
/// Both Chinese and English cover every quest field and all five condition lines.
/// </summary>
internal static class TrustTakesTime02Texts
{
    private const string ZhQuestName = "信任是需要时间的-02";
    private const string EnQuestName = "Trust Takes Time - 02";

    private const string ZhDescription = """
这一次，你没有让我失望。水、糖、炼乳，还有那些干脆利落的战绩——我都看见了。看来，你比我想象中更值得依靠一点。只是一点而已。

不过，别以为这样就算通过考验了。有些对手，光靠枪法可不够。Killa 和 Tagilla——这两个名字你应该听过。一个是火力凶猛的硬茬，一个是抡着大锤、戴着面罩的怪物。说实话，他们让我也有点头疼。

所以，这次不用你带什么东西回来。去任何你认为对的地方，用你的枪解决四十名 Scav 和三十名 PMC。至于那两个硬骨头……Killa 三次，Tagilla 三次。怎么打随你，用枪、用刀、用雷，还是别的什么，我只要结果。

别误会，我才不是非你不可。只是……这一次，我确实需要一个信得过的人站在我身边。

——芙宁娜
""";

    private const string EnDescription = """
This time, you did not disappoint me. The water, sugar, condensed milk, and those clean victories—I saw them all. It seems you are a little more dependable than I thought. Only a little.

But do not think that means you have passed. Some opponents cannot be beaten by marksmanship alone. Killa and Tagilla—you must have heard those names. One is a ferocious fighter; the other swings a sledgehammer behind a mask. Frankly, even I find them a headache.

So this time, you do not need to bring anything back. Go wherever you see fit and use your guns to eliminate forty Scavs and thirty PMCs. As for those two stubborn ones... Killa three times and Tagilla three times. Fight them however you like—with guns, knives, grenades, or anything else; I only care about the result.

Do not misunderstand. It is not as if I cannot do without you. It is just... this time, I truly need someone I can trust by my side.

— Furina
""";

    private const string ZhNote = """
芙宁娜的下一场硬仗。

任意地图：用枪械击杀 Scav ×40、PMC ×30。
击败 Killa ×3、Tagilla ×3；不限地图、武器与方式。
接取后开始统计，可多局累计。
""";

    private const string EnNote = """
Furina's next hard fight.

Any map: eliminate 40 Scavs and 30 PMCs with firearms.
Defeat Killa ×3 and Tagilla ×3; no map, weapon, or method restriction.
Progress starts when you accept the quest and carries across raids.
""";

    private const string ZhAccept = "很好。别以为我是特意在等你——只是这张委托，交到别人手里我不放心。去吧，任何地图都可以。四十名 Scav、三十名 PMC，用枪解决；Killa 和 Tagilla 各三次，随便你用什么东西，我只要看到结果。……小心点，亲爱的搭档。";

    private const string EnAccept = "Very well. Do not think I was waiting for you in particular—I simply would not trust this commission to anyone else. Go, any map will do. Forty Scavs and thirty PMCs, with guns; Killa and Tagilla three times each, with whatever you like. I only want to see results. ...Be careful, my dear partner.";

    private const string ZhSuccess = """
四十名 Scav、三十名 PMC，还有三次 Killa、三次 Tagilla……我都收到了。哼，明明是两个连我都嫌麻烦的对手，你居然真的做到了。

这下，我总算可以放心地把后背交给你了。别得意！只是……比起第一次见面时，我确实更愿意相信你了。茶会的事，我还记着呢。等这一切结束，我们一起回家——在那之前，可别倒在半路上，亲爱的搭档。

这是说好的报酬。收下吧。还有……谢谢。
""";

    private const string EnSuccess = """
Forty Scavs, thirty PMCs, three Killas, three Tagillas... I received it all. Hmph. Even I found those two a nuisance, and you actually pulled it off.

Now, at last, I can safely leave my back to you. Do not get too proud! It is just... compared with our first meeting, I am indeed more willing to trust you. I still remember the tea party. When all this is over, we will go home together—until then, do not fall along the way, my dear partner.

Here is the payment we agreed on. Take it. And... thank you.
""";

    private const string ZhDecline = "……我还是那句话，信任需要时间。我等你。";
    private const string EnDecline = "...I will say it again: trust takes time. I will wait.";

    private const string ZhChange = "条件没有变：任意地图，用枪击败四十名 Scav、三十名 PMC；Killa 和 Tagilla 各三次，不限武器与方式。";
    private const string EnChange = "The terms have not changed: on any map, eliminate forty Scavs and thirty PMCs with firearms; Killa and Tagilla three times each, with any weapon or method.";

    private const string ZhFail = "信任一旦破碎，可没那么容易拼回去。";
    private const string EnFail = "Trust, once broken, is not so easily pieced back together.";

    private const string ZhPrerequisite = "完成《信任是需要时间的-01》";
    private const string EnPrerequisite = "Complete Trust Takes Time - 01";

    private const string ZhScav = "使用任意枪械击杀 40 名 Scav（不限地图）";
    private const string EnScav = "Eliminate 40 Scavs with any firearm (any map)";

    private const string ZhPmc = "使用任意枪械击杀 30 名 PMC（不限地图）";
    private const string EnPmc = "Eliminate 30 PMCs with any firearm (any map)";

    private const string ZhKilla = "击杀 Killa ×3（不限地图、武器与方式）";
    private const string EnKilla = "Eliminate Killa ×3 (any map, weapon, or method)";

    private const string ZhTagilla = "击杀 Tagilla ×3（不限地图、武器与方式）";
    private const string EnTagilla = "Eliminate Tagilla ×3 (any map, weapon, or method)";

    public static void Apply(IDictionary<string, string> data, string? language)
    {
        data[$"{TrustTakesTime02Rules.QuestId} name"] = QuestName(language);
        data[$"{TrustTakesTime02Rules.QuestId} description"] = Description(language);
        data[$"{TrustTakesTime02Rules.QuestId} note"] = Note(language);
        data[$"{TrustTakesTime02Rules.QuestId} acceptPlayerMessage"] = AcceptPlayerMessage(language);
        data[$"{TrustTakesTime02Rules.QuestId} startedMessageText"] = StartedMessageText(language);
        data[$"{TrustTakesTime02Rules.QuestId} successMessageText"] = SuccessMessageText(language);
        data[$"{TrustTakesTime02Rules.QuestId} declinePlayerMessage"] = DeclinePlayerMessage(language);
        data[$"{TrustTakesTime02Rules.QuestId} completePlayerMessage"] = CompletePlayerMessage(language);
        data[$"{TrustTakesTime02Rules.QuestId} changeQuestMessageText"] = ChangeQuestMessageText(language);
        data[$"{TrustTakesTime02Rules.QuestId} failMessageText"] = FailMessageText(language);

        data[TrustTakesTime02Rules.LocalId(2500)] = PrerequisiteObjective(language);
        data[TrustTakesTime02Rules.LocalId(2510)] = ScavObjective(language);
        data[TrustTakesTime02Rules.LocalId(2520)] = PmcObjective(language);
        data[TrustTakesTime02Rules.LocalId(2530)] = KillaObjective(language);
        data[TrustTakesTime02Rules.LocalId(2540)] = TagillaObjective(language);
    }

    public static string QuestName(string? language) => IsChinese(language) ? ZhQuestName : EnQuestName;

    public static string Description(string? language) => IsChinese(language) ? ZhDescription : EnDescription;

    public static string Note(string? language) => IsChinese(language) ? ZhNote : EnNote;

    public static string AcceptPlayerMessage(string? language) => IsChinese(language) ? ZhAccept : EnAccept;

    public static string StartedMessageText(string? language) => IsChinese(language) ? ZhAccept : EnAccept;

    public static string SuccessMessageText(string? language) => IsChinese(language) ? ZhSuccess : EnSuccess;

    public static string DeclinePlayerMessage(string? language) => IsChinese(language) ? ZhDecline : EnDecline;

    public static string CompletePlayerMessage(string? language) => IsChinese(language) ? ZhSuccess : EnSuccess;

    public static string ChangeQuestMessageText(string? language) => IsChinese(language) ? ZhChange : EnChange;

    public static string FailMessageText(string? language) => IsChinese(language) ? ZhFail : EnFail;

    public static string PrerequisiteObjective(string? language) => IsChinese(language) ? ZhPrerequisite : EnPrerequisite;

    public static string ScavObjective(string? language) => IsChinese(language) ? ZhScav : EnScav;

    public static string PmcObjective(string? language) => IsChinese(language) ? ZhPmc : EnPmc;

    public static string KillaObjective(string? language) => IsChinese(language) ? ZhKilla : EnKilla;

    public static string TagillaObjective(string? language) => IsChinese(language) ? ZhTagilla : EnTagilla;

    private static bool IsChinese(string? language) => LocalizationTexts.IsChinese(language);
}
