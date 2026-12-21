using Kinnect.Localization;
using Kinnect.Models.Localization;

namespace Kinnect.Models.Dto;

public static class PersonEventType
{
    public const string Birth = "BIRT";
    public const string Death = "DEAT";
    public const string Burial = "BURI";
    public const string Cremation = "CREM";
    public const string Christening = "CHR";
    public const string Baptism = "BAPM";
    public const string BarMitzvah = "BARM";
    public const string BasMitzvah = "BASM";
    public const string Blessing = "BLES";
    public const string AdultChristening = "CHRA";
    public const string Confirmation = "CONF";
    public const string FirstCommunion = "FCOM";
    public const string Ordination = "ORDN";
    public const string Adoption = "ADOP";
    public const string Marriage = "MARR";
    public const string Divorce = "DIV";
    public const string DivorceFiled = "DIVF";
    public const string Annulment = "ANUL";
    public const string Engagement = "ENGA";
    public const string MarriageBanns = "MARB";
    public const string MarriageContract = "MARC";
    public const string MarriageLicense = "MARL";
    public const string MarriageSettlement = "MARS";
    public const string Naturalization = "NATU";
    public const string Emigration = "EMIG";
    public const string Immigration = "IMMI";
    public const string Census = "CENS";
    public const string Probate = "PROB";
    public const string Will = "WILL";
    public const string Graduation = "GRAD";
    public const string Retirement = "RETI";
    public const string Occupation = "OCCU";
    public const string Education = "EDUC";
    public const string Religion = "RELI";
    public const string Residence = "RESI";
    public const string Caste = "CAST";
    public const string PhysicalDescription = "DSCR";
    public const string IdentificationNumber = "IDNO";
    public const string Nationality = "NATI";
    public const string NumberOfChildren = "NCHI";
    public const string NumberOfMarriages = "NMR";
    public const string Property = "PROP";
    public const string SocialSecurityNumber = "SSN";
    public const string Title = "TITL";
    public const string Fact = "FACT";

    /// <summary>GEDCOM <c>EVEN</c>, a user-defined event. The description says what kind it is.</summary>
    public const string Custom = "EVEN";

    private static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
    {
        [Birth] = KinnectModelStrings.Event.Birth,
        [Death] = KinnectModelStrings.Event.Death,
        [Burial] = KinnectModelStrings.Event.Burial,
        [Cremation] = KinnectModelStrings.Event.Cremation,
        [Christening] = KinnectModelStrings.Event.Christening,
        [Baptism] = KinnectModelStrings.Event.Baptism,
        [BarMitzvah] = KinnectModelStrings.Event.BarMitzvah,
        [BasMitzvah] = KinnectModelStrings.Event.BasMitzvah,
        [Blessing] = KinnectModelStrings.Event.Blessing,
        [AdultChristening] = KinnectModelStrings.Event.AdultChristening,
        [Confirmation] = KinnectModelStrings.Event.Confirmation,
        [FirstCommunion] = KinnectModelStrings.Event.FirstCommunion,
        [Ordination] = KinnectModelStrings.Event.Ordination,
        [Adoption] = KinnectModelStrings.Event.Adoption,
        [Marriage] = KinnectModelStrings.Event.Marriage,
        [Divorce] = KinnectModelStrings.Event.Divorce,
        [DivorceFiled] = KinnectModelStrings.Event.DivorceFiled,
        [Annulment] = KinnectModelStrings.Event.Annulment,
        [Engagement] = KinnectModelStrings.Event.Engagement,
        [MarriageBanns] = KinnectModelStrings.Event.MarriageBanns,
        [MarriageContract] = KinnectModelStrings.Event.MarriageContract,
        [MarriageLicense] = KinnectModelStrings.Event.MarriageLicense,
        [MarriageSettlement] = KinnectModelStrings.Event.MarriageSettlement,
        [Naturalization] = KinnectModelStrings.Event.Naturalization,
        [Emigration] = KinnectModelStrings.Event.Emigration,
        [Immigration] = KinnectModelStrings.Event.Immigration,
        [Census] = KinnectModelStrings.Event.Census,
        [Probate] = KinnectModelStrings.Event.Probate,
        [Will] = KinnectModelStrings.Event.Will,
        [Graduation] = KinnectModelStrings.Event.Graduation,
        [Retirement] = KinnectModelStrings.Event.Retirement,
        [Occupation] = KinnectModelStrings.Event.Occupation,
        [Education] = KinnectModelStrings.Event.Education,
        [Religion] = KinnectModelStrings.Event.Religion,
        [Residence] = KinnectModelStrings.Event.Residence,
        [Caste] = KinnectModelStrings.Event.Caste,
        [PhysicalDescription] = KinnectModelStrings.Event.PhysicalDescription,
        [IdentificationNumber] = KinnectModelStrings.Event.IdentificationNumber,
        [Nationality] = KinnectModelStrings.Event.Nationality,
        [NumberOfChildren] = KinnectModelStrings.Event.NumberOfChildren,
        [NumberOfMarriages] = KinnectModelStrings.Event.NumberOfMarriages,
        [Property] = KinnectModelStrings.Event.Property,
        [SocialSecurityNumber] = KinnectModelStrings.Event.SocialSecurityNumber,
        [Title] = KinnectModelStrings.Event.Title,
        [Fact] = KinnectModelStrings.Event.Fact,
        [Custom] = KinnectModelStrings.Event.Custom,
    };

