namespace FurinaTrader.Server;

/// <summary>
/// Localization keys added for the four traders and the custom SICC. Display
/// names use the same "中文 (English)" form in every locale; other texts use
/// Chinese for the game's "ch" locale and English for every other locale.
/// </summary>
internal static class LocalizationTexts
{
    public static bool IsChinese(string? language) =>
        !string.IsNullOrEmpty(language) &&
        (language.StartsWith("ch", System.StringComparison.OrdinalIgnoreCase) ||
         language.StartsWith("zh", System.StringComparison.OrdinalIgnoreCase));

    public static string TraderLocation(string? language) =>
        IsChinese(language) ? "藏身处" : "Hideout";

    public static string TraderDescription(string? language, TraderKind kind)
    {
        var chinese = IsChinese(language);
        return kind switch
        {
            TraderKind.Rossi => chinese
                ? "钥匙商人：出售全部 241 把钥匙、原版 SICC 与全钥匙 SICC。"
                : "Key trader: all 241 keys, the original SICC, and the All-Keys SICC.",
            TraderKind.Furina => chinese
                ? "突然来到塔科夫的枫丹明星。她谁也不认识，却仍习惯把求助说成一场优雅的试演。完成《初次联系》后，她愿意与你谈下一幕的合作。"
                : "A star from Fontaine who suddenly arrived in Tarkov. She knows no one here, yet still wraps her need for help in an elegant trial. Complete \"First Contact\" and she will speak with you about the next act.",
            TraderKind.Kei => chinese
                ? "弹药商人：出售全部子弹类弹药以及弹药盒/弹药包。"
                : "Ammunition trader: all bullet-type ammunition plus ammo boxes and ammo packs.",
            TraderKind.Ceobo => chinese
                ? "杂物商人：出售其余所有未归入其他商人的可用物品。"
                : "Miscellaneous trader: every other available item not covered by the other traders.",
            _ => string.Empty,
        };
    }

    public static string SiccName(string? language) =>
        IsChinese(language) ? "全钥匙 SICC" : "All-Keys SICC";

    public static string SiccShortName(string? language) =>
        IsChinese(language) ? "全钥匙SICC" : "AllKeys SICC";

    public static string SiccDescription(string? language) =>
        IsChinese(language)
            ? "原版 SICC 外观的一次性礼包容器。\n右键选择「拆开」并确认后，会把基准数据库中的 241 把钥匙一次性放入仓库，SICC 随即被消耗。\n发放的钥匙全部不标记为 FiR。\n拆开前请确保仓库有足够空间；空间不足时整单取消并保留 SICC。"
            : "A one-shot gift container in the original SICC shell.\nChoose \"Unpack\" from the right-click menu and confirm: all 241 keys from the baseline database are added to your stash at once, and the SICC is consumed.\nThe granted keys are never FiR.\nMake sure your stash has enough free space first; if it does not, the whole action is cancelled and the SICC is kept.";
}
