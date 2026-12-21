using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Hebrew text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "לא ניתן להוסיף את עצמך כבן או בת זוג.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "קשר הזוגיות כבר קיים.",
        [KinnectServicesStrings.Person.NotFound] = "האדם לא נמצא.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "אין רשומת אדם המקושרת למשתמש זה.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "חשבון משתמש זה כבר מקושר לאדם אחר.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "קשר הזוגיות לא נמצא.",
        [KinnectServicesStrings.Person.VersionNotFound] = "הגרסה לא נמצאה.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "קריאת נתוני הגרסה נכשלה.",
        [KinnectServicesStrings.Person.ChooseContactType] = "בחרו סוג איש קשר.",
        [KinnectServicesStrings.Person.ContactTooLong] = "ערכי איש קשר יכולים להיות באורך של עד {0} תווים.",
        [KinnectServicesStrings.Person.TooManyContacts] = "בפרופיל יכולים להיות לכל היותר {0} אנשי קשר.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "תנו לקישור שם.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "שמות קישורים יכולים להיות באורך של עד {0} תווים.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "קישורים צריכים כתובת http או https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "בפרופיל יכולים להיות לכל היותר {0} קישורים.",
        [KinnectServicesStrings.Chat.MessageRequired] = "נדרש תוכן הודעה.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "משתמש הנמען לא נמצא.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "נדרש שם חדר.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "כבר קיים חדר בשם זה.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "החדר לא נמצא.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "ההודעה לא נמצאה.",
        [KinnectServicesStrings.Chat.UserNotFound] = "המשתמש לא נמצא.",
        [KinnectServicesStrings.Backup.InvalidFile] = "קובץ הגיבוי אינו תקין.",
        [KinnectServicesStrings.Backup.Unreadable] = "לא ניתן לקרוא או לנתח את קובץ הגיבוי.",
        [KinnectServicesStrings.Backup.Unsupported] = "קובץ הגיבוי אינו נתמך או ריק.",
        [KinnectServicesStrings.Backup.NoPeople] = "הגיבוי אינו מכיל אנשים.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "השחזור נכשל. לא הוחלו שינויים.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "נדרש שם קובץ.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "שם הקובץ אינו תקין.",
        [KinnectServicesStrings.Backup.NotRecognized] = "זה אינו קובץ גיבוי מוכר.",
        [KinnectServicesStrings.Backup.InvalidPath] = "הנתיב אינו תקין.",
        [KinnectServicesStrings.Backup.NotFound] = "קובץ הגיבוי לא נמצא.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "האנשים האלה עדיין אינם ב-Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "הארכיון אינו מכיל GEDCOM (.ged או .gedcom) או מסמך GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "לא ניתן לקרוא את הקובץ כ-GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "ייבוא GEDCOM נכשל: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: דילגנו על קישור הלידה למשפחה {1}. לאדם יכולה להיות רק קבוצת הורי לידה אחת.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: דילגנו על הקישור למשפחה {1} כי הייחוס '{2}' אינו נתמך. נתמכים רק לידה, אימוץ ואומנה.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: דילגנו על הקישור למשפחה {1} כי המשפחה אינה בקובץ.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: דילגנו על הקישור למשפחה {1} כי אין לה הורים בקובץ.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: דילגנו על קישור {1} למשפחה {2}. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "דילגנו על \"{0}\": קישורים לדפי אינטרנט ולכתובות דוא\"ל אינם מיובאים.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "דילגנו על \"{0}\": הוא מציין תיקייה ולא קובץ.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" לא נמצא בקובץ ה-zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "דילגנו על \"{0}\": הקובץ גדול מ-{1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "דילגנו על \"{0}\": לא ניתן לקרוא את הקובץ.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "ה-GEDCOM מפנה אל {0} קובצי מדיה, אבל הועלה רק ה-.ged. כדי לייבא אותם, העלו .zip או .gdz שמכיל את קובץ ה-GEDCOM ואת תיקיות המדיה שלו.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "יש עוד {0} אזהרות מדיה שלא הוצגו.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "לקבוצת הורים נדרשים אדם אחד או שניים.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} מציג את אותו הורה פעמיים.",
        [KinnectServicesStrings.Parents.OwnParent] = "אדם אינו יכול להיות ההורה של עצמו.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "זה יהפוך את {0} לאב הקדמון של עצמו.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} אינו יכול להיוולד לפני {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "תאריכי ההורים של {0} אינם יכולים להיות לפני לידתו.",
        [KinnectServicesStrings.Parents.ThatPerson] = "האדם הזה",
        [KinnectServicesStrings.Parents.Hidden] = "לא ניתן להוסיף את ההורים האלה.",
        [KinnectServicesStrings.Parents.ChooseType] = "בחרו לידה, אימוץ או אומנה.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "לקבוצת הורים נדרשים אב, אם או שניהם.",
        [KinnectServicesStrings.Parents.PersonGone] = "האדם הזה כבר אינו במשפחה.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "השתמשו בתאריך אמיתי, כגון 1987, 1987-06 או 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "ל-{0} כבר יש הורי לידה.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "ל-{0} כבר יש את קבוצת ההורים הזו.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "רק מנהל או האדם עצמו יכולים להגביל מי רואה את ההורים האלה.",
        [KinnectServicesStrings.Parents.Gone] = "ההורים האלה כבר אינם שם.",
        [KinnectServicesStrings.Event.NotFound] = "האירוע לא נמצא.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "ניתן להוסיף את {0} פעם אחת בלבד.",
        [KinnectServicesStrings.Event.ChooseRelative] = "בחרו לפחות קרוב משפחה אחד.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} שייך לאדם אחד ולא ניתן להעתיק אותו.",
        [KinnectServicesStrings.Event.ChooseRelation] = "בחרו בן או בת זוג, הורה, אח או אחות, או ילד.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "סוג אירוע זה אינו נשמר בציר הזמן.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "אדם המחבר לא נמצא.",
        [KinnectServicesStrings.Post.NotFound] = "הפוסט לא נמצא.",
        [KinnectServicesStrings.Settings.InvalidValue] = "ערך לא תקין.",
        [KinnectServicesStrings.Settings.NeedExtension] = "אפשרו לפחות סיומת קובץ אחת.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' אינו גודל וידאו ש-FFmpeg מכיר. נסו Hd720 או Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "זו אינה כתובת דוא\"ל תקינה.",
        [KinnectServicesStrings.Video.NotFound] = "הווידאו לא נמצא.",
        [KinnectServicesStrings.Video.FileOpen] = "קובץ הווידאו עדיין פתוח בתוכנה אחרת, ולכן לא ניתן היה להסיר אותו.",
        [KinnectServicesStrings.Photo.NotFound] = "התמונה לא נמצאה.",
        [KinnectServicesStrings.Photo.LoadFailed] = "טעינת התמונה שנוצרה נכשלה.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "לתמונה זו יש קואורדינטות GPS מ-EXIF ולא ניתן לערוך את המיקום.",
        [KinnectServicesStrings.Document.NotFound] = "המסמך לא נמצא.",
        [KinnectServicesStrings.Email.MentionedSubject] = "הוזכרתם ב-Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "יש לכם הודעה שלא נקראה ב-Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "יש לכם {0} הודעות שלא נקראו ב-Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "הוזכרתם ב-Kinnect ({0} הודעות שלא נקראו{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "יש לכם {0} הודעות שלא נקראו{1} שממתינות לכם ב-Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = " נוספות",
        [KinnectServicesStrings.Email.Body] = "שלום {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nהיכנסו כדי לקרוא ולהשיב.\r\n\r\n— צוות Kinnect",
    };
}
