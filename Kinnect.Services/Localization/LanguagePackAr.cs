using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Arabic text for service messages, GEDCOM warnings, and emails.</summary>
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
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "لا يمكن إضافة النفس كزوج أو زوجة.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "علاقة الزوجية موجودة بالفعل.",
        [KinnectServicesStrings.Person.NotFound] = "الشخص غير موجود.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "لا يوجد سجل شخص مرتبط بهذا المستخدم.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "حساب المستخدم هذا مرتبط بالفعل بشخص آخر.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "علاقة الزوجية غير موجودة.",
        [KinnectServicesStrings.Person.VersionNotFound] = "الإصدار غير موجود.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "تعذرت قراءة بيانات الإصدار.",
        [KinnectServicesStrings.Person.ChooseContactType] = "اختر نوع جهة الاتصال.",
        [KinnectServicesStrings.Person.ContactTooLong] = "يمكن أن تكون قيم جهة الاتصال بحد أقصى {0} حرفًا.",
        [KinnectServicesStrings.Person.TooManyContacts] = "يمكن أن يحتوي الملف الشخصي على {0} جهات اتصال كحد أقصى.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "أعطِ الرابط اسمًا.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "يمكن أن تكون أسماء الروابط بحد أقصى {0} حرفًا.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "تحتاج الروابط إلى عنوان http أو https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "يمكن أن يحتوي الملف الشخصي على {0} روابط كحد أقصى.",
        [KinnectServicesStrings.Chat.MessageRequired] = "محتوى الرسالة مطلوب.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "المستخدم المستلم غير موجود.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "اسم الغرفة مطلوب.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "توجد غرفة بهذا الاسم بالفعل.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "الغرفة غير موجودة.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "الرسالة غير موجودة.",
        [KinnectServicesStrings.Chat.UserNotFound] = "المستخدم غير موجود.",
        [KinnectServicesStrings.Backup.InvalidFile] = "ملف النسخ الاحتياطي غير صالح.",
        [KinnectServicesStrings.Backup.Unreadable] = "تعذرت قراءة ملف النسخ الاحتياطي أو تحليله.",
        [KinnectServicesStrings.Backup.Unsupported] = "ملف النسخ الاحتياطي غير مدعوم أو فارغ.",
        [KinnectServicesStrings.Backup.NoPeople] = "النسخة الاحتياطية لا تحتوي على أشخاص.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "فشلت الاستعادة. لم تُطبَّق أي تغييرات.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "اسم الملف مطلوب.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "اسم الملف غير صالح.",
        [KinnectServicesStrings.Backup.NotRecognized] = "ليس ملف نسخ احتياطي معروفًا.",
        [KinnectServicesStrings.Backup.InvalidPath] = "المسار غير صالح.",
        [KinnectServicesStrings.Backup.NotFound] = "ملف النسخ الاحتياطي غير موجود.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "هؤلاء الأشخاص ليسوا في Kinnect بعد.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "لا يحتوي الأرشيف على GEDCOM (.ged أو .gedcom) أو مستند GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "تعذرت قراءة الملف كـ GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "فشل استيراد GEDCOM: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: تم تخطي رابط الولادة إلى العائلة {1}. يمكن للشخص أن يكون له مجموعة واحدة فقط من والدي الولادة.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: تم تخطي الرابط إلى العائلة {1} لأن النسب '{2}' غير مدعوم. المدعوم هو الولادة والتبني والكفالة فقط.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: تم تخطي الرابط إلى العائلة {1} لأن تلك العائلة ليست في الملف.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: تم تخطي الرابط إلى العائلة {1} لأنه لا يوجد لها والدان في الملف.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: تم تخطي رابط {1} إلى العائلة {2}. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "تم تخطي \"{0}\": لا يتم استيراد الروابط إلى صفحات الويب وعناوين البريد الإلكتروني.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "تم تخطي \"{0}\": يشير إلى مجلد وليس ملفًا.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "لم يتم العثور على \"{0}\" في ملف zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "تم تخطي \"{0}\": الملف أكبر من {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "تم تخطي \"{0}\": تعذرت قراءة الملف.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "يشير GEDCOM إلى {0} ملف وسائط، لكن تم رفع .ged فقط. لاستيرادها، ارفع ملف .zip أو .gdz يحتوي على ملف GEDCOM ومجلدات الوسائط الخاصة به.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "هناك {0} تحذيرات وسائط إضافية غير معروضة.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "تحتاج مجموعة الوالدين إلى شخص واحد أو شخصين.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} يسرد الوالد نفسه مرتين.",
        [KinnectServicesStrings.Parents.OwnParent] = "لا يمكن أن يكون الشخص والد نفسه.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "سيجعل ذلك {0} سلفًا لنفسه.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "لا يمكن أن يولد {0} قبل {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "لا يمكن أن تكون تواريخ والدي {0} قبل ولادته.",
        [KinnectServicesStrings.Parents.ThatPerson] = "ذلك الشخص",
        [KinnectServicesStrings.Parents.Hidden] = "لا يمكن إضافة هؤلاء الوالدين.",
        [KinnectServicesStrings.Parents.ChooseType] = "اختر الولادة أو التبني أو الكفالة.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "تحتاج مجموعة الوالدين إلى أب أو أم أو كليهما.",
        [KinnectServicesStrings.Parents.PersonGone] = "ذلك الشخص لم يعد في العائلة.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "استخدم تاريخًا حقيقيًا، مثل 1987 أو 1987-06 أو 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} لديه بالفعل والدا ولادة.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} لديه بالفعل تلك المجموعة من الوالدين.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "يمكن للمسؤول أو الشخص نفسه فقط تقييد من يرى هؤلاء الوالدين.",
        [KinnectServicesStrings.Parents.Gone] = "أولئك الوالدان لم يعودا موجودين.",
        [KinnectServicesStrings.Event.NotFound] = "الحدث غير موجود.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "يمكن إضافة {0} مرة واحدة فقط.",
        [KinnectServicesStrings.Event.ChooseRelative] = "اختر قريبًا واحدًا على الأقل.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} يخص شخصًا واحدًا ولا يمكن نسخه.",
        [KinnectServicesStrings.Event.ChooseRelation] = "اختر زوجًا أو والدًا أو أخًا أو ابنًا.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "نوع الحدث هذا لا يُحفظ في الجدول الزمني.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "شخص الكاتب غير موجود.",
        [KinnectServicesStrings.Post.NotFound] = "المنشور غير موجود.",
        [KinnectServicesStrings.Settings.InvalidValue] = "قيمة غير صالحة.",
        [KinnectServicesStrings.Settings.NeedExtension] = "اسمح بامتداد ملف واحد على الأقل.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' ليس حجم فيديو يعرفه FFmpeg. جرّب Hd720 أو Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "هذا ليس عنوان بريد إلكتروني صالحًا.",
        [KinnectServicesStrings.Video.NotFound] = "الفيديو غير موجود.",
        [KinnectServicesStrings.Video.FileOpen] = "ملف الفيديو ما زال مفتوحًا في برنامج آخر، لذلك تعذر حذفه.",
        [KinnectServicesStrings.Photo.NotFound] = "الصورة غير موجودة.",
        [KinnectServicesStrings.Photo.LoadFailed] = "فشل تحميل الصورة التي تم إنشاؤها.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "تحتوي هذه الصورة على إحداثيات GPS من EXIF ولا يُسمح بتعديل الموقع.",
        [KinnectServicesStrings.Document.NotFound] = "المستند غير موجود.",
        [KinnectServicesStrings.Email.MentionedSubject] = "تمت الإشارة إليك على Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "لديك رسالة غير مقروءة على Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "لديك {0} رسائل غير مقروءة على Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "تمت الإشارة إليك على Kinnect ({0} رسالة غير مقروءة{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "لديك {0} رسالة غير مقروءة{1} بانتظارك على Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = " (جمع)",
        [KinnectServicesStrings.Email.Body] = "مرحبًا {0}،\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nسجّل الدخول للقراءة والرد.\r\n\r\n— فريق Kinnect",
    };
}
