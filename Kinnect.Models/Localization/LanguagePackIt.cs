using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Italian text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Nascita",
        [KinnectModelStrings.Event.Death] = "Morte",
        [KinnectModelStrings.Event.Burial] = "Sepoltura",
        [KinnectModelStrings.Event.Cremation] = "Cremazione",
        [KinnectModelStrings.Event.Christening] = "Battesimo",
        [KinnectModelStrings.Event.Baptism] = "Battesimo",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar mitzvah",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat mitzvah",
        [KinnectModelStrings.Event.Blessing] = "Benedizione",
        [KinnectModelStrings.Event.AdultChristening] = "Battesimo da adulto",
        [KinnectModelStrings.Event.Confirmation] = "Cresima",
        [KinnectModelStrings.Event.FirstCommunion] = "Prima comunione",
        [KinnectModelStrings.Event.Ordination] = "Ordinazione",
        [KinnectModelStrings.Event.Adoption] = "Adozione",
        [KinnectModelStrings.Event.Marriage] = "Matrimonio",
        [KinnectModelStrings.Event.Divorce] = "Divorzio",
        [KinnectModelStrings.Event.DivorceFiled] = "Domanda di divorzio",
        [KinnectModelStrings.Event.Annulment] = "Annullamento",
        [KinnectModelStrings.Event.Engagement] = "Fidanzamento",
        [KinnectModelStrings.Event.MarriageBanns] = "Pubblicazioni di matrimonio",
        [KinnectModelStrings.Event.MarriageContract] = "Contratto di matrimonio",
        [KinnectModelStrings.Event.MarriageLicense] = "Licenza di matrimonio",
        [KinnectModelStrings.Event.MarriageSettlement] = "Convenzioni matrimoniali",
        [KinnectModelStrings.Event.Naturalization] = "Naturalizzazione",
        [KinnectModelStrings.Event.Emigration] = "Emigrazione",
        [KinnectModelStrings.Event.Immigration] = "Immigrazione",
        [KinnectModelStrings.Event.Census] = "Censimento",
        [KinnectModelStrings.Event.Probate] = "Omologazione del testamento",
        [KinnectModelStrings.Event.Will] = "Testamento",
        [KinnectModelStrings.Event.Graduation] = "Laurea",
        [KinnectModelStrings.Event.Retirement] = "Pensionamento",
        [KinnectModelStrings.Event.Occupation] = "Occupazione",
        [KinnectModelStrings.Event.Education] = "Istruzione",
        [KinnectModelStrings.Event.Religion] = "Religione",
        [KinnectModelStrings.Event.Residence] = "Residenza",
        [KinnectModelStrings.Event.Caste] = "Casta",
        [KinnectModelStrings.Event.PhysicalDescription] = "Descrizione fisica",
        [KinnectModelStrings.Event.IdentificationNumber] = "Numero di identificazione",
        [KinnectModelStrings.Event.Nationality] = "Nazionalità",
        [KinnectModelStrings.Event.NumberOfChildren] = "Numero di figli",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Numero di matrimoni",
        [KinnectModelStrings.Event.Property] = "Proprietà",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Numero di previdenza sociale",
        [KinnectModelStrings.Event.Title] = "Titolo",
        [KinnectModelStrings.Event.Fact] = "Fatto",
        [KinnectModelStrings.Event.Custom] = "Evento personalizzato",
        [KinnectModelStrings.Event.CustomWithTag] = "Evento personalizzato ({0})",
    };
}
