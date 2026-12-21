using Localize;

namespace Kinnect.Localization;

/// <summary>Traditional Chinese text for contact, parentage, and relationship labels.</summary>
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
        [KinnectCoreStrings.Contact.Email] = "電子郵件",
        [KinnectCoreStrings.Contact.Phone] = "電話",
        [KinnectCoreStrings.Contact.Mobile] = "行動電話",
        [KinnectCoreStrings.Contact.Fax] = "傳真",
        [KinnectCoreStrings.Contact.Website] = "網站",
        [KinnectCoreStrings.Contact.Address] = "地址",
        [KinnectCoreStrings.Parentage.Birth] = "親生",
        [KinnectCoreStrings.Parentage.Adopted] = "收養",
        [KinnectCoreStrings.Parentage.Foster] = "寄養",
        [KinnectCoreStrings.Parentage.Father] = "父親",
        [KinnectCoreStrings.Parentage.Mother] = "母親",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "養父",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "養母",
        [KinnectCoreStrings.Parentage.FosterFather] = "寄養父親",
        [KinnectCoreStrings.Parentage.FosterMother] = "寄養母親",
        [KinnectCoreStrings.Parentage.BirthParents] = "親生父母",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "養父母",
        [KinnectCoreStrings.Parentage.FosterParents] = "寄養父母",
        [KinnectCoreStrings.Visibility.Everyone] = "家族中的所有人",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "僅家族管理員",
        [KinnectCoreStrings.Visibility.ChildOnly] = "僅該子女",
        [KinnectCoreStrings.Relationship.Spouse] = "配偶",
        [KinnectCoreStrings.Relationship.Parent] = "父母",
        [KinnectCoreStrings.Relationship.Child] = "子女",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "養子女",
        [KinnectCoreStrings.Relationship.FosterChild] = "寄養子女",
        [KinnectCoreStrings.Relationship.Sibling] = "兄弟姊妹",
    };
}
