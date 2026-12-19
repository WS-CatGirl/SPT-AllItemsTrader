namespace FurinaTrader.Server;

/// <summary>
/// Localization keys added for the trader and the custom SICC. The trader name
/// is identical in every locale; other texts use Chinese for the game's "ch"
/// locale and English for every other locale.
/// </summary>
internal static class LocalizationTexts
{
    public const string TraderDisplayName = "芙宁娜 (Furina)";

    public static bool IsChinese(string? language) =>
        !string.IsNullOrEmpty(language) &&
        (language.StartsWith("ch", System.StringComparison.OrdinalIgnoreCase) ||
         language.StartsWith("zh", System.StringComparison.OrdinalIgnoreCase));

    public static string TraderName(string? language) => TraderDisplayName;

    public static string TraderLocation(string? language) =>
        IsChinese(language) ? "藏身处" : "Hideout";

    public static string TraderDescription(string? language) =>
        IsChinese(language)
            ? "来自枫丹的猫娘商人，出售塔科夫中所有可用的物品，也出售能一次拆出全部钥匙的全钥匙 SICC。"
            : "A catgirl merchant from Fontaine who sells every usable item in Tarkov, plus the All-Keys SICC that releases every key in one go.";

    public static string SiccName(string? language) =>
        IsChinese(language) ? "全钥匙 SICC" : "All-Keys SICC";

    public static string SiccShortName(string? language) =>
        IsChinese(language) ? "全钥匙SICC" : "AllKeys SICC";

    public static string SiccDescription(string? language) =>
        IsChinese(language)
            ? "原版 SICC 外观的一次性礼包容器。\n右键选择「拆开」并确认后，会把基准数据库中的 241 把钥匙一次性放入仓库，SICC 随即被消耗。\n发放的钥匙全部不标记为 FiR。\n拆开前请确保仓库有足够空间；空间不足时整单取消并保留 SICC。"
            : "A one-shot gift container in the original SICC shell.\nChoose \"Unpack\" from the right-click menu and confirm: all 241 keys from the baseline database are added to your stash at once, and the SICC is consumed.\nThe granted keys are never FiR.\nMake sure your stash has enough free space first; if it does not, the whole action is cancelled and the SICC is kept.";
}
