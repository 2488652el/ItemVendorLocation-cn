using System.Collections.Generic;
using CheapLoc;
using Dalamud.Game;
using Newtonsoft.Json;

namespace ItemVendorLocation;

internal class Localization
{
    // All user-facing strings. English is the fallback for every language.
    private static readonly Dictionary<string, string> English = new()
    {
        // Context menu / command
        ["ContextMenuItem"] = "Vendor location",
        ["GlamourSuffix"] = "(Glamour)",
        ["CommandHelpMessage"] = "Displays the Item Vendor Location config window",

        // Chat output
        ["ChatNoItemsFound"] = " No items found for \"{0}\"",
        ["ChatRefineSearch"] = "You may want to refine your search",
        ["ChatDisplayedMatches"] = "Displayed {0}/{1} matches.",
        ["ChatBeMoreSpecific"] = "You may want to be more specific.",
        ["ChatNoVendorsFound"] = "No vendors found for \"{0}\"",
        ["ChatNoNpcWithLocation"] = "No NPCs with a location could be found for ",
        ["ChatCanBePurchasedFrom"] = " can be purchased from ",
        ["ChatVendorAt"] = " at ",

        // Item tooltip
        ["ShopSellingPricePrefix"] = "Shop Selling Price",
        ["TooltipShopSellingPrice"] = "Shop Selling Price: {0}",
        ["TooltipShopSellingPriceNone"] = "Shop Selling Price: None",
        ["TooltipSpecialVendor"] = "Special Vendor",
        ["TooltipSpecialShop"] = "Special Shop",
        ["TooltipFcCredits"] = "FC Credits",
        ["TooltipCollectablesReward"] = "Collectables Exchange Reward",

        // Settings window
        ["SettingsWindowTitle"] = "Item Vendor Location Settings",
        ["FilterDuplicates"] = "Filter Duplicates",
        ["FilterDuplicatesHelp"] = "If checked, will filter duplicate vendors by location",
        ["FilterGcResults"] = "Filter GC Results",
        ["FilterGcResultsHelp"] = "If checked, will only show your own GC vendor",
        ["FilterNoLocation"] = "Filter Results With No Location",
        ["FilterNoLocationHelp"] = "If checked, will only show npcs with a location",
        ["ShowShopInfo"] = "Show Shop Info",
        ["ShowShopInfoHelp"] = "If checked, will show shop name info e.g. 'Purchase Disciple of Magic Gear - Purchase Gear (Lv. 20-29)'",
        ["HighlightSelectedNpc"] = "Highlight selected npc",
        ["HighlightSelectedNpcHelp"] = "If checked, will highlight npcs that sell last item searched for once they are visible on-screen",
        ["HighlightColor"] = "Highlight Color",
        ["HighlightMenuSelections"] = "Highlight menu selections",
        ["HighlightMenuSelectionsHelp"] = """
                                        If checked, will highlight menu selections so items are easier to find.

                                        NOTE: If you search for another item that is sold by a vendor whose menu you already have open, this
                                        will cause both the previous item and the new item to be highlighted. I could fix this, but the only way I
                                        know how is to redraw every non-highlighted item with the original color. The highlighting occurs every
                                        frame, and I'm not willing to add another loop per frame for this use case which I think is stupid.
                                        """,
        ["MaxSearchResults"] = "Max Search Results",
        ["MaxSearchResultsHelp"] = """
                                   The max number of search results when using the text command to prevent chat spam.

                                   Max allowable is 50.
                                   """,
        ["ResultsViewType"] = "Results View Type",
        ["ResultsViewTypeHelp"] = """
                                  How the plugin displays vendor location results.

                                  Single will pick the first result and print it to your chat window.

                                  Multiple will display the results in a popup window. If you leave it as this the plugin will function as it did before with no changes.
                                  """,
        ["NpcNameTextColor"] = "NPC Name Text Color",
        ["NpcNameTextColorHelp"] = "The chat text color of the NPC name when searching via /pvendor.",
        ["ResultsViewTypeModifier"] = "Results View Type Modifier",
        ["ResultsViewTypeModifierHelp"] = "Changes the Results View Type when held.",
        ["KeyNone"] = "None",
        ["ResultsViewTypeSingle"] = "Single",
        ["ResultsViewTypeMultiple"] = "Multiple",
        ["HighlightColorNone"] = "None",
        ["HighlightColorRed"] = "Red",
        ["HighlightColorGreen"] = "Green",
        ["HighlightColorBlue"] = "Blue",
        ["HighlightColorYellow"] = "Yellow",
        ["HighlightColorOrange"] = "Orange",
        ["HighlightColorMagenta"] = "Magenta",
        ["HighlightColorBlack"] = "Black",

        // Item search window
        ["ItemSearchWindowTitle"] = "Item Vendor Search",
        ["SearchLabel"] = "Search:",

        // Vendor results window
        ["VendorResultsWindowTitle"] = "Item Vendor Location",
        ["VendorListHeader"] = "{0} Vendor list:",
        ["RightClickCopyHelp"] = "You can right-click the button to copy vendor info to clipboard",
        ["PlayerHousing"] = "Player Housing",
        ["NoLocation"] = "No location",
        ["CopiedToClipboard"] = "Copied vendor info to clipboard",
        ["ClipboardFormat"] = "{0} -> {1}@{2}, costs {3}",
        ["ColumnNpcName"] = "NPC Name",
        ["ColumnShopName"] = "Shop Name",
        ["ColumnLocation"] = "Location",
        ["ColumnCost"] = "Cost",
        ["ColumnExchangeRate"] = "Exchange Rate",
        ["ColumnObtainRequirement"] = "Obtain Requirement",
        ["CostWillYield"] = "{0} will yield {1}",

        // Collectables exchange cost description
        ["MinCollectability"] = "{0} min collectability of {1}",
    };

