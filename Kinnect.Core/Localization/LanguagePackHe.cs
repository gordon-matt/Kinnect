using Localize;

namespace Kinnect.Localization;

/// <summary>Hebrew text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "דוא\"ל",
        [KinnectCoreStrings.Contact.Phone] = "טלפון",
        [KinnectCoreStrings.Contact.Mobile] = "נייד",
        [KinnectCoreStrings.Contact.Fax] = "פקס",
        [KinnectCoreStrings.Contact.Website] = "אתר",
        [KinnectCoreStrings.Contact.Address] = "כתובת",
        [KinnectCoreStrings.Parentage.Birth] = "לידה",
        [KinnectCoreStrings.Parentage.Adopted] = "מאומץ",
        [KinnectCoreStrings.Parentage.Foster] = "אומנה",
        [KinnectCoreStrings.Parentage.Father] = "אב",
        [KinnectCoreStrings.Parentage.Mother] = "אם",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "אב מאמץ",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "אם מאמצת",
        [KinnectCoreStrings.Parentage.FosterFather] = "אב אומן",
        [KinnectCoreStrings.Parentage.FosterMother] = "אם אומנת",
        [KinnectCoreStrings.Parentage.BirthParents] = "הורים ביולוגיים",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "הורים מאמצים",
        [KinnectCoreStrings.Parentage.FosterParents] = "הורים אומנים",
        [KinnectCoreStrings.Visibility.Everyone] = "כל בני המשפחה",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "מנהלי המשפחה בלבד",
        [KinnectCoreStrings.Visibility.ChildOnly] = "הילד בלבד",
        [KinnectCoreStrings.Relationship.Spouse] = "בן או בת זוג",
        [KinnectCoreStrings.Relationship.Parent] = "הורה",
        [KinnectCoreStrings.Relationship.Child] = "ילד",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "ילד מאומץ",
        [KinnectCoreStrings.Relationship.FosterChild] = "ילד באומנה",
        [KinnectCoreStrings.Relationship.Sibling] = "אח או אחות",
    };
}
