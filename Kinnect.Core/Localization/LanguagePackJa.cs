using Localize;

namespace Kinnect.Localization;

/// <summary>Japanese text for contact, parentage, and relationship labels.</summary>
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
        [KinnectCoreStrings.Contact.Email] = "メール",
        [KinnectCoreStrings.Contact.Phone] = "電話",
        [KinnectCoreStrings.Contact.Mobile] = "携帯電話",
        [KinnectCoreStrings.Contact.Fax] = "ファックス",
        [KinnectCoreStrings.Contact.Website] = "ウェブサイト",
        [KinnectCoreStrings.Contact.Address] = "住所",
        [KinnectCoreStrings.Parentage.Birth] = "出生",
        [KinnectCoreStrings.Parentage.Adopted] = "養子",
        [KinnectCoreStrings.Parentage.Foster] = "里子",
        [KinnectCoreStrings.Parentage.Father] = "父",
        [KinnectCoreStrings.Parentage.Mother] = "母",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "養父",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "養母",
        [KinnectCoreStrings.Parentage.FosterFather] = "里親の父",
        [KinnectCoreStrings.Parentage.FosterMother] = "里親の母",
        [KinnectCoreStrings.Parentage.BirthParents] = "実の両親",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "養父母",
        [KinnectCoreStrings.Parentage.FosterParents] = "里親",
        [KinnectCoreStrings.Visibility.Everyone] = "家族全員",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "家族の管理者のみ",
        [KinnectCoreStrings.Visibility.ChildOnly] = "本人（子ども）のみ",
        [KinnectCoreStrings.Relationship.Spouse] = "配偶者",
        [KinnectCoreStrings.Relationship.Parent] = "親",
        [KinnectCoreStrings.Relationship.Child] = "子",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "養子",
        [KinnectCoreStrings.Relationship.FosterChild] = "里子",
        [KinnectCoreStrings.Relationship.Sibling] = "兄弟姉妹",
    };
}
