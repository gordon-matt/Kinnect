using Localize;

namespace Kinnect.Localization;

/// <summary>Dutch text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "E-mail",
        [KinnectCoreStrings.Contact.Phone] = "Telefoon",
        [KinnectCoreStrings.Contact.Mobile] = "Mobiel",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Website",
        [KinnectCoreStrings.Contact.Address] = "Adres",
        [KinnectCoreStrings.Parentage.Birth] = "Geboorte",
        [KinnectCoreStrings.Parentage.Adopted] = "Geadopteerd",
        [KinnectCoreStrings.Parentage.Foster] = "Pleeg",
        [KinnectCoreStrings.Parentage.Father] = "Vader",
        [KinnectCoreStrings.Parentage.Mother] = "Moeder",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Adoptievader",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Adoptiemoeder",
        [KinnectCoreStrings.Parentage.FosterFather] = "Pleegvader",
        [KinnectCoreStrings.Parentage.FosterMother] = "Pleegmoeder",
        [KinnectCoreStrings.Parentage.BirthParents] = "Biologische ouders",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Adoptieouders",
        [KinnectCoreStrings.Parentage.FosterParents] = "Pleegouders",
        [KinnectCoreStrings.Visibility.Everyone] = "Iedereen in de familie",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Alleen familiebeheerders",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Alleen het kind",
        [KinnectCoreStrings.Relationship.Spouse] = "Partner",
        [KinnectCoreStrings.Relationship.Parent] = "Ouder",
        [KinnectCoreStrings.Relationship.Child] = "Kind",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Adoptiekind",
        [KinnectCoreStrings.Relationship.FosterChild] = "Pleegkind",
        [KinnectCoreStrings.Relationship.Sibling] = "Broer of zus",
    };
}
