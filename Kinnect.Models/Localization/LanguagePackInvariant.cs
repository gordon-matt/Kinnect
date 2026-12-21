using Localize;

namespace Kinnect.Models.Localization;

/// <summary>English text used when a request culture has no translation.</summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Birth",
        [KinnectModelStrings.Event.Death] = "Death",
        [KinnectModelStrings.Event.Burial] = "Burial",
        [KinnectModelStrings.Event.Cremation] = "Cremation",
        [KinnectModelStrings.Event.Christening] = "Christening",
        [KinnectModelStrings.Event.Baptism] = "Baptism",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar Mitzvah",
        [KinnectModelStrings.Event.BasMitzvah] = "Bas Mitzvah",
        [KinnectModelStrings.Event.Blessing] = "Blessing",
        [KinnectModelStrings.Event.AdultChristening] = "Adult Christening",
        [KinnectModelStrings.Event.Confirmation] = "Confirmation",
        [KinnectModelStrings.Event.FirstCommunion] = "First Communion",
        [KinnectModelStrings.Event.Ordination] = "Ordination",
        [KinnectModelStrings.Event.Adoption] = "Adoption",
        [KinnectModelStrings.Event.Marriage] = "Marriage",
        [KinnectModelStrings.Event.Divorce] = "Divorce",
        [KinnectModelStrings.Event.DivorceFiled] = "Divorce Filed",
        [KinnectModelStrings.Event.Annulment] = "Annulment",
        [KinnectModelStrings.Event.Engagement] = "Engagement",
        [KinnectModelStrings.Event.MarriageBanns] = "Marriage Banns",
        [KinnectModelStrings.Event.MarriageContract] = "Marriage Contract",
        [KinnectModelStrings.Event.MarriageLicense] = "Marriage License",
        [KinnectModelStrings.Event.MarriageSettlement] = "Marriage Settlement",
        [KinnectModelStrings.Event.Naturalization] = "Naturalization",
        [KinnectModelStrings.Event.Emigration] = "Emigration",
        [KinnectModelStrings.Event.Immigration] = "Immigration",
        [KinnectModelStrings.Event.Census] = "Census",
        [KinnectModelStrings.Event.Probate] = "Probate",
        [KinnectModelStrings.Event.Will] = "Will",
        [KinnectModelStrings.Event.Graduation] = "Graduation",
        [KinnectModelStrings.Event.Retirement] = "Retirement",
        [KinnectModelStrings.Event.Occupation] = "Occupation",
        [KinnectModelStrings.Event.Education] = "Education",
        [KinnectModelStrings.Event.Religion] = "Religion",
        [KinnectModelStrings.Event.Residence] = "Residence",
        [KinnectModelStrings.Event.Caste] = "Caste",
        [KinnectModelStrings.Event.PhysicalDescription] = "Physical Description",
        [KinnectModelStrings.Event.IdentificationNumber] = "Identification Number",
        [KinnectModelStrings.Event.Nationality] = "Nationality",
        [KinnectModelStrings.Event.NumberOfChildren] = "Number of Children",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Number of Marriages",
        [KinnectModelStrings.Event.Property] = "Property",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Social Security Number",
        [KinnectModelStrings.Event.Title] = "Title",
        [KinnectModelStrings.Event.Fact] = "Fact",
        [KinnectModelStrings.Event.Custom] = "Custom Event",
        [KinnectModelStrings.Event.CustomWithTag] = "Custom Event ({0})",
    };
}