    // 简体中文（国服 / 卫月）
    private static readonly Dictionary<string, string> Chinese = new()
    {
        // 右键菜单 / 指令
        ["ContextMenuItem"] = "查找兑换位置",
        ["GlamourSuffix"] = "（幻化）",
        ["CommandHelpMessage"] = "显示物品兑换位置的设置窗口",

        // 聊天栏输出
        ["ChatNoItemsFound"] = " 未找到与“{0}”相关的物品",
        ["ChatRefineSearch"] = "搜索结果过多，建议细化搜索关键词",
        ["ChatDisplayedMatches"] = "已显示 {0}/{1} 条匹配结果。",
        ["ChatBeMoreSpecific"] = "建议使用更具体的搜索关键词。",
        ["ChatNoVendorsFound"] = "未找到出售“{0}”的商人",
        ["ChatNoNpcWithLocation"] = "未找到出售该物品的有位置商人：",
        ["ChatCanBePurchasedFrom"] = " 可从 ",
        ["ChatVendorAt"] = " 处购买：",

        // 物品提示框
        ["ShopSellingPricePrefix"] = "商店贩售",
        ["TooltipShopSellingPrice"] = "商店贩售价格：{0}",
        ["TooltipShopSellingPriceNone"] = "商店贩售：无",
        ["TooltipSpecialVendor"] = "特殊商店",
        ["TooltipSpecialShop"] = "特殊商店",
        ["TooltipFcCredits"] = "部队战绩",
        ["TooltipCollectablesReward"] = "收藏品交易报酬",

        // 设置窗口
        ["SettingsWindowTitle"] = "物品兑换位置 设置",
        ["FilterDuplicates"] = "过滤重复商人",
        ["FilterDuplicatesHelp"] = "勾选后，将按位置过滤重复的商人",
        ["FilterGcResults"] = "只显示所属国防联军商人",
        ["FilterGcResultsHelp"] = "勾选后，只显示你所属国防联军的商人",
        ["FilterNoLocation"] = "过滤无位置信息的结果",
        ["FilterNoLocationHelp"] = "勾选后，只显示有位置信息的商人",
        ["ShowShopInfo"] = "显示商店信息",
        ["ShowShopInfoHelp"] = "勾选后，将显示商店名称信息，例如“购买魔法导师装备 - 购买装备（Lv. 20-29）”",
        ["HighlightSelectedNpc"] = "高亮选中的商人",
        ["HighlightSelectedNpcHelp"] = "勾选后，当出售上次查询物品的商人在画面中可见时，将其高亮显示",
        ["HighlightColor"] = "高亮颜色",
        ["HighlightMenuSelections"] = "高亮菜单选项",
        ["HighlightMenuSelectionsHelp"] = """
                                        勾选后，将高亮显示商店菜单中的对应选项，方便查找物品。

                                        注意：如果你查询的另一个物品由菜单已打开的商人出售，之前查询的物品和新物品会被同时高亮。
                                        这个问题可以修复，但唯一的办法是把每个未高亮的物品用原颜色重绘一遍。高亮每帧都会执行，
                                        而作者不愿为这个认为没有必要的用例再增加每帧一次的循环。
                                        """,
        ["MaxSearchResults"] = "最大搜索结果数",
        ["MaxSearchResultsHelp"] = """
                                   使用文本指令搜索时显示的最大结果数，以防聊天栏刷屏。

                                   最大允许值为 50。
                                   """,
        ["ResultsViewType"] = "结果显示方式",
        ["ResultsViewTypeHelp"] = """
                                  插件显示兑换位置结果的方式。

                                  单个：取第一个结果并输出到聊天窗口。

                                  多个：在弹出窗口中显示所有结果。保持此选项时，插件行为与之前版本一致。
                                  """,
        ["NpcNameTextColor"] = "商人名字文本颜色",
        ["NpcNameTextColorHelp"] = "使用 /pvendor 搜索时，聊天栏中商人名字的文本颜色。",
        ["ResultsViewTypeModifier"] = "结果显示方式切换键",
        ["ResultsViewTypeModifierHelp"] = "按住该键时，临时切换结果显示方式。",
        ["KeyNone"] = "无",
        ["ResultsViewTypeSingle"] = "单个",
        ["ResultsViewTypeMultiple"] = "多个",
        ["HighlightColorNone"] = "无",
        ["HighlightColorRed"] = "红",
        ["HighlightColorGreen"] = "绿",
        ["HighlightColorBlue"] = "蓝",
        ["HighlightColorYellow"] = "黄",
        ["HighlightColorOrange"] = "橙",
        ["HighlightColorMagenta"] = "品红",
        ["HighlightColorBlack"] = "黑",

        // 物品搜索窗口
        ["ItemSearchWindowTitle"] = "物品兑换搜索",
        ["SearchLabel"] = "搜索：",

        // 商人结果窗口
        ["VendorResultsWindowTitle"] = "物品兑换位置",
        ["VendorListHeader"] = "{0} 的出售商人列表：",
        ["RightClickCopyHelp"] = "右键点击位置按钮，可将商人信息复制到剪贴板",
        ["PlayerHousing"] = "玩家住宅区",
        ["NoLocation"] = "无位置信息",
        ["CopiedToClipboard"] = "已将商人信息复制到剪贴板",
        ["ClipboardFormat"] = "{0} -> {1}@{2}，价格：{3}",
        ["ColumnNpcName"] = "商人",
        ["ColumnShopName"] = "商店",
        ["ColumnLocation"] = "位置",
        ["ColumnCost"] = "价格",
        ["ColumnExchangeRate"] = "兑换比例",
        ["ColumnObtainRequirement"] = "获得条件",
        ["CostWillYield"] = "{0} 可换得 {1} 个",

        // 收藏品兑换描述
        ["MinCollectability"] = "{0} 收藏价值 {1} 以上",
    };

