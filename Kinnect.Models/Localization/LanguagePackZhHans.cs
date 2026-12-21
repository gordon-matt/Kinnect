using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Simplified Chinese text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "出生",
        [KinnectModelStrings.Event.Death] = "死亡",
        [KinnectModelStrings.Event.Burial] = "安葬",
        [KinnectModelStrings.Event.Cremation] = "火化",
        [KinnectModelStrings.Event.Christening] = "命名礼",
        [KinnectModelStrings.Event.Baptism] = "洗礼",
        [KinnectModelStrings.Event.BarMitzvah] = "成人礼（男）",
        [KinnectModelStrings.Event.BasMitzvah] = "成人礼（女）",
        [KinnectModelStrings.Event.Blessing] = "祝福",
        [KinnectModelStrings.Event.AdultChristening] = "成人命名礼",
        [KinnectModelStrings.Event.Confirmation] = "坚信礼",
        [KinnectModelStrings.Event.FirstCommunion] = "首次圣餐",
        [KinnectModelStrings.Event.Ordination] = "授职",
        [KinnectModelStrings.Event.Adoption] = "收养",
        [KinnectModelStrings.Event.Marriage] = "结婚",
        [KinnectModelStrings.Event.Divorce] = "离婚",
        [KinnectModelStrings.Event.DivorceFiled] = "提出离婚",
        [KinnectModelStrings.Event.Annulment] = "婚姻无效",
        [KinnectModelStrings.Event.Engagement] = "订婚",
        [KinnectModelStrings.Event.MarriageBanns] = "结婚公告",
        [KinnectModelStrings.Event.MarriageContract] = "婚姻契约",
        [KinnectModelStrings.Event.MarriageLicense] = "结婚许可证",
        [KinnectModelStrings.Event.MarriageSettlement] = "婚姻财产协议",
        [KinnectModelStrings.Event.Naturalization] = "入籍",
        [KinnectModelStrings.Event.Emigration] = "移出",
        [KinnectModelStrings.Event.Immigration] = "移入",
        [KinnectModelStrings.Event.Census] = "人口普查",
        [KinnectModelStrings.Event.Probate] = "遗嘱认证",
        [KinnectModelStrings.Event.Will] = "遗嘱",
        [KinnectModelStrings.Event.Graduation] = "毕业",
        [KinnectModelStrings.Event.Retirement] = "退休",
        [KinnectModelStrings.Event.Occupation] = "职业",
        [KinnectModelStrings.Event.Education] = "教育",
        [KinnectModelStrings.Event.Religion] = "宗教",
        [KinnectModelStrings.Event.Residence] = "居住地",
        [KinnectModelStrings.Event.Caste] = "种姓",
        [KinnectModelStrings.Event.PhysicalDescription] = "体貌特征",
        [KinnectModelStrings.Event.IdentificationNumber] = "身份证件号码",
        [KinnectModelStrings.Event.Nationality] = "国籍",
        [KinnectModelStrings.Event.NumberOfChildren] = "子女人数",
        [KinnectModelStrings.Event.NumberOfMarriages] = "结婚次数",
        [KinnectModelStrings.Event.Property] = "财产",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "社会保障号码",
        [KinnectModelStrings.Event.Title] = "头衔",
        [KinnectModelStrings.Event.Fact] = "事实",
        [KinnectModelStrings.Event.Custom] = "自定义事件",
        [KinnectModelStrings.Event.CustomWithTag] = "自定义事件（{0}）",
    };
}
