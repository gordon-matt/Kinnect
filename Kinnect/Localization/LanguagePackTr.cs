using Localize;

namespace Kinnect.Localization;

/// <summary>Turkish text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Kişi ara",
        [KinnectStrings.Shell.MyProfile] = "Profilim",
        [KinnectStrings.Shell.Home] = "Ana sayfa",
        [KinnectStrings.Shell.FamilyTree] = "Soy ağacı",
        [KinnectStrings.Shell.Map] = "Harita",
        [KinnectStrings.Shell.Messages] = "İletiler",
        [KinnectStrings.Shell.PersonBackups] = "Kişi yedekleri",
        [KinnectStrings.Shell.Settings] = "Ayarlar",
        [KinnectStrings.Shell.Logs] = "Günlükler",
        [KinnectStrings.Shell.Jobs] = "İşler",
        [KinnectStrings.Shell.Users] = "Kullanıcılar",
        [KinnectStrings.Shell.Admin] = "Yönetim",
        [KinnectStrings.Common.Loading] = "Yükleniyor…",
        [KinnectStrings.Common.Save] = "Kaydet",
        [KinnectStrings.Common.Cancel] = "İptal",
        [KinnectStrings.Common.Edit] = "Düzenle",
        [KinnectStrings.Common.Delete] = "Sil",
        [KinnectStrings.Common.Close] = "Kapat",
        [KinnectStrings.Common.Copy] = "Kopyala",
        [KinnectStrings.Common.Post] = "Paylaş",
        [KinnectStrings.Common.Name] = "Ad",
        [KinnectStrings.Common.Email] = "E-posta",
        [KinnectStrings.Common.Year] = "Yıl",
        [KinnectStrings.Common.Month] = "Ay",
        [KinnectStrings.Common.Day] = "Gün",
        [KinnectStrings.Common.Title] = "Başlık",
        [KinnectStrings.Common.Description] = "Açıklama",
        [KinnectStrings.Common.Place] = "Yer",
        [KinnectStrings.Common.Tags] = "Etiketler",
        [KinnectStrings.Common.Male] = "Erkek",
        [KinnectStrings.Common.Female] = "Kadın",
        [KinnectStrings.Common.Unknown] = "Bilinmiyor",
        [KinnectStrings.Common.Sex] = "Cinsiyet",
        [KinnectStrings.Common.GivenNames] = "Adlar",
        [KinnectStrings.Common.FamilyName] = "Soyadı",
        [KinnectStrings.Common.DateUnknown] = "Tarih bilinmiyor",
        [KinnectStrings.Common.NoMatches] = "Eşleşme yok.",
        [KinnectStrings.Common.Actions] = "İşlemler",
        [KinnectStrings.Common.Upload] = "Yükle",
        [KinnectStrings.Common.Photo] = "Fotoğraf",
        [KinnectStrings.Common.Video] = "Video",
        [KinnectStrings.Common.Document] = "Belge",
        [KinnectStrings.Common.People] = "Kişiler",
        [KinnectStrings.Common.Events] = "Olaylar",
        [KinnectStrings.Common.Photos] = "Fotoğraflar",
        [KinnectStrings.Common.Videos] = "Videolar",
        [KinnectStrings.Common.Documents] = "Belgeler",
        [KinnectStrings.Common.Notes] = "Notlar",
        [KinnectStrings.Common.Contacts] = "İletişimler",
        [KinnectStrings.Home.Title] = "Ana sayfa",
        [KinnectStrings.Home.NotLinked] = "Hesabınız henüz bir kişiye bağlı değil.",
        [KinnectStrings.Home.GetStarted] = "Başlayın",
        [KinnectStrings.Home.LoadingFeed] = "Akış yükleniyor…",
        [KinnectStrings.Home.SharePlaceholder] = "Aileyle bir şey paylaşın",
        [KinnectStrings.Home.EmptyTitle] = "Henüz burada bir şey yok",
        [KinnectStrings.Home.EmptyDescription] = "Aileden gelen gönderiler, fotoğraflar ve videolar burada görünecek.",
        [KinnectStrings.People.Title] = "Kişiler",
        [KinnectStrings.People.Searching] = "Aranıyor…",
        [KinnectStrings.People.NoOneMatches] = "Kimse eşleşmiyor",
        [KinnectStrings.People.TryDifferentName] = "Farklı bir ad deneyin.",
        [KinnectStrings.People.Deceased] = "vefat etmiş",
        [KinnectStrings.Tree.Title] = "Soy ağacı",
        [KinnectStrings.Tree.People] = "Kişiler",
        [KinnectStrings.Tree.ExportGedcom] = "GEDCOM dışa aktar",
        [KinnectStrings.Tree.FindMe] = "Beni bul",
        [KinnectStrings.Tree.Loading] = "Aile yükleniyor…",
        [KinnectStrings.Tree.ViewProfile] = "Profili görüntüle",
        [KinnectStrings.Tree.NotLinked] = "Kimseye bağlı değil",
        [KinnectStrings.Map.Title] = "Harita",
        [KinnectStrings.Map.EmptyTitle] = "Henüz yer yok",
        [KinnectStrings.Map.EmptyDescription] = "Bir profile konum ekleyin, burada görünecek.",
        [KinnectStrings.Map.EventTitle] = "Olay haritası",
        [KinnectStrings.Map.EventDescription] = "Tarihli olaylar en eskiden en yeniye bağlanır.",
        [KinnectStrings.Map.NoEventPlaces] = "Olay yeri yok",
        [KinnectStrings.Map.EventsNeedLocation] = "Konumu olan olaylar bu haritada görünecek.",
        [KinnectStrings.Map.WithoutLocation] = "{0} konumsuz",
        [KinnectStrings.Map.EventsSuffix] = "{0} — olaylar",
        [KinnectStrings.Map.PhotoTitle] = "Fotoğraf haritası",
        [KinnectStrings.Map.NoPhotoPlaces] = "Fotoğraf yeri yok",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Koordinatı olan fotoğraflar bu haritada görünecek.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — fotoğraflar",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 fotoğrafın konumu yok.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} fotoğrafın konumu yok.",
        [KinnectStrings.Onboarding.Title] = "Hoş geldiniz",
        [KinnectStrings.Onboarding.Welcome] = "Kinnect'e hoş geldiniz",
        [KinnectStrings.Onboarding.ThisIsMe] = "Bu benim",
        [KinnectStrings.Onboarding.CreateProfile] = "Profilimi oluştur",
        [KinnectStrings.Onboarding.WhichPerson] = "Siz hangi kişisiniz?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Zaten ağaçtayım",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Bu ağaç içe aktarıldı, bu yüzden hesabınız bu kişilerden biri olmalı.",
        [KinnectStrings.Onboarding.SearchByName] = "Ada göre ara",
        [KinnectStrings.Onboarding.NoOneMatches] = "Bu aramayla kimse eşleşmiyor.",
        [KinnectStrings.Onboarding.ImportGedcom] = "GEDCOM içe aktar",
        [KinnectStrings.Onboarding.ImportHint] = "Mevcut ağacınızı içe aktarın, sonra adınızı seçin. Bu yalnızca bir kez yapılabilir.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 ve 7.0 bir .ged veya .gedcom dosyası olabilir. Bir .zip veya .gdz (GEDZIP) yanındaki fotoğrafları içerebilir. GEDCOM X, JSON, XML veya belgenin ve ortamının zip hali olarak kabul edilir. Tek başına bir JSON veya XML dosyası resimleri içermez. Bir .gdz dosyası bir zip arşividir; kendiniz açmak isterseniz uzantıyı .zip olarak değiştirin.",
        [KinnectStrings.Onboarding.ImportButton] = "GEDCOM içe aktar",
        [KinnectStrings.Onboarding.ImportSummary] = "İçe aktarma özeti",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Fotoğraflar bulunamadı",
        [KinnectStrings.Onboarding.MediaSkipped] = "Ortam atlandı",
        [KinnectStrings.Onboarding.ChooseFromImported] = "İçe aktarılan ağaçtan adınızı seçin.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Adlarınızı girin.",
        [KinnectStrings.Onboarding.CannotLink] = "Bu kişi bağlanamaz.",
        [KinnectStrings.Onboarding.ImportComplete] = "İçe aktarma tamamlandı.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "İçe aktarma tamamlandı. Adınızı seçin.",
        [KinnectStrings.Profile.Title] = "Profil",
        [KinnectStrings.Profile.NotFound] = "Kişi bulunamadı",
        [KinnectStrings.Profile.ViewOnTree] = "Ağaçta görüntüle",
        [KinnectStrings.Profile.EventMap] = "Olay haritası",
        [KinnectStrings.Profile.PhotoMap] = "Fotoğraf haritası",
        [KinnectStrings.Profile.About] = "Hakkında",
        [KinnectStrings.Profile.Posts] = "Gönderiler",
        [KinnectStrings.Profile.Timeline] = "Zaman çizelgesi",
        [KinnectStrings.Profile.NamePrefix] = "Ön ek",
        [KinnectStrings.Profile.Suffix] = "Son ek",
        [KinnectStrings.Profile.FamilyNameFirst] = "Soyadı önce gelir",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Soyadının önce yazıldığı adlar için, örneğin Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Takma ad",
        [KinnectStrings.Profile.Occupation] = "Meslek",
        [KinnectStrings.Profile.Education] = "Eğitim",
        [KinnectStrings.Profile.Religion] = "Din",
        [KinnectStrings.Profile.Deceased] = "Vefat etmiş",
        [KinnectStrings.Profile.Links] = "Bağlantılar",
        [KinnectStrings.Profile.UserAccount] = "Kullanıcı hesabı",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Bağlı olmayan hesap yok.",
        [KinnectStrings.Profile.SelectUser] = "Bir kullanıcı seçin",
        [KinnectStrings.Profile.LinkUser] = "Kullanıcıyı bağla",
        [KinnectStrings.Profile.ThisIsNotMe] = "Bu ben değilim",
        [KinnectStrings.Profile.UnlinkUser] = "Kullanıcı bağını kaldır",
        [KinnectStrings.Profile.ProfilePicture] = "Profil fotoğrafı",
        [KinnectStrings.Profile.UploadPicture] = "Fotoğraf yükle",
        [KinnectStrings.Profile.ContactInfo] = "İletişim bilgileri",
        [KinnectStrings.Profile.Location] = "Konum",
        [KinnectStrings.Profile.AddLink] = "Bağlantı ekle",
        [KinnectStrings.Profile.RemoveLink] = "Bağlantıyı kaldır",
        [KinnectStrings.Profile.AddContact] = "İletişim ekle",
        [KinnectStrings.Profile.ContactPlaceholder] = "Adres, numara veya URL",
        [KinnectStrings.Profile.MoveUp] = "Yukarı taşı",
        [KinnectStrings.Profile.MoveDown] = "Aşağı taşı",
        [KinnectStrings.Profile.RemoveContact] = "İletişimi kaldır",
        [KinnectStrings.Profile.WritePost] = "Gönderi yaz",
        [KinnectStrings.Profile.EditEvent] = "Olayı düzenle",
        [KinnectStrings.Profile.CopyToRelatives] = "Akrabalara kopyala",
        [KinnectStrings.Profile.DeleteEvent] = "Olayı sil",
        [KinnectStrings.Profile.AddEvent] = "Olay ekle",
        [KinnectStrings.Profile.PlaceSearch] = "Yer arama",
        [KinnectStrings.Profile.SearchMedia] = "Başlık, açıklama veya etiket ara",
        [KinnectStrings.Profile.Anyone] = "Herkes",
        [KinnectStrings.Profile.LocationFromPhoto] = "Konum fotoğraftan gelir ve {0}, {1} olarak kalır.",
        [KinnectStrings.Profile.LocationValue] = "Konum: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Akrabalara uygulansın mı?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Akrabalara uygulansın mı?",
        [KinnectStrings.Profile.AddPhoto] = "Fotoğraf ekle",
        [KinnectStrings.Profile.UploadPhoto] = "Fotoğraf yükle",
        [KinnectStrings.Profile.EditPhoto] = "Fotoğrafı düzenle",
        [KinnectStrings.Profile.CommaSeparated] = "Virgülle ayrılmış",
        [KinnectStrings.Profile.PhotoPlace] = "Fotoğraf yeri",
        [KinnectStrings.Profile.LinkedEvents] = "Bağlı olaylar",
        [KinnectStrings.Profile.AddVideo] = "Video ekle",
        [KinnectStrings.Profile.UploadVideo] = "Video yükle",
        [KinnectStrings.Profile.EditVideo] = "Videoyu düzenle",
        [KinnectStrings.Profile.Processing] = "İşleniyor…",
        [KinnectStrings.Profile.AddDocument] = "Belge ekle",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Etiketler, virgülle ayrılmış",
        [KinnectStrings.Profile.UploadDocument] = "Belge yükle",
        [KinnectStrings.Profile.EditDocument] = "Belgeyi düzenle",
        [KinnectStrings.Profile.KnownAs] = "{0} olarak bilinir",
        [KinnectStrings.Profile.ToPerson] = "Kime: {0}",
        [KinnectStrings.Profile.FromPerson] = "Kimden: {0}",
        [KinnectStrings.Profile.Parents] = "Ebeveynler",
        [KinnectStrings.Profile.NoParents] = "Kayıtlı ebeveyn yok.",
        [KinnectStrings.Profile.Primary] = "Birincil",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Bunu kim görebilir",
        [KinnectStrings.Profile.OpenInTree] = "Soy ağacında aç",
        [KinnectStrings.Profile.FamilyMember] = "Aile üyesi",
        [KinnectStrings.Profile.VisibilitySaved] = "Bu ebeveynleri kimin görebileceği kaydedildi.",
        [KinnectStrings.Profile.SpouseRelationships] = "Eş ilişkileri",
        [KinnectStrings.Profile.SpouseEditHint] = "Her çift için nişan, evlilik veya boşanma ayrıntılarını kaydetmek üzere aşağıdaki kutuları işaretleyin.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Kayıtlı eş bağlantısı yok.",
        [KinnectStrings.Profile.AddEngagement] = "Nişan ekle",
        [KinnectStrings.Profile.AddMarriage] = "Evlilik ekle",
        [KinnectStrings.Profile.AddDivorce] = "Boşanma ekle",
        [KinnectStrings.Profile.SaveDates] = "Tarihleri kaydet",
        [KinnectStrings.Profile.Engaged] = "Nişanlı: {0}",
        [KinnectStrings.Profile.Married] = "Evli: {0}",
        [KinnectStrings.Profile.Divorced] = "Boşanmış: {0}",
        [KinnectStrings.Profile.Annotate] = "Açıklama ekle",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Soyadı '{0}' olan doğrudan atalar ve torunlar için de soyadı önce gösterilsin mi?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Soyadı '{0}' olan doğrudan atalar ve torunlar için de adlar önce gösterilsin mi?",
        [KinnectStrings.Profile.Saved] = "Kaydedildi.",
        [KinnectStrings.Profile.PhotoSaved] = "Fotoğraf kaydedildi.",
        [KinnectStrings.Profile.VideoSaved] = "Video kaydedildi.",
        [KinnectStrings.Profile.DocumentSaved] = "Belge kaydedildi.",
        [KinnectStrings.Profile.PictureSaved] = "Fotoğraf kaydedildi.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Eş tarihleri kaydedildi.",
        [KinnectStrings.Profile.EventSaved] = "Olay kaydedildi.",
        [KinnectStrings.Profile.EventAdded] = "Olay eklendi.",
        [KinnectStrings.Profile.DeleteNamed] = "{0} silinsin mi?",
        [KinnectStrings.Profile.PhotoDeleted] = "Fotoğraf silindi.",
        [KinnectStrings.Profile.VideoDeleted] = "Video silindi.",
        [KinnectStrings.Profile.DocumentDeleted] = "Belge silindi.",
        [KinnectStrings.Profile.ThisEvent] = "bu olay",
        [KinnectStrings.Profile.EventDeleted] = "Olay silindi.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Bu akrabaların bu olayı zaten var.",
        [KinnectStrings.Profile.CopiedToOne] = "1 akrabaya kopyalandı.",
        [KinnectStrings.Profile.CopiedToMany] = "{0} akrabaya kopyalandı.",
        [KinnectStrings.Profile.SelectUserToLink] = "Bağlamak için bir kullanıcı seçin.",
        [KinnectStrings.Profile.AccountLinked] = "Hesap bağlandı.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Hesap bağı kaldırıldı. Doğru kişiyi seçin.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Hesap bağı kaldırıldı ve kilitlendi.",
        [KinnectStrings.Profile.Event] = "Olay",
        [KinnectStrings.AdminUsers.Title] = "Kullanıcılar",
        [KinnectStrings.AdminUsers.Role] = "Rol",
        [KinnectStrings.AdminUsers.Person] = "Kişi",
        [KinnectStrings.AdminUsers.Unlink] = "Bağı kaldır",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Bağlı olmayan kişi yok",
        [KinnectStrings.AdminUsers.SelectPerson] = "Bir kişi seçin",
        [KinnectStrings.AdminUsers.Link] = "Bağla",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Onaylamadan önce bir kişi bağlayın",
        [KinnectStrings.AdminUsers.Approve] = "Onayla",
        [KinnectStrings.AdminUsers.Lock] = "Kilitle",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Bağlamak için bir kişi seçin.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Hesap bağlandı.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Hesap bağı kaldırıldı. Doğru kişiyi seçin.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Hesap bağı kaldırıldı ve kilitlendi.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Onaylamadan önce bu hesabı bir kişiye bağlayın.",
        [KinnectStrings.AdminBackups.Title] = "Kişi yedekleri",
        [KinnectStrings.AdminBackups.BackUpNow] = "Şimdi yedekle",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Henüz yedek yok",
        [KinnectStrings.AdminBackups.EmptyDescription] = "Haftalık iş buraya bir yedek yazar veya şimdi bir tane alabilirsiniz.",
        [KinnectStrings.AdminBackups.Restore] = "Geri yükle",
        [KinnectStrings.AdminBackups.Written] = "Yedek yazıldı.",
        [KinnectStrings.AdminBackups.Restored] = "Geri yüklendi.",
        [KinnectStrings.AdminBackups.Deleted] = "Yedek silindi.",
        [KinnectStrings.AdminSettings.Title] = "Ayarlar",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect bunları veritabanından okur. Bir bölüm hiç kaydedilmediyse, appsettings.json veya docker compose ortamındaki değerler ilk ihtiyaçta içe aktarılır ve bundan sonra veritabanı geçerlidir.",
        [KinnectStrings.AdminSettings.Images] = "Görseller",
        [KinnectStrings.AdminSettings.Documents] = "Belgeler",
        [KinnectStrings.AdminSettings.Videos] = "Videolar",
        [KinnectStrings.AdminSettings.Email] = "E-posta",
        [KinnectStrings.AdminSettings.FamilyTree] = "Soy ağacı",
        [KinnectStrings.AdminSettings.Backups] = "Yedekler",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Yüklendiğinde fotoğrafları küçült",
        [KinnectStrings.AdminSettings.MaxWidth] = "En fazla genişlik (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "En fazla yükseklik (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG kalitesi (1 ile 100 arası)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Küçük resim genişliği (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Küçük resim yüksekliği (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Küçük resim kalitesi (1 ile 100 arası)",
        [KinnectStrings.AdminSettings.SaveImages] = "Görsel ayarlarını kaydet",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "İzin verilen dosya uzantıları",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Virgülle ayrılmış, başında nokta ile, örneğin .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "En büyük yükleme (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Yüklenen görselleri küçült (PDF dosyalarına dokunulmaz)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Belge ayarlarını kaydet",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "FFmpeg araç klasörü",
        [KinnectStrings.AdminSettings.FfmpegHint] = "ffmpeg ve ffprobe içeren klasör. Olağan yerlere bakmak, sonra bir kopya indirmek için boş bırakın.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Yüklendikten sonra videoları sıkıştır",
        [KinnectStrings.AdminSettings.MaximumSize] = "En büyük boyut",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Bu boyuta zaten sığan videolar olduğu gibi kalır. Yan duran bir video dik çevrilir ve yeni dosya çok daha büyük değilse korunur. Daha büyük videolar sığacak şekilde küçültülür ve sonuç özgününden küçük değilse atılır.",
        [KinnectStrings.AdminSettings.Crf] = "Kalite (CRF, 0 ile 51 arası)",
        [KinnectStrings.AdminSettings.CrfHint] = "Daha düşük değer daha iyi kalite ve daha büyük dosya demektir. 18 ile 28 arası uygundur.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Ses bit hızı (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Video ayarlarını kaydet",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP sunucusu",
        [KinnectStrings.AdminSettings.Port] = "Bağlantı noktası",
        [KinnectStrings.AdminSettings.UseSsl] = "SSL / TLS kullan",
        [KinnectStrings.AdminSettings.Username] = "Kullanıcı adı",
        [KinnectStrings.AdminSettings.Password] = "Parola",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Kaydedildi. Değiştirmek için yazın.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Kayıtlı parolayı kaldır",
        [KinnectStrings.AdminSettings.FromAddress] = "Gönderen adresi",
        [KinnectStrings.AdminSettings.FromName] = "Gönderen adı",
        [KinnectStrings.AdminSettings.PasswordHint] = "Parola yazıldığı gibi veritabanında tutulur ve burada bir daha gösterilmez.",
        [KinnectStrings.AdminSettings.EmailOff] = "Bir sunucu ve gönderen adresi kaydedilene kadar e-posta kapalıdır.",
        [KinnectStrings.AdminSettings.SaveEmail] = "E-posta ayarlarını kaydet",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Gösterilecek en fazla kuşak (1 ile {0} arası)",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Atalar ve torunlar için geçerlidir. Her kişi yine bu sınıra kadar kendi sayısını seçer.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Soyadlarını büyük harfle göster",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Ağaçta, profillerde, iletilerde ve Kinnect'in geri kalanında kullanılır. Adlar veritabanında yazıldığı gibi kalır ve düzenlenen profil onları öyle gösterir.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Varsayılan ad sırası",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Önce adlar",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Önce soyadı",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Bu kaydedildikten sonra eklenen kişiler için, GEDCOM içe aktarma dahil, kullanılır. Her profil yine kendi sırasını seçebilir.",
        [KinnectStrings.AdminSettings.SaveTree] = "Ağaç ayarlarını kaydet",
        [KinnectStrings.AdminSettings.KeepCount] = "Saklanacak kişi yedekleri (0 ile 100 arası)",
        [KinnectStrings.AdminSettings.KeepHint] = "En yeni dosyalar saklanır. Sıfır her yedeği saklar. Haftalık yedek ve Şimdi yedekle, yeni bir tane yazmadan önce eski dosyaları siler.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Yedek ayarlarını kaydet",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Görsel ayarları kaydedildi.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Belge ayarları kaydedildi.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Video ayarları kaydedildi.",
        [KinnectStrings.AdminSettings.EmailSaved] = "E-posta ayarları kaydedildi.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Ağaç ayarları kaydedildi.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Yedek ayarları kaydedildi.",
        [KinnectStrings.Export.Title] = "GEDCOM dışa aktar",
        [KinnectStrings.Export.Hint] = "İşaretli bölümler Kinnect'ten güncellenir. İçe aktarılan dosyadaki diğer her şey, Kinnect'in kullanmadığı etiketler dahil, kalır.",
        [KinnectStrings.Export.Format] = "Biçim",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X ağacın bir dönüşümüdür. Kinnect'in kullanmadığı etiketler buna kopyalanmaz.",
        [KinnectStrings.Export.NamesAndSex] = "Adlar ve cinsiyet",
        [KinnectStrings.Export.Families] = "Aileler",
        [KinnectStrings.Export.IncludePrivate] = "Özel ebeveyn bağlarını dahil et",
        [KinnectStrings.Export.IncludePrivateHint] = "Yalnızca yöneticilerin veya yalnızca çocuğun görebildiği ebeveynler. Bunu işaretlemezseniz dışarıda bırakılır.",
        [KinnectStrings.Export.GedcomXMedia] = "Fotoğraflar, videolar ve belgeler GEDCOM X belgesiyle birlikte bir zip dosyasına paketlenir.",
        [KinnectStrings.Export.GedzipMedia] = "Fotoğraflar, videolar ve belgeler GEDCOM ile birlikte bir GEDZIP dosyasına (.gdz) paketlenir. Bu normal bir zip arşividir. Kendiniz açmak için uzantıyı .zip yapın ve herhangi bir zip aracıyla çıkarın.",
        [KinnectStrings.Export.Start] = "Dışa aktar",
        [KinnectStrings.Export.Ready] = "Dosya hazır.",
        [KinnectStrings.Export.Download] = "İndir",
        [KinnectStrings.Export.Preparing] = "Dışa aktarma hazırlanıyor…",
        [KinnectStrings.Export.Writing] = "Dosya yazılıyor…",
        [KinnectStrings.Export.Failed] = "GEDCOM dışa aktarma başarısız oldu.",
        [KinnectStrings.Upload.Failed] = "Yükleme başarısız oldu.",
        [KinnectStrings.Upload.SearchPlace] = "Bir yer ara",
        [KinnectStrings.Upload.Place] = "Yer",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Açıklamaları göster",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Bu fotoğraftaki kişiler",
        [KinnectStrings.Lightbox.NobodyTagged] = "Henüz kimse etiketlenmedi.",
        [KinnectStrings.Lightbox.RemoveTag] = "Etiketi kaldır",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Etiketlemek için ad yazın...",
        [KinnectStrings.Lightbox.Annotations] = "Açıklamalar",
        [KinnectStrings.Lightbox.Rectangle] = "Dikdörtgen",
        [KinnectStrings.Lightbox.Polygon] = "Çokgen",
        [KinnectStrings.Lightbox.EditText] = "Metni düzenle",
        [KinnectStrings.Lightbox.DeleteSelected] = "Seçileni sil",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Açıklamaları kaydet",
        [KinnectStrings.Lightbox.ReadOnly] = "Salt okunur",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Önce bir açıklama seçin.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Açıklamalar kaydedildi.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Açıklamalar kaydedilmedi. Düzenleyiciyi kapatmak istediğinizden emin misiniz?",
        [KinnectStrings.Identity.SignIn] = "Oturum aç",
        [KinnectStrings.Identity.SignInHint] = "Devam etmek için Kinnect hesabınızı kullanın.",
        [KinnectStrings.Identity.RememberMe] = "Beni hatırla",
        [KinnectStrings.Identity.ForgotPassword] = "Parolanızı mı unuttunuz?",
        [KinnectStrings.Identity.RegisterNew] = "Yeni kullanıcı olarak kaydol",
        [KinnectStrings.Identity.ResendConfirmation] = "E-posta onayını yeniden gönder",
        [KinnectStrings.Identity.Locked] = "Bu hesap kilitli. Az önce kaydolduysanız, bir yöneticinin hâlâ onaylaması gerekir.",
        [KinnectStrings.Identity.InvalidLogin] = "Geçersiz oturum açma denemesi.",
        [KinnectStrings.Identity.Password] = "Parola",
        [KinnectStrings.Identity.Register] = "Kaydol",
        [KinnectStrings.Identity.RegisterHint] = "Kayıttan sonra, oturum açabilmeniz için hesabınız bir yönetici tarafından incelenecek.",
        [KinnectStrings.Identity.ConfirmPassword] = "Parolayı doğrula",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Zaten hesabınız var mı? Oturum açın",
        [KinnectStrings.Identity.PasswordLength] = "{0} en az {2} ve en fazla {1} karakter uzunluğunda olmalıdır.",
        [KinnectStrings.Identity.PasswordMismatch] = "Parola ve parola doğrulaması eşleşmiyor.",
        [KinnectStrings.Identity.EmailInvalid] = "{0} alanı geçerli bir e-posta adresi değil.",
        [KinnectStrings.Identity.Required] = "{0} alanı zorunludur.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Kayıt gönderildi",
        [KinnectStrings.Identity.RegistrationBody] = "Hesabınız oluşturuldu ve yönetici onayı bekliyor. Bir yönetici isteğinizi inceleyecek ve hesabınızı bir aile üyesi kaydına bağlayacak. Hesabınız onaylandığında oturum açabileceksiniz.",
        [KinnectStrings.Identity.GoToLogin] = "Oturum açmaya git",
        [KinnectStrings.Identity.SignOut] = "Oturumu kapat",
        [KinnectStrings.Identity.SignOutHint] = "Kinnect oturumunu kapatın ve giriş sayfasına dönün.",
        [KinnectStrings.Api.AlreadyLinked] = "Bu kişinin zaten bağlı bir hesabı var.",
        [KinnectStrings.Api.EmailRequired] = "E-posta adresi gerekli.",
        [KinnectStrings.Api.InviteFailed] = "Davet e-postası gönderilemedi. Lütfen SMTP ayarlarını kontrol edin.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "'{0}' dosya türüne izin verilmiyor. İzin verilen türler: {1}",
        [KinnectStrings.Api.FileTooLarge] = "Dosya boyutu izin verilen en büyük boyut olan {0} MB'yi aşıyor.",
        [KinnectStrings.Api.AdminOnlyImport] = "GEDCOM'u yalnızca bir yönetici içe aktarabilir.",
        [KinnectStrings.Api.ImportOnce] = "GEDCOM içe aktarma yalnızca ilk kurulumda bir kez kullanılabilir.",
        [KinnectStrings.Api.SelectGedcomFile] = "Lütfen içe aktarmak için bir GEDCOM dosyası seçin.",
        [KinnectStrings.Error.Title] = "Hata",
        [KinnectStrings.NotFound.Title] = "Bulunamadı",
        [KinnectStrings.AccessDenied.Title] = "Erişim reddedildi",
        [KinnectStrings.Me.Title] = "Profilim",
        [KinnectStrings.Messages.Title] = "İletiler",
    };
}