    private static readonly Dictionary<string, string> Japanese = new()
    {
        ["ContextMenuItem"] = "ベンダーロケーション",
    };

    private static readonly Dictionary<string, string> German = new()
    {
        ["ContextMenuItem"] = "Standort des Anbieters",
    };

    private static readonly Dictionary<string, string> French = new()
    {
        ["ContextMenuItem"] = "Emplacement du Vendeur",
    };

    public static void SetupLocalization(ClientLanguage language)
    {
        var translations = language switch
        {
            ClientLanguage.Japanese => Japanese,
            ClientLanguage.German => German,
            ClientLanguage.French => French,
            (ClientLanguage)4 => Chinese, // 简体中文（卫月）
            _ => English,
        };

        // CheapLoc expects { "Key": { "message": "text" } }; missing keys fall back to English
        var localization = new Dictionary<string, Dictionary<string, string>>();
        foreach (var (key, fallback) in English)
        {
            localization[key] = new() { ["message"] = translations.TryGetValue(key, out var message) ? message : fallback };
        }

        Loc.Setup(JsonConvert.SerializeObject(localization));
    }

    // CheapLoc has no string.Format overload, so wrap it for strings with placeholders
    internal static string Localize(string key, string @default, params object[] args)
        => string.Format(Loc.Localize(key, @default), args);
}
