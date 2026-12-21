using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Korean text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "출생",
        [KinnectModelStrings.Event.Death] = "사망",
        [KinnectModelStrings.Event.Burial] = "매장",
        [KinnectModelStrings.Event.Cremation] = "화장",
        [KinnectModelStrings.Event.Christening] = "명명식",
        [KinnectModelStrings.Event.Baptism] = "세례",
        [KinnectModelStrings.Event.BarMitzvah] = "바르 미츠바",
        [KinnectModelStrings.Event.BasMitzvah] = "바트 미츠바",
        [KinnectModelStrings.Event.Blessing] = "축복",
        [KinnectModelStrings.Event.AdultChristening] = "성인 명명식",
        [KinnectModelStrings.Event.Confirmation] = "견진",
        [KinnectModelStrings.Event.FirstCommunion] = "첫 영성체",
        [KinnectModelStrings.Event.Ordination] = "서품",
        [KinnectModelStrings.Event.Adoption] = "입양",
        [KinnectModelStrings.Event.Marriage] = "결혼",
        [KinnectModelStrings.Event.Divorce] = "이혼",
        [KinnectModelStrings.Event.DivorceFiled] = "이혼 신청",
        [KinnectModelStrings.Event.Annulment] = "혼인 무효",
        [KinnectModelStrings.Event.Engagement] = "약혼",
        [KinnectModelStrings.Event.MarriageBanns] = "결혼 공고",
        [KinnectModelStrings.Event.MarriageContract] = "혼인 계약",
        [KinnectModelStrings.Event.MarriageLicense] = "혼인 허가",
        [KinnectModelStrings.Event.MarriageSettlement] = "혼인 재산 계약",
        [KinnectModelStrings.Event.Naturalization] = "귀화",
        [KinnectModelStrings.Event.Emigration] = "출국",
        [KinnectModelStrings.Event.Immigration] = "입국",
        [KinnectModelStrings.Event.Census] = "인구 조사",
        [KinnectModelStrings.Event.Probate] = "유언 검인",
        [KinnectModelStrings.Event.Will] = "유언",
        [KinnectModelStrings.Event.Graduation] = "졸업",
        [KinnectModelStrings.Event.Retirement] = "은퇴",
        [KinnectModelStrings.Event.Occupation] = "직업",
        [KinnectModelStrings.Event.Education] = "학력",
        [KinnectModelStrings.Event.Religion] = "종교",
        [KinnectModelStrings.Event.Residence] = "거주지",
        [KinnectModelStrings.Event.Caste] = "카스트",
        [KinnectModelStrings.Event.PhysicalDescription] = "신체 특징",
        [KinnectModelStrings.Event.IdentificationNumber] = "식별 번호",
        [KinnectModelStrings.Event.Nationality] = "국적",
        [KinnectModelStrings.Event.NumberOfChildren] = "자녀 수",
        [KinnectModelStrings.Event.NumberOfMarriages] = "결혼 횟수",
        [KinnectModelStrings.Event.Property] = "재산",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "사회보장번호",
        [KinnectModelStrings.Event.Title] = "칭호",
        [KinnectModelStrings.Event.Fact] = "사실",
        [KinnectModelStrings.Event.Custom] = "사용자 지정 이벤트",
        [KinnectModelStrings.Event.CustomWithTag] = "사용자 지정 이벤트({0})",
    };
}
