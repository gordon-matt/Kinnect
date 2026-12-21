using Localize;

namespace Kinnect.Localization;

/// <summary>Spanish (Spain) text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackEsES : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "es-ES";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "Correo electrónico",
        [KinnectCoreStrings.Contact.Phone] = "Teléfono",
        [KinnectCoreStrings.Contact.Mobile] = "Móvil",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Sitio web",
        [KinnectCoreStrings.Contact.Address] = "Dirección",
        [KinnectCoreStrings.Parentage.Birth] = "Nacimiento",
        [KinnectCoreStrings.Parentage.Adopted] = "Adoptado",
        [KinnectCoreStrings.Parentage.Foster] = "Acogida",
        [KinnectCoreStrings.Parentage.Father] = "Padre",
        [KinnectCoreStrings.Parentage.Mother] = "Madre",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Padre adoptivo",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Madre adoptiva",
        [KinnectCoreStrings.Parentage.FosterFather] = "Padre de acogida",
        [KinnectCoreStrings.Parentage.FosterMother] = "Madre de acogida",
        [KinnectCoreStrings.Parentage.BirthParents] = "Padres biológicos",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Padres adoptivos",
        [KinnectCoreStrings.Parentage.FosterParents] = "Padres de acogida",
        [KinnectCoreStrings.Visibility.Everyone] = "Toda la familia",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Solo administradores de la familia",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Solo el hijo",
        [KinnectCoreStrings.Relationship.Spouse] = "Cónyuge",
        [KinnectCoreStrings.Relationship.Parent] = "Progenitor",
        [KinnectCoreStrings.Relationship.Child] = "Hijo",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Hijo adoptado",
        [KinnectCoreStrings.Relationship.FosterChild] = "Hijo de acogida",
        [KinnectCoreStrings.Relationship.Sibling] = "Hermano",
    };
}
