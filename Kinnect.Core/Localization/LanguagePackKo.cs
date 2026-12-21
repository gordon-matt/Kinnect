using Localize;

namespace Kinnect.Localization;

/// <summary>Korean text for contact, parentage, and relationship labels.</summary>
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
        [KinnectCoreStrings.Contact.Email] = "이메일",
        [KinnectCoreStrings.Contact.Phone] = "전화",
        [KinnectCoreStrings.Contact.Mobile] = "휴대전화",
        [KinnectCoreStrings.Contact.Fax] = "팩스",
        [KinnectCoreStrings.Contact.Website] = "웹사이트",
        [KinnectCoreStrings.Contact.Address] = "주소",
        [KinnectCoreStrings.Parentage.Birth] = "출생",
        [KinnectCoreStrings.Parentage.Adopted] = "입양",
        [KinnectCoreStrings.Parentage.Foster] = "위탁",
        [KinnectCoreStrings.Parentage.Father] = "아버지",
        [KinnectCoreStrings.Parentage.Mother] = "어머니",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "양아버지",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "양어머니",
        [KinnectCoreStrings.Parentage.FosterFather] = "위탁 아버지",
        [KinnectCoreStrings.Parentage.FosterMother] = "위탁 어머니",
        [KinnectCoreStrings.Parentage.BirthParents] = "친부모",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "양부모",
        [KinnectCoreStrings.Parentage.FosterParents] = "위탁 부모",
        [KinnectCoreStrings.Visibility.Everyone] = "가족 모두",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "가족 관리자만",
        [KinnectCoreStrings.Visibility.ChildOnly] = "해당 자녀만",
        [KinnectCoreStrings.Relationship.Spouse] = "배우자",
        [KinnectCoreStrings.Relationship.Parent] = "부모",
        [KinnectCoreStrings.Relationship.Child] = "자녀",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "입양 자녀",
        [KinnectCoreStrings.Relationship.FosterChild] = "위탁 자녀",
        [KinnectCoreStrings.Relationship.Sibling] = "형제자매",
    };
}
