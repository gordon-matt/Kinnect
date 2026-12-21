using Localize;

namespace Kinnect.Localization;

/// <summary>Austrian German text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "E-Mail-Adresse",
        [KinnectCoreStrings.Contact.Phone] = "Telefon",
        [KinnectCoreStrings.Contact.Mobile] = "Handy",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Webseite",
        [KinnectCoreStrings.Contact.Address] = "Adresse",
        [KinnectCoreStrings.Parentage.Birth] = "Geburt",
        [KinnectCoreStrings.Parentage.Adopted] = "Adoptiert",
        [KinnectCoreStrings.Parentage.Foster] = "Pflege",
        [KinnectCoreStrings.Parentage.Father] = "Vater",
        [KinnectCoreStrings.Parentage.Mother] = "Mutter",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Adoptivvater",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Adoptivmutter",
        [KinnectCoreStrings.Parentage.FosterFather] = "Pflegevater",
        [KinnectCoreStrings.Parentage.FosterMother] = "Pflegemutter",
        [KinnectCoreStrings.Parentage.BirthParents] = "Leibliche Eltern",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Adoptiveltern",
        [KinnectCoreStrings.Parentage.FosterParents] = "Pflegeeltern",
        [KinnectCoreStrings.Visibility.Everyone] = "Alle in der Familie",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Nur Familienadministratoren",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Nur das Kind",
        [KinnectCoreStrings.Relationship.Spouse] = "Ehepartner",
        [KinnectCoreStrings.Relationship.Parent] = "Elternteil",
        [KinnectCoreStrings.Relationship.Child] = "Kind",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Adoptivkind",
        [KinnectCoreStrings.Relationship.FosterChild] = "Pflegekind",
        [KinnectCoreStrings.Relationship.Sibling] = "Geschwister",
    };
}
