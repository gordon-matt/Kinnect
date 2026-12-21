using Localize;

namespace Kinnect.Localization;

/// <summary>French (France) text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackFrFR : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "fr-FR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "E-mail",
        [KinnectCoreStrings.Contact.Phone] = "Téléphone",
        [KinnectCoreStrings.Contact.Mobile] = "Mobile",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Site web",
        [KinnectCoreStrings.Contact.Address] = "Adresse",
        [KinnectCoreStrings.Parentage.Birth] = "Naissance",
        [KinnectCoreStrings.Parentage.Adopted] = "Adopté",
        [KinnectCoreStrings.Parentage.Foster] = "Famille d'accueil",
        [KinnectCoreStrings.Parentage.Father] = "Père",
        [KinnectCoreStrings.Parentage.Mother] = "Mère",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Père adoptif",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Mère adoptive",
        [KinnectCoreStrings.Parentage.FosterFather] = "Père d'accueil",
        [KinnectCoreStrings.Parentage.FosterMother] = "Mère d'accueil",
        [KinnectCoreStrings.Parentage.BirthParents] = "Parents biologiques",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Parents adoptifs",
        [KinnectCoreStrings.Parentage.FosterParents] = "Parents d'accueil",
        [KinnectCoreStrings.Visibility.Everyone] = "Toute la famille",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Administrateurs de la famille uniquement",
        [KinnectCoreStrings.Visibility.ChildOnly] = "L'enfant uniquement",
        [KinnectCoreStrings.Relationship.Spouse] = "Conjoint",
        [KinnectCoreStrings.Relationship.Parent] = "Parent",
        [KinnectCoreStrings.Relationship.Child] = "Enfant",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Enfant adopté",
        [KinnectCoreStrings.Relationship.FosterChild] = "Enfant placé",
        [KinnectCoreStrings.Relationship.Sibling] = "Frère ou sœur",
    };
}
