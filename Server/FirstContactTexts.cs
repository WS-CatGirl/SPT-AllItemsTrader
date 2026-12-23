using System.Collections.Generic;

namespace FurinaTrader.Server;

/// <summary>
/// Confirmed Simplified Chinese / English player-facing texts for the first
/// main quest. The long form prose lives here instead of embedding it in the
/// quest builder. The completion text intentionally does not name the trader
/// unlocked by the quest.
/// </summary>
public static class FirstContactTexts
{
    private const string ZhQuestName = "初次联系";
    private const string EnQuestName = "First Contact";

    private const string ZhDescription = """
陌生的枪声停下之后，我一直在想——那个从储备站活着走出来的人，究竟值不值得我把手伸出去。

别误会，我不是在夸你。只是这片陌生的土地不会为任何人鼓掌，我总得为自己找一位还靠得住的搭档。这里没有我认识的人，也没有谁会无缘无故相信一位突然跌进枪声里的大明星。

所以，先让我看到你的诚意吧。用你手里的枪，交给我三份像样的答卷：十名 Scav、十名 PMC，再加一名 Boss。地图随你选，枪也随你选。

等你做到了，我们再谈下一幕。至于报酬，我已经一枚不少地替你留好了。

——芙宁娜
""";

    private const string EnDescription = """
Ever since the gunfire at Reserve fell silent, I have been asking myself one question: is the one who walked out alive truly worth offering my hand to?

Do not mistake this for flattery. This unfamiliar land will not applaud anyone, so I need a partner I can still count on. I know no one here, and no one is going to trust a brilliant star who has tumbled into a world of gunfire out of nowhere.

So show me a little sincerity first. Take whatever gun suits you and bring me three proper answers: ten Scavs, ten PMCs, and a Boss. Any map will do.

Once you have done that, we shall discuss the next act. As for your payment, I have already set aside every last rouble.

— Furina
""";

    private const string ZhNote = """
芙宁娜来自提瓦特的枫丹，曾是欧庇克莱歌剧院里最耀眼的明星。某个无法解释的时刻，她离开了熟悉的舞台，孤身跌入这片被战争撕开的陌生土地。这里没有她认识的人，没有掌声，也没有人在等她的下一场演出。她最先学会的，是在枪声响起时先躲到掩体后面。

在储备站，她看见一个人击倒了格鲁哈尔，又活着离开了那里。那是她来到此地后第一次看见希望的模样：也许这个人能成为她的听众，成为她的搭档，成为她在陌生的世界里可以依靠的人。

可她是芙宁娜。哪怕需要帮助，也要把话说得体面；哪怕心里没底，也要先把幕布拉开。于是，她把求助写成了一份试炼：先证明你足够可靠，再谈今后的合作。至于藏在华丽辞藻背后的那一点不安，只能等下一幕开场时再说了。
""";

    private const string EnNote = """
Furina comes from Fontaine on Teyvat, once the most radiant star of the Opera Epiclese. In a way no one can explain, she left the familiar stage behind and fell alone into a land torn open by war. She knows no one here. There is no applause, no audience, no one waiting for her next performance. The first thing this land taught her was to find cover when the shooting starts.

At Reserve, she saw someone defeat Glukhar and walk away alive. For the first time since arriving, she caught a glimpse of hope: perhaps this person could be her audience, her partner, someone she could rely on in an unfamiliar world.

But she is Furina. Even when she needs help, she must keep her dignity intact; even when she is uncertain, she must raise the curtain first. So she turns her plea into a trial: prove yourself reliable, and only then shall we speak of what comes next. Whatever unease hides beneath all that flourish will have to wait until the next act begins.
""";

    private const string ZhAccept = "很好，契约成立。别让我等太久，亲爱的搭档。";
    private const string EnAccept = "Excellent. The contract is sealed. Do not keep me waiting too long, my dear partner.";

