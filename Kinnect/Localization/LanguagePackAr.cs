using Localize;

namespace Kinnect.Localization;

/// <summary>Arabic text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "البحث عن أشخاص",
        [KinnectStrings.Shell.MyProfile] = "ملفي الشخصي",
        [KinnectStrings.Shell.Home] = "الرئيسية",
        [KinnectStrings.Shell.FamilyTree] = "شجرة العائلة",
        [KinnectStrings.Shell.Map] = "الخريطة",
        [KinnectStrings.Shell.Messages] = "الرسائل",
        [KinnectStrings.Shell.PersonBackups] = "نسخ الأشخاص الاحتياطية",
        [KinnectStrings.Shell.Settings] = "الإعدادات",
        [KinnectStrings.Shell.Logs] = "السجلات",
        [KinnectStrings.Shell.Jobs] = "المهام",
        [KinnectStrings.Shell.Users] = "المستخدمون",
        [KinnectStrings.Shell.Admin] = "الإدارة",
        [KinnectStrings.Common.Loading] = "جارٍ التحميل…",
        [KinnectStrings.Common.Save] = "حفظ",
        [KinnectStrings.Common.Cancel] = "إلغاء",
        [KinnectStrings.Common.Edit] = "تعديل",
        [KinnectStrings.Common.Delete] = "حذف",
        [KinnectStrings.Common.Close] = "إغلاق",
        [KinnectStrings.Common.Copy] = "نسخ",
        [KinnectStrings.Common.Post] = "نشر",
        [KinnectStrings.Common.Name] = "الاسم",
        [KinnectStrings.Common.Email] = "البريد الإلكتروني",
        [KinnectStrings.Common.Year] = "السنة",
        [KinnectStrings.Common.Month] = "الشهر",
        [KinnectStrings.Common.Day] = "اليوم",
        [KinnectStrings.Common.Title] = "العنوان",
        [KinnectStrings.Common.Description] = "الوصف",
        [KinnectStrings.Common.Place] = "المكان",
        [KinnectStrings.Common.Tags] = "الوسوم",
        [KinnectStrings.Common.Male] = "ذكر",
        [KinnectStrings.Common.Female] = "أنثى",
        [KinnectStrings.Common.Unknown] = "غير معروف",
        [KinnectStrings.Common.Sex] = "الجنس",
        [KinnectStrings.Common.GivenNames] = "الأسماء الشخصية",
        [KinnectStrings.Common.FamilyName] = "اسم العائلة",
        [KinnectStrings.Common.DateUnknown] = "التاريخ غير معروف",
        [KinnectStrings.Common.NoMatches] = "لا توجد نتائج.",
        [KinnectStrings.Common.Actions] = "الإجراءات",
        [KinnectStrings.Common.Upload] = "رفع",
        [KinnectStrings.Common.Photo] = "صورة",
        [KinnectStrings.Common.Video] = "فيديو",
        [KinnectStrings.Common.Document] = "مستند",
        [KinnectStrings.Common.People] = "الأشخاص",
        [KinnectStrings.Common.Events] = "الأحداث",
        [KinnectStrings.Common.Photos] = "الصور",
        [KinnectStrings.Common.Videos] = "الفيديوهات",
        [KinnectStrings.Common.Documents] = "المستندات",
        [KinnectStrings.Common.Notes] = "الملاحظات",
        [KinnectStrings.Common.Contacts] = "جهات الاتصال",
        [KinnectStrings.Home.Title] = "الرئيسية",
        [KinnectStrings.Home.NotLinked] = "حسابك غير مرتبط بشخص بعد.",
        [KinnectStrings.Home.GetStarted] = "ابدأ",
        [KinnectStrings.Home.LoadingFeed] = "جارٍ تحميل الموجز…",
        [KinnectStrings.Home.SharePlaceholder] = "شارك شيئًا مع العائلة",
        [KinnectStrings.Home.EmptyTitle] = "لا يوجد شيء هنا بعد",
        [KinnectStrings.Home.EmptyDescription] = "ستظهر هنا منشورات العائلة وصورها وفيديوهاتها.",
        [KinnectStrings.People.Title] = "الأشخاص",
        [KinnectStrings.People.Searching] = "جارٍ البحث…",
        [KinnectStrings.People.NoOneMatches] = "لا أحد يطابق",
        [KinnectStrings.People.TryDifferentName] = "جرّب اسمًا مختلفًا.",
        [KinnectStrings.People.Deceased] = "متوفى",
        [KinnectStrings.Tree.Title] = "شجرة العائلة",
        [KinnectStrings.Tree.People] = "الأشخاص",
        [KinnectStrings.Tree.ExportGedcom] = "تصدير GEDCOM",
        [KinnectStrings.Tree.FindMe] = "اعثر عليّ",
        [KinnectStrings.Tree.Loading] = "جارٍ تحميل العائلة…",
        [KinnectStrings.Tree.ViewProfile] = "عرض الملف الشخصي",
        [KinnectStrings.Tree.NotLinked] = "غير مرتبط بأي شخص",
        [KinnectStrings.Map.Title] = "الخريطة",
        [KinnectStrings.Map.EmptyTitle] = "لا توجد أماكن بعد",
        [KinnectStrings.Map.EmptyDescription] = "أضف موقعًا في ملف شخصي وسيظهر هنا.",
        [KinnectStrings.Map.EventTitle] = "خريطة الأحداث",
        [KinnectStrings.Map.EventDescription] = "الأحداث المؤرخة متصلة من الأقدم إلى الأحدث.",
        [KinnectStrings.Map.NoEventPlaces] = "لا توجد أماكن أحداث",
        [KinnectStrings.Map.EventsNeedLocation] = "ستظهر الأحداث ذات الموقع على هذه الخريطة.",
        [KinnectStrings.Map.WithoutLocation] = "{0} بلا موقع",
        [KinnectStrings.Map.EventsSuffix] = "{0} — الأحداث",
        [KinnectStrings.Map.PhotoTitle] = "خريطة الصور",
        [KinnectStrings.Map.NoPhotoPlaces] = "لا توجد أماكن صور",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "ستظهر الصور ذات الإحداثيات على هذه الخريطة.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — الصور",
        [KinnectStrings.Map.OnePhotoNoLocation] = "صورة واحدة بلا موقع.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} صور بلا موقع.",
        [KinnectStrings.Onboarding.Title] = "مرحبًا",
        [KinnectStrings.Onboarding.Welcome] = "مرحبًا بك في Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "هذا أنا",
        [KinnectStrings.Onboarding.CreateProfile] = "إنشاء ملفي الشخصي",
        [KinnectStrings.Onboarding.WhichPerson] = "أي شخص أنت؟",
        [KinnectStrings.Onboarding.AlreadyInTree] = "أنا موجود بالفعل في الشجرة",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "تم استيراد هذه الشجرة، لذلك يجب أن يكون حسابك أحد هؤلاء الأشخاص.",
        [KinnectStrings.Onboarding.SearchByName] = "البحث بالاسم",
        [KinnectStrings.Onboarding.NoOneMatches] = "لا أحد يطابق ذلك البحث.",
        [KinnectStrings.Onboarding.ImportGedcom] = "استيراد GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "استورد شجرتك الحالية ثم اختر اسمك. يمكن القيام بذلك مرة واحدة فقط.",
        [KinnectStrings.Onboarding.ImportFormats] = "يمكن أن تكون GEDCOM 5.5 و5.5.1 و5.5.5 و7.0 ملف .ged أو .gedcom. يمكن أن يتضمن .zip أو .gdz (GEDZIP) الصور بجانبه. يُقبل GEDCOM X كـ JSON أو XML أو ملف zip للمستند ووسائطه. ملف JSON أو XML وحده لا يتضمن الصور. ملف .gdz هو أرشيف zip؛ أعد تسميته إلى .zip إذا أردت فكّه بنفسك.",
        [KinnectStrings.Onboarding.ImportButton] = "استيراد GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "ملخص الاستيراد",
        [KinnectStrings.Onboarding.PhotosNotFound] = "الصور غير موجودة",
        [KinnectStrings.Onboarding.MediaSkipped] = "تم تخطي الوسائط",
        [KinnectStrings.Onboarding.ChooseFromImported] = "اختر اسمك من الشجرة المستوردة.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "أدخل أسماءك الشخصية.",
        [KinnectStrings.Onboarding.CannotLink] = "لا يمكن ربط ذلك الشخص.",
        [KinnectStrings.Onboarding.ImportComplete] = "اكتمل الاستيراد.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "اكتمل الاستيراد. اختر اسمك.",
        [KinnectStrings.Profile.Title] = "الملف الشخصي",
        [KinnectStrings.Profile.NotFound] = "الشخص غير موجود",
        [KinnectStrings.Profile.ViewOnTree] = "العرض على الشجرة",
        [KinnectStrings.Profile.EventMap] = "خريطة الأحداث",
        [KinnectStrings.Profile.PhotoMap] = "خريطة الصور",
        [KinnectStrings.Profile.About] = "نبذة",
        [KinnectStrings.Profile.Posts] = "المنشورات",
        [KinnectStrings.Profile.Timeline] = "الجدول الزمني",
        [KinnectStrings.Profile.NamePrefix] = "البادئة",
        [KinnectStrings.Profile.Suffix] = "اللاحقة",
        [KinnectStrings.Profile.FamilyNameFirst] = "اسم العائلة يأتي أولًا",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "للأسماء المكتوبة باسم العائلة أولًا، مثل Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "الكنية",
        [KinnectStrings.Profile.Occupation] = "المهنة",
        [KinnectStrings.Profile.Education] = "التعليم",
        [KinnectStrings.Profile.Religion] = "الديانة",
        [KinnectStrings.Profile.Deceased] = "متوفى",
        [KinnectStrings.Profile.Links] = "الروابط",
        [KinnectStrings.Profile.UserAccount] = "حساب المستخدم",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "لا توجد حسابات غير مرتبطة.",
        [KinnectStrings.Profile.SelectUser] = "اختر مستخدمًا",
        [KinnectStrings.Profile.LinkUser] = "ربط المستخدم",
        [KinnectStrings.Profile.ThisIsNotMe] = "هذا لست أنا",
        [KinnectStrings.Profile.UnlinkUser] = "إلغاء ربط المستخدم",
        [KinnectStrings.Profile.ProfilePicture] = "صورة الملف الشخصي",
        [KinnectStrings.Profile.UploadPicture] = "رفع صورة",
        [KinnectStrings.Profile.ContactInfo] = "معلومات الاتصال",
        [KinnectStrings.Profile.Location] = "الموقع",
        [KinnectStrings.Profile.AddLink] = "إضافة رابط",
        [KinnectStrings.Profile.RemoveLink] = "إزالة الرابط",
        [KinnectStrings.Profile.AddContact] = "إضافة جهة اتصال",
        [KinnectStrings.Profile.ContactPlaceholder] = "عنوان أو رقم أو URL",
        [KinnectStrings.Profile.MoveUp] = "نقل لأعلى",
        [KinnectStrings.Profile.MoveDown] = "نقل لأسفل",
        [KinnectStrings.Profile.RemoveContact] = "إزالة جهة الاتصال",
        [KinnectStrings.Profile.WritePost] = "كتابة منشور",
        [KinnectStrings.Profile.EditEvent] = "تعديل الحدث",
        [KinnectStrings.Profile.CopyToRelatives] = "نسخ إلى الأقارب",
        [KinnectStrings.Profile.DeleteEvent] = "حذف الحدث",
        [KinnectStrings.Profile.AddEvent] = "إضافة حدث",
        [KinnectStrings.Profile.PlaceSearch] = "البحث عن مكان",
        [KinnectStrings.Profile.SearchMedia] = "البحث في العنوان أو الوصف أو الوسم",
        [KinnectStrings.Profile.Anyone] = "أي شخص",
        [KinnectStrings.Profile.LocationFromPhoto] = "الموقع مأخوذ من الصورة ويبقى {0}، {1}.",
        [KinnectStrings.Profile.LocationValue] = "الموقع: {0}، {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "التطبيق على الأقارب؟",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "التطبيق على الأقارب؟",
        [KinnectStrings.Profile.AddPhoto] = "إضافة صورة",
        [KinnectStrings.Profile.UploadPhoto] = "رفع صورة",
        [KinnectStrings.Profile.EditPhoto] = "تعديل الصورة",
        [KinnectStrings.Profile.CommaSeparated] = "مفصولة بفواصل",
        [KinnectStrings.Profile.PhotoPlace] = "مكان الصورة",
        [KinnectStrings.Profile.LinkedEvents] = "الأحداث المرتبطة",
        [KinnectStrings.Profile.AddVideo] = "إضافة فيديو",
        [KinnectStrings.Profile.UploadVideo] = "رفع فيديو",
        [KinnectStrings.Profile.EditVideo] = "تعديل الفيديو",
        [KinnectStrings.Profile.Processing] = "جارٍ المعالجة…",
        [KinnectStrings.Profile.AddDocument] = "إضافة مستند",
        [KinnectStrings.Profile.TagsCommaSeparated] = "الوسوم، مفصولة بفواصل",
        [KinnectStrings.Profile.UploadDocument] = "رفع مستند",
        [KinnectStrings.Profile.EditDocument] = "تعديل المستند",
        [KinnectStrings.Profile.KnownAs] = "معروف باسم {0}",
        [KinnectStrings.Profile.ToPerson] = "إلى {0}",
        [KinnectStrings.Profile.FromPerson] = "من {0}",
        [KinnectStrings.Profile.Parents] = "الوالدان",
        [KinnectStrings.Profile.NoParents] = "لا يوجد والدان مسجلان.",
        [KinnectStrings.Profile.Primary] = "أساسي",
        [KinnectStrings.Profile.WhoCanSeeThis] = "من يمكنه رؤية هذا",
        [KinnectStrings.Profile.OpenInTree] = "الفتح في شجرة العائلة",
        [KinnectStrings.Profile.FamilyMember] = "فرد من العائلة",
        [KinnectStrings.Profile.VisibilitySaved] = "تم حفظ من يمكنه رؤية هؤلاء الوالدين.",
        [KinnectStrings.Profile.SpouseRelationships] = "علاقات الزوجية",
        [KinnectStrings.Profile.SpouseEditHint] = "حدّد المربعات أدناه لتسجيل تفاصيل الخطوبة أو الزواج أو الطلاق لكل زوجين.",
        [KinnectStrings.Profile.NoSpouseLinks] = "لا توجد روابط زوجية مسجلة.",
        [KinnectStrings.Profile.AddEngagement] = "إضافة خطوبة",
        [KinnectStrings.Profile.AddMarriage] = "إضافة زواج",
        [KinnectStrings.Profile.AddDivorce] = "إضافة طلاق",
        [KinnectStrings.Profile.SaveDates] = "حفظ التواريخ",
        [KinnectStrings.Profile.Engaged] = "مخطوبان: {0}",
        [KinnectStrings.Profile.Married] = "متزوجان: {0}",
        [KinnectStrings.Profile.Divorced] = "مطلّقان: {0}",
        [KinnectStrings.Profile.Annotate] = "تعليق توضيحي",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "هل تريد أيضًا إظهار اسم العائلة أولًا للأسلاف والأحفاد المباشرين الذين اسم عائلتهم '{0}'؟",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "هل تريد أيضًا إظهار الأسماء الشخصية أولًا للأسلاف والأحفاد المباشرين الذين اسم عائلتهم '{0}'؟",
        [KinnectStrings.Profile.Saved] = "تم الحفظ.",
        [KinnectStrings.Profile.PhotoSaved] = "تم حفظ الصورة.",
        [KinnectStrings.Profile.VideoSaved] = "تم حفظ الفيديو.",
        [KinnectStrings.Profile.DocumentSaved] = "تم حفظ المستند.",
        [KinnectStrings.Profile.PictureSaved] = "تم حفظ الصورة الشخصية.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "تم حفظ تواريخ الزوجية.",
        [KinnectStrings.Profile.EventSaved] = "تم حفظ الحدث.",
        [KinnectStrings.Profile.EventAdded] = "تمت إضافة الحدث.",
        [KinnectStrings.Profile.DeleteNamed] = "حذف {0}؟",
        [KinnectStrings.Profile.PhotoDeleted] = "تم حذف الصورة.",
        [KinnectStrings.Profile.VideoDeleted] = "تم حذف الفيديو.",
        [KinnectStrings.Profile.DocumentDeleted] = "تم حذف المستند.",
        [KinnectStrings.Profile.ThisEvent] = "هذا الحدث",
        [KinnectStrings.Profile.EventDeleted] = "تم حذف الحدث.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "أولئك الأقارب لديهم هذا الحدث بالفعل.",
        [KinnectStrings.Profile.CopiedToOne] = "تم النسخ إلى قريب واحد.",
        [KinnectStrings.Profile.CopiedToMany] = "تم النسخ إلى {0} أقارب.",
        [KinnectStrings.Profile.SelectUserToLink] = "اختر مستخدمًا للربط.",
        [KinnectStrings.Profile.AccountLinked] = "تم ربط الحساب.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "تم إلغاء ربط الحساب. اختر الشخص الصحيح.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "تم إلغاء ربط الحساب وقفله.",
        [KinnectStrings.Profile.Event] = "حدث",
        [KinnectStrings.AdminUsers.Title] = "المستخدمون",
        [KinnectStrings.AdminUsers.Role] = "الدور",
        [KinnectStrings.AdminUsers.Person] = "الشخص",
        [KinnectStrings.AdminUsers.Unlink] = "إلغاء الربط",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "لا يوجد أشخاص غير مرتبطين",
        [KinnectStrings.AdminUsers.SelectPerson] = "اختر شخصًا",
        [KinnectStrings.AdminUsers.Link] = "ربط",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "اربط شخصًا قبل الموافقة",
        [KinnectStrings.AdminUsers.Approve] = "موافقة",
        [KinnectStrings.AdminUsers.Lock] = "قفل",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "اختر شخصًا للربط.",
        [KinnectStrings.AdminUsers.AccountLinked] = "تم ربط الحساب.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "تم إلغاء ربط الحساب. اختر الشخص الصحيح.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "تم إلغاء ربط الحساب وقفله.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "اربط هذا الحساب بشخص قبل الموافقة عليه.",
        [KinnectStrings.AdminBackups.Title] = "نسخ الأشخاص الاحتياطية",
        [KinnectStrings.AdminBackups.BackUpNow] = "انسخ احتياطيًا الآن",
        [KinnectStrings.AdminBackups.EmptyTitle] = "لا توجد نسخ احتياطية بعد",
        [KinnectStrings.AdminBackups.EmptyDescription] = "تكتب المهمة الأسبوعية نسخة هنا، أو يمكنك إنشاء واحدة الآن.",
        [KinnectStrings.AdminBackups.Restore] = "استعادة",
        [KinnectStrings.AdminBackups.Written] = "تمت كتابة النسخة الاحتياطية.",
        [KinnectStrings.AdminBackups.Restored] = "تمت الاستعادة.",
        [KinnectStrings.AdminBackups.Deleted] = "تم حذف النسخة الاحتياطية.",
        [KinnectStrings.AdminSettings.Title] = "الإعدادات",
        [KinnectStrings.AdminSettings.Intro] = "يقرأ Kinnect هذه القيم من قاعدة البيانات. إذا لم يُحفظ قسم من قبل، تُستورد القيم من appsettings.json أو بيئة docker compose في أول مرة تُحتاج فيها، وبعد ذلك تكون الأولوية لقاعدة البيانات.",
        [KinnectStrings.AdminSettings.Images] = "الصور",
        [KinnectStrings.AdminSettings.Documents] = "المستندات",
        [KinnectStrings.AdminSettings.Videos] = "الفيديوهات",
        [KinnectStrings.AdminSettings.Email] = "البريد الإلكتروني",
        [KinnectStrings.AdminSettings.FamilyTree] = "شجرة العائلة",
        [KinnectStrings.AdminSettings.Backups] = "النسخ الاحتياطية",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "تصغير الصور عند رفعها",
        [KinnectStrings.AdminSettings.MaxWidth] = "أقصى عرض (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "أقصى ارتفاع (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "جودة JPEG (من 1 إلى 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "عرض الصورة المصغرة (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "ارتفاع الصورة المصغرة (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "جودة الصورة المصغرة (من 1 إلى 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "حفظ إعدادات الصور",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "امتدادات الملفات المسموح بها",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "مفصولة بفواصل مع النقطة البادئة، مثل .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "أكبر رفع (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "تصغير الصور المرفوعة (تُترك ملفات PDF كما هي)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "حفظ إعدادات المستندات",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "مجلد أدوات FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "المجلد الذي يحتوي على ffmpeg وffprobe. اتركه فارغًا للبحث في الأماكن المعتادة ثم تنزيل نسخة.",
        [KinnectStrings.AdminSettings.CompressVideos] = "ضغط الفيديوهات بعد رفعها",
        [KinnectStrings.AdminSettings.MaximumSize] = "أقصى حجم",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "الفيديوهات التي هي أصلًا ضمن هذا الحجم تبقى كما هي. يُدار الفيديو الجانبي ليصبح قائمًا ويُحتفظ به عندما لا يكون الملف الجديد أكبر بكثير. تُصغَّر الفيديوهات الأكبر لتناسب الحجم، ويُهمل الناتج إذا لم يكن أصغر من الأصل.",
        [KinnectStrings.AdminSettings.Crf] = "الجودة (CRF، من 0 إلى 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "كلما انخفض الرقم زادت الجودة وكبر الملف. من 18 إلى 28 مناسب.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "معدل بت الصوت (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "حفظ إعدادات الفيديو",
        [KinnectStrings.AdminSettings.SmtpHost] = "مضيف SMTP",
        [KinnectStrings.AdminSettings.Port] = "المنفذ",
        [KinnectStrings.AdminSettings.UseSsl] = "استخدام SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "اسم المستخدم",
        [KinnectStrings.AdminSettings.Password] = "كلمة المرور",
        [KinnectStrings.AdminSettings.PasswordSaved] = "محفوظة. اكتب لاستبدالها.",
        [KinnectStrings.AdminSettings.RemovePassword] = "إزالة كلمة المرور المحفوظة",
        [KinnectStrings.AdminSettings.FromAddress] = "عنوان المرسل",
        [KinnectStrings.AdminSettings.FromName] = "اسم المرسل",
        [KinnectStrings.AdminSettings.PasswordHint] = "تُحفظ كلمة المرور في قاعدة البيانات كما كُتبت ولا تُعرض هنا مرة أخرى.",
        [KinnectStrings.AdminSettings.EmailOff] = "البريد الإلكتروني متوقف حتى يُحفظ مضيف وعنوان مرسل.",
        [KinnectStrings.AdminSettings.SaveEmail] = "حفظ إعدادات البريد الإلكتروني",
        [KinnectStrings.AdminSettings.MaxGenerations] = "أكثر الأجيال للعرض (من 1 إلى {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "ينطبق على الأسلاف والأحفاد. لا يزال كل شخص يختار رقمه حتى هذا الحد.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "إظهار أسماء العائلة بأحرف كبيرة",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "يُستخدم في الشجرة والملفات الشخصية والرسائل وبقية Kinnect. تبقى الأسماء كما كُتبت في قاعدة البيانات، ويعرضها الملف الشخصي أثناء التعديل بهذه الطريقة.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "ترتيب الاسم الافتراضي",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "الأسماء الشخصية أولًا",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "اسم العائلة أولًا",
        [KinnectStrings.AdminSettings.NameOrderHint] = "يُستخدم للأشخاص المضافين بعد حفظ هذا، بما في ذلك استيراد GEDCOM. لا يزال كل ملف شخصي يختار ترتيبه.",
        [KinnectStrings.AdminSettings.SaveTree] = "حفظ إعدادات الشجرة",
        [KinnectStrings.AdminSettings.KeepCount] = "نسخ الأشخاص الاحتياطية للاحتفاظ بها (من 0 إلى 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "تُحفظ أحدث الملفات. الصفر يحتفظ بكل النسخ الاحتياطية. النسخ الأسبوعي و«انسخ احتياطيًا الآن» يحذفان الملفات الأقدم قبل كتابة ملف جديد.",
        [KinnectStrings.AdminSettings.SaveBackups] = "حفظ إعدادات النسخ الاحتياطي",
        [KinnectStrings.AdminSettings.ImagesSaved] = "تم حفظ إعدادات الصور.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "تم حفظ إعدادات المستندات.",
        [KinnectStrings.AdminSettings.VideosSaved] = "تم حفظ إعدادات الفيديو.",
        [KinnectStrings.AdminSettings.EmailSaved] = "تم حفظ إعدادات البريد الإلكتروني.",
        [KinnectStrings.AdminSettings.TreeSaved] = "تم حفظ إعدادات الشجرة.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "تم حفظ إعدادات النسخ الاحتياطي.",
        [KinnectStrings.Export.Title] = "تصدير GEDCOM",
        [KinnectStrings.Export.Hint] = "تُحدَّث الأجزاء المحددة من Kinnect. يبقى كل شيء آخر في الملف المستورد، بما في ذلك الوسوم التي لا يستخدمها Kinnect.",
        [KinnectStrings.Export.Format] = "التنسيق",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X تحويل للشجرة. لا تُنسخ إليه الوسوم التي لا يستخدمها Kinnect.",
        [KinnectStrings.Export.NamesAndSex] = "الأسماء والجنس",
        [KinnectStrings.Export.Families] = "العائلات",
        [KinnectStrings.Export.IncludePrivate] = "تضمين روابط الوالدين الخاصة",
        [KinnectStrings.Export.IncludePrivateHint] = "الوالدان اللذان يراهما المسؤولون فقط أو الطفل فقط. يُستبعدان ما لم تحدد هذا.",
        [KinnectStrings.Export.GedcomXMedia] = "تُحزم الصور والفيديوهات والمستندات مع مستند GEDCOM X في ملف zip.",
        [KinnectStrings.Export.GedzipMedia] = "تُحزم الصور والفيديوهات والمستندات مع GEDCOM في ملف GEDZIP (.gdz). هذا أرشيف zip عادي. لفتحه بنفسك، غيّر الامتداد إلى .zip وفكّه بأي أداة zip.",
        [KinnectStrings.Export.Start] = "تصدير",
        [KinnectStrings.Export.Ready] = "الملف جاهز.",
        [KinnectStrings.Export.Download] = "تنزيل",
        [KinnectStrings.Export.Preparing] = "جارٍ تجهيز التصدير…",
        [KinnectStrings.Export.Writing] = "جارٍ كتابة الملف…",
        [KinnectStrings.Export.Failed] = "فشل تصدير GEDCOM.",
        [KinnectStrings.Upload.Failed] = "فشل الرفع.",
        [KinnectStrings.Upload.SearchPlace] = "البحث عن مكان",
        [KinnectStrings.Upload.Place] = "المكان",
        [KinnectStrings.Lightbox.ShowAnnotations] = "إظهار التعليقات التوضيحية",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "الأشخاص في هذه الصورة",
        [KinnectStrings.Lightbox.NobodyTagged] = "لم يُوسم أحد بعد.",
        [KinnectStrings.Lightbox.RemoveTag] = "إزالة الوسم",
        [KinnectStrings.Lightbox.TagPlaceholder] = "اكتب اسمًا للوسم...",
        [KinnectStrings.Lightbox.Annotations] = "التعليقات التوضيحية",
        [KinnectStrings.Lightbox.Rectangle] = "مستطيل",
        [KinnectStrings.Lightbox.Polygon] = "مضلع",
        [KinnectStrings.Lightbox.EditText] = "تعديل النص",
        [KinnectStrings.Lightbox.DeleteSelected] = "حذف المحدد",
        [KinnectStrings.Lightbox.SaveAnnotations] = "حفظ التعليقات التوضيحية",
        [KinnectStrings.Lightbox.ReadOnly] = "للقراءة فقط",
        [KinnectStrings.Lightbox.SelectAnnotation] = "اختر تعليقًا توضيحيًا أولًا.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "تم حفظ التعليقات التوضيحية.",
        [KinnectStrings.Lightbox.UnsavedClose] = "لم تُحفظ التعليقات التوضيحية. هل أنت متأكد أنك تريد إغلاق المحرر؟",
        [KinnectStrings.Identity.SignIn] = "تسجيل الدخول",
        [KinnectStrings.Identity.SignInHint] = "استخدم حساب Kinnect للمتابعة.",
        [KinnectStrings.Identity.RememberMe] = "تذكرني",
        [KinnectStrings.Identity.ForgotPassword] = "هل نسيت كلمة المرور؟",
        [KinnectStrings.Identity.RegisterNew] = "التسجيل كمستخدم جديد",
        [KinnectStrings.Identity.ResendConfirmation] = "إعادة إرسال تأكيد البريد الإلكتروني",
        [KinnectStrings.Identity.Locked] = "هذا الحساب مقفل. إذا كنت قد سجلت للتو، فما زال المسؤول بحاجة إلى الموافقة عليه.",
        [KinnectStrings.Identity.InvalidLogin] = "محاولة تسجيل دخول غير صالحة.",
        [KinnectStrings.Identity.Password] = "كلمة المرور",
        [KinnectStrings.Identity.Register] = "تسجيل",
        [KinnectStrings.Identity.RegisterHint] = "بعد التسجيل، سيراجع المسؤول حسابك قبل أن تتمكن من تسجيل الدخول.",
        [KinnectStrings.Identity.ConfirmPassword] = "تأكيد كلمة المرور",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "لديك حساب بالفعل؟ سجّل الدخول",
        [KinnectStrings.Identity.PasswordLength] = "يجب أن يكون {0} بطول {2} أحرف على الأقل و{1} أحرف كحد أقصى.",
        [KinnectStrings.Identity.PasswordMismatch] = "كلمة المرور وتأكيدها غير متطابقتين.",
        [KinnectStrings.Identity.EmailInvalid] = "الحقل {0} ليس عنوان بريد إلكتروني صالحًا.",
        [KinnectStrings.Identity.Required] = "الحقل {0} مطلوب.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "تم إرسال التسجيل",
        [KinnectStrings.Identity.RegistrationBody] = "تم إنشاء حسابك وهو بانتظار موافقة المسؤول. سيراجع المسؤول طلبك ويربط حسابك بسجل فرد من العائلة. ستتمكن من تسجيل الدخول بعد الموافقة على حسابك.",
        [KinnectStrings.Identity.GoToLogin] = "الانتقال إلى تسجيل الدخول",
        [KinnectStrings.Identity.SignOut] = "تسجيل الخروج",
        [KinnectStrings.Identity.SignOutHint] = "سجّل الخروج من Kinnect وعد إلى صفحة تسجيل الدخول.",
        [KinnectStrings.Api.AlreadyLinked] = "هذا الشخص لديه حساب مرتبط بالفعل.",
        [KinnectStrings.Api.EmailRequired] = "عنوان البريد الإلكتروني مطلوب.",
        [KinnectStrings.Api.InviteFailed] = "فشل إرسال رسالة الدعوة. يرجى التحقق من إعدادات SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "نوع الملف '{0}' غير مسموح. الأنواع المسموح بها: {1}",
        [KinnectStrings.Api.FileTooLarge] = "حجم الملف يتجاوز الحد الأقصى المسموح به وهو {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "يمكن للمسؤول فقط استيراد GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "استيراد GEDCOM متاح مرة واحدة فقط أثناء الإعداد لأول مرة.",
        [KinnectStrings.Api.SelectGedcomFile] = "يرجى اختيار ملف GEDCOM للاستيراد.",
        [KinnectStrings.Error.Title] = "خطأ",
        [KinnectStrings.NotFound.Title] = "غير موجود",
        [KinnectStrings.AccessDenied.Title] = "تم رفض الوصول",
        [KinnectStrings.Me.Title] = "ملفي الشخصي",
        [KinnectStrings.Messages.Title] = "الرسائل",
    };
}