    public static string GetLabel(string type) => string.IsNullOrWhiteSpace(type)
            ? KinnectText.Text(KinnectModelStrings.Event.Custom)
            : Labels.TryGetValue(type, out string? key) ? KinnectText.Text(key) : KinnectText.Format(KinnectModelStrings.Event.CustomWithTag, type);

    /// <summary>
    /// A custom event stored before the original tag was kept on <see cref="Custom"/> may have that tag in the
    /// description (<c>_MILT</c> or <c>_MILT: Enlisted</c>). A normal description such as <c>Enlisted</c> is left alone.
    /// </summary>
    public static bool TryReadStoredTag(string eventType, string? description, out string tag, out string? detail)
    {
        tag = eventType;
        detail = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (!string.Equals(eventType, Custom, StringComparison.OrdinalIgnoreCase) || detail is null)
        {
            return false;
        }

        int colon = detail.IndexOf(':');
        string head = (colon < 0 ? detail : detail[..colon]).Trim();
        if (head.Length is < 1 or > 20 || Labels.ContainsKey(head))
        {
            return false;
        }

        foreach (char character in head)
        {
            if (character is not ('_' or (>= 'A' and <= 'Z') or (>= '0' and <= '9')))
            {
                return false;
            }
        }

        tag = head;
        detail = colon < 0 ? null : detail[(colon + 1)..].Trim();
        if (detail?.Length == 0)
        {
            detail = null;
        }

        return true;
    }

    /// <summary>Types that belong on the person timeline. Marriage, divorce and engagement live on the spouse relationship.</summary>
    public static IEnumerable<(string Type, string Label)> TimelineSelectableTypes =>
        Labels.Where(kv => !NonTimelineEventTypes.Contains(kv.Key))
            .Select(kv => (kv.Key, GetLabel(kv.Key)));

    private static readonly HashSet<string> NonTimelineEventTypes =
    [
        Marriage, Divorce, Engagement,
    ];

    private static readonly HashSet<string> SingleInstanceTimelineEventTypes =
    [
        Birth, Death, Christening, Burial, Cremation,
    ];

    private static readonly HashSet<string> CopyableToRelatives =
    [
        Residence, Emigration, Immigration, Naturalization, Census, Custom,
    ];

    /// <summary>Stored on the spouse relationship, not as a person event.</summary>
    public static bool IsNonTimelineEventType(string eventType) =>
        NonTimelineEventTypes.Contains(eventType.ToUpperInvariant());

    /// <summary>Timeline event types that can only exist once per person.</summary>
    public static bool IsSingleInstanceTimelineEventType(string eventType) =>
        SingleInstanceTimelineEventTypes.Contains(eventType.ToUpperInvariant());

    /// <summary>Events that can sensibly be copied onto relatives, such as a shared residence.</summary>
    public static bool CanCopyToRelatives(string eventType) =>
        CopyableToRelatives.Contains(eventType.ToUpperInvariant()) || !Labels.ContainsKey(eventType);
}