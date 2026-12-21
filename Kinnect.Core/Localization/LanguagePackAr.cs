using Localize;

namespace Kinnect.Localization;

/// <summary>Arabic text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackAr : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ar";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "البريد الإلكتروني",
        [KinnectCoreStrings.Contact.Phone] = "الهاتف",
        [KinnectCoreStrings.Contact.Mobile] = "الجوال",
        [KinnectCoreStrings.Contact.Fax] = "الفاكس",
        [KinnectCoreStrings.Contact.Website] = "الموقع الإلكتروني",
        [KinnectCoreStrings.Contact.Address] = "العنوان",
        [KinnectCoreStrings.Parentage.Birth] = "ولادة",
        [KinnectCoreStrings.Parentage.Adopted] = "متبنّى",
        [KinnectCoreStrings.Parentage.Foster] = "كفالة",
        [KinnectCoreStrings.Parentage.Father] = "الأب",
        [KinnectCoreStrings.Parentage.Mother] = "الأم",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "الأب بالتبني",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "الأم بالتبني",
        [KinnectCoreStrings.Parentage.FosterFather] = "الأب الكافل",
        [KinnectCoreStrings.Parentage.FosterMother] = "الأم الكافلة",
        [KinnectCoreStrings.Parentage.BirthParents] = "الوالدان البيولوجيان",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "الوالدان بالتبني",
        [KinnectCoreStrings.Parentage.FosterParents] = "الوالدان الكافلان",
        [KinnectCoreStrings.Visibility.Everyone] = "الجميع في العائلة",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "مسؤولو العائلة فقط",
        [KinnectCoreStrings.Visibility.ChildOnly] = "الطفل فقط",
        [KinnectCoreStrings.Relationship.Spouse] = "الزوج أو الزوجة",
        [KinnectCoreStrings.Relationship.Parent] = "أحد الوالدين",
        [KinnectCoreStrings.Relationship.Child] = "الابن أو الابنة",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "ابن أو ابنة بالتبني",
        [KinnectCoreStrings.Relationship.FosterChild] = "ابن أو ابنة بالكفالة",
        [KinnectCoreStrings.Relationship.Sibling] = "الأخ أو الأخت",
    };
}
