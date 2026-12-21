using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Hindi text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "जन्म",
        [KinnectModelStrings.Event.Death] = "मृत्यु",
        [KinnectModelStrings.Event.Burial] = "दफ़न",
        [KinnectModelStrings.Event.Cremation] = "दाह संस्कार",
        [KinnectModelStrings.Event.Christening] = "नामकरण",
        [KinnectModelStrings.Event.Baptism] = "बपतिस्मा",
        [KinnectModelStrings.Event.BarMitzvah] = "बार मिट्ज़्वा",
        [KinnectModelStrings.Event.BasMitzvah] = "बत मिट्ज़्वा",
        [KinnectModelStrings.Event.Blessing] = "आशीर्वाद",
        [KinnectModelStrings.Event.AdultChristening] = "वयस्क नामकरण",
        [KinnectModelStrings.Event.Confirmation] = "पुष्टिकरण",
        [KinnectModelStrings.Event.FirstCommunion] = "प्रथम कम्युनियन",
        [KinnectModelStrings.Event.Ordination] = "दीक्षा",
        [KinnectModelStrings.Event.Adoption] = "गोद लेना",
        [KinnectModelStrings.Event.Marriage] = "विवाह",
        [KinnectModelStrings.Event.Divorce] = "तलाक",
        [KinnectModelStrings.Event.DivorceFiled] = "तलाक दायर",
        [KinnectModelStrings.Event.Annulment] = "विवाह रद्द",
        [KinnectModelStrings.Event.Engagement] = "सगाई",
        [KinnectModelStrings.Event.MarriageBanns] = "विवाह की घोषणा",
        [KinnectModelStrings.Event.MarriageContract] = "विवाह अनुबंध",
        [KinnectModelStrings.Event.MarriageLicense] = "विवाह लाइसेंस",
        [KinnectModelStrings.Event.MarriageSettlement] = "विवाह समझौता",
        [KinnectModelStrings.Event.Naturalization] = "नागरिकता",
        [KinnectModelStrings.Event.Emigration] = "प्रवास",
        [KinnectModelStrings.Event.Immigration] = "आगमन",
        [KinnectModelStrings.Event.Census] = "जनगणना",
        [KinnectModelStrings.Event.Probate] = "वसीयत प्रमाणन",
        [KinnectModelStrings.Event.Will] = "वसीयत",
        [KinnectModelStrings.Event.Graduation] = "स्नातक",
        [KinnectModelStrings.Event.Retirement] = "सेवानिवृत्ति",
        [KinnectModelStrings.Event.Occupation] = "व्यवसाय",
        [KinnectModelStrings.Event.Education] = "शिक्षा",
        [KinnectModelStrings.Event.Religion] = "धर्म",
        [KinnectModelStrings.Event.Residence] = "निवास",
        [KinnectModelStrings.Event.Caste] = "जाति",
        [KinnectModelStrings.Event.PhysicalDescription] = "शारीरिक विवरण",
        [KinnectModelStrings.Event.IdentificationNumber] = "पहचान संख्या",
        [KinnectModelStrings.Event.Nationality] = "राष्ट्रीयता",
        [KinnectModelStrings.Event.NumberOfChildren] = "संतानों की संख्या",
        [KinnectModelStrings.Event.NumberOfMarriages] = "विवाहों की संख्या",
        [KinnectModelStrings.Event.Property] = "संपत्ति",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "सामाजिक सुरक्षा संख्या",
        [KinnectModelStrings.Event.Title] = "उपाधि",
        [KinnectModelStrings.Event.Fact] = "तथ्य",
        [KinnectModelStrings.Event.Custom] = "कस्टम घटना",
        [KinnectModelStrings.Event.CustomWithTag] = "कस्टम घटना ({0})",
    };
}
