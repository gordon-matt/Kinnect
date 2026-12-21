using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Austrian German text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Geburt",
        [KinnectModelStrings.Event.Death] = "Tod",
        [KinnectModelStrings.Event.Burial] = "Beerdigung",
        [KinnectModelStrings.Event.Cremation] = "Einäscherung",
        [KinnectModelStrings.Event.Christening] = "Kindtaufe",
        [KinnectModelStrings.Event.Baptism] = "Taufe",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar Mizwa",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat Mizwa",
        [KinnectModelStrings.Event.Blessing] = "Segen",
        [KinnectModelStrings.Event.AdultChristening] = "Erwachsenentaufe",
        [KinnectModelStrings.Event.Confirmation] = "Firmung",
        [KinnectModelStrings.Event.FirstCommunion] = "Erstkommunion",
        [KinnectModelStrings.Event.Ordination] = "Ordination",
        [KinnectModelStrings.Event.Adoption] = "Adoption",
        [KinnectModelStrings.Event.Marriage] = "Heirat",
        [KinnectModelStrings.Event.Divorce] = "Scheidung",
        [KinnectModelStrings.Event.DivorceFiled] = "Scheidung eingereicht",
        [KinnectModelStrings.Event.Annulment] = "Annullierung",
        [KinnectModelStrings.Event.Engagement] = "Verlobung",
        [KinnectModelStrings.Event.MarriageBanns] = "Aufgebot",
        [KinnectModelStrings.Event.MarriageContract] = "Ehevertrag",
        [KinnectModelStrings.Event.MarriageLicense] = "Ehefähigkeitszeugnis",
        [KinnectModelStrings.Event.MarriageSettlement] = "Ehegütervertrag",
        [KinnectModelStrings.Event.Naturalization] = "Einbürgerung",
        [KinnectModelStrings.Event.Emigration] = "Auswanderung",
        [KinnectModelStrings.Event.Immigration] = "Einwanderung",
        [KinnectModelStrings.Event.Census] = "Volkszählung",
        [KinnectModelStrings.Event.Probate] = "Verlassenschaftsabhandlung",
        [KinnectModelStrings.Event.Will] = "Testament",
        [KinnectModelStrings.Event.Graduation] = "Abschluss",
        [KinnectModelStrings.Event.Retirement] = "Ruhestand",
        [KinnectModelStrings.Event.Occupation] = "Beruf",
        [KinnectModelStrings.Event.Education] = "Ausbildung",
        [KinnectModelStrings.Event.Religion] = "Religion",
        [KinnectModelStrings.Event.Residence] = "Wohnsitz",
        [KinnectModelStrings.Event.Caste] = "Kaste",
        [KinnectModelStrings.Event.PhysicalDescription] = "Personenbeschreibung",
        [KinnectModelStrings.Event.IdentificationNumber] = "Ausweisnummer",
        [KinnectModelStrings.Event.Nationality] = "Staatsangehörigkeit",
        [KinnectModelStrings.Event.NumberOfChildren] = "Anzahl der Kinder",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Anzahl der Ehen",
        [KinnectModelStrings.Event.Property] = "Besitz",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Sozialversicherungsnummer",
        [KinnectModelStrings.Event.Title] = "Titel",
        [KinnectModelStrings.Event.Fact] = "Fakt",
        [KinnectModelStrings.Event.Custom] = "Eigenes Ereignis",
        [KinnectModelStrings.Event.CustomWithTag] = "Eigenes Ereignis ({0})",
    };
}
