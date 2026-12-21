using Localize;

namespace Kinnect.Localization;

/// <summary>English text used when a request culture has no translation.</summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "Email",
        [KinnectCoreStrings.Contact.Phone] = "Phone",
        [KinnectCoreStrings.Contact.Mobile] = "Mobile",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Website",
        [KinnectCoreStrings.Contact.Address] = "Address",
        [KinnectCoreStrings.Parentage.Birth] = "Birth",
        [KinnectCoreStrings.Parentage.Adopted] = "Adopted",
        [KinnectCoreStrings.Parentage.Foster] = "Foster",
        [KinnectCoreStrings.Parentage.Father] = "Father",
        [KinnectCoreStrings.Parentage.Mother] = "Mother",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Adoptive father",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Adoptive mother",
        [KinnectCoreStrings.Parentage.FosterFather] = "Foster father",
        [KinnectCoreStrings.Parentage.FosterMother] = "Foster mother",
        [KinnectCoreStrings.Parentage.BirthParents] = "Birth parents",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Adoptive parents",
        [KinnectCoreStrings.Parentage.FosterParents] = "Foster parents",
        [KinnectCoreStrings.Visibility.Everyone] = "Everyone in the family",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Family administrators only",
        [KinnectCoreStrings.Visibility.ChildOnly] = "The child only",
        [KinnectCoreStrings.Relationship.Spouse] = "Spouse",
        [KinnectCoreStrings.Relationship.Parent] = "Parent",
        [KinnectCoreStrings.Relationship.Child] = "Child",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Adopted child",
        [KinnectCoreStrings.Relationship.FosterChild] = "Foster child",
        [KinnectCoreStrings.Relationship.Sibling] = "Sibling",
    };
}