    private const string ZhSuccess = "十名 Scav，十名 PMC，还有一名 Boss……三份答卷，一份不少。哈，你果然没让我失望。拿着吧，这是你应得的：卢布、药，还有一位大明星难得的谢意。别太谦虚——你交上来的战绩，我可看得清清楚楚。至于我为什么偏偏找上你……下次见面，再告诉你。";
    private const string EnSuccess = "Ten Scavs, ten PMCs, and a Boss... Three answers, not one missing. Ha—you really did not disappoint me. Take this. You have earned every bit of it: roubles, medicine, and a rare word of thanks from a star. And do not be so modest—I have seen your record with my own eyes. As for why I chose you... I will tell you the next time we meet.";

    private const string ZhDecline = "我明白。不必勉强，舞台可以等。";
    private const string EnDecline = "I understand. Take your time; the stage can wait.";
    private const string ZhChange = "条款没有改变：三份答卷，一份都不能少。";
    private const string EnChange = "The terms have not changed: three answers, not one missing.";
    private const string ZhFail = "这可不是我想看到的结局。";
    private const string EnFail = "This is not the ending I had in mind.";

    private const string ZhContactMessage = """
哦？你居然真的从储备站活着走出来了。Glukhar 倒下的动静，我在这儿都听得一清二楚——别误会，这可不是在夸你。只是……这片陌生的土地不会为任何人鼓掌，我总得为自己找一位还靠得住的搭档。而你的表现，勉强值得我把下一句话说完。

我替你留了一份试炼，叫《初次联系》。它可不会自己开场——我可没有替你点头。若你愿意赴约，就亲自来我面前，把这份约定亲口应下。

在你开口之前，这场试炼不会揭幕，你之后的表现也一笔都不会算数。别让我等太久呀，我亲爱的候选人。至于报酬……只要你把这场戏演好，一枚卢布都不会少。
""";

    private const string EnContactMessage = """
Oh? So you really did walk out of Reserve alive. I heard Glukhar fall from all the way over here—do not mistake that for praise. It is simply that this unfamiliar land will not applaud anyone, and I need a partner I can still count on. Your performance was... just barely enough to earn my next sentence.

I have left a trial for you: First Contact. It will not begin on its own—and I certainly will not answer for you. If you intend to come, come to me in person and give me your word.

Until I hear it from your own lips, the curtain stays down, and none of what you do afterward will count. Do not keep me waiting too long, my dear prospective partner. As for your reward... play your part well, and not a single rouble will be missing.
""";

    private const string ZhLevelObjective = "达到 1 级";
    private const string EnLevelObjective = "Reach level 1";
    private const string ZhScavObjective = "使用任意枪械在任意地图击杀 10 名 Scav";
    private const string EnScavObjective = "Eliminate 10 Scavs on any location using any firearm";
    private const string ZhPmcObjective = "使用任意枪械在任意地图击杀 10 名 PMC";
    private const string EnPmcObjective = "Eliminate 10 PMCs on any location using any firearm";
    private const string ZhBossObjective = "使用任意枪械在任意地图击杀 1 名 Boss";
    private const string EnBossObjective = "Eliminate 1 boss on any location using any firearm";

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

    public static string ContactMessage(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhContactMessage : EnContactMessage;

    public static string LevelObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhLevelObjective : EnLevelObjective;

    public static string ScavObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhScavObjective : EnScavObjective;

    public static string PmcObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhPmcObjective : EnPmcObjective;

    public static string BossObjective(string? language) =>
        LocalizationTexts.IsChinese(language) ? ZhBossObjective : EnBossObjective;

    /// <summary>
    /// Adds all First Contact locale keys. The native quest UI looks up each
    /// outer condition id directly, so those ids must have labels too.
    /// </summary>
    public static void Apply(IDictionary<string, string> data, string language)
    {
        var id = FirstContactRules.QuestId;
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
        data[FirstContactRules.MessageLocaleKey] = ContactMessage(language);

        data[FirstContactRules.LocalId(100)] = LevelObjective(language);
        data[FirstContactRules.LocalId(110)] = ScavObjective(language);
        data[FirstContactRules.LocalId(120)] = PmcObjective(language);
        data[FirstContactRules.LocalId(130)] = BossObjective(language);
    }
}
