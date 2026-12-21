using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Dutch text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Geboorte",
        [KinnectModelStrings.Event.Death] = "Overlijden",
        [KinnectModelStrings.Event.Burial] = "Begrafenis",
        [KinnectModelStrings.Event.Cremation] = "Crematie",
        [KinnectModelStrings.Event.Christening] = "Doopplechtigheid",
        [KinnectModelStrings.Event.Baptism] = "Doop",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar mitswa",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat mitswa",
        [KinnectModelStrings.Event.Blessing] = "Zegen",
        [KinnectModelStrings.Event.AdultChristening] = "Volwassenendoop",
        [KinnectModelStrings.Event.Confirmation] = "Vormsel of belijdenis",
        [KinnectModelStrings.Event.FirstCommunion] = "Eerste communie",
        [KinnectModelStrings.Event.Ordination] = "Wijding",
        [KinnectModelStrings.Event.Adoption] = "Adoptie",
        [KinnectModelStrings.Event.Marriage] = "Huwelijk",
        [KinnectModelStrings.Event.Divorce] = "Echtscheiding",
        [KinnectModelStrings.Event.DivorceFiled] = "Echtscheiding aangevraagd",
        [KinnectModelStrings.Event.Annulment] = "Nietigverklaring",
        [KinnectModelStrings.Event.Engagement] = "Verloving",
        [KinnectModelStrings.Event.MarriageBanns] = "Huwelijksafkondiging",
        [KinnectModelStrings.Event.MarriageContract] = "Huwelijkscontract",
        [KinnectModelStrings.Event.MarriageLicense] = "Huwelijksvergunning",
        [KinnectModelStrings.Event.MarriageSettlement] = "Huwelijkse voorwaarden",
        [KinnectModelStrings.Event.Naturalization] = "Naturalisatie",
        [KinnectModelStrings.Event.Emigration] = "Emigratie",
        [KinnectModelStrings.Event.Immigration] = "Immigratie",
        [KinnectModelStrings.Event.Census] = "Volkstelling",
        [KinnectModelStrings.Event.Probate] = "Nalatenschapsprocedure",
        [KinnectModelStrings.Event.Will] = "Testament",
        [KinnectModelStrings.Event.Graduation] = "Diploma-uitreiking",
        [KinnectModelStrings.Event.Retirement] = "Pensioen",
        [KinnectModelStrings.Event.Occupation] = "Beroep",
        [KinnectModelStrings.Event.Education] = "Opleiding",
        [KinnectModelStrings.Event.Religion] = "Religie",
        [KinnectModelStrings.Event.Residence] = "Woonplaats",
        [KinnectModelStrings.Event.Caste] = "Kaste",
        [KinnectModelStrings.Event.PhysicalDescription] = "Uiterlijke beschrijving",
        [KinnectModelStrings.Event.IdentificationNumber] = "Identificatienummer",
        [KinnectModelStrings.Event.Nationality] = "Nationaliteit",
        [KinnectModelStrings.Event.NumberOfChildren] = "Aantal kinderen",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Aantal huwelijken",
        [KinnectModelStrings.Event.Property] = "Bezit",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Burgerservicenummer",
        [KinnectModelStrings.Event.Title] = "Titel",
        [KinnectModelStrings.Event.Fact] = "Feit",
        [KinnectModelStrings.Event.Custom] = "Eigen gebeurtenis",
        [KinnectModelStrings.Event.CustomWithTag] = "Eigen gebeurtenis ({0})",
    };
}
