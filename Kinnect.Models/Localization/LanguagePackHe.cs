using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Hebrew text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "לידה",
        [KinnectModelStrings.Event.Death] = "פטירה",
        [KinnectModelStrings.Event.Burial] = "קבורה",
        [KinnectModelStrings.Event.Cremation] = "שריפה",
        [KinnectModelStrings.Event.Christening] = "קריאת שם",
        [KinnectModelStrings.Event.Baptism] = "טבילה",
        [KinnectModelStrings.Event.BarMitzvah] = "בר מצווה",
        [KinnectModelStrings.Event.BasMitzvah] = "בת מצווה",
        [KinnectModelStrings.Event.Blessing] = "ברכה",
        [KinnectModelStrings.Event.AdultChristening] = "קריאת שם למבוגר",
        [KinnectModelStrings.Event.Confirmation] = "קונפירמציה",
        [KinnectModelStrings.Event.FirstCommunion] = "סעודת הקודש הראשונה",
        [KinnectModelStrings.Event.Ordination] = "הסמכה",
        [KinnectModelStrings.Event.Adoption] = "אימוץ",
        [KinnectModelStrings.Event.Marriage] = "נישואין",
        [KinnectModelStrings.Event.Divorce] = "גירושין",
        [KinnectModelStrings.Event.DivorceFiled] = "הגשת גירושין",
        [KinnectModelStrings.Event.Annulment] = "ביטול נישואין",
        [KinnectModelStrings.Event.Engagement] = "אירוסין",
        [KinnectModelStrings.Event.MarriageBanns] = "הכרזת נישואין",
        [KinnectModelStrings.Event.MarriageContract] = "חוזה נישואין",
        [KinnectModelStrings.Event.MarriageLicense] = "רישיון נישואין",
        [KinnectModelStrings.Event.MarriageSettlement] = "הסדר נישואין",
        [KinnectModelStrings.Event.Naturalization] = "התאזרחות",
        [KinnectModelStrings.Event.Emigration] = "הגירה החוצה",
        [KinnectModelStrings.Event.Immigration] = "הגירה פנימה",
        [KinnectModelStrings.Event.Census] = "מפקד אוכלוסין",
        [KinnectModelStrings.Event.Probate] = "אישור צוואה",
        [KinnectModelStrings.Event.Will] = "צוואה",
        [KinnectModelStrings.Event.Graduation] = "סיום לימודים",
        [KinnectModelStrings.Event.Retirement] = "פרישה",
        [KinnectModelStrings.Event.Occupation] = "עיסוק",
        [KinnectModelStrings.Event.Education] = "השכלה",
        [KinnectModelStrings.Event.Religion] = "דת",
        [KinnectModelStrings.Event.Residence] = "מגורים",
        [KinnectModelStrings.Event.Caste] = "קאסטה",
        [KinnectModelStrings.Event.PhysicalDescription] = "תיאור גופני",
        [KinnectModelStrings.Event.IdentificationNumber] = "מספר זהות",
        [KinnectModelStrings.Event.Nationality] = "אזרחות",
        [KinnectModelStrings.Event.NumberOfChildren] = "מספר ילדים",
        [KinnectModelStrings.Event.NumberOfMarriages] = "מספר נישואין",
        [KinnectModelStrings.Event.Property] = "רכוש",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "מספר ביטוח לאומי",
        [KinnectModelStrings.Event.Title] = "תואר",
        [KinnectModelStrings.Event.Fact] = "עובדה",
        [KinnectModelStrings.Event.Custom] = "אירוע מותאם",
        [KinnectModelStrings.Event.CustomWithTag] = "אירוע מותאם ({0})",
    };
}
