using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Spanish (Spain) text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackEsES : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "es-ES";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Nacimiento",
        [KinnectModelStrings.Event.Death] = "Fallecimiento",
        [KinnectModelStrings.Event.Burial] = "Entierro",
        [KinnectModelStrings.Event.Cremation] = "Cremación",
        [KinnectModelStrings.Event.Christening] = "Bautizo",
        [KinnectModelStrings.Event.Baptism] = "Bautismo",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar mitzvá",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat mitzvá",
        [KinnectModelStrings.Event.Blessing] = "Bendición",
        [KinnectModelStrings.Event.AdultChristening] = "Bautizo de adulto",
        [KinnectModelStrings.Event.Confirmation] = "Confirmación",
        [KinnectModelStrings.Event.FirstCommunion] = "Primera comunión",
        [KinnectModelStrings.Event.Ordination] = "Ordenación",
        [KinnectModelStrings.Event.Adoption] = "Adopción",
        [KinnectModelStrings.Event.Marriage] = "Matrimonio",
        [KinnectModelStrings.Event.Divorce] = "Divorcio",
        [KinnectModelStrings.Event.DivorceFiled] = "Demanda de divorcio",
        [KinnectModelStrings.Event.Annulment] = "Anulación",
        [KinnectModelStrings.Event.Engagement] = "Compromiso",
        [KinnectModelStrings.Event.MarriageBanns] = "Amonestaciones",
        [KinnectModelStrings.Event.MarriageContract] = "Contrato matrimonial",
        [KinnectModelStrings.Event.MarriageLicense] = "Licencia matrimonial",
        [KinnectModelStrings.Event.MarriageSettlement] = "Capitulaciones matrimoniales",
        [KinnectModelStrings.Event.Naturalization] = "Naturalización",
        [KinnectModelStrings.Event.Emigration] = "Emigración",
        [KinnectModelStrings.Event.Immigration] = "Inmigración",
        [KinnectModelStrings.Event.Census] = "Censo",
        [KinnectModelStrings.Event.Probate] = "Sucesión testamentaria",
        [KinnectModelStrings.Event.Will] = "Testamento",
        [KinnectModelStrings.Event.Graduation] = "Graduación",
        [KinnectModelStrings.Event.Retirement] = "Jubilación",
        [KinnectModelStrings.Event.Occupation] = "Ocupación",
        [KinnectModelStrings.Event.Education] = "Educación",
        [KinnectModelStrings.Event.Religion] = "Religión",
        [KinnectModelStrings.Event.Residence] = "Residencia",
        [KinnectModelStrings.Event.Caste] = "Casta",
        [KinnectModelStrings.Event.PhysicalDescription] = "Descripción física",
        [KinnectModelStrings.Event.IdentificationNumber] = "Número de identificación",
        [KinnectModelStrings.Event.Nationality] = "Nacionalidad",
        [KinnectModelStrings.Event.NumberOfChildren] = "Número de hijos",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Número de matrimonios",
        [KinnectModelStrings.Event.Property] = "Bienes",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Número de la Seguridad Social",
        [KinnectModelStrings.Event.Title] = "Título",
        [KinnectModelStrings.Event.Fact] = "Hecho",
        [KinnectModelStrings.Event.Custom] = "Evento personalizado",
        [KinnectModelStrings.Event.CustomWithTag] = "Evento personalizado ({0})",
    };
}
