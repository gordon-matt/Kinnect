using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Turkish text for service messages, GEDCOM warnings, and emails.</summary>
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
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Kendinizi eş olarak ekleyemezsiniz.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Eş ilişkisi zaten var.",
        [KinnectServicesStrings.Person.NotFound] = "Kişi bulunamadı.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Bu kullanıcıya bağlı bir kişi kaydı yok.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Bu kullanıcı hesabı zaten başka bir kişiye bağlı.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Eş ilişkisi bulunamadı.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Sürüm bulunamadı.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Sürüm verileri okunamadı.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Bir iletişim türü seçin.",
        [KinnectServicesStrings.Person.ContactTooLong] = "İletişim değerleri en fazla {0} karakter olabilir.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Bir profilde en fazla {0} iletişim olabilir.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Bağlantıya bir ad verin.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Bağlantı adları en fazla {0} karakter olabilir.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Bağlantılar http veya https adresi gerektirir.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Bir profilde en fazla {0} bağlantı olabilir.",
        [KinnectServicesStrings.Chat.MessageRequired] = "İleti içeriği gerekli.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Alıcı kullanıcı bulunamadı.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Oda adı gerekli.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Bu adda bir oda zaten var.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Oda bulunamadı.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "İleti bulunamadı.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Kullanıcı bulunamadı.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Geçersiz yedek dosyası.",
        [KinnectServicesStrings.Backup.Unreadable] = "Yedek dosyası okunamadı veya çözümlenemedi.",
        [KinnectServicesStrings.Backup.Unsupported] = "Desteklenmeyen veya boş yedek dosyası.",
        [KinnectServicesStrings.Backup.NoPeople] = "Yedekte hiç kişi yok.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Geri yükleme başarısız oldu. Hiçbir değişiklik uygulanmadı.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Dosya adı gerekli.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Geçersiz dosya adı.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Tanınan bir yedek dosyası değil.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Geçersiz yol.",
        [KinnectServicesStrings.Backup.NotFound] = "Yedek dosyası bulunamadı.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Bu kişiler henüz Kinnect'te değil.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "Arşivde bir GEDCOM (.ged veya .gedcom) ya da GEDCOM X belgesi yok.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Dosya GEDCOM olarak okunamadı.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "GEDCOM içe aktarma başarısız: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: {1} ailesine doğum bağlantısı atlandı. Bir kişinin yalnızca bir biyolojik ebeveyn kümesi olabilir.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: '{2}' soy türü desteklenmediği için {1} ailesine bağlantı atlandı. Yalnızca doğum, evlat edinme ve koruyucu aile desteklenir.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: {1} ailesi dosyada olmadığı için bu aileye bağlantı atlandı.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: {1} ailesinin dosyada ebeveyni olmadığı için bağlantı atlandı.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: {2} ailesine {1} bağlantısı atlandı. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "\"{0}\" atlandı: web sayfalarına ve e-posta adreslerine bağlantılar içe aktarılmaz.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "\"{0}\" atlandı: bir dosya değil, klasör adı.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" zip dosyasında bulunamadı.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "\"{0}\" atlandı: dosya {1} MB'den büyük.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "\"{0}\" atlandı: dosya okunamadı.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM {0} ortam dosyasına başvuruyor, ancak yalnızca .ged yüklendi. Bunları içe aktarmak için GEDCOM dosyasını ve ortam klasörlerini içeren bir .zip veya .gdz yükleyin.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} ortam uyarısı daha gösterilmedi.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Bir ebeveyn kümesi bir veya iki kişi gerektirir.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} aynı ebeveyni iki kez listeliyor.",
        [KinnectServicesStrings.Parents.OwnParent] = "Bir kişi kendi ebeveyni olamaz.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Bu, {0} kişisini kendi atası yapardı.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0}, {1} kişisinden önce doğamaz.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "{0} kişisinin ebeveynleri, doğumlarından önce tarihlenemez.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Bu kişi",
        [KinnectServicesStrings.Parents.Hidden] = "Bu ebeveynler eklenemez.",
        [KinnectServicesStrings.Parents.ChooseType] = "Doğum, evlat edinme veya koruyucu aile seçin.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Bir ebeveyn kümesi bir baba, bir anne veya her ikisini gerektirir.",
        [KinnectServicesStrings.Parents.PersonGone] = "Bu kişi artık ailede değil.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "1987, 1987-06 veya 1987-06-14 gibi gerçek bir tarih kullanın.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} zaten biyolojik ebeveynlere sahip.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} zaten bu ebeveyn kümesine sahip.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Bu ebeveynleri kimin göreceğini yalnızca bir yönetici veya kişinin kendisi sınırlayabilir.",
        [KinnectServicesStrings.Parents.Gone] = "Bu ebeveynler artık yok.",
        [KinnectServicesStrings.Event.NotFound] = "Olay bulunamadı.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} yalnızca bir kez eklenebilir.",
        [KinnectServicesStrings.Event.ChooseRelative] = "En az bir akraba seçin.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} tek bir kişiye aittir ve kopyalanamaz.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Bir eş, ebeveyn, kardeş veya çocuk seçin.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Bu olay türü zaman çizelgesinde saklanmaz.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Yazar kişi bulunamadı.",
        [KinnectServicesStrings.Post.NotFound] = "Gönderi bulunamadı.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Geçersiz değer.",
        [KinnectServicesStrings.Settings.NeedExtension] = "En az bir dosya uzantısına izin verin.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' FFmpeg'in bildiği bir video boyutu değil. Hd720 veya Hd1080 deneyin.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Bu geçerli bir e-posta adresi değil.",
        [KinnectServicesStrings.Video.NotFound] = "Video bulunamadı.",
        [KinnectServicesStrings.Video.FileOpen] = "Video dosyası hâlâ başka bir programda açık olduğu için kaldırılamadı.",
        [KinnectServicesStrings.Photo.NotFound] = "Fotoğraf bulunamadı.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Oluşturulan fotoğraf yüklenemedi.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Bu fotoğrafta EXIF kaynaklı GPS koordinatları var ve konum düzenlemesine izin verilmiyor.",
        [KinnectServicesStrings.Document.NotFound] = "Belge bulunamadı.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Kinnect'te sizden bahsedildi",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Kinnect'te okunmamış bir iletiniz var",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Kinnect'te {0} okunmamış iletiniz var",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Kinnect'te sizden bahsedildi ({0} okunmamış ileti{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Kinnect'te sizi bekleyen {0} okunmamış ileti{1} var.",
        [KinnectServicesStrings.Email.PluralS] = "ler",
        [KinnectServicesStrings.Email.Body] = "Merhaba {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nOkumak ve yanıtlamak için oturum açın.\r\n\r\n— Kinnect ekibi",
    };
}
