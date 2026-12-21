using Localize;

namespace Kinnect.Localization;

/// <summary>Italian text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "Email",
        [KinnectCoreStrings.Contact.Phone] = "Telefono",
        [KinnectCoreStrings.Contact.Mobile] = "Cellulare",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Sito web",
        [KinnectCoreStrings.Contact.Address] = "Indirizzo",
        [KinnectCoreStrings.Parentage.Birth] = "Nascita",
        [KinnectCoreStrings.Parentage.Adopted] = "Adottato",
        [KinnectCoreStrings.Parentage.Foster] = "Affido",
        [KinnectCoreStrings.Parentage.Father] = "Padre",
        [KinnectCoreStrings.Parentage.Mother] = "Madre",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Padre adottivo",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Madre adottiva",
        [KinnectCoreStrings.Parentage.FosterFather] = "Padre affidatario",
        [KinnectCoreStrings.Parentage.FosterMother] = "Madre affidataria",
        [KinnectCoreStrings.Parentage.BirthParents] = "Genitori biologici",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Genitori adottivi",
        [KinnectCoreStrings.Parentage.FosterParents] = "Genitori affidatari",
        [KinnectCoreStrings.Visibility.Everyone] = "Tutti in famiglia",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Solo gli amministratori della famiglia",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Solo il figlio",
        [KinnectCoreStrings.Relationship.Spouse] = "Coniuge",
        [KinnectCoreStrings.Relationship.Parent] = "Genitore",
        [KinnectCoreStrings.Relationship.Child] = "Figlio",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Figlio adottato",
        [KinnectCoreStrings.Relationship.FosterChild] = "Figlio in affido",
        [KinnectCoreStrings.Relationship.Sibling] = "Fratello o sorella",
    };
}
