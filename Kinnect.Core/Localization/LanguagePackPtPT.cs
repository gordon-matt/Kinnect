using Localize;

namespace Kinnect.Localization;

/// <summary>Portuguese (Portugal) text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "Correio eletrónico",
        [KinnectCoreStrings.Contact.Phone] = "Telefone",
        [KinnectCoreStrings.Contact.Mobile] = "Telemóvel",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Sítio Web",
        [KinnectCoreStrings.Contact.Address] = "Morada",
        [KinnectCoreStrings.Parentage.Birth] = "Nascimento",
        [KinnectCoreStrings.Parentage.Adopted] = "Adotado",
        [KinnectCoreStrings.Parentage.Foster] = "Acolhimento",
        [KinnectCoreStrings.Parentage.Father] = "Pai",
        [KinnectCoreStrings.Parentage.Mother] = "Mãe",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Pai adotivo",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Mãe adotiva",
        [KinnectCoreStrings.Parentage.FosterFather] = "Pai de acolhimento",
        [KinnectCoreStrings.Parentage.FosterMother] = "Mãe de acolhimento",
        [KinnectCoreStrings.Parentage.BirthParents] = "Pais biológicos",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Pais adotivos",
        [KinnectCoreStrings.Parentage.FosterParents] = "Pais de acolhimento",
        [KinnectCoreStrings.Visibility.Everyone] = "Toda a família",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Apenas administradores da família",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Apenas a criança",
        [KinnectCoreStrings.Relationship.Spouse] = "Cônjuge",
        [KinnectCoreStrings.Relationship.Parent] = "Progenitor",
        [KinnectCoreStrings.Relationship.Child] = "Filho",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Filho adotado",
        [KinnectCoreStrings.Relationship.FosterChild] = "Filho de acolhimento",
        [KinnectCoreStrings.Relationship.Sibling] = "Irmão",
    };
}
