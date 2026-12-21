using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Arabic text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackAr : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ar";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "الولادة",
        [KinnectModelStrings.Event.Death] = "الوفاة",
        [KinnectModelStrings.Event.Burial] = "الدفن",
        [KinnectModelStrings.Event.Cremation] = "حرق الجثمان",
        [KinnectModelStrings.Event.Christening] = "التسمية",
        [KinnectModelStrings.Event.Baptism] = "المعمودية",
        [KinnectModelStrings.Event.BarMitzvah] = "بار متسفا",
        [KinnectModelStrings.Event.BasMitzvah] = "بات متسفا",
        [KinnectModelStrings.Event.Blessing] = "البركة",
        [KinnectModelStrings.Event.AdultChristening] = "تسمية البالغين",
        [KinnectModelStrings.Event.Confirmation] = "التثبيت",
        [KinnectModelStrings.Event.FirstCommunion] = "المناولة الأولى",
        [KinnectModelStrings.Event.Ordination] = "الرسامة",
        [KinnectModelStrings.Event.Adoption] = "التبني",
        [KinnectModelStrings.Event.Marriage] = "الزواج",
        [KinnectModelStrings.Event.Divorce] = "الطلاق",
        [KinnectModelStrings.Event.DivorceFiled] = "رفع دعوى الطلاق",
        [KinnectModelStrings.Event.Annulment] = "إبطال الزواج",
        [KinnectModelStrings.Event.Engagement] = "الخطوبة",
        [KinnectModelStrings.Event.MarriageBanns] = "إعلان الزواج",
        [KinnectModelStrings.Event.MarriageContract] = "عقد الزواج",
        [KinnectModelStrings.Event.MarriageLicense] = "رخصة الزواج",
        [KinnectModelStrings.Event.MarriageSettlement] = "تسوية الزواج",
        [KinnectModelStrings.Event.Naturalization] = "التجنيس",
        [KinnectModelStrings.Event.Emigration] = "الهجرة إلى الخارج",
        [KinnectModelStrings.Event.Immigration] = "الهجرة إلى الداخل",
        [KinnectModelStrings.Event.Census] = "التعداد السكاني",
        [KinnectModelStrings.Event.Probate] = "إثبات الوصية",
        [KinnectModelStrings.Event.Will] = "الوصية",
        [KinnectModelStrings.Event.Graduation] = "التخرج",
        [KinnectModelStrings.Event.Retirement] = "التقاعد",
        [KinnectModelStrings.Event.Occupation] = "المهنة",
        [KinnectModelStrings.Event.Education] = "التعليم",
        [KinnectModelStrings.Event.Religion] = "الديانة",
        [KinnectModelStrings.Event.Residence] = "محل الإقامة",
        [KinnectModelStrings.Event.Caste] = "الطائفة",
        [KinnectModelStrings.Event.PhysicalDescription] = "الوصف الجسدي",
        [KinnectModelStrings.Event.IdentificationNumber] = "رقم الهوية",
        [KinnectModelStrings.Event.Nationality] = "الجنسية",
        [KinnectModelStrings.Event.NumberOfChildren] = "عدد الأبناء",
        [KinnectModelStrings.Event.NumberOfMarriages] = "عدد الزيجات",
        [KinnectModelStrings.Event.Property] = "الممتلكات",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "رقم الضمان الاجتماعي",
        [KinnectModelStrings.Event.Title] = "اللقب",
        [KinnectModelStrings.Event.Fact] = "واقعة",
        [KinnectModelStrings.Event.Custom] = "حدث مخصص",
        [KinnectModelStrings.Event.CustomWithTag] = "حدث مخصص ({0})",
    };
}
