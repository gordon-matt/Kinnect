using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Turkish text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Doğum",
        [KinnectModelStrings.Event.Death] = "Ölüm",
        [KinnectModelStrings.Event.Burial] = "Defin",
        [KinnectModelStrings.Event.Cremation] = "Yakılma",
        [KinnectModelStrings.Event.Christening] = "Vaftiz töreni",
        [KinnectModelStrings.Event.Baptism] = "Vaftiz",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar Mitsva",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat Mitsva",
        [KinnectModelStrings.Event.Blessing] = "Kutsama",
        [KinnectModelStrings.Event.AdultChristening] = "Yetişkin vaftizi",
        [KinnectModelStrings.Event.Confirmation] = "Konfirmasyon",
        [KinnectModelStrings.Event.FirstCommunion] = "İlk Komünyon",
        [KinnectModelStrings.Event.Ordination] = "Ruhbanlık",
        [KinnectModelStrings.Event.Adoption] = "Evlat edinme",
        [KinnectModelStrings.Event.Marriage] = "Evlilik",
        [KinnectModelStrings.Event.Divorce] = "Boşanma",
        [KinnectModelStrings.Event.DivorceFiled] = "Boşanma başvurusu",
        [KinnectModelStrings.Event.Annulment] = "Evliliğin iptali",
        [KinnectModelStrings.Event.Engagement] = "Nişan",
        [KinnectModelStrings.Event.MarriageBanns] = "Evlilik ilanı",
        [KinnectModelStrings.Event.MarriageContract] = "Evlilik sözleşmesi",
        [KinnectModelStrings.Event.MarriageLicense] = "Evlilik izni",
        [KinnectModelStrings.Event.MarriageSettlement] = "Evlilik anlaşması",
        [KinnectModelStrings.Event.Naturalization] = "Vatandaşlığa kabul",
        [KinnectModelStrings.Event.Emigration] = "Göç (çıkış)",
        [KinnectModelStrings.Event.Immigration] = "Göç (giriş)",
        [KinnectModelStrings.Event.Census] = "Nüfus sayımı",
        [KinnectModelStrings.Event.Probate] = "Vasiyetname onayı",
        [KinnectModelStrings.Event.Will] = "Vasiyetname",
        [KinnectModelStrings.Event.Graduation] = "Mezuniyet",
        [KinnectModelStrings.Event.Retirement] = "Emeklilik",
        [KinnectModelStrings.Event.Occupation] = "Meslek",
        [KinnectModelStrings.Event.Education] = "Eğitim",
        [KinnectModelStrings.Event.Religion] = "Din",
        [KinnectModelStrings.Event.Residence] = "İkamet",
        [KinnectModelStrings.Event.Caste] = "Kast",
        [KinnectModelStrings.Event.PhysicalDescription] = "Fiziksel özellikler",
        [KinnectModelStrings.Event.IdentificationNumber] = "Kimlik numarası",
        [KinnectModelStrings.Event.Nationality] = "Uyruk",
        [KinnectModelStrings.Event.NumberOfChildren] = "Çocuk sayısı",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Evlilik sayısı",
        [KinnectModelStrings.Event.Property] = "Mülk",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Sosyal güvenlik numarası",
        [KinnectModelStrings.Event.Title] = "Unvan",
        [KinnectModelStrings.Event.Fact] = "Olgu",
        [KinnectModelStrings.Event.Custom] = "Özel olay",
        [KinnectModelStrings.Event.CustomWithTag] = "Özel olay ({0})",
    };
}
