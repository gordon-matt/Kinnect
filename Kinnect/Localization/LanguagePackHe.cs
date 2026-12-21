using Localize;

namespace Kinnect.Localization;

/// <summary>Hebrew text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "חיפוש אנשים",
        [KinnectStrings.Shell.MyProfile] = "הפרופיל שלי",
        [KinnectStrings.Shell.Home] = "בית",
        [KinnectStrings.Shell.FamilyTree] = "עץ משפחה",
        [KinnectStrings.Shell.Map] = "מפה",
        [KinnectStrings.Shell.Messages] = "הודעות",
        [KinnectStrings.Shell.PersonBackups] = "גיבויי אנשים",
        [KinnectStrings.Shell.Settings] = "הגדרות",
        [KinnectStrings.Shell.Logs] = "יומנים",
        [KinnectStrings.Shell.Jobs] = "משימות",
        [KinnectStrings.Shell.Users] = "משתמשים",
        [KinnectStrings.Shell.Admin] = "ניהול",
        [KinnectStrings.Common.Loading] = "טוען…",
        [KinnectStrings.Common.Save] = "שמירה",
        [KinnectStrings.Common.Cancel] = "ביטול",
        [KinnectStrings.Common.Edit] = "עריכה",
        [KinnectStrings.Common.Delete] = "מחיקה",
        [KinnectStrings.Common.Close] = "סגירה",
        [KinnectStrings.Common.Copy] = "העתקה",
        [KinnectStrings.Common.Post] = "פרסום",
        [KinnectStrings.Common.Name] = "שם",
        [KinnectStrings.Common.Email] = "דוא\"ל",
        [KinnectStrings.Common.Year] = "שנה",
        [KinnectStrings.Common.Month] = "חודש",
        [KinnectStrings.Common.Day] = "יום",
        [KinnectStrings.Common.Title] = "כותרת",
        [KinnectStrings.Common.Description] = "תיאור",
        [KinnectStrings.Common.Place] = "מקום",
        [KinnectStrings.Common.Tags] = "תגיות",
        [KinnectStrings.Common.Male] = "זכר",
        [KinnectStrings.Common.Female] = "נקבה",
        [KinnectStrings.Common.Unknown] = "לא ידוע",
        [KinnectStrings.Common.Sex] = "מין",
        [KinnectStrings.Common.GivenNames] = "שמות פרטיים",
        [KinnectStrings.Common.FamilyName] = "שם משפחה",
        [KinnectStrings.Common.DateUnknown] = "תאריך לא ידוע",
        [KinnectStrings.Common.NoMatches] = "אין התאמות.",
        [KinnectStrings.Common.Actions] = "פעולות",
        [KinnectStrings.Common.Upload] = "העלאה",
        [KinnectStrings.Common.Photo] = "תמונה",
        [KinnectStrings.Common.Video] = "וידאו",
        [KinnectStrings.Common.Document] = "מסמך",
        [KinnectStrings.Common.People] = "אנשים",
        [KinnectStrings.Common.Events] = "אירועים",
        [KinnectStrings.Common.Photos] = "תמונות",
        [KinnectStrings.Common.Videos] = "סרטונים",
        [KinnectStrings.Common.Documents] = "מסמכים",
        [KinnectStrings.Common.Notes] = "הערות",
        [KinnectStrings.Common.Contacts] = "אנשי קשר",
        [KinnectStrings.Home.Title] = "בית",
        [KinnectStrings.Home.NotLinked] = "החשבון שלכם עדיין אינו מקושר לאדם.",
        [KinnectStrings.Home.GetStarted] = "בואו נתחיל",
        [KinnectStrings.Home.LoadingFeed] = "טוען את הפיד…",
        [KinnectStrings.Home.SharePlaceholder] = "שתפו משהו עם המשפחה",
        [KinnectStrings.Home.EmptyTitle] = "עדיין אין כאן כלום",
        [KinnectStrings.Home.EmptyDescription] = "פוסטים, תמונות וסרטונים מהמשפחה יופיעו כאן.",
        [KinnectStrings.People.Title] = "אנשים",
        [KinnectStrings.People.Searching] = "מחפש…",
        [KinnectStrings.People.NoOneMatches] = "אף אחד לא תואם",
        [KinnectStrings.People.TryDifferentName] = "נסו שם אחר.",
        [KinnectStrings.People.Deceased] = "נפטר",
        [KinnectStrings.Tree.Title] = "עץ משפחה",
        [KinnectStrings.Tree.People] = "אנשים",
        [KinnectStrings.Tree.ExportGedcom] = "ייצוא GEDCOM",
        [KinnectStrings.Tree.FindMe] = "מצא אותי",
        [KinnectStrings.Tree.Loading] = "טוען את המשפחה…",
        [KinnectStrings.Tree.ViewProfile] = "הצגת פרופיל",
        [KinnectStrings.Tree.NotLinked] = "לא מקושר לאף אחד",
        [KinnectStrings.Map.Title] = "מפה",
        [KinnectStrings.Map.EmptyTitle] = "עדיין אין מקומות",
        [KinnectStrings.Map.EmptyDescription] = "הוסיפו מיקום בפרופיל והוא יופיע כאן.",
        [KinnectStrings.Map.EventTitle] = "מפת אירועים",
        [KinnectStrings.Map.EventDescription] = "אירועים עם תאריך מחוברים מהישן לחדש.",
        [KinnectStrings.Map.NoEventPlaces] = "אין מקומות אירועים",
        [KinnectStrings.Map.EventsNeedLocation] = "אירועים עם מיקום יופיעו במפה זו.",
        [KinnectStrings.Map.WithoutLocation] = "{0} בלי מיקום",
        [KinnectStrings.Map.EventsSuffix] = "{0} — אירועים",
        [KinnectStrings.Map.PhotoTitle] = "מפת תמונות",
        [KinnectStrings.Map.NoPhotoPlaces] = "אין מקומות תמונות",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "תמונות עם קואורדינטות יופיעו במפה זו.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — תמונות",
        [KinnectStrings.Map.OnePhotoNoLocation] = "לתמונה אחת אין מיקום.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "ל-{0} תמונות אין מיקום.",
        [KinnectStrings.Onboarding.Title] = "ברוכים הבאים",
        [KinnectStrings.Onboarding.Welcome] = "ברוכים הבאים ל-Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "זה אני",
        [KinnectStrings.Onboarding.CreateProfile] = "יצירת הפרופיל שלי",
        [KinnectStrings.Onboarding.WhichPerson] = "מי אתם?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "אני כבר בעץ",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "העץ הזה יובא, ולכן החשבון שלכם חייב להיות אחד מהאנשים האלה.",
        [KinnectStrings.Onboarding.SearchByName] = "חיפוש לפי שם",
        [KinnectStrings.Onboarding.NoOneMatches] = "אף אחד לא תואם לחיפוש הזה.",
        [KinnectStrings.Onboarding.ImportGedcom] = "ייבוא GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "ייבאו את העץ הקיים ואז בחרו את שמכם. ניתן לעשות זאת פעם אחת בלבד.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 ו-7.0 יכולים להיות קובץ .ged או .gedcom. קובץ .zip או .gdz (GEDZIP) יכול לכלול את התמונות לידו. GEDCOM X מתקבל כ-JSON, XML או zip של המסמך והמדיה שלו. קובץ JSON או XML לבדו אינו כולל את התמונות. קובץ .gdz הוא ארכיון zip; שנו את שמו ל-.zip אם ברצונכם לחלץ אותו בעצמכם.",
        [KinnectStrings.Onboarding.ImportButton] = "ייבוא GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "סיכום הייבוא",
        [KinnectStrings.Onboarding.PhotosNotFound] = "התמונות לא נמצאו",
        [KinnectStrings.Onboarding.MediaSkipped] = "המדיה דולגה",
        [KinnectStrings.Onboarding.ChooseFromImported] = "בחרו את שמכם מהעץ שיובא.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "הזינו את השמות הפרטיים שלכם.",
        [KinnectStrings.Onboarding.CannotLink] = "לא ניתן לקשר את האדם הזה.",
        [KinnectStrings.Onboarding.ImportComplete] = "הייבוא הושלם.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "הייבוא הושלם. בחרו את שמכם.",
        [KinnectStrings.Profile.Title] = "פרופיל",
        [KinnectStrings.Profile.NotFound] = "האדם לא נמצא",
        [KinnectStrings.Profile.ViewOnTree] = "הצגה בעץ",
        [KinnectStrings.Profile.EventMap] = "מפת אירועים",
        [KinnectStrings.Profile.PhotoMap] = "מפת תמונות",
        [KinnectStrings.Profile.About] = "אודות",
        [KinnectStrings.Profile.Posts] = "פוסטים",
        [KinnectStrings.Profile.Timeline] = "ציר זמן",
        [KinnectStrings.Profile.NamePrefix] = "קידומת",
        [KinnectStrings.Profile.Suffix] = "סיומת",
        [KinnectStrings.Profile.FamilyNameFirst] = "שם המשפחה מופיע ראשון",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "לשמות שנכתבים עם שם המשפחה תחילה, כמו Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "כינוי",
        [KinnectStrings.Profile.Occupation] = "עיסוק",
        [KinnectStrings.Profile.Education] = "השכלה",
        [KinnectStrings.Profile.Religion] = "דת",
        [KinnectStrings.Profile.Deceased] = "נפטר",
        [KinnectStrings.Profile.Links] = "קישורים",
        [KinnectStrings.Profile.UserAccount] = "חשבון משתמש",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "אין חשבונות לא מקושרים.",
        [KinnectStrings.Profile.SelectUser] = "בחירת משתמש",
        [KinnectStrings.Profile.LinkUser] = "קישור משתמש",
        [KinnectStrings.Profile.ThisIsNotMe] = "זה לא אני",
        [KinnectStrings.Profile.UnlinkUser] = "ביטול קישור משתמש",
        [KinnectStrings.Profile.ProfilePicture] = "תמונת פרופיל",
        [KinnectStrings.Profile.UploadPicture] = "העלאת תמונה",
        [KinnectStrings.Profile.ContactInfo] = "פרטי קשר",
        [KinnectStrings.Profile.Location] = "מיקום",
        [KinnectStrings.Profile.AddLink] = "הוספת קישור",
        [KinnectStrings.Profile.RemoveLink] = "הסרת קישור",
        [KinnectStrings.Profile.AddContact] = "הוספת איש קשר",
        [KinnectStrings.Profile.ContactPlaceholder] = "כתובת, מספר או URL",
        [KinnectStrings.Profile.MoveUp] = "העברה למעלה",
        [KinnectStrings.Profile.MoveDown] = "העברה למטה",
        [KinnectStrings.Profile.RemoveContact] = "הסרת איש קשר",
        [KinnectStrings.Profile.WritePost] = "כתיבת פוסט",
        [KinnectStrings.Profile.EditEvent] = "עריכת אירוע",
        [KinnectStrings.Profile.CopyToRelatives] = "העתקה לקרובים",
        [KinnectStrings.Profile.DeleteEvent] = "מחיקת אירוע",
        [KinnectStrings.Profile.AddEvent] = "הוספת אירוע",
        [KinnectStrings.Profile.PlaceSearch] = "חיפוש מקום",
        [KinnectStrings.Profile.SearchMedia] = "חיפוש בכותרת, בתיאור או בתגית",
        [KinnectStrings.Profile.Anyone] = "כל אחד",
        [KinnectStrings.Profile.LocationFromPhoto] = "המיקום מגיע מהתמונה ונשאר {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "מיקום: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "להחיל על קרובים?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "להחיל על קרובים?",
        [KinnectStrings.Profile.AddPhoto] = "הוספת תמונה",
        [KinnectStrings.Profile.UploadPhoto] = "העלאת תמונה",
        [KinnectStrings.Profile.EditPhoto] = "עריכת תמונה",
        [KinnectStrings.Profile.CommaSeparated] = "מופרד בפסיקים",
        [KinnectStrings.Profile.PhotoPlace] = "מקום התמונה",
        [KinnectStrings.Profile.LinkedEvents] = "אירועים מקושרים",
        [KinnectStrings.Profile.AddVideo] = "הוספת וידאו",
        [KinnectStrings.Profile.UploadVideo] = "העלאת וידאו",
        [KinnectStrings.Profile.EditVideo] = "עריכת וידאו",
        [KinnectStrings.Profile.Processing] = "מעבד…",
        [KinnectStrings.Profile.AddDocument] = "הוספת מסמך",
        [KinnectStrings.Profile.TagsCommaSeparated] = "תגיות, מופרדות בפסיקים",
        [KinnectStrings.Profile.UploadDocument] = "העלאת מסמך",
        [KinnectStrings.Profile.EditDocument] = "עריכת מסמך",
        [KinnectStrings.Profile.KnownAs] = "ידוע בשם {0}",
        [KinnectStrings.Profile.ToPerson] = "אל {0}",
        [KinnectStrings.Profile.FromPerson] = "מאת {0}",
        [KinnectStrings.Profile.Parents] = "הורים",
        [KinnectStrings.Profile.NoParents] = "לא נרשמו הורים.",
        [KinnectStrings.Profile.Primary] = "ראשי",
        [KinnectStrings.Profile.WhoCanSeeThis] = "מי יכול לראות זאת",
        [KinnectStrings.Profile.OpenInTree] = "פתיחה בעץ המשפחה",
        [KinnectStrings.Profile.FamilyMember] = "בן משפחה",
        [KinnectStrings.Profile.VisibilitySaved] = "נשמר מי יכול לראות את ההורים האלה.",
        [KinnectStrings.Profile.SpouseRelationships] = "קשרי זוגיות",
        [KinnectStrings.Profile.SpouseEditHint] = "סמנו את התיבות למטה כדי לרשום פרטי אירוסין, נישואין או גירושין לכל זוג.",
        [KinnectStrings.Profile.NoSpouseLinks] = "לא נרשמו קישורי זוגיות.",
        [KinnectStrings.Profile.AddEngagement] = "הוספת אירוסין",
        [KinnectStrings.Profile.AddMarriage] = "הוספת נישואין",
        [KinnectStrings.Profile.AddDivorce] = "הוספת גירושין",
        [KinnectStrings.Profile.SaveDates] = "שמירת תאריכים",
        [KinnectStrings.Profile.Engaged] = "מאורסים: {0}",
        [KinnectStrings.Profile.Married] = "נשואים: {0}",
        [KinnectStrings.Profile.Divorced] = "גרושים: {0}",
        [KinnectStrings.Profile.Annotate] = "הוספת הערות",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "להציג גם את שם המשפחה תחילה לאבות קדמונים ולצאצאים ישירים עם שם המשפחה '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "להציג גם את השמות הפרטיים תחילה לאבות קדמונים ולצאצאים ישירים עם שם המשפחה '{0}'?",
        [KinnectStrings.Profile.Saved] = "נשמר.",
        [KinnectStrings.Profile.PhotoSaved] = "התמונה נשמרה.",
        [KinnectStrings.Profile.VideoSaved] = "הווידאו נשמר.",
        [KinnectStrings.Profile.DocumentSaved] = "המסמך נשמר.",
        [KinnectStrings.Profile.PictureSaved] = "התמונה נשמרה.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "תאריכי הזוגיות נשמרו.",
        [KinnectStrings.Profile.EventSaved] = "האירוע נשמר.",
        [KinnectStrings.Profile.EventAdded] = "האירוע נוסף.",
        [KinnectStrings.Profile.DeleteNamed] = "למחוק את {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "התמונה נמחקה.",
        [KinnectStrings.Profile.VideoDeleted] = "הווידאו נמחק.",
        [KinnectStrings.Profile.DocumentDeleted] = "המסמך נמחק.",
        [KinnectStrings.Profile.ThisEvent] = "האירוע הזה",
        [KinnectStrings.Profile.EventDeleted] = "האירוע נמחק.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "לקרובים האלה כבר יש את האירוע הזה.",
        [KinnectStrings.Profile.CopiedToOne] = "הועתק לקרוב משפחה אחד.",
        [KinnectStrings.Profile.CopiedToMany] = "הועתק ל-{0} קרובי משפחה.",
        [KinnectStrings.Profile.SelectUserToLink] = "בחרו משתמש לקישור.",
        [KinnectStrings.Profile.AccountLinked] = "החשבון קושר.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "קישור החשבון בוטל. בחרו את האדם הנכון.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "קישור החשבון בוטל והחשבון ננעל.",
        [KinnectStrings.Profile.Event] = "אירוע",
        [KinnectStrings.AdminUsers.Title] = "משתמשים",
        [KinnectStrings.AdminUsers.Role] = "תפקיד",
        [KinnectStrings.AdminUsers.Person] = "אדם",
        [KinnectStrings.AdminUsers.Unlink] = "ביטול קישור",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "אין אנשים לא מקושרים",
        [KinnectStrings.AdminUsers.SelectPerson] = "בחירת אדם",
        [KinnectStrings.AdminUsers.Link] = "קישור",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "קשרו אדם לפני האישור",
        [KinnectStrings.AdminUsers.Approve] = "אישור",
        [KinnectStrings.AdminUsers.Lock] = "נעילה",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "בחרו אדם לקישור.",
        [KinnectStrings.AdminUsers.AccountLinked] = "החשבון קושר.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "קישור החשבון בוטל. בחרו את האדם הנכון.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "קישור החשבון בוטל והחשבון ננעל.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "קשרו חשבון זה לאדם לפני אישורו.",
        [KinnectStrings.AdminBackups.Title] = "גיבויי אנשים",
        [KinnectStrings.AdminBackups.BackUpNow] = "גיבוי עכשיו",
        [KinnectStrings.AdminBackups.EmptyTitle] = "עדיין אין גיבויים",
        [KinnectStrings.AdminBackups.EmptyDescription] = "המשימה השבועית כותבת גיבוי כאן, או שאפשר ליצור אחד עכשיו.",
        [KinnectStrings.AdminBackups.Restore] = "שחזור",
        [KinnectStrings.AdminBackups.Written] = "הגיבוי נכתב.",
        [KinnectStrings.AdminBackups.Restored] = "שוחזר.",
        [KinnectStrings.AdminBackups.Deleted] = "הגיבוי נמחק.",
        [KinnectStrings.AdminSettings.Title] = "הגדרות",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect קורא אותן ממסד הנתונים. אם מקטע מעולם לא נשמר, הערכים מ-appsettings.json או מסביבת docker compose מיובאים בפעם הראשונה שהם נדרשים, ולאחר מכן מסד הנתונים גובר.",
        [KinnectStrings.AdminSettings.Images] = "תמונות",
        [KinnectStrings.AdminSettings.Documents] = "מסמכים",
        [KinnectStrings.AdminSettings.Videos] = "סרטונים",
        [KinnectStrings.AdminSettings.Email] = "דוא\"ל",
        [KinnectStrings.AdminSettings.FamilyTree] = "עץ משפחה",
        [KinnectStrings.AdminSettings.Backups] = "גיבויים",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "הקטנת תמונות בעת ההעלאה",
        [KinnectStrings.AdminSettings.MaxWidth] = "רוחב מרבי (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "גובה מרבי (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "איכות JPEG (1 עד 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "רוחב תמונה ממוזערת (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "גובה תמונה ממוזערת (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "איכות תמונה ממוזערת (1 עד 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "שמירת הגדרות תמונה",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "סיומות קבצים מותרות",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "מופרדות בפסיקים, עם הנקודה המובילה, למשל .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "העלאה מרבית (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "הקטנת תמונות שהועלו (קובצי PDF נשארים כפי שהם)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "שמירת הגדרות מסמכים",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "תיקיית כלי FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "תיקייה שמכילה את ffmpeg ואת ffprobe. השאירו ריק כדי לחפש במקומות הרגילים ואז להוריד עותק.",
        [KinnectStrings.AdminSettings.CompressVideos] = "דחיסת סרטונים אחרי ההעלאה",
        [KinnectStrings.AdminSettings.MaximumSize] = "גודל מרבי",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "סרטונים שכבר בתוך גודל זה נשארים כפי שהם. סרטון מוטה מועמד ונשמר כשהקובץ החדש אינו גדול בהרבה. סרטונים גדולים יותר מוקטנים כדי להתאים, והתוצאה נזרקת אם היא אינה קטנה מהמקור.",
        [KinnectStrings.AdminSettings.Crf] = "איכות (CRF, 0 עד 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "ערך נמוך יותר הוא איכות טובה יותר וקובץ גדול יותר. 18 עד 28 סביר.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "קצב סיביות שמע (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "שמירת הגדרות וידאו",
        [KinnectStrings.AdminSettings.SmtpHost] = "מארח SMTP",
        [KinnectStrings.AdminSettings.Port] = "יציאה",
        [KinnectStrings.AdminSettings.UseSsl] = "שימוש ב-SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "שם משתמש",
        [KinnectStrings.AdminSettings.Password] = "סיסמה",
        [KinnectStrings.AdminSettings.PasswordSaved] = "נשמרה. הקלידו כדי להחליף אותה.",
        [KinnectStrings.AdminSettings.RemovePassword] = "הסרת הסיסמה השמורה",
        [KinnectStrings.AdminSettings.FromAddress] = "כתובת השולח",
        [KinnectStrings.AdminSettings.FromName] = "שם השולח",
        [KinnectStrings.AdminSettings.PasswordHint] = "הסיסמה נשמרת במסד הנתונים כפי שהוקלדה ואינה מוצגת כאן שוב.",
        [KinnectStrings.AdminSettings.EmailOff] = "הדוא\"ל כבוי עד שיישמרו מארח וכתובת שולח.",
        [KinnectStrings.AdminSettings.SaveEmail] = "שמירת הגדרות דוא\"ל",
        [KinnectStrings.AdminSettings.MaxGenerations] = "מספר הדורות המרבי להצגה (1 עד {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "חל על אבות קדמונים ועל צאצאים. כל אדם עדיין בוחר מספר משלו עד למגבלה זו.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "הצגת שמות משפחה באותיות גדולות",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "בשימוש בעץ, בפרופילים, בהודעות ובשאר Kinnect. השמות נשארים כפי שהוקלדו במסד הנתונים, ופרופיל בעריכה מציג אותם כך.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "סדר שמות ברירת מחדל",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "שמות פרטיים תחילה",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "שם משפחה תחילה",
        [KinnectStrings.AdminSettings.NameOrderHint] = "בשימוש לאנשים שנוספים אחרי שמירה זו, כולל ייבוא GEDCOM. כל פרופיל עדיין יכול לבחור סדר משלו.",
        [KinnectStrings.AdminSettings.SaveTree] = "שמירת הגדרות העץ",
        [KinnectStrings.AdminSettings.KeepCount] = "גיבויי אנשים לשמירה (0 עד 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "הקבצים החדשים ביותר נשמרים. אפס שומר כל גיבוי. הגיבוי השבועי וגיבוי עכשיו מסירים קבצים ישנים יותר לפני כתיבת קובץ חדש.",
        [KinnectStrings.AdminSettings.SaveBackups] = "שמירת הגדרות גיבוי",
        [KinnectStrings.AdminSettings.ImagesSaved] = "הגדרות התמונה נשמרו.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "הגדרות המסמכים נשמרו.",
        [KinnectStrings.AdminSettings.VideosSaved] = "הגדרות הווידאו נשמרו.",
        [KinnectStrings.AdminSettings.EmailSaved] = "הגדרות הדוא\"ל נשמרו.",
        [KinnectStrings.AdminSettings.TreeSaved] = "הגדרות העץ נשמרו.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "הגדרות הגיבוי נשמרו.",
        [KinnectStrings.Export.Title] = "ייצוא GEDCOM",
        [KinnectStrings.Export.Hint] = "החלקים המסומנים מתעדכנים מ-Kinnect. כל השאר בקובץ שיובא נשאר, כולל תגיות ש-Kinnect אינו משתמש בהן.",
        [KinnectStrings.Export.Format] = "תבנית",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X הוא המרה של העץ. תגיות ש-Kinnect אינו משתמש בהן אינן מועתקות אליו.",
        [KinnectStrings.Export.NamesAndSex] = "שמות ומין",
        [KinnectStrings.Export.Families] = "משפחות",
        [KinnectStrings.Export.IncludePrivate] = "כלול קישורי הורים פרטיים",
        [KinnectStrings.Export.IncludePrivateHint] = "הורים שרק מנהלים, או רק הילד, יכולים לראות. מושמטים אלא אם תסמנו זאת.",
        [KinnectStrings.Export.GedcomXMedia] = "תמונות, סרטונים ומסמכים נארזים עם מסמך GEDCOM X לקובץ zip.",
        [KinnectStrings.Export.GedzipMedia] = "תמונות, סרטונים ומסמכים נארזים עם ה-GEDCOM לקובץ GEDZIP (.gdz). זה ארכיון zip רגיל. כדי לפתוח אותו בעצמכם, שנו את הסיומת ל-.zip וחלצו בכל כלי zip.",
        [KinnectStrings.Export.Start] = "ייצוא",
        [KinnectStrings.Export.Ready] = "הקובץ מוכן.",
        [KinnectStrings.Export.Download] = "הורדה",
        [KinnectStrings.Export.Preparing] = "מכין את הייצוא…",
        [KinnectStrings.Export.Writing] = "כותב את הקובץ…",
        [KinnectStrings.Export.Failed] = "ייצוא ה-GEDCOM נכשל.",
        [KinnectStrings.Upload.Failed] = "ההעלאה נכשלה.",
        [KinnectStrings.Upload.SearchPlace] = "חיפוש מקום",
        [KinnectStrings.Upload.Place] = "מקום",
        [KinnectStrings.Lightbox.ShowAnnotations] = "הצגת הערות",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "אנשים בתמונה זו",
        [KinnectStrings.Lightbox.NobodyTagged] = "עדיין לא תויג אף אחד.",
        [KinnectStrings.Lightbox.RemoveTag] = "הסרת תגית",
        [KinnectStrings.Lightbox.TagPlaceholder] = "הקלידו שם כדי לתייג...",
        [KinnectStrings.Lightbox.Annotations] = "הערות",
        [KinnectStrings.Lightbox.Rectangle] = "מלבן",
        [KinnectStrings.Lightbox.Polygon] = "מצולע",
        [KinnectStrings.Lightbox.EditText] = "עריכת טקסט",
        [KinnectStrings.Lightbox.DeleteSelected] = "מחיקת הנבחר",
        [KinnectStrings.Lightbox.SaveAnnotations] = "שמירת הערות",
        [KinnectStrings.Lightbox.ReadOnly] = "לקריאה בלבד",
        [KinnectStrings.Lightbox.SelectAnnotation] = "בחרו קודם הערה.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "ההערות נשמרו.",
        [KinnectStrings.Lightbox.UnsavedClose] = "ההערות לא נשמרו. האם אתם בטוחים שברצונכם לסגור את העורך?",
        [KinnectStrings.Identity.SignIn] = "כניסה",
        [KinnectStrings.Identity.SignInHint] = "השתמשו בחשבון Kinnect כדי להמשיך.",
        [KinnectStrings.Identity.RememberMe] = "זכור אותי",
        [KinnectStrings.Identity.ForgotPassword] = "שכחתם את הסיסמה?",
        [KinnectStrings.Identity.RegisterNew] = "הרשמה כמשתמש חדש",
        [KinnectStrings.Identity.ResendConfirmation] = "שליחה מחדש של אישור דוא\"ל",
        [KinnectStrings.Identity.Locked] = "החשבון הזה נעול. אם נרשמתם זה עתה, מנהל עדיין צריך לאשר אותו.",
        [KinnectStrings.Identity.InvalidLogin] = "ניסיון כניסה לא תקין.",
        [KinnectStrings.Identity.Password] = "סיסמה",
        [KinnectStrings.Identity.Register] = "הרשמה",
        [KinnectStrings.Identity.RegisterHint] = "לאחר ההרשמה, מנהל יבדוק את החשבון לפני שתוכלו להיכנס.",
        [KinnectStrings.Identity.ConfirmPassword] = "אימות סיסמה",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "כבר יש לכם חשבון? היכנסו",
        [KinnectStrings.Identity.PasswordLength] = "{0} חייב להיות באורך של לפחות {2} ולכל היותר {1} תווים.",
        [KinnectStrings.Identity.PasswordMismatch] = "הסיסמה ואימות הסיסמה אינם תואמים.",
        [KinnectStrings.Identity.EmailInvalid] = "השדה {0} אינו כתובת דוא\"ל תקינה.",
        [KinnectStrings.Identity.Required] = "השדה {0} נדרש.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "ההרשמה נשלחה",
        [KinnectStrings.Identity.RegistrationBody] = "החשבון שלכם נוצר וממתין לאישור מנהל. מנהל יבדוק את הבקשה ויקשר את החשבון לרשומת בן משפחה. תוכלו להיכנס לאחר שהחשבון יאושר.",
        [KinnectStrings.Identity.GoToLogin] = "מעבר לכניסה",
        [KinnectStrings.Identity.SignOut] = "יציאה",
        [KinnectStrings.Identity.SignOutHint] = "צאו מ-Kinnect וחזרו לדף הכניסה.",
        [KinnectStrings.Api.AlreadyLinked] = "לאדם זה כבר מקושר חשבון.",
        [KinnectStrings.Api.EmailRequired] = "נדרשת כתובת דוא\"ל.",
        [KinnectStrings.Api.InviteFailed] = "שליחת דוא\"ל ההזמנה נכשלה. בדקו את הגדרות SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "סוג הקובץ '{0}' אינו מותר. סוגים מותרים: {1}",
        [KinnectStrings.Api.FileTooLarge] = "גודל הקובץ חורג מהגודל המרבי המותר של {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "רק מנהל יכול לייבא GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "ייבוא GEDCOM זמין פעם אחת בלבד במהלך ההגדרה הראשונית.",
        [KinnectStrings.Api.SelectGedcomFile] = "בחרו קובץ GEDCOM לייבוא.",
        [KinnectStrings.Error.Title] = "שגיאה",
        [KinnectStrings.NotFound.Title] = "לא נמצא",
        [KinnectStrings.AccessDenied.Title] = "הגישה נדחתה",
        [KinnectStrings.Me.Title] = "הפרופיל שלי",
        [KinnectStrings.Messages.Title] = "הודעות",
    };
}
