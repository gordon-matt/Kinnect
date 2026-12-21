using Localize;

namespace Kinnect.Localization;

/// <summary>Polish text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "E-mail",
        [KinnectCoreStrings.Contact.Phone] = "Telefon",
        [KinnectCoreStrings.Contact.Mobile] = "Komórka",
        [KinnectCoreStrings.Contact.Fax] = "Faks",
        [KinnectCoreStrings.Contact.Website] = "Witryna",
        [KinnectCoreStrings.Contact.Address] = "Adres",
        [KinnectCoreStrings.Parentage.Birth] = "Urodzenie",
        [KinnectCoreStrings.Parentage.Adopted] = "Adopcja",
        [KinnectCoreStrings.Parentage.Foster] = "Piecza zastępcza",
        [KinnectCoreStrings.Parentage.Father] = "Ojciec",
        [KinnectCoreStrings.Parentage.Mother] = "Matka",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Ojciec adopcyjny",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Matka adopcyjna",
        [KinnectCoreStrings.Parentage.FosterFather] = "Ojciec zastępczy",
        [KinnectCoreStrings.Parentage.FosterMother] = "Matka zastępcza",
        [KinnectCoreStrings.Parentage.BirthParents] = "Rodzice biologiczni",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Rodzice adopcyjni",
        [KinnectCoreStrings.Parentage.FosterParents] = "Rodzice zastępczy",
        [KinnectCoreStrings.Visibility.Everyone] = "Wszyscy w rodzinie",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Tylko administratorzy rodziny",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Tylko dziecko",
        [KinnectCoreStrings.Relationship.Spouse] = "Małżonek",
        [KinnectCoreStrings.Relationship.Parent] = "Rodzic",
        [KinnectCoreStrings.Relationship.Child] = "Dziecko",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Dziecko adoptowane",
        [KinnectCoreStrings.Relationship.FosterChild] = "Dziecko w pieczy zastępczej",
        [KinnectCoreStrings.Relationship.Sibling] = "Rodzeństwo",
    };
}
