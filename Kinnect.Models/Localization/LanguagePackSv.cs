using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Swedish text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Födelse",
        [KinnectModelStrings.Event.Death] = "Död",
        [KinnectModelStrings.Event.Burial] = "Begravning",
        [KinnectModelStrings.Event.Cremation] = "Kremering",
        [KinnectModelStrings.Event.Christening] = "Kristning",
        [KinnectModelStrings.Event.Baptism] = "Dop",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar mitzva",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat mitzva",
        [KinnectModelStrings.Event.Blessing] = "Välsignelse",
        [KinnectModelStrings.Event.AdultChristening] = "Vuxenkristning",
        [KinnectModelStrings.Event.Confirmation] = "Konfirmation",
        [KinnectModelStrings.Event.FirstCommunion] = "Första kommunionen",
        [KinnectModelStrings.Event.Ordination] = "Prästvigning",
        [KinnectModelStrings.Event.Adoption] = "Adoption",
        [KinnectModelStrings.Event.Marriage] = "Giftermål",
        [KinnectModelStrings.Event.Divorce] = "Skilsmässa",
        [KinnectModelStrings.Event.DivorceFiled] = "Skilsmässa inlämnad",
        [KinnectModelStrings.Event.Annulment] = "Annullering",
        [KinnectModelStrings.Event.Engagement] = "Förlovning",
        [KinnectModelStrings.Event.MarriageBanns] = "Lysning",
        [KinnectModelStrings.Event.MarriageContract] = "Äktenskapsförord",
        [KinnectModelStrings.Event.MarriageLicense] = "Äktenskapslicens",
        [KinnectModelStrings.Event.MarriageSettlement] = "Äktenskapsförordnande",
        [KinnectModelStrings.Event.Naturalization] = "Naturalisation",
        [KinnectModelStrings.Event.Emigration] = "Utvandring",
        [KinnectModelStrings.Event.Immigration] = "Invandring",
        [KinnectModelStrings.Event.Census] = "Folkräkning",
        [KinnectModelStrings.Event.Probate] = "Bouppteckning",
        [KinnectModelStrings.Event.Will] = "Testamente",
        [KinnectModelStrings.Event.Graduation] = "Examen",
        [KinnectModelStrings.Event.Retirement] = "Pensionering",
        [KinnectModelStrings.Event.Occupation] = "Yrke",
        [KinnectModelStrings.Event.Education] = "Utbildning",
        [KinnectModelStrings.Event.Religion] = "Religion",
        [KinnectModelStrings.Event.Residence] = "Bostad",
        [KinnectModelStrings.Event.Caste] = "Kast",
        [KinnectModelStrings.Event.PhysicalDescription] = "Fysisk beskrivning",
        [KinnectModelStrings.Event.IdentificationNumber] = "Identifikationsnummer",
        [KinnectModelStrings.Event.Nationality] = "Nationalitet",
        [KinnectModelStrings.Event.NumberOfChildren] = "Antal barn",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Antal äktenskap",
        [KinnectModelStrings.Event.Property] = "Egendom",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Personnummer",
        [KinnectModelStrings.Event.Title] = "Titel",
        [KinnectModelStrings.Event.Fact] = "Fakta",
        [KinnectModelStrings.Event.Custom] = "Egen händelse",
        [KinnectModelStrings.Event.CustomWithTag] = "Egen händelse ({0})",
    };
}
