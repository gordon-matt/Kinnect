using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Polish text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Urodzenie",
        [KinnectModelStrings.Event.Death] = "Zgon",
        [KinnectModelStrings.Event.Burial] = "Pochówek",
        [KinnectModelStrings.Event.Cremation] = "Kremacja",
        [KinnectModelStrings.Event.Christening] = "Chrzest",
        [KinnectModelStrings.Event.Baptism] = "Chrzest",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar micwa",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat micwa",
        [KinnectModelStrings.Event.Blessing] = "Błogosławieństwo",
        [KinnectModelStrings.Event.AdultChristening] = "Chrzest dorosłych",
        [KinnectModelStrings.Event.Confirmation] = "Bierzmowanie",
        [KinnectModelStrings.Event.FirstCommunion] = "Pierwsza Komunia",
        [KinnectModelStrings.Event.Ordination] = "Święcenia",
        [KinnectModelStrings.Event.Adoption] = "Adopcja",
        [KinnectModelStrings.Event.Marriage] = "Małżeństwo",
        [KinnectModelStrings.Event.Divorce] = "Rozwód",
        [KinnectModelStrings.Event.DivorceFiled] = "Wniosek o rozwód",
        [KinnectModelStrings.Event.Annulment] = "Unieważnienie",
        [KinnectModelStrings.Event.Engagement] = "Zaręczyny",
        [KinnectModelStrings.Event.MarriageBanns] = "Zapowiedzi",
        [KinnectModelStrings.Event.MarriageContract] = "Intercyza",
        [KinnectModelStrings.Event.MarriageLicense] = "Licencja małżeńska",
        [KinnectModelStrings.Event.MarriageSettlement] = "Ugoda małżeńska",
        [KinnectModelStrings.Event.Naturalization] = "Naturalizacja",
        [KinnectModelStrings.Event.Emigration] = "Emigracja",
        [KinnectModelStrings.Event.Immigration] = "Imigracja",
        [KinnectModelStrings.Event.Census] = "Spis ludności",
        [KinnectModelStrings.Event.Probate] = "Postępowanie spadkowe",
        [KinnectModelStrings.Event.Will] = "Testament",
        [KinnectModelStrings.Event.Graduation] = "Ukończenie nauki",
        [KinnectModelStrings.Event.Retirement] = "Emerytura",
        [KinnectModelStrings.Event.Occupation] = "Zawód",
        [KinnectModelStrings.Event.Education] = "Wykształcenie",
        [KinnectModelStrings.Event.Religion] = "Religia",
        [KinnectModelStrings.Event.Residence] = "Miejsce zamieszkania",
        [KinnectModelStrings.Event.Caste] = "Kasta",
        [KinnectModelStrings.Event.PhysicalDescription] = "Opis fizyczny",
        [KinnectModelStrings.Event.IdentificationNumber] = "Numer identyfikacyjny",
        [KinnectModelStrings.Event.Nationality] = "Narodowość",
        [KinnectModelStrings.Event.NumberOfChildren] = "Liczba dzieci",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Liczba małżeństw",
        [KinnectModelStrings.Event.Property] = "Majątek",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Numer ubezpieczenia społecznego",
        [KinnectModelStrings.Event.Title] = "Tytuł",
        [KinnectModelStrings.Event.Fact] = "Fakt",
        [KinnectModelStrings.Event.Custom] = "Zdarzenie niestandardowe",
        [KinnectModelStrings.Event.CustomWithTag] = "Zdarzenie niestandardowe ({0})",
    };
}
