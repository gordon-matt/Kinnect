using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Japanese text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "出生",
        [KinnectModelStrings.Event.Death] = "死亡",
        [KinnectModelStrings.Event.Burial] = "埋葬",
        [KinnectModelStrings.Event.Cremation] = "火葬",
        [KinnectModelStrings.Event.Christening] = "命名式",
        [KinnectModelStrings.Event.Baptism] = "洗礼",
        [KinnectModelStrings.Event.BarMitzvah] = "バル・ミツバー",
        [KinnectModelStrings.Event.BasMitzvah] = "バット・ミツバー",
        [KinnectModelStrings.Event.Blessing] = "祝福",
        [KinnectModelStrings.Event.AdultChristening] = "成人の命名式",
        [KinnectModelStrings.Event.Confirmation] = "堅信",
        [KinnectModelStrings.Event.FirstCommunion] = "初聖体",
        [KinnectModelStrings.Event.Ordination] = "叙階",
        [KinnectModelStrings.Event.Adoption] = "養子縁組",
        [KinnectModelStrings.Event.Marriage] = "結婚",
        [KinnectModelStrings.Event.Divorce] = "離婚",
        [KinnectModelStrings.Event.DivorceFiled] = "離婚申請",
        [KinnectModelStrings.Event.Annulment] = "婚姻無効",
        [KinnectModelStrings.Event.Engagement] = "婚約",
        [KinnectModelStrings.Event.MarriageBanns] = "結婚公告",
        [KinnectModelStrings.Event.MarriageContract] = "婚姻契約",
        [KinnectModelStrings.Event.MarriageLicense] = "婚姻許可",
        [KinnectModelStrings.Event.MarriageSettlement] = "婚姻財産契約",
        [KinnectModelStrings.Event.Naturalization] = "帰化",
        [KinnectModelStrings.Event.Emigration] = "出国",
        [KinnectModelStrings.Event.Immigration] = "入国",
        [KinnectModelStrings.Event.Census] = "国勢調査",
        [KinnectModelStrings.Event.Probate] = "遺言検認",
        [KinnectModelStrings.Event.Will] = "遺言",
        [KinnectModelStrings.Event.Graduation] = "卒業",
        [KinnectModelStrings.Event.Retirement] = "退職",
        [KinnectModelStrings.Event.Occupation] = "職業",
        [KinnectModelStrings.Event.Education] = "学歴",
        [KinnectModelStrings.Event.Religion] = "宗教",
        [KinnectModelStrings.Event.Residence] = "居住地",
        [KinnectModelStrings.Event.Caste] = "カースト",
        [KinnectModelStrings.Event.PhysicalDescription] = "身体的特徴",
        [KinnectModelStrings.Event.IdentificationNumber] = "識別番号",
        [KinnectModelStrings.Event.Nationality] = "国籍",
        [KinnectModelStrings.Event.NumberOfChildren] = "子どもの数",
        [KinnectModelStrings.Event.NumberOfMarriages] = "結婚回数",
        [KinnectModelStrings.Event.Property] = "財産",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "社会保障番号",
        [KinnectModelStrings.Event.Title] = "称号",
        [KinnectModelStrings.Event.Fact] = "事実",
        [KinnectModelStrings.Event.Custom] = "カスタムイベント",
        [KinnectModelStrings.Event.CustomWithTag] = "カスタムイベント（{0}）",
    };
}
