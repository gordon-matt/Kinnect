using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Indonesian text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Kelahiran",
        [KinnectModelStrings.Event.Death] = "Kematian",
        [KinnectModelStrings.Event.Burial] = "Pemakaman",
        [KinnectModelStrings.Event.Cremation] = "Kremasi",
        [KinnectModelStrings.Event.Christening] = "Pembaptisan bayi",
        [KinnectModelStrings.Event.Baptism] = "Baptisan",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar Mitswa",
        [KinnectModelStrings.Event.BasMitzvah] = "Bat Mitswa",
        [KinnectModelStrings.Event.Blessing] = "Berkat",
        [KinnectModelStrings.Event.AdultChristening] = "Pembaptisan dewasa",
        [KinnectModelStrings.Event.Confirmation] = "Krisma",
        [KinnectModelStrings.Event.FirstCommunion] = "Komuni pertama",
        [KinnectModelStrings.Event.Ordination] = "Penahbisan",
        [KinnectModelStrings.Event.Adoption] = "Adopsi",
        [KinnectModelStrings.Event.Marriage] = "Pernikahan",
        [KinnectModelStrings.Event.Divorce] = "Perceraian",
        [KinnectModelStrings.Event.DivorceFiled] = "Pengajuan cerai",
        [KinnectModelStrings.Event.Annulment] = "Pembatalan nikah",
        [KinnectModelStrings.Event.Engagement] = "Pertunangan",
        [KinnectModelStrings.Event.MarriageBanns] = "Pengumuman nikah",
        [KinnectModelStrings.Event.MarriageContract] = "Perjanjian nikah",
        [KinnectModelStrings.Event.MarriageLicense] = "Izin nikah",
        [KinnectModelStrings.Event.MarriageSettlement] = "Kesepakatan nikah",
        [KinnectModelStrings.Event.Naturalization] = "Naturalisasi",
        [KinnectModelStrings.Event.Emigration] = "Emigrasi",
        [KinnectModelStrings.Event.Immigration] = "Imigrasi",
        [KinnectModelStrings.Event.Census] = "Sensus",
        [KinnectModelStrings.Event.Probate] = "Pengesahan wasiat",
        [KinnectModelStrings.Event.Will] = "Wasiat",
        [KinnectModelStrings.Event.Graduation] = "Kelulusan",
        [KinnectModelStrings.Event.Retirement] = "Pensiun",
        [KinnectModelStrings.Event.Occupation] = "Pekerjaan",
        [KinnectModelStrings.Event.Education] = "Pendidikan",
        [KinnectModelStrings.Event.Religion] = "Agama",
        [KinnectModelStrings.Event.Residence] = "Tempat tinggal",
        [KinnectModelStrings.Event.Caste] = "Kasta",
        [KinnectModelStrings.Event.PhysicalDescription] = "Ciri fisik",
        [KinnectModelStrings.Event.IdentificationNumber] = "Nomor identitas",
        [KinnectModelStrings.Event.Nationality] = "Kewarganegaraan",
        [KinnectModelStrings.Event.NumberOfChildren] = "Jumlah anak",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Jumlah pernikahan",
        [KinnectModelStrings.Event.Property] = "Harta",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Nomor jaminan sosial",
        [KinnectModelStrings.Event.Title] = "Gelar",
        [KinnectModelStrings.Event.Fact] = "Fakta",
        [KinnectModelStrings.Event.Custom] = "Peristiwa khusus",
        [KinnectModelStrings.Event.CustomWithTag] = "Peristiwa khusus ({0})",
    };
}
