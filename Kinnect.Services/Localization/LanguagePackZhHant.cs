using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Traditional Chinese text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "不能將自己新增為配偶。",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "配偶關係已存在。",
        [KinnectServicesStrings.Person.NotFound] = "找不到該人物。",
        [KinnectServicesStrings.Person.NoPersonLinked] = "此使用者未連結人物記錄。",
        [KinnectServicesStrings.Person.AlreadyLinked] = "此使用者帳戶已連結到另一人物。",
        [KinnectServicesStrings.Person.SpouseNotFound] = "找不到配偶關係。",
        [KinnectServicesStrings.Person.VersionNotFound] = "找不到該版本。",
        [KinnectServicesStrings.Person.VersionUnreadable] = "無法讀取版本資料。",
        [KinnectServicesStrings.Person.ChooseContactType] = "請選擇聯絡方式類型。",
        [KinnectServicesStrings.Person.ContactTooLong] = "聯絡方式最多 {0} 個字元。",
        [KinnectServicesStrings.Person.TooManyContacts] = "一份資料最多可有 {0} 個聯絡方式。",
        [KinnectServicesStrings.Person.LinkNeedsName] = "請為連結填寫名稱。",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "連結名稱最多 {0} 個字元。",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "連結需要 http 或 https 位址。",
        [KinnectServicesStrings.Person.TooManyLinks] = "一份資料最多可有 {0} 個連結。",
        [KinnectServicesStrings.Chat.MessageRequired] = "必須填寫訊息內容。",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "找不到收件使用者。",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "必須填寫聊天室名稱。",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "已存在同名聊天室。",
        [KinnectServicesStrings.Chat.RoomNotFound] = "找不到該聊天室。",
        [KinnectServicesStrings.Chat.MessageNotFound] = "找不到該訊息。",
        [KinnectServicesStrings.Chat.UserNotFound] = "找不到該使用者。",
        [KinnectServicesStrings.Backup.InvalidFile] = "備份檔案無效。",
        [KinnectServicesStrings.Backup.Unreadable] = "無法讀取或解析備份檔案。",
        [KinnectServicesStrings.Backup.Unsupported] = "備份檔案不受支援或為空。",
        [KinnectServicesStrings.Backup.NoPeople] = "備份中沒有任何人物。",
        [KinnectServicesStrings.Backup.RestoreFailed] = "還原失敗。未套用任何變更。",
        [KinnectServicesStrings.Backup.FileNameRequired] = "必須填寫檔案名稱。",
        [KinnectServicesStrings.Backup.InvalidFileName] = "檔案名稱無效。",
        [KinnectServicesStrings.Backup.NotRecognized] = "不是可識別的備份檔案。",
        [KinnectServicesStrings.Backup.InvalidPath] = "路徑無效。",
        [KinnectServicesStrings.Backup.NotFound] = "找不到備份檔案。",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "這些人還不在 Kinnect 中。",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "壓縮檔中沒有 GEDCOM（.ged 或 .gedcom）或 GEDCOM X 文件。",
        [KinnectServicesStrings.Gedcom.Unreadable] = "無法將該檔案作為 GEDCOM 讀取。",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "GEDCOM 匯入失敗：{0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}：已略過與家庭 {1} 的出生關聯。一個人只能有一組親生父母。",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}：因譜系 '{2}' 不受支援，已略過與家庭 {1} 的關聯。僅支援出生、收養和寄養。",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}：檔案中沒有該家庭，已略過與家庭 {1} 的關聯。",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}：檔案中該家庭沒有父母，已略過與家庭 {1} 的關聯。",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}：已略過與家庭 {2} 的 {1} 關聯。{3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "已略過「{0}」：不會匯入指向網頁和電子郵件的連結。",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "已略過「{0}」：它指向的是資料夾，不是檔案。",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "在 zip 檔案中找不到「{0}」。",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "已略過「{0}」：檔案大於 {1} MB。",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "已略過「{0}」：無法讀取該檔案。",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM 參照了 {0} 個媒體檔案，但只上傳了 .ged。要匯入它們，請上傳包含 GEDCOM 檔案及其媒體資料夾的 .zip 或 .gdz。",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "還有 {0} 則媒體警告未顯示。",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "一組父母需要一人或兩人。",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} 將同一位父母列出了兩次。",
        [KinnectServicesStrings.Parents.OwnParent] = "一個人不能成為自己的父母。",
        [KinnectServicesStrings.Parents.OwnAncestor] = "那樣會讓 {0} 成為自己的祖先。",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} 不能出生在 {1} 之前。",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "{0} 的父母日期不能早於其出生日期。",
        [KinnectServicesStrings.Parents.ThatPerson] = "該人物",
        [KinnectServicesStrings.Parents.Hidden] = "無法新增這些父母。",
        [KinnectServicesStrings.Parents.ChooseType] = "請選擇出生、收養或寄養。",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "一組父母需要父親、母親或兩者。",
        [KinnectServicesStrings.Parents.PersonGone] = "該人物已不在家族中。",
        [KinnectServicesStrings.Parents.NeedRealDate] = "請使用真實日期，例如 1987、1987-06 或 1987-06-14。",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} 已有親生父母。",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} 已有該組父母。",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "只有管理員或本人可以限制誰能看到這些父母。",
        [KinnectServicesStrings.Parents.Gone] = "這些父母已不存在。",
        [KinnectServicesStrings.Event.NotFound] = "找不到該事件。",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} 只能新增一次。",
        [KinnectServicesStrings.Event.ChooseRelative] = "請至少選擇一位親屬。",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} 屬於一個人，無法複製。",
        [KinnectServicesStrings.Event.ChooseRelation] = "請選擇配偶、父母、兄弟姊妹或子女。",
        [KinnectServicesStrings.Event.NotOnTimeline] = "此事件類型不會儲存在時間軸上。",
        [KinnectServicesStrings.Post.AuthorNotFound] = "找不到作者人物。",
        [KinnectServicesStrings.Post.NotFound] = "找不到該貼文。",
        [KinnectServicesStrings.Settings.InvalidValue] = "值無效。",
        [KinnectServicesStrings.Settings.NeedExtension] = "請至少允許一種副檔名。",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' 不是 FFmpeg 支援的影片尺寸。請嘗試 Hd720 或 Hd1080。",
        [KinnectServicesStrings.Settings.InvalidEmail] = "這不是有效的電子郵件地址。",
        [KinnectServicesStrings.Video.NotFound] = "找不到該影片。",
        [KinnectServicesStrings.Video.FileOpen] = "影片檔案仍在其他程式中開啟，因此無法刪除。",
        [KinnectServicesStrings.Photo.NotFound] = "找不到該相片。",
        [KinnectServicesStrings.Photo.LoadFailed] = "無法載入已建立的相片。",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "此相片含有來自 EXIF 的 GPS 座標，不允許修改位置。",
        [KinnectServicesStrings.Document.NotFound] = "找不到該文件。",
        [KinnectServicesStrings.Email.MentionedSubject] = "有人在 Kinnect 上提到了你",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "你在 Kinnect 上有一則未讀訊息",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "你在 Kinnect 上有 {0} 則未讀訊息",
        [KinnectServicesStrings.Email.MentionedWaiting] = "有人在 Kinnect 上提到了你（未讀訊息 {0}{1}）。",
        [KinnectServicesStrings.Email.UnreadWaiting] = "你在 Kinnect 上有未讀訊息 {0}{1} 待查看。",
        [KinnectServicesStrings.Email.PluralS] = "則",
        [KinnectServicesStrings.Email.Body] = "{0}，你好：\r\n\r\n{1}\r\n\r\n{2}\r\n\r\n請登入以閱讀並回覆。\r\n\r\n— Kinnect 團隊",
    };
}
