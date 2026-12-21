using Localize;

namespace Kinnect.Localization;

/// <summary>Indonesian text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Cari orang",
        [KinnectStrings.Shell.MyProfile] = "Profil saya",
        [KinnectStrings.Shell.Home] = "Beranda",
        [KinnectStrings.Shell.FamilyTree] = "Pohon keluarga",
        [KinnectStrings.Shell.Map] = "Peta",
        [KinnectStrings.Shell.Messages] = "Pesan",
        [KinnectStrings.Shell.PersonBackups] = "Cadangan orang",
        [KinnectStrings.Shell.Settings] = "Pengaturan",
        [KinnectStrings.Shell.Logs] = "Catatan",
        [KinnectStrings.Shell.Jobs] = "Pekerjaan",
        [KinnectStrings.Shell.Users] = "Pengguna",
        [KinnectStrings.Shell.Admin] = "Pengelola",
        [KinnectStrings.Common.Loading] = "Memuat…",
        [KinnectStrings.Common.Save] = "Simpan",
        [KinnectStrings.Common.Cancel] = "Batal",
        [KinnectStrings.Common.Edit] = "Sunting",
        [KinnectStrings.Common.Delete] = "Hapus",
        [KinnectStrings.Common.Close] = "Tutup",
        [KinnectStrings.Common.Copy] = "Salin",
        [KinnectStrings.Common.Post] = "Kirim",
        [KinnectStrings.Common.Name] = "Nama",
        [KinnectStrings.Common.Email] = "Email",
        [KinnectStrings.Common.Year] = "Tahun",
        [KinnectStrings.Common.Month] = "Bulan",
        [KinnectStrings.Common.Day] = "Hari",
        [KinnectStrings.Common.Title] = "Judul",
        [KinnectStrings.Common.Description] = "Deskripsi",
        [KinnectStrings.Common.Place] = "Tempat",
        [KinnectStrings.Common.Tags] = "Label",
        [KinnectStrings.Common.Male] = "Laki-laki",
        [KinnectStrings.Common.Female] = "Perempuan",
        [KinnectStrings.Common.Unknown] = "Tidak diketahui",
        [KinnectStrings.Common.Sex] = "Jenis kelamin",
        [KinnectStrings.Common.GivenNames] = "Nama depan",
        [KinnectStrings.Common.FamilyName] = "Nama keluarga",
        [KinnectStrings.Common.DateUnknown] = "Tanggal tidak diketahui",
        [KinnectStrings.Common.NoMatches] = "Tidak ada yang cocok.",
        [KinnectStrings.Common.Actions] = "Tindakan",
        [KinnectStrings.Common.Upload] = "Unggah",
        [KinnectStrings.Common.Photo] = "Foto",
        [KinnectStrings.Common.Video] = "Video",
        [KinnectStrings.Common.Document] = "Dokumen",
        [KinnectStrings.Common.People] = "Orang",
        [KinnectStrings.Common.Events] = "Peristiwa",
        [KinnectStrings.Common.Photos] = "Foto",
        [KinnectStrings.Common.Videos] = "Video",
        [KinnectStrings.Common.Documents] = "Dokumen",
        [KinnectStrings.Common.Notes] = "Catatan",
        [KinnectStrings.Common.Contacts] = "Kontak",
        [KinnectStrings.Home.Title] = "Beranda",
        [KinnectStrings.Home.NotLinked] = "Akun Anda belum tertaut ke seseorang.",
        [KinnectStrings.Home.GetStarted] = "Mulai",
        [KinnectStrings.Home.LoadingFeed] = "Memuat umpan…",
        [KinnectStrings.Home.SharePlaceholder] = "Bagikan sesuatu dengan keluarga",
        [KinnectStrings.Home.EmptyTitle] = "Belum ada apa-apa di sini",
        [KinnectStrings.Home.EmptyDescription] = "Kiriman, foto, dan video dari keluarga akan muncul di sini.",
        [KinnectStrings.People.Title] = "Orang",
        [KinnectStrings.People.Searching] = "Mencari…",
        [KinnectStrings.People.NoOneMatches] = "Tidak ada yang cocok",
        [KinnectStrings.People.TryDifferentName] = "Coba nama lain.",
        [KinnectStrings.People.Deceased] = "meninggal",
        [KinnectStrings.Tree.Title] = "Pohon keluarga",
        [KinnectStrings.Tree.People] = "Orang",
        [KinnectStrings.Tree.ExportGedcom] = "Ekspor GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Temukan saya",
        [KinnectStrings.Tree.Loading] = "Memuat keluarga…",
        [KinnectStrings.Tree.ViewProfile] = "Lihat profil",
        [KinnectStrings.Tree.NotLinked] = "Tidak tertaut ke siapa pun",
        [KinnectStrings.Map.Title] = "Peta",
        [KinnectStrings.Map.EmptyTitle] = "Belum ada tempat",
        [KinnectStrings.Map.EmptyDescription] = "Tambahkan lokasi di profil dan tempat itu akan muncul di sini.",
        [KinnectStrings.Map.EventTitle] = "Peta peristiwa",
        [KinnectStrings.Map.EventDescription] = "Peristiwa bertanggal dihubungkan dari yang tertua ke yang terbaru.",
        [KinnectStrings.Map.NoEventPlaces] = "Tidak ada tempat peristiwa",
        [KinnectStrings.Map.EventsNeedLocation] = "Peristiwa yang memiliki lokasi akan muncul di peta ini.",
        [KinnectStrings.Map.WithoutLocation] = "{0} tanpa lokasi",
        [KinnectStrings.Map.EventsSuffix] = "{0} — peristiwa",
        [KinnectStrings.Map.PhotoTitle] = "Peta foto",
        [KinnectStrings.Map.NoPhotoPlaces] = "Tidak ada tempat foto",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Foto yang memiliki koordinat akan muncul di peta ini.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — foto",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 foto tidak memiliki lokasi.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} foto tidak memiliki lokasi.",
        [KinnectStrings.Onboarding.Title] = "Selamat datang",
        [KinnectStrings.Onboarding.Welcome] = "Selamat datang di Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Ini saya",
        [KinnectStrings.Onboarding.CreateProfile] = "Buat profil saya",
        [KinnectStrings.Onboarding.WhichPerson] = "Anda orang yang mana?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Saya sudah ada di pohon",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Pohon ini diimpor, jadi akun Anda harus salah satu dari orang-orang ini.",
        [KinnectStrings.Onboarding.SearchByName] = "Cari berdasarkan nama",
        [KinnectStrings.Onboarding.NoOneMatches] = "Tidak ada yang cocok dengan pencarian itu.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Impor GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Impor pohon yang sudah ada, lalu pilih nama Anda. Ini hanya dapat dilakukan sekali.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5, dan 7.0 dapat berupa berkas .ged atau .gedcom. Berkas .zip atau .gdz (GEDZIP) dapat menyertakan foto di sampingnya. GEDCOM X diterima sebagai JSON, XML, atau zip dokumen beserta medianya. Berkas JSON atau XML sendiri tidak menyertakan gambar. Berkas .gdz adalah arsip zip; ganti namanya menjadi .zip jika Anda ingin mengekstraknya sendiri.",
        [KinnectStrings.Onboarding.ImportButton] = "Impor GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Ringkasan impor",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Foto tidak ditemukan",
        [KinnectStrings.Onboarding.MediaSkipped] = "Media dilewati",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Pilih nama Anda dari pohon yang diimpor.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Masukkan nama depan Anda.",
        [KinnectStrings.Onboarding.CannotLink] = "Orang itu tidak dapat ditautkan.",
        [KinnectStrings.Onboarding.ImportComplete] = "Impor selesai.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Impor selesai. Pilih nama Anda.",
        [KinnectStrings.Profile.Title] = "Profil",
        [KinnectStrings.Profile.NotFound] = "Orang tidak ditemukan",
        [KinnectStrings.Profile.ViewOnTree] = "Lihat di pohon",
        [KinnectStrings.Profile.EventMap] = "Peta peristiwa",
        [KinnectStrings.Profile.PhotoMap] = "Peta foto",
        [KinnectStrings.Profile.About] = "Tentang",
        [KinnectStrings.Profile.Posts] = "Kiriman",
        [KinnectStrings.Profile.Timeline] = "Linimasa",
        [KinnectStrings.Profile.NamePrefix] = "Awalan",
        [KinnectStrings.Profile.Suffix] = "Akhiran",
        [KinnectStrings.Profile.FamilyNameFirst] = "Nama keluarga ditulis lebih dulu",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Untuk nama yang ditulis dengan nama keluarga lebih dulu, misalnya Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Nama panggilan",
        [KinnectStrings.Profile.Occupation] = "Pekerjaan",
        [KinnectStrings.Profile.Education] = "Pendidikan",
        [KinnectStrings.Profile.Religion] = "Agama",
        [KinnectStrings.Profile.Deceased] = "Meninggal",
        [KinnectStrings.Profile.Links] = "Tautan",
        [KinnectStrings.Profile.UserAccount] = "Akun pengguna",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Tidak ada akun yang belum tertaut.",
        [KinnectStrings.Profile.SelectUser] = "Pilih pengguna",
        [KinnectStrings.Profile.LinkUser] = "Tautkan pengguna",
        [KinnectStrings.Profile.ThisIsNotMe] = "Ini bukan saya",
        [KinnectStrings.Profile.UnlinkUser] = "Lepas tautan pengguna",
        [KinnectStrings.Profile.ProfilePicture] = "Foto profil",
        [KinnectStrings.Profile.UploadPicture] = "Unggah foto",
        [KinnectStrings.Profile.ContactInfo] = "Info kontak",
        [KinnectStrings.Profile.Location] = "Lokasi",
        [KinnectStrings.Profile.AddLink] = "Tambah tautan",
        [KinnectStrings.Profile.RemoveLink] = "Hapus tautan",
        [KinnectStrings.Profile.AddContact] = "Tambah kontak",
        [KinnectStrings.Profile.ContactPlaceholder] = "Alamat, nomor, atau URL",
        [KinnectStrings.Profile.MoveUp] = "Pindah ke atas",
        [KinnectStrings.Profile.MoveDown] = "Pindah ke bawah",
        [KinnectStrings.Profile.RemoveContact] = "Hapus kontak",
        [KinnectStrings.Profile.WritePost] = "Tulis kiriman",
        [KinnectStrings.Profile.EditEvent] = "Sunting peristiwa",
        [KinnectStrings.Profile.CopyToRelatives] = "Salin ke kerabat",
        [KinnectStrings.Profile.DeleteEvent] = "Hapus peristiwa",
        [KinnectStrings.Profile.AddEvent] = "Tambah peristiwa",
        [KinnectStrings.Profile.PlaceSearch] = "Pencarian tempat",
        [KinnectStrings.Profile.SearchMedia] = "Cari judul, deskripsi, atau label",
        [KinnectStrings.Profile.Anyone] = "Siapa saja",
        [KinnectStrings.Profile.LocationFromPhoto] = "Lokasi berasal dari foto dan tetap {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Lokasi: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Terapkan ke kerabat?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Terapkan ke kerabat?",
        [KinnectStrings.Profile.AddPhoto] = "Tambah foto",
        [KinnectStrings.Profile.UploadPhoto] = "Unggah foto",
        [KinnectStrings.Profile.EditPhoto] = "Sunting foto",
        [KinnectStrings.Profile.CommaSeparated] = "Dipisahkan koma",
        [KinnectStrings.Profile.PhotoPlace] = "Tempat foto",
        [KinnectStrings.Profile.LinkedEvents] = "Peristiwa tertaut",
        [KinnectStrings.Profile.AddVideo] = "Tambah video",
        [KinnectStrings.Profile.UploadVideo] = "Unggah video",
        [KinnectStrings.Profile.EditVideo] = "Sunting video",
        [KinnectStrings.Profile.Processing] = "Memproses…",
        [KinnectStrings.Profile.AddDocument] = "Tambah dokumen",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Label, dipisahkan koma",
        [KinnectStrings.Profile.UploadDocument] = "Unggah dokumen",
        [KinnectStrings.Profile.EditDocument] = "Sunting dokumen",
        [KinnectStrings.Profile.KnownAs] = "Dikenal sebagai {0}",
        [KinnectStrings.Profile.ToPerson] = "Kepada {0}",
        [KinnectStrings.Profile.FromPerson] = "Dari {0}",
        [KinnectStrings.Profile.Parents] = "Orang tua",
        [KinnectStrings.Profile.NoParents] = "Tidak ada orang tua yang tercatat.",
        [KinnectStrings.Profile.Primary] = "Utama",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Siapa yang dapat melihat ini",
        [KinnectStrings.Profile.OpenInTree] = "Buka di pohon keluarga",
        [KinnectStrings.Profile.FamilyMember] = "Anggota keluarga",
        [KinnectStrings.Profile.VisibilitySaved] = "Tersimpan siapa yang dapat melihat orang tua ini.",
        [KinnectStrings.Profile.SpouseRelationships] = "Hubungan pasangan",
        [KinnectStrings.Profile.SpouseEditHint] = "Centang kotak di bawah untuk mencatat pertunangan, pernikahan, atau perceraian setiap pasangan.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Tidak ada tautan pasangan yang tercatat.",
        [KinnectStrings.Profile.AddEngagement] = "Tambah pertunangan",
        [KinnectStrings.Profile.AddMarriage] = "Tambah pernikahan",
        [KinnectStrings.Profile.AddDivorce] = "Tambah perceraian",
        [KinnectStrings.Profile.SaveDates] = "Simpan tanggal",
        [KinnectStrings.Profile.Engaged] = "Bertunangan: {0}",
        [KinnectStrings.Profile.Married] = "Menikah: {0}",
        [KinnectStrings.Profile.Divorced] = "Bercerai: {0}",
        [KinnectStrings.Profile.Annotate] = "Anotasi",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Tampilkan juga nama keluarga lebih dulu untuk leluhur dan keturunan langsung dengan nama keluarga '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Tampilkan juga nama depan lebih dulu untuk leluhur dan keturunan langsung dengan nama keluarga '{0}'?",
        [KinnectStrings.Profile.Saved] = "Tersimpan.",
        [KinnectStrings.Profile.PhotoSaved] = "Foto tersimpan.",
        [KinnectStrings.Profile.VideoSaved] = "Video tersimpan.",
        [KinnectStrings.Profile.DocumentSaved] = "Dokumen tersimpan.",
        [KinnectStrings.Profile.PictureSaved] = "Gambar tersimpan.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Tanggal pasangan tersimpan.",
        [KinnectStrings.Profile.EventSaved] = "Peristiwa tersimpan.",
        [KinnectStrings.Profile.EventAdded] = "Peristiwa ditambahkan.",
        [KinnectStrings.Profile.DeleteNamed] = "Hapus {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Foto dihapus.",
        [KinnectStrings.Profile.VideoDeleted] = "Video dihapus.",
        [KinnectStrings.Profile.DocumentDeleted] = "Dokumen dihapus.",
        [KinnectStrings.Profile.ThisEvent] = "peristiwa ini",
        [KinnectStrings.Profile.EventDeleted] = "Peristiwa dihapus.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Kerabat itu sudah memiliki peristiwa ini.",
        [KinnectStrings.Profile.CopiedToOne] = "Disalin ke 1 kerabat.",
        [KinnectStrings.Profile.CopiedToMany] = "Disalin ke {0} kerabat.",
        [KinnectStrings.Profile.SelectUserToLink] = "Pilih pengguna untuk ditautkan.",
        [KinnectStrings.Profile.AccountLinked] = "Akun tertaut.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Tautan akun dilepas. Pilih orang yang tepat.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Tautan akun dilepas dan dikunci.",
        [KinnectStrings.Profile.Event] = "Peristiwa",
        [KinnectStrings.AdminUsers.Title] = "Pengguna",
        [KinnectStrings.AdminUsers.Role] = "Peran",
        [KinnectStrings.AdminUsers.Person] = "Orang",
        [KinnectStrings.AdminUsers.Unlink] = "Lepas tautan",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Tidak ada orang yang belum tertaut",
        [KinnectStrings.AdminUsers.SelectPerson] = "Pilih orang",
        [KinnectStrings.AdminUsers.Link] = "Tautkan",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Tautkan orang sebelum menyetujui",
        [KinnectStrings.AdminUsers.Approve] = "Setujui",
        [KinnectStrings.AdminUsers.Lock] = "Kunci",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Pilih orang untuk ditautkan.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Akun tertaut.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Tautan akun dilepas. Pilih orang yang tepat.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Tautan akun dilepas dan dikunci.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Tautkan akun ini ke seseorang sebelum menyetujuinya.",
        [KinnectStrings.AdminBackups.Title] = "Cadangan orang",
        [KinnectStrings.AdminBackups.BackUpNow] = "Cadangkan sekarang",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Belum ada cadangan",
        [KinnectStrings.AdminBackups.EmptyDescription] = "Pekerjaan mingguan menulis satu di sini, atau Anda dapat membuatnya sekarang.",
        [KinnectStrings.AdminBackups.Restore] = "Pulihkan",
        [KinnectStrings.AdminBackups.Written] = "Cadangan ditulis.",
        [KinnectStrings.AdminBackups.Restored] = "Dipulihkan.",
        [KinnectStrings.AdminBackups.Deleted] = "Cadangan dihapus.",
        [KinnectStrings.AdminSettings.Title] = "Pengaturan",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect membaca ini dari basis data. Jika suatu bagian belum pernah disimpan, nilai dari appsettings.json atau lingkungan docker compose diimpor saat pertama kali dibutuhkan, dan setelah itu basis data yang berlaku.",
        [KinnectStrings.AdminSettings.Images] = "Gambar",
        [KinnectStrings.AdminSettings.Documents] = "Dokumen",
        [KinnectStrings.AdminSettings.Videos] = "Video",
        [KinnectStrings.AdminSettings.Email] = "Email",
        [KinnectStrings.AdminSettings.FamilyTree] = "Pohon keluarga",
        [KinnectStrings.AdminSettings.Backups] = "Cadangan",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Perkecil foto saat diunggah",
        [KinnectStrings.AdminSettings.MaxWidth] = "Lebar maks. (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Tinggi maks. (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Kualitas JPEG (1 sampai 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Lebar gambar mini (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Tinggi gambar mini (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Kualitas gambar mini (1 sampai 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Simpan pengaturan gambar",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Ekstensi berkas yang diizinkan",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Dipisahkan koma, dengan titik di depan, misalnya .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Unggahan terbesar (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Perkecil gambar yang diunggah (berkas PDF dibiarkan)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Simpan pengaturan dokumen",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Folder alat FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Folder yang berisi ffmpeg dan ffprobe. Biarkan kosong untuk mencari di tempat biasa, lalu mengunduh salinan.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Kompres video setelah diunggah",
        [KinnectStrings.AdminSettings.MaximumSize] = "Ukuran maksimum",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Video yang sudah masuk ukuran ini tetap seperti semula. Video yang miring diputar tegak dan disimpan jika berkas baru tidak jauh lebih besar. Video yang lebih besar diperkecil agar muat, dan hasilnya dibuang jika tidak lebih kecil dari aslinya.",
        [KinnectStrings.AdminSettings.Crf] = "Kualitas (CRF, 0 sampai 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Nilai lebih rendah berarti kualitas lebih baik dan berkas lebih besar. 18 sampai 28 sudah wajar.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Bitrate audio (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Simpan pengaturan video",
        [KinnectStrings.AdminSettings.SmtpHost] = "Server SMTP",
        [KinnectStrings.AdminSettings.Port] = "Porta",
        [KinnectStrings.AdminSettings.UseSsl] = "Gunakan SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Nama pengguna",
        [KinnectStrings.AdminSettings.Password] = "Kata sandi",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Tersimpan. Ketik untuk menggantinya.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Hapus kata sandi yang tersimpan",
        [KinnectStrings.AdminSettings.FromAddress] = "Alamat pengirim",
        [KinnectStrings.AdminSettings.FromName] = "Nama pengirim",
        [KinnectStrings.AdminSettings.PasswordHint] = "Kata sandi disimpan di basis data seperti yang diketik dan tidak pernah ditampilkan lagi di sini.",
        [KinnectStrings.AdminSettings.EmailOff] = "Email nonaktif sampai host dan alamat pengirim disimpan.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Simpan pengaturan email",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Jumlah generasi terbanyak yang ditampilkan (1 sampai {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Berlaku untuk leluhur dan keturunan. Setiap orang tetap memilih angkanya sendiri hingga batas ini.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Tampilkan nama keluarga dengan huruf kapital",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Digunakan di pohon, profil, pesan, dan bagian Kinnect lainnya. Nama tetap seperti yang diketik di basis data, dan profil yang sedang disunting menampilkannya demikian.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Urutan nama bawaan",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Nama depan lebih dulu",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Nama keluarga lebih dulu",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Digunakan untuk orang yang ditambahkan setelah ini disimpan, termasuk impor GEDCOM. Setiap profil tetap dapat memilih urutannya sendiri.",
        [KinnectStrings.AdminSettings.SaveTree] = "Simpan pengaturan pohon",
        [KinnectStrings.AdminSettings.KeepCount] = "Cadangan orang yang disimpan (0 sampai 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Berkas terbaru yang disimpan. Nol menyimpan setiap cadangan. Cadangan mingguan, dan Cadangkan sekarang, menghapus berkas lama sebelum menulis yang baru.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Simpan pengaturan cadangan",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Pengaturan gambar tersimpan.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Pengaturan dokumen tersimpan.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Pengaturan video tersimpan.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Pengaturan email tersimpan.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Pengaturan pohon tersimpan.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Pengaturan cadangan tersimpan.",
        [KinnectStrings.Export.Title] = "Ekspor GEDCOM",
        [KinnectStrings.Export.Hint] = "Bagian yang dicentang diperbarui dari Kinnect. Semua yang lain dalam berkas yang diimpor tetap ada, termasuk label yang tidak digunakan Kinnect.",
        [KinnectStrings.Export.Format] = "Format berkas",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X adalah konversi pohon. Label yang tidak digunakan Kinnect tidak disalin ke dalamnya.",
        [KinnectStrings.Export.NamesAndSex] = "Nama dan jenis kelamin",
        [KinnectStrings.Export.Families] = "Keluarga",
        [KinnectStrings.Export.IncludePrivate] = "Sertakan tautan orang tua pribadi",
        [KinnectStrings.Export.IncludePrivateHint] = "Orang tua yang hanya dapat dilihat administrator, atau hanya anak. Ditinggalkan kecuali Anda mencentang ini.",
        [KinnectStrings.Export.GedcomXMedia] = "Foto, video, dan dokumen dikemas bersama dokumen GEDCOM X ke dalam berkas zip.",
        [KinnectStrings.Export.GedzipMedia] = "Foto, video, dan dokumen dikemas bersama GEDCOM ke dalam berkas GEDZIP (.gdz). Itu arsip zip biasa. Untuk membukanya sendiri, ganti ekstensi menjadi .zip dan ekstrak dengan alat zip apa pun.",
        [KinnectStrings.Export.Start] = "Ekspor",
        [KinnectStrings.Export.Ready] = "Berkas sudah siap.",
        [KinnectStrings.Export.Download] = "Unduh",
        [KinnectStrings.Export.Preparing] = "Menyiapkan ekspor…",
        [KinnectStrings.Export.Writing] = "Menulis berkas…",
        [KinnectStrings.Export.Failed] = "Ekspor GEDCOM gagal.",
        [KinnectStrings.Upload.Failed] = "Unggahan gagal.",
        [KinnectStrings.Upload.SearchPlace] = "Cari tempat",
        [KinnectStrings.Upload.Place] = "Tempat",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Tampilkan anotasi",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Orang dalam foto ini",
        [KinnectStrings.Lightbox.NobodyTagged] = "Belum ada yang ditandai.",
        [KinnectStrings.Lightbox.RemoveTag] = "Hapus label",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Ketik nama untuk menandai...",
        [KinnectStrings.Lightbox.Annotations] = "Anotasi",
        [KinnectStrings.Lightbox.Rectangle] = "Persegi panjang",
        [KinnectStrings.Lightbox.Polygon] = "Poligon",
        [KinnectStrings.Lightbox.EditText] = "Sunting teks",
        [KinnectStrings.Lightbox.DeleteSelected] = "Hapus yang dipilih",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Simpan anotasi",
        [KinnectStrings.Lightbox.ReadOnly] = "Hanya baca",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Pilih anotasi terlebih dahulu.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Anotasi tersimpan.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Anotasi belum disimpan. Yakin ingin menutup editor?",
        [KinnectStrings.Identity.SignIn] = "Masuk",
        [KinnectStrings.Identity.SignInHint] = "Gunakan akun Kinnect Anda untuk melanjutkan.",
        [KinnectStrings.Identity.RememberMe] = "Ingat saya",
        [KinnectStrings.Identity.ForgotPassword] = "Lupa kata sandi?",
        [KinnectStrings.Identity.RegisterNew] = "Daftar sebagai pengguna baru",
        [KinnectStrings.Identity.ResendConfirmation] = "Kirim ulang konfirmasi email",
        [KinnectStrings.Identity.Locked] = "Akun ini dikunci. Jika Anda baru saja mendaftar, administrator masih perlu menyetujuinya.",
        [KinnectStrings.Identity.InvalidLogin] = "Percobaan masuk tidak valid.",
        [KinnectStrings.Identity.Password] = "Kata sandi",
        [KinnectStrings.Identity.Register] = "Daftar",
        [KinnectStrings.Identity.RegisterHint] = "Setelah mendaftar, akun Anda akan ditinjau administrator sebelum Anda dapat masuk.",
        [KinnectStrings.Identity.ConfirmPassword] = "Konfirmasi kata sandi",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Sudah punya akun? Masuk",
        [KinnectStrings.Identity.PasswordLength] = "{0} harus paling sedikit {2} dan paling banyak {1} karakter.",
        [KinnectStrings.Identity.PasswordMismatch] = "Kata sandi dan konfirmasi kata sandi tidak cocok.",
        [KinnectStrings.Identity.EmailInvalid] = "Bidang {0} bukan alamat email yang valid.",
        [KinnectStrings.Identity.Required] = "Bidang {0} wajib diisi.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Pendaftaran dikirim",
        [KinnectStrings.Identity.RegistrationBody] = "Akun Anda telah dibuat dan menunggu persetujuan admin. Seorang administrator akan meninjau permintaan Anda dan menautkan akun Anda ke catatan anggota keluarga. Anda dapat masuk setelah akun disetujui.",
        [KinnectStrings.Identity.GoToLogin] = "Ke halaman masuk",
        [KinnectStrings.Identity.SignOut] = "Keluar",
        [KinnectStrings.Identity.SignOutHint] = "Keluar dari Kinnect dan kembali ke halaman masuk.",
        [KinnectStrings.Api.AlreadyLinked] = "Orang ini sudah memiliki akun yang tertaut.",
        [KinnectStrings.Api.EmailRequired] = "Alamat email wajib diisi.",
        [KinnectStrings.Api.InviteFailed] = "Gagal mengirim email undangan. Periksa pengaturan SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Jenis berkas '{0}' tidak diizinkan. Jenis yang diizinkan: {1}",
        [KinnectStrings.Api.FileTooLarge] = "Ukuran berkas melebihi ukuran maksimum yang diizinkan yaitu {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Hanya administrator yang dapat mengimpor GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "Impor GEDCOM hanya tersedia sekali saat penyiapan pertama.",
        [KinnectStrings.Api.SelectGedcomFile] = "Pilih berkas GEDCOM untuk diimpor.",
        [KinnectStrings.Error.Title] = "Kesalahan",
        [KinnectStrings.NotFound.Title] = "Tidak ditemukan",
        [KinnectStrings.AccessDenied.Title] = "Akses ditolak",
        [KinnectStrings.Me.Title] = "Profil saya",
        [KinnectStrings.Messages.Title] = "Pesan",
    };
}
