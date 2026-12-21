using Localize;

namespace Kinnect.Localization;

/// <summary>Swedish text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "E-post",
        [KinnectCoreStrings.Contact.Phone] = "Telefon",
        [KinnectCoreStrings.Contact.Mobile] = "Mobil",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Webbplats",
        [KinnectCoreStrings.Contact.Address] = "Adress",
        [KinnectCoreStrings.Parentage.Birth] = "Födelse",
        [KinnectCoreStrings.Parentage.Adopted] = "Adopterad",
        [KinnectCoreStrings.Parentage.Foster] = "Foster",
        [KinnectCoreStrings.Parentage.Father] = "Far",
        [KinnectCoreStrings.Parentage.Mother] = "Mor",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Adoptivfar",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Adoptivmor",
        [KinnectCoreStrings.Parentage.FosterFather] = "Fosterfar",
        [KinnectCoreStrings.Parentage.FosterMother] = "Fostermor",
        [KinnectCoreStrings.Parentage.BirthParents] = "Biologiska föräldrar",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Adoptivföräldrar",
        [KinnectCoreStrings.Parentage.FosterParents] = "Fosterföräldrar",
        [KinnectCoreStrings.Visibility.Everyone] = "Alla i familjen",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Endast familjeadministratörer",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Endast barnet",
        [KinnectCoreStrings.Relationship.Spouse] = "Make/maka",
        [KinnectCoreStrings.Relationship.Parent] = "Förälder",
        [KinnectCoreStrings.Relationship.Child] = "Barn",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Adopterat barn",
        [KinnectCoreStrings.Relationship.FosterChild] = "Fosterbarn",
        [KinnectCoreStrings.Relationship.Sibling] = "Syskon",
    };
}
