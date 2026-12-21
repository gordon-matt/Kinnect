using Localize;

namespace Kinnect.Localization;

/// <summary>Spanish (Mexico) text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackEsMX : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "es-MX";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "Correo",
        [KinnectCoreStrings.Contact.Phone] = "Teléfono",
        [KinnectCoreStrings.Contact.Mobile] = "Celular",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Sitio web",
        [KinnectCoreStrings.Contact.Address] = "Dirección",
        [KinnectCoreStrings.Parentage.Birth] = "Nacimiento",
        [KinnectCoreStrings.Parentage.Adopted] = "Adoptado",
        [KinnectCoreStrings.Parentage.Foster] = "Hogar temporal",
        [KinnectCoreStrings.Parentage.Father] = "Padre",
        [KinnectCoreStrings.Parentage.Mother] = "Madre",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Padre adoptivo",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Madre adoptiva",
        [KinnectCoreStrings.Parentage.FosterFather] = "Padre de hogar temporal",
        [KinnectCoreStrings.Parentage.FosterMother] = "Madre de hogar temporal",
        [KinnectCoreStrings.Parentage.BirthParents] = "Padres biológicos",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Padres adoptivos",
        [KinnectCoreStrings.Parentage.FosterParents] = "Padres de hogar temporal",
        [KinnectCoreStrings.Visibility.Everyone] = "Toda la familia",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Solo administradores familiares",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Solo el hijo",
        [KinnectCoreStrings.Relationship.Spouse] = "Cónyuge",
        [KinnectCoreStrings.Relationship.Parent] = "Padre o madre",
        [KinnectCoreStrings.Relationship.Child] = "Hijo",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Hijo adoptado",
        [KinnectCoreStrings.Relationship.FosterChild] = "Hijo de hogar temporal",
        [KinnectCoreStrings.Relationship.Sibling] = "Hermano",
    };
}
