using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Traditional Chinese text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "出生",
        [KinnectModelStrings.Event.Death] = "死亡",
        [KinnectModelStrings.Event.Burial] = "安葬",
        [KinnectModelStrings.Event.Cremation] = "火葬",
        [KinnectModelStrings.Event.Christening] = "命名禮",
        [KinnectModelStrings.Event.Baptism] = "洗禮",
        [KinnectModelStrings.Event.BarMitzvah] = "成年禮（男）",
        [KinnectModelStrings.Event.BasMitzvah] = "成年禮（女）",
        [KinnectModelStrings.Event.Blessing] = "祝福",
        [KinnectModelStrings.Event.AdultChristening] = "成人命名禮",
        [KinnectModelStrings.Event.Confirmation] = "堅信禮",
        [KinnectModelStrings.Event.FirstCommunion] = "初領聖體",
        [KinnectModelStrings.Event.Ordination] = "授秩",
        [KinnectModelStrings.Event.Adoption] = "收養",
        [KinnectModelStrings.Event.Marriage] = "結婚",
        [KinnectModelStrings.Event.Divorce] = "離婚",
        [KinnectModelStrings.Event.DivorceFiled] = "提出離婚",
        [KinnectModelStrings.Event.Annulment] = "婚姻無效",
        [KinnectModelStrings.Event.Engagement] = "訂婚",
        [KinnectModelStrings.Event.MarriageBanns] = "結婚公告",
        [KinnectModelStrings.Event.MarriageContract] = "婚姻契約",
        [KinnectModelStrings.Event.MarriageLicense] = "結婚許可證",
        [KinnectModelStrings.Event.MarriageSettlement] = "婚姻財產協議",
        [KinnectModelStrings.Event.Naturalization] = "入籍",
        [KinnectModelStrings.Event.Emigration] = "移出",
        [KinnectModelStrings.Event.Immigration] = "移入",
        [KinnectModelStrings.Event.Census] = "人口普查",
        [KinnectModelStrings.Event.Probate] = "遺囑認證",
        [KinnectModelStrings.Event.Will] = "遺囑",
        [KinnectModelStrings.Event.Graduation] = "畢業",
        [KinnectModelStrings.Event.Retirement] = "退休",
        [KinnectModelStrings.Event.Occupation] = "職業",
        [KinnectModelStrings.Event.Education] = "教育",
        [KinnectModelStrings.Event.Religion] = "宗教",
        [KinnectModelStrings.Event.Residence] = "居住地",
        [KinnectModelStrings.Event.Caste] = "種姓",
        [KinnectModelStrings.Event.PhysicalDescription] = "體貌特徵",
        [KinnectModelStrings.Event.IdentificationNumber] = "身分證件號碼",
        [KinnectModelStrings.Event.Nationality] = "國籍",
        [KinnectModelStrings.Event.NumberOfChildren] = "子女人數",
        [KinnectModelStrings.Event.NumberOfMarriages] = "結婚次數",
        [KinnectModelStrings.Event.Property] = "財產",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "社會安全號碼",
        [KinnectModelStrings.Event.Title] = "頭銜",
        [KinnectModelStrings.Event.Fact] = "事實",
        [KinnectModelStrings.Event.Custom] = "自訂事件",
        [KinnectModelStrings.Event.CustomWithTag] = "自訂事件（{0}）",
    };
}
