using Localize;

namespace Kinnect.Localization;

/// <summary>Indonesian text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "Email",
        [KinnectCoreStrings.Contact.Phone] = "Telepon",
        [KinnectCoreStrings.Contact.Mobile] = "Ponsel",
        [KinnectCoreStrings.Contact.Fax] = "Faks",
        [KinnectCoreStrings.Contact.Website] = "Situs web",
        [KinnectCoreStrings.Contact.Address] = "Alamat",
        [KinnectCoreStrings.Parentage.Birth] = "Kelahiran",
        [KinnectCoreStrings.Parentage.Adopted] = "Adopsi",
        [KinnectCoreStrings.Parentage.Foster] = "Asuh",
        [KinnectCoreStrings.Parentage.Father] = "Ayah",
        [KinnectCoreStrings.Parentage.Mother] = "Ibu",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Ayah angkat",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Ibu angkat",
        [KinnectCoreStrings.Parentage.FosterFather] = "Ayah asuh",
        [KinnectCoreStrings.Parentage.FosterMother] = "Ibu asuh",
        [KinnectCoreStrings.Parentage.BirthParents] = "Orang tua kandung",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Orang tua angkat",
        [KinnectCoreStrings.Parentage.FosterParents] = "Orang tua asuh",
        [KinnectCoreStrings.Visibility.Everyone] = "Semua orang dalam keluarga",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Hanya administrator keluarga",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Hanya anak tersebut",
        [KinnectCoreStrings.Relationship.Spouse] = "Pasangan",
        [KinnectCoreStrings.Relationship.Parent] = "Orang tua",
        [KinnectCoreStrings.Relationship.Child] = "Anak",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Anak angkat",
        [KinnectCoreStrings.Relationship.FosterChild] = "Anak asuh",
        [KinnectCoreStrings.Relationship.Sibling] = "Saudara kandung",
    };
}
