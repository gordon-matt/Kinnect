using Localize;

namespace Kinnect.Models.Localization;

/// <summary>French (France) text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackFrFR : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "fr-FR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Naissance",
        [KinnectModelStrings.Event.Death] = "Décès",
        [KinnectModelStrings.Event.Burial] = "Inhumation",
        [KinnectModelStrings.Event.Cremation] = "Crémation",
        [KinnectModelStrings.Event.Christening] = "Ondoiement",
        [KinnectModelStrings.Event.Baptism] = "Baptême",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar Mitsva",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat Mitsva",
        [KinnectModelStrings.Event.Blessing] = "Bénédiction",
        [KinnectModelStrings.Event.AdultChristening] = "Baptême d'adulte",
        [KinnectModelStrings.Event.Confirmation] = "Confirmation",
        [KinnectModelStrings.Event.FirstCommunion] = "Première communion",
        [KinnectModelStrings.Event.Ordination] = "Ordination",
        [KinnectModelStrings.Event.Adoption] = "Adoption",
        [KinnectModelStrings.Event.Marriage] = "Mariage",
        [KinnectModelStrings.Event.Divorce] = "Divorce",
        [KinnectModelStrings.Event.DivorceFiled] = "Demande de divorce",
        [KinnectModelStrings.Event.Annulment] = "Annulation",
        [KinnectModelStrings.Event.Engagement] = "Fiançailles",
        [KinnectModelStrings.Event.MarriageBanns] = "Bans de mariage",
        [KinnectModelStrings.Event.MarriageContract] = "Contrat de mariage",
        [KinnectModelStrings.Event.MarriageLicense] = "Licence de mariage",
        [KinnectModelStrings.Event.MarriageSettlement] = "Convention matrimoniale",
        [KinnectModelStrings.Event.Naturalization] = "Naturalisation",
        [KinnectModelStrings.Event.Emigration] = "Émigration",
        [KinnectModelStrings.Event.Immigration] = "Immigration",
        [KinnectModelStrings.Event.Census] = "Recensement",
        [KinnectModelStrings.Event.Probate] = "Homologation du testament",
        [KinnectModelStrings.Event.Will] = "Testament",
        [KinnectModelStrings.Event.Graduation] = "Remise de diplôme",
        [KinnectModelStrings.Event.Retirement] = "Retraite",
        [KinnectModelStrings.Event.Occupation] = "Profession",
        [KinnectModelStrings.Event.Education] = "Études",
        [KinnectModelStrings.Event.Religion] = "Religion",
        [KinnectModelStrings.Event.Residence] = "Résidence",
        [KinnectModelStrings.Event.Caste] = "Caste",
        [KinnectModelStrings.Event.PhysicalDescription] = "Description physique",
        [KinnectModelStrings.Event.IdentificationNumber] = "Numéro d'identification",
        [KinnectModelStrings.Event.Nationality] = "Nationalité",
        [KinnectModelStrings.Event.NumberOfChildren] = "Nombre d'enfants",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Nombre de mariages",
        [KinnectModelStrings.Event.Property] = "Biens",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Numéro de sécurité sociale",
        [KinnectModelStrings.Event.Title] = "Titre",
        [KinnectModelStrings.Event.Fact] = "Fait",
        [KinnectModelStrings.Event.Custom] = "Événement personnalisé",
        [KinnectModelStrings.Event.CustomWithTag] = "Événement personnalisé ({0})",
    };
}
