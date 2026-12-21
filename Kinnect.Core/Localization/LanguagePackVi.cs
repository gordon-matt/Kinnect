using Localize;

namespace Kinnect.Localization;

/// <summary>Vietnamese text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackVi : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "vi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "Email",
        [KinnectCoreStrings.Contact.Phone] = "Điện thoại",
        [KinnectCoreStrings.Contact.Mobile] = "Di động",
        [KinnectCoreStrings.Contact.Fax] = "Fax",
        [KinnectCoreStrings.Contact.Website] = "Trang web",
        [KinnectCoreStrings.Contact.Address] = "Địa chỉ",
        [KinnectCoreStrings.Parentage.Birth] = "Khai sinh",
        [KinnectCoreStrings.Parentage.Adopted] = "Nhận nuôi",
        [KinnectCoreStrings.Parentage.Foster] = "Nuôi dưỡng",
        [KinnectCoreStrings.Parentage.Father] = "Cha",
        [KinnectCoreStrings.Parentage.Mother] = "Mẹ",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Cha nuôi",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Mẹ nuôi",
        [KinnectCoreStrings.Parentage.FosterFather] = "Cha bảo trợ",
        [KinnectCoreStrings.Parentage.FosterMother] = "Mẹ bảo trợ",
        [KinnectCoreStrings.Parentage.BirthParents] = "Cha mẹ ruột",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Cha mẹ nuôi",
        [KinnectCoreStrings.Parentage.FosterParents] = "Cha mẹ bảo trợ",
        [KinnectCoreStrings.Visibility.Everyone] = "Mọi người trong gia đình",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Chỉ quản trị viên gia đình",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Chỉ người con",
        [KinnectCoreStrings.Relationship.Spouse] = "Vợ/chồng",
        [KinnectCoreStrings.Relationship.Parent] = "Cha/mẹ",
        [KinnectCoreStrings.Relationship.Child] = "Con",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Con nuôi",
        [KinnectCoreStrings.Relationship.FosterChild] = "Con được bảo trợ",
        [KinnectCoreStrings.Relationship.Sibling] = "Anh chị em",
    };
}
