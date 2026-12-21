using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Indonesian text for service messages, GEDCOM warnings, and emails.</summary>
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
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Tidak dapat menambahkan diri sendiri sebagai pasangan.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Hubungan pasangan sudah ada.",
        [KinnectServicesStrings.Person.NotFound] = "Orang tidak ditemukan.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Tidak ada catatan orang yang tertaut ke pengguna ini.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Akun pengguna ini sudah tertaut ke orang lain.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Hubungan pasangan tidak ditemukan.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Versi tidak ditemukan.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Gagal membaca data versi.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Pilih jenis kontak.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Nilai kontak paling banyak {0} karakter.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Profil paling banyak memiliki {0} kontak.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Beri nama pada tautan.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Nama tautan paling banyak {0} karakter.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Tautan memerlukan alamat http atau https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Profil paling banyak memiliki {0} tautan.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Isi pesan wajib diisi.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Pengguna penerima tidak ditemukan.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Nama ruang wajib diisi.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Ruang dengan nama itu sudah ada.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Ruang tidak ditemukan.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Pesan tidak ditemukan.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Pengguna tidak ditemukan.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Berkas cadangan tidak valid.",
        [KinnectServicesStrings.Backup.Unreadable] = "Tidak dapat membaca atau mengurai berkas cadangan.",
        [KinnectServicesStrings.Backup.Unsupported] = "Berkas cadangan tidak didukung atau kosong.",
        [KinnectServicesStrings.Backup.NoPeople] = "Cadangan tidak berisi orang.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Pemulihan gagal. Tidak ada perubahan yang diterapkan.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Nama berkas wajib diisi.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Nama berkas tidak valid.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Bukan berkas cadangan yang dikenali.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Jalur tidak valid.",
        [KinnectServicesStrings.Backup.NotFound] = "Berkas cadangan tidak ditemukan.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Orang-orang itu belum ada di Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "Arsip tidak berisi dokumen GEDCOM (.ged atau .gedcom) atau GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Berkas tidak dapat dibaca sebagai GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "Impor GEDCOM gagal: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: tautan kelahiran ke keluarga {1} dilewati. Seseorang hanya boleh memiliki satu set orang tua kandung.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: tautan ke keluarga {1} dilewati karena silsilah '{2}' tidak didukung. Hanya kelahiran, adopsi, dan asuh yang didukung.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: tautan ke keluarga {1} dilewati karena keluarga itu tidak ada dalam berkas.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: tautan ke keluarga {1} dilewati karena tidak ada orang tua dalam berkas.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: tautan {1} ke keluarga {2} dilewati. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Melewati \"{0}\": tautan ke halaman web dan alamat email tidak diimpor.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Melewati \"{0}\": itu nama folder, bukan berkas.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" tidak ditemukan dalam berkas zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Melewati \"{0}\": berkas lebih besar dari {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Melewati \"{0}\": berkas tidak dapat dibaca.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM merujuk ke {0} berkas media, tetapi hanya .ged yang diunggah. Untuk mengimpornya, unggah .zip atau .gdz yang berisi berkas GEDCOM dan folder medianya.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} peringatan media lainnya tidak ditampilkan.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Satu set orang tua memerlukan satu atau dua orang.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} mencantumkan orang tua yang sama dua kali.",
        [KinnectServicesStrings.Parents.OwnParent] = "Seseorang tidak boleh menjadi orang tua dirinya sendiri.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Itu akan membuat {0} menjadi leluhur dirinya sendiri.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} tidak boleh lahir sebelum {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Orang tua {0} tidak boleh bertanggal sebelum mereka lahir.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Orang itu",
        [KinnectServicesStrings.Parents.Hidden] = "Orang tua itu tidak dapat ditambahkan.",
        [KinnectServicesStrings.Parents.ChooseType] = "Pilih kelahiran, adopsi, atau asuh.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Satu set orang tua memerlukan ayah, ibu, atau keduanya.",
        [KinnectServicesStrings.Parents.PersonGone] = "Orang itu sudah tidak ada dalam keluarga.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Gunakan tanggal yang sah, misalnya 1987, 1987-06, atau 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} sudah memiliki orang tua kandung.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} sudah memiliki set orang tua itu.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Hanya administrator atau orang itu sendiri yang dapat membatasi siapa yang melihat orang tua ini.",
        [KinnectServicesStrings.Parents.Gone] = "Orang tua itu sudah tidak ada.",
        [KinnectServicesStrings.Event.NotFound] = "Peristiwa tidak ditemukan.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} hanya dapat ditambahkan sekali.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Pilih setidaknya satu kerabat.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} milik satu orang dan tidak dapat disalin.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Pilih pasangan, orang tua, saudara, atau anak.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Jenis peristiwa ini tidak disimpan di linimasa.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Orang penulis tidak ditemukan.",
        [KinnectServicesStrings.Post.NotFound] = "Kiriman tidak ditemukan.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Nilai tidak valid.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Izinkan setidaknya satu ekstensi berkas.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' bukan ukuran video yang dikenali FFmpeg. Coba Hd720 atau Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Itu bukan alamat email yang valid.",
        [KinnectServicesStrings.Video.NotFound] = "Video tidak ditemukan.",
        [KinnectServicesStrings.Video.FileOpen] = "Berkas video masih terbuka di program lain, sehingga tidak dapat dihapus.",
        [KinnectServicesStrings.Photo.NotFound] = "Foto tidak ditemukan.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Gagal memuat foto yang dibuat.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Foto ini memiliki koordinat GPS dari EXIF dan pengeditan lokasi tidak diizinkan.",
        [KinnectServicesStrings.Document.NotFound] = "Dokumen tidak ditemukan.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Anda disebut di Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Anda memiliki pesan belum dibaca di Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Anda memiliki {0} pesan belum dibaca di Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Anda disebut di Kinnect ({0} pesan belum dibaca{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Anda memiliki {0} pesan belum dibaca{1} yang menunggu di Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = " (jamak)",
        [KinnectServicesStrings.Email.Body] = "Halo {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nMasuk untuk membaca dan membalas.\r\n\r\n— Tim Kinnect",
    };
}
