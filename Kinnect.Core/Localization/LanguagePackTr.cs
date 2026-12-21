using Localize;

namespace Kinnect.Localization;

/// <summary>Turkish text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "E-posta",
        [KinnectCoreStrings.Contact.Phone] = "Telefon",
        [KinnectCoreStrings.Contact.Mobile] = "Cep telefonu",
        [KinnectCoreStrings.Contact.Fax] = "Faks",
        [KinnectCoreStrings.Contact.Website] = "Web sitesi",
        [KinnectCoreStrings.Contact.Address] = "Adres",
        [KinnectCoreStrings.Parentage.Birth] = "Doğum",
        [KinnectCoreStrings.Parentage.Adopted] = "Evlat edinme",
        [KinnectCoreStrings.Parentage.Foster] = "Koruyucu aile",
        [KinnectCoreStrings.Parentage.Father] = "Baba",
        [KinnectCoreStrings.Parentage.Mother] = "Anne",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Evlat edinen baba",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Evlat edinen anne",
        [KinnectCoreStrings.Parentage.FosterFather] = "Koruyucu baba",
        [KinnectCoreStrings.Parentage.FosterMother] = "Koruyucu anne",
        [KinnectCoreStrings.Parentage.BirthParents] = "Biyolojik ebeveynler",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Evlat edinen ebeveynler",
        [KinnectCoreStrings.Parentage.FosterParents] = "Koruyucu ebeveynler",
        [KinnectCoreStrings.Visibility.Everyone] = "Ailedeki herkes",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Yalnızca aile yöneticileri",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Yalnızca çocuk",
        [KinnectCoreStrings.Relationship.Spouse] = "Eş",
        [KinnectCoreStrings.Relationship.Parent] = "Ebeveyn",
        [KinnectCoreStrings.Relationship.Child] = "Çocuk",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Evlat edinilmiş çocuk",
        [KinnectCoreStrings.Relationship.FosterChild] = "Koruyucu ailedeki çocuk",
        [KinnectCoreStrings.Relationship.Sibling] = "Kardeş",
    };
}
