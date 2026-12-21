using Localize;

namespace Kinnect.Localization;

/// <summary>Simplified Chinese text for contact, parentage, and relationship labels.</summary>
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
        [KinnectCoreStrings.Contact.Email] = "电子邮箱",
        [KinnectCoreStrings.Contact.Phone] = "电话",
        [KinnectCoreStrings.Contact.Mobile] = "手机",
        [KinnectCoreStrings.Contact.Fax] = "传真",
        [KinnectCoreStrings.Contact.Website] = "网站",
        [KinnectCoreStrings.Contact.Address] = "地址",
        [KinnectCoreStrings.Parentage.Birth] = "亲生",
        [KinnectCoreStrings.Parentage.Adopted] = "收养",
        [KinnectCoreStrings.Parentage.Foster] = "寄养",
        [KinnectCoreStrings.Parentage.Father] = "父亲",
        [KinnectCoreStrings.Parentage.Mother] = "母亲",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "养父",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "养母",
        [KinnectCoreStrings.Parentage.FosterFather] = "寄养父亲",
        [KinnectCoreStrings.Parentage.FosterMother] = "寄养母亲",
        [KinnectCoreStrings.Parentage.BirthParents] = "亲生父母",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "养父母",
        [KinnectCoreStrings.Parentage.FosterParents] = "寄养父母",
        [KinnectCoreStrings.Visibility.Everyone] = "家族中的所有人",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "仅家族管理员",
        [KinnectCoreStrings.Visibility.ChildOnly] = "仅该子女",
        [KinnectCoreStrings.Relationship.Spouse] = "配偶",
        [KinnectCoreStrings.Relationship.Parent] = "父母",
        [KinnectCoreStrings.Relationship.Child] = "子女",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "养子女",
        [KinnectCoreStrings.Relationship.FosterChild] = "寄养子女",
        [KinnectCoreStrings.Relationship.Sibling] = "兄弟姐妹",
    };
}
