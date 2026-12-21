using Localize;

namespace Kinnect.Localization;

/// <summary>Hindi text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "ईमेल",
        [KinnectCoreStrings.Contact.Phone] = "फ़ोन",
        [KinnectCoreStrings.Contact.Mobile] = "मोबाइल",
        [KinnectCoreStrings.Contact.Fax] = "फ़ैक्स",
        [KinnectCoreStrings.Contact.Website] = "वेबसाइट",
        [KinnectCoreStrings.Contact.Address] = "पता",
        [KinnectCoreStrings.Parentage.Birth] = "जन्म",
        [KinnectCoreStrings.Parentage.Adopted] = "गोद लिया",
        [KinnectCoreStrings.Parentage.Foster] = "पालन-पोषण",
        [KinnectCoreStrings.Parentage.Father] = "पिता",
        [KinnectCoreStrings.Parentage.Mother] = "माता",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "दत्तक पिता",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "दत्तक माता",
        [KinnectCoreStrings.Parentage.FosterFather] = "पालक पिता",
        [KinnectCoreStrings.Parentage.FosterMother] = "पालक माता",
        [KinnectCoreStrings.Parentage.BirthParents] = "जन्म माता-पिता",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "दत्तक माता-पिता",
        [KinnectCoreStrings.Parentage.FosterParents] = "पालक माता-पिता",
        [KinnectCoreStrings.Visibility.Everyone] = "परिवार के सभी लोग",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "केवल परिवार व्यवस्थापक",
        [KinnectCoreStrings.Visibility.ChildOnly] = "केवल वह बच्चा",
        [KinnectCoreStrings.Relationship.Spouse] = "जीवनसाथी",
        [KinnectCoreStrings.Relationship.Parent] = "माता या पिता",
        [KinnectCoreStrings.Relationship.Child] = "संतान",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "गोद ली संतान",
        [KinnectCoreStrings.Relationship.FosterChild] = "पालन-पोषण में संतान",
        [KinnectCoreStrings.Relationship.Sibling] = "भाई या बहन",
    };
}
