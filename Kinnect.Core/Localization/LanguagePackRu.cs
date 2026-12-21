using Localize;

namespace Kinnect.Localization;

/// <summary>Russian text for contact, parentage, and relationship labels.</summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectCoreStrings.Contact.Email] = "Эл. почта",
        [KinnectCoreStrings.Contact.Phone] = "Телефон",
        [KinnectCoreStrings.Contact.Mobile] = "Мобильный",
        [KinnectCoreStrings.Contact.Fax] = "Факс",
        [KinnectCoreStrings.Contact.Website] = "Сайт",
        [KinnectCoreStrings.Contact.Address] = "Адрес",
        [KinnectCoreStrings.Parentage.Birth] = "Рождение",
        [KinnectCoreStrings.Parentage.Adopted] = "Усыновление",
        [KinnectCoreStrings.Parentage.Foster] = "Опека",
        [KinnectCoreStrings.Parentage.Father] = "Отец",
        [KinnectCoreStrings.Parentage.Mother] = "Мать",
        [KinnectCoreStrings.Parentage.AdoptiveFather] = "Приёмный отец",
        [KinnectCoreStrings.Parentage.AdoptiveMother] = "Приёмная мать",
        [KinnectCoreStrings.Parentage.FosterFather] = "Опекун (отец)",
        [KinnectCoreStrings.Parentage.FosterMother] = "Опекун (мать)",
        [KinnectCoreStrings.Parentage.BirthParents] = "Биологические родители",
        [KinnectCoreStrings.Parentage.AdoptiveParents] = "Приёмные родители",
        [KinnectCoreStrings.Parentage.FosterParents] = "Опекуны",
        [KinnectCoreStrings.Visibility.Everyone] = "Все члены семьи",
        [KinnectCoreStrings.Visibility.FamilyAdmins] = "Только администраторы семьи",
        [KinnectCoreStrings.Visibility.ChildOnly] = "Только ребёнок",
        [KinnectCoreStrings.Relationship.Spouse] = "Супруг(а)",
        [KinnectCoreStrings.Relationship.Parent] = "Родитель",
        [KinnectCoreStrings.Relationship.Child] = "Ребёнок",
        [KinnectCoreStrings.Relationship.AdoptedChild] = "Приёмный ребёнок",
        [KinnectCoreStrings.Relationship.FosterChild] = "Ребёнок под опекой",
        [KinnectCoreStrings.Relationship.Sibling] = "Брат или сестра",
    };
}
