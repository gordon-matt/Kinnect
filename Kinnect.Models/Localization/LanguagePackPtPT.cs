using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Portuguese (Portugal) text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Nascimento",
        [KinnectModelStrings.Event.Death] = "Morte",
        [KinnectModelStrings.Event.Burial] = "Enterro",
        [KinnectModelStrings.Event.Cremation] = "Cremação",
        [KinnectModelStrings.Event.Christening] = "Batizado",
        [KinnectModelStrings.Event.Baptism] = "Batismo",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar Mitzvá",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat Mitzvá",
        [KinnectModelStrings.Event.Blessing] = "Bênção",
        [KinnectModelStrings.Event.AdultChristening] = "Batizado de adulto",
        [KinnectModelStrings.Event.Confirmation] = "Crisma",
        [KinnectModelStrings.Event.FirstCommunion] = "Primeira comunhão",
        [KinnectModelStrings.Event.Ordination] = "Ordenação",
        [KinnectModelStrings.Event.Adoption] = "Adoção",
        [KinnectModelStrings.Event.Marriage] = "Casamento",
        [KinnectModelStrings.Event.Divorce] = "Divórcio",
        [KinnectModelStrings.Event.DivorceFiled] = "Pedido de divórcio",
        [KinnectModelStrings.Event.Annulment] = "Anulação",
        [KinnectModelStrings.Event.Engagement] = "Noivado",
        [KinnectModelStrings.Event.MarriageBanns] = "Banhos de casamento",
        [KinnectModelStrings.Event.MarriageContract] = "Contrato de casamento",
        [KinnectModelStrings.Event.MarriageLicense] = "Licença de casamento",
        [KinnectModelStrings.Event.MarriageSettlement] = "Acordo matrimonial",
        [KinnectModelStrings.Event.Naturalization] = "Naturalização",
        [KinnectModelStrings.Event.Emigration] = "Emigração",
        [KinnectModelStrings.Event.Immigration] = "Imigração",
        [KinnectModelStrings.Event.Census] = "Recenseamento",
        [KinnectModelStrings.Event.Probate] = "Inventário",
        [KinnectModelStrings.Event.Will] = "Testamento",
        [KinnectModelStrings.Event.Graduation] = "Licenciatura",
        [KinnectModelStrings.Event.Retirement] = "Reforma",
        [KinnectModelStrings.Event.Occupation] = "Profissão",
        [KinnectModelStrings.Event.Education] = "Educação",
        [KinnectModelStrings.Event.Religion] = "Religião",
        [KinnectModelStrings.Event.Residence] = "Residência",
        [KinnectModelStrings.Event.Caste] = "Casta",
        [KinnectModelStrings.Event.PhysicalDescription] = "Descrição física",
        [KinnectModelStrings.Event.IdentificationNumber] = "Número de identificação",
        [KinnectModelStrings.Event.Nationality] = "Nacionalidade",
        [KinnectModelStrings.Event.NumberOfChildren] = "Número de filhos",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Número de casamentos",
        [KinnectModelStrings.Event.Property] = "Propriedade",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Número de Segurança Social",
        [KinnectModelStrings.Event.Title] = "Título",
        [KinnectModelStrings.Event.Fact] = "Facto",
        [KinnectModelStrings.Event.Custom] = "Evento personalizado",
        [KinnectModelStrings.Event.CustomWithTag] = "Evento personalizado ({0})",
    };
}
