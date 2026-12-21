using Localize;

namespace Kinnect.Localization;

/// <summary>Traditional Chinese text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "搜尋人物",
        [KinnectStrings.Shell.MyProfile] = "我的資料",
        [KinnectStrings.Shell.Home] = "首頁",
        [KinnectStrings.Shell.FamilyTree] = "家譜",
        [KinnectStrings.Shell.Map] = "地圖",
        [KinnectStrings.Shell.Messages] = "訊息",
        [KinnectStrings.Shell.PersonBackups] = "人物備份",
        [KinnectStrings.Shell.Settings] = "設定",
        [KinnectStrings.Shell.Logs] = "記錄",
        [KinnectStrings.Shell.Jobs] = "工作",
        [KinnectStrings.Shell.Users] = "使用者",
        [KinnectStrings.Shell.Admin] = "管理",
        [KinnectStrings.Common.Loading] = "正在載入…",
        [KinnectStrings.Common.Save] = "儲存",
        [KinnectStrings.Common.Cancel] = "取消",
        [KinnectStrings.Common.Edit] = "編輯",
        [KinnectStrings.Common.Delete] = "刪除",
        [KinnectStrings.Common.Close] = "關閉",
        [KinnectStrings.Common.Copy] = "複製",
        [KinnectStrings.Common.Post] = "發佈",
        [KinnectStrings.Common.Name] = "姓名",
        [KinnectStrings.Common.Email] = "電子郵件",
        [KinnectStrings.Common.Year] = "年",
        [KinnectStrings.Common.Month] = "月",
        [KinnectStrings.Common.Day] = "日",
        [KinnectStrings.Common.Title] = "標題",
        [KinnectStrings.Common.Description] = "描述",
        [KinnectStrings.Common.Place] = "地點",
        [KinnectStrings.Common.Tags] = "標籤",
        [KinnectStrings.Common.Male] = "男",
        [KinnectStrings.Common.Female] = "女",
        [KinnectStrings.Common.Unknown] = "未知",
        [KinnectStrings.Common.Sex] = "性別",
        [KinnectStrings.Common.GivenNames] = "名",
        [KinnectStrings.Common.FamilyName] = "姓",
        [KinnectStrings.Common.DateUnknown] = "日期未知",
        [KinnectStrings.Common.NoMatches] = "沒有符合項目。",
        [KinnectStrings.Common.Actions] = "操作",
        [KinnectStrings.Common.Upload] = "上傳",
        [KinnectStrings.Common.Photo] = "相片",
        [KinnectStrings.Common.Video] = "影片",
        [KinnectStrings.Common.Document] = "文件",
        [KinnectStrings.Common.People] = "人物",
        [KinnectStrings.Common.Events] = "事件",
        [KinnectStrings.Common.Photos] = "相片",
        [KinnectStrings.Common.Videos] = "影片",
        [KinnectStrings.Common.Documents] = "文件",
        [KinnectStrings.Common.Notes] = "備註",
        [KinnectStrings.Common.Contacts] = "聯絡方式",
        [KinnectStrings.Home.Title] = "首頁",
        [KinnectStrings.Home.NotLinked] = "你的帳戶尚未連結到人物。",
        [KinnectStrings.Home.GetStarted] = "開始使用",
        [KinnectStrings.Home.LoadingFeed] = "正在載入動態…",
        [KinnectStrings.Home.SharePlaceholder] = "和家人分享一些內容",
        [KinnectStrings.Home.EmptyTitle] = "這裡還沒有內容",
        [KinnectStrings.Home.EmptyDescription] = "家人的貼文、相片和影片會顯示在這裡。",
        [KinnectStrings.People.Title] = "人物",
        [KinnectStrings.People.Searching] = "正在搜尋…",
        [KinnectStrings.People.NoOneMatches] = "沒有符合的人",
        [KinnectStrings.People.TryDifferentName] = "請嘗試其他姓名。",
        [KinnectStrings.People.Deceased] = "已故",
        [KinnectStrings.Tree.Title] = "家譜",
        [KinnectStrings.Tree.People] = "人物",
        [KinnectStrings.Tree.ExportGedcom] = "匯出 GEDCOM",
        [KinnectStrings.Tree.FindMe] = "找到我",
        [KinnectStrings.Tree.Loading] = "正在載入家族…",
        [KinnectStrings.Tree.ViewProfile] = "查看資料",
        [KinnectStrings.Tree.NotLinked] = "未連結到任何人",
        [KinnectStrings.Map.Title] = "地圖",
        [KinnectStrings.Map.EmptyTitle] = "還沒有地點",
        [KinnectStrings.Map.EmptyDescription] = "在資料中新增位置後，會顯示在這裡。",
        [KinnectStrings.Map.EventTitle] = "事件地圖",
        [KinnectStrings.Map.EventDescription] = "有日期的事件按從早到晚連接。",
        [KinnectStrings.Map.NoEventPlaces] = "沒有事件地點",
        [KinnectStrings.Map.EventsNeedLocation] = "帶有位置的事件會顯示在此地圖上。",
        [KinnectStrings.Map.WithoutLocation] = "{0} 個沒有位置",
        [KinnectStrings.Map.EventsSuffix] = "{0} — 事件",
        [KinnectStrings.Map.PhotoTitle] = "相片地圖",
        [KinnectStrings.Map.NoPhotoPlaces] = "沒有相片地點",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "帶有座標的相片會顯示在此地圖上。",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — 相片",
        [KinnectStrings.Map.OnePhotoNoLocation] = "有 1 張相片沒有位置。",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "有 {0} 張相片沒有位置。",
        [KinnectStrings.Onboarding.Title] = "歡迎",
        [KinnectStrings.Onboarding.Welcome] = "歡迎使用 Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "這是我",
        [KinnectStrings.Onboarding.CreateProfile] = "建立我的資料",
        [KinnectStrings.Onboarding.WhichPerson] = "你是哪一位？",
        [KinnectStrings.Onboarding.AlreadyInTree] = "我已經在家譜中",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "這家譜是匯入的，因此你的帳戶必須是這些人之一。",
        [KinnectStrings.Onboarding.SearchByName] = "按姓名搜尋",
        [KinnectStrings.Onboarding.NoOneMatches] = "沒有人符合該搜尋。",
        [KinnectStrings.Onboarding.ImportGedcom] = "匯入 GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "匯入現有家譜，然後選擇你的姓名。此操作只能進行一次。",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5、5.5.1、5.5.5 和 7.0 可以是 .ged 或 .gedcom 檔案。.zip 或 .gdz（GEDZIP）可以附帶相片。GEDCOM X 可以是 JSON、XML，或文件及其媒體的 zip。單獨的 JSON 或 XML 檔案不包含圖片。.gdz 檔案是 zip 壓縮檔；若要自行解壓，請將其重新命名為 .zip。",
        [KinnectStrings.Onboarding.ImportButton] = "匯入 GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "匯入摘要",
        [KinnectStrings.Onboarding.PhotosNotFound] = "找不到相片",
        [KinnectStrings.Onboarding.MediaSkipped] = "已略過媒體",
        [KinnectStrings.Onboarding.ChooseFromImported] = "請從匯入的家譜中選擇你的姓名。",
        [KinnectStrings.Onboarding.EnterGivenNames] = "請輸入你的名。",
        [KinnectStrings.Onboarding.CannotLink] = "無法連結該人物。",
        [KinnectStrings.Onboarding.ImportComplete] = "匯入完成。",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "匯入完成。請選擇你的姓名。",
        [KinnectStrings.Profile.Title] = "資料",
        [KinnectStrings.Profile.NotFound] = "找不到該人物",
        [KinnectStrings.Profile.ViewOnTree] = "在家譜中查看",
        [KinnectStrings.Profile.EventMap] = "事件地圖",
        [KinnectStrings.Profile.PhotoMap] = "相片地圖",
        [KinnectStrings.Profile.About] = "關於",
        [KinnectStrings.Profile.Posts] = "貼文",
        [KinnectStrings.Profile.Timeline] = "時間軸",
        [KinnectStrings.Profile.NamePrefix] = "前綴",
        [KinnectStrings.Profile.Suffix] = "後綴",
        [KinnectStrings.Profile.FamilyNameFirst] = "姓氏在前",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "適用於姓在前的姓名，例如 Nguyen Thanh Ha。",
        [KinnectStrings.Profile.Nickname] = "暱稱",
        [KinnectStrings.Profile.Occupation] = "職業",
        [KinnectStrings.Profile.Education] = "教育",
        [KinnectStrings.Profile.Religion] = "宗教",
        [KinnectStrings.Profile.Deceased] = "已故",
        [KinnectStrings.Profile.Links] = "連結",
        [KinnectStrings.Profile.UserAccount] = "使用者帳戶",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "沒有未連結的帳戶。",
        [KinnectStrings.Profile.SelectUser] = "選擇使用者",
        [KinnectStrings.Profile.LinkUser] = "連結使用者",
        [KinnectStrings.Profile.ThisIsNotMe] = "這不是我",
        [KinnectStrings.Profile.UnlinkUser] = "取消連結使用者",
        [KinnectStrings.Profile.ProfilePicture] = "頭像",
        [KinnectStrings.Profile.UploadPicture] = "上傳頭像",
        [KinnectStrings.Profile.ContactInfo] = "聯絡資訊",
        [KinnectStrings.Profile.Location] = "位置",
        [KinnectStrings.Profile.AddLink] = "新增連結",
        [KinnectStrings.Profile.RemoveLink] = "移除連結",
        [KinnectStrings.Profile.AddContact] = "新增聯絡方式",
        [KinnectStrings.Profile.ContactPlaceholder] = "地址、號碼或 URL",
        [KinnectStrings.Profile.MoveUp] = "上移",
        [KinnectStrings.Profile.MoveDown] = "下移",
        [KinnectStrings.Profile.RemoveContact] = "移除聯絡方式",
        [KinnectStrings.Profile.WritePost] = "寫貼文",
        [KinnectStrings.Profile.EditEvent] = "編輯事件",
        [KinnectStrings.Profile.CopyToRelatives] = "複製給親屬",
        [KinnectStrings.Profile.DeleteEvent] = "刪除事件",
        [KinnectStrings.Profile.AddEvent] = "新增事件",
        [KinnectStrings.Profile.PlaceSearch] = "搜尋地點",
        [KinnectStrings.Profile.SearchMedia] = "搜尋標題、描述或標籤",
        [KinnectStrings.Profile.Anyone] = "任何人",
        [KinnectStrings.Profile.LocationFromPhoto] = "位置來自相片，並保持為 {0}, {1}。",
        [KinnectStrings.Profile.LocationValue] = "位置：{0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "套用到親屬？",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "套用到親屬？",
        [KinnectStrings.Profile.AddPhoto] = "新增相片",
        [KinnectStrings.Profile.UploadPhoto] = "上傳相片",
        [KinnectStrings.Profile.EditPhoto] = "編輯相片",
        [KinnectStrings.Profile.CommaSeparated] = "用逗號分隔",
        [KinnectStrings.Profile.PhotoPlace] = "相片地點",
        [KinnectStrings.Profile.LinkedEvents] = "關聯事件",
        [KinnectStrings.Profile.AddVideo] = "新增影片",
        [KinnectStrings.Profile.UploadVideo] = "上傳影片",
        [KinnectStrings.Profile.EditVideo] = "編輯影片",
        [KinnectStrings.Profile.Processing] = "正在處理…",
        [KinnectStrings.Profile.AddDocument] = "新增文件",
        [KinnectStrings.Profile.TagsCommaSeparated] = "標籤，用逗號分隔",
        [KinnectStrings.Profile.UploadDocument] = "上傳文件",
        [KinnectStrings.Profile.EditDocument] = "編輯文件",
        [KinnectStrings.Profile.KnownAs] = "又名 {0}",
        [KinnectStrings.Profile.ToPerson] = "發給 {0}",
        [KinnectStrings.Profile.FromPerson] = "來自 {0}",
        [KinnectStrings.Profile.Parents] = "父母",
        [KinnectStrings.Profile.NoParents] = "沒有記錄父母。",
        [KinnectStrings.Profile.Primary] = "主要",
        [KinnectStrings.Profile.WhoCanSeeThis] = "誰可以檢視",
        [KinnectStrings.Profile.OpenInTree] = "在家譜中開啟",
        [KinnectStrings.Profile.FamilyMember] = "家族成員",
        [KinnectStrings.Profile.VisibilitySaved] = "已儲存誰可以檢視這些父母。",
        [KinnectStrings.Profile.SpouseRelationships] = "配偶關係",
        [KinnectStrings.Profile.SpouseEditHint] = "勾選下方核取方塊，為每對伴侶記錄訂婚、結婚或離婚詳情。",
        [KinnectStrings.Profile.NoSpouseLinks] = "沒有記錄配偶關聯。",
        [KinnectStrings.Profile.AddEngagement] = "新增訂婚",
        [KinnectStrings.Profile.AddMarriage] = "新增結婚",
        [KinnectStrings.Profile.AddDivorce] = "新增離婚",
        [KinnectStrings.Profile.SaveDates] = "儲存日期",
        [KinnectStrings.Profile.Engaged] = "訂婚：{0}",
        [KinnectStrings.Profile.Married] = "結婚：{0}",
        [KinnectStrings.Profile.Divorced] = "離婚：{0}",
        [KinnectStrings.Profile.Annotate] = "標註",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "是否也對姓為 '{0}' 的直系祖先和後代將姓氏顯示在前？",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "是否也對姓為 '{0}' 的直系祖先和後代將名字顯示在前？",
        [KinnectStrings.Profile.Saved] = "已儲存。",
        [KinnectStrings.Profile.PhotoSaved] = "相片已儲存。",
        [KinnectStrings.Profile.VideoSaved] = "影片已儲存。",
        [KinnectStrings.Profile.DocumentSaved] = "文件已儲存。",
        [KinnectStrings.Profile.PictureSaved] = "頭像已儲存。",
        [KinnectStrings.Profile.SpouseDatesSaved] = "配偶日期已儲存。",
        [KinnectStrings.Profile.EventSaved] = "事件已儲存。",
        [KinnectStrings.Profile.EventAdded] = "事件已新增。",
        [KinnectStrings.Profile.DeleteNamed] = "刪除 {0}？",
        [KinnectStrings.Profile.PhotoDeleted] = "相片已刪除。",
        [KinnectStrings.Profile.VideoDeleted] = "影片已刪除。",
        [KinnectStrings.Profile.DocumentDeleted] = "文件已刪除。",
        [KinnectStrings.Profile.ThisEvent] = "此事件",
        [KinnectStrings.Profile.EventDeleted] = "事件已刪除。",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "那些親屬已經有此事件。",
        [KinnectStrings.Profile.CopiedToOne] = "已複製給 1 位親屬。",
        [KinnectStrings.Profile.CopiedToMany] = "已複製給 {0} 位親屬。",
        [KinnectStrings.Profile.SelectUserToLink] = "請選擇要連結的使用者。",
        [KinnectStrings.Profile.AccountLinked] = "帳戶已連結。",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "帳戶已取消連結。請選擇正確的人物。",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "帳戶已取消連結並鎖定。",
        [KinnectStrings.Profile.Event] = "事件",
        [KinnectStrings.AdminUsers.Title] = "使用者",
        [KinnectStrings.AdminUsers.Role] = "角色",
        [KinnectStrings.AdminUsers.Person] = "人物",
        [KinnectStrings.AdminUsers.Unlink] = "取消連結",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "沒有未連結的人物",
        [KinnectStrings.AdminUsers.SelectPerson] = "選擇人物",
        [KinnectStrings.AdminUsers.Link] = "連結",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "核准前請先連結人物",
        [KinnectStrings.AdminUsers.Approve] = "核准",
        [KinnectStrings.AdminUsers.Lock] = "鎖定",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "請選擇要連結的人物。",
        [KinnectStrings.AdminUsers.AccountLinked] = "帳戶已連結。",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "帳戶已取消連結。請選擇正確的人物。",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "帳戶已取消連結並鎖定。",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "核准前請先將此帳戶連結到人物。",
        [KinnectStrings.AdminBackups.Title] = "人物備份",
        [KinnectStrings.AdminBackups.BackUpNow] = "立即備份",
        [KinnectStrings.AdminBackups.EmptyTitle] = "還沒有備份",
        [KinnectStrings.AdminBackups.EmptyDescription] = "每週工作會在此寫入一份，你也可以現在建立。",
        [KinnectStrings.AdminBackups.Restore] = "還原",
        [KinnectStrings.AdminBackups.Written] = "備份已寫入。",
        [KinnectStrings.AdminBackups.Restored] = "已還原。",
        [KinnectStrings.AdminBackups.Deleted] = "備份已刪除。",
        [KinnectStrings.AdminSettings.Title] = "設定",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect 從資料庫讀取這些設定。如果某個部分從未儲存過，首次需要時會匯入 appsettings.json 或 docker compose 環境中的值，之後以資料庫為準。",
        [KinnectStrings.AdminSettings.Images] = "影像",
        [KinnectStrings.AdminSettings.Documents] = "文件",
        [KinnectStrings.AdminSettings.Videos] = "影片",
        [KinnectStrings.AdminSettings.Email] = "電子郵件",
        [KinnectStrings.AdminSettings.FamilyTree] = "家譜",
        [KinnectStrings.AdminSettings.Backups] = "備份",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "上傳時縮小相片",
        [KinnectStrings.AdminSettings.MaxWidth] = "最大寬度（px）",
        [KinnectStrings.AdminSettings.MaxHeight] = "最大高度（px）",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG 品質（1 到 100）",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "縮圖寬度（px）",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "縮圖高度（px）",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "縮圖品質（1 到 100）",
        [KinnectStrings.AdminSettings.SaveImages] = "儲存影像設定",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "允許的副檔名",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "用逗號分隔並帶上前導點，例如 .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "最大上傳（MB）",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "縮小上傳的影像（PDF 檔案保持不變）",
        [KinnectStrings.AdminSettings.SaveDocuments] = "儲存文件設定",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "FFmpeg 工具資料夾",
        [KinnectStrings.AdminSettings.FfmpegHint] = "存放 ffmpeg 和 ffprobe 的資料夾。留空則先在常見位置尋找，然後下載一份。",
        [KinnectStrings.AdminSettings.CompressVideos] = "上傳後壓縮影片",
        [KinnectStrings.AdminSettings.MaximumSize] = "最大尺寸",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "已在此尺寸內的影片保持原樣。橫置的影片會轉為正向，且在新檔案沒有明顯變大時保留。更大的影片會縮小以符合，若結果不比原檔案更小則捨棄。",
        [KinnectStrings.AdminSettings.Crf] = "品質（CRF，0 到 51）",
        [KinnectStrings.AdminSettings.CrfHint] = "數值越低品質越好、檔案越大。18 到 28 比較合適。",
        [KinnectStrings.AdminSettings.AudioBitrate] = "音訊位元速率（kbps）",
        [KinnectStrings.AdminSettings.SaveVideos] = "儲存影片設定",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP 主機",
        [KinnectStrings.AdminSettings.Port] = "連接埠",
        [KinnectStrings.AdminSettings.UseSsl] = "使用 SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "使用者名稱",
        [KinnectStrings.AdminSettings.Password] = "密碼",
        [KinnectStrings.AdminSettings.PasswordSaved] = "已儲存。輸入即可取代。",
        [KinnectStrings.AdminSettings.RemovePassword] = "刪除已儲存的密碼",
        [KinnectStrings.AdminSettings.FromAddress] = "寄件地址",
        [KinnectStrings.AdminSettings.FromName] = "寄件人名稱",
        [KinnectStrings.AdminSettings.PasswordHint] = "密碼按輸入內容儲存在資料庫中，不會在此再次顯示。",
        [KinnectStrings.AdminSettings.EmailOff] = "在儲存主機和寄件地址之前，電子郵件處於關閉狀態。",
        [KinnectStrings.AdminSettings.SaveEmail] = "儲存電子郵件設定",
        [KinnectStrings.AdminSettings.MaxGenerations] = "最多顯示的世代數（1 到 {0}）",
        [KinnectStrings.AdminSettings.GenerationsHint] = "同時適用於祖先和後代。每個人仍可在此上限內選擇自己的數量。",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "以大寫顯示姓氏",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "用於家譜、資料、訊息以及 Kinnect 的其餘部分。姓名在資料庫中保持輸入原樣，正在編輯的資料也會這樣顯示。",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "預設姓名順序",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "名字在前",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "姓氏在前",
        [KinnectStrings.AdminSettings.NameOrderHint] = "用於儲存此設定之後新增的人物，包括 GEDCOM 匯入。每個資料仍可選擇自己的順序。",
        [KinnectStrings.AdminSettings.SaveTree] = "儲存家譜設定",
        [KinnectStrings.AdminSettings.KeepCount] = "保留的人物備份數量（0 到 100）",
        [KinnectStrings.AdminSettings.KeepHint] = "保留最新的檔案。零表示保留全部備份。每週備份和「立即備份」會在寫入新檔案前刪除較舊的檔案。",
        [KinnectStrings.AdminSettings.SaveBackups] = "儲存備份設定",
        [KinnectStrings.AdminSettings.ImagesSaved] = "影像設定已儲存。",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "文件設定已儲存。",
        [KinnectStrings.AdminSettings.VideosSaved] = "影片設定已儲存。",
        [KinnectStrings.AdminSettings.EmailSaved] = "電子郵件設定已儲存。",
        [KinnectStrings.AdminSettings.TreeSaved] = "家譜設定已儲存。",
        [KinnectStrings.AdminSettings.BackupsSaved] = "備份設定已儲存。",
        [KinnectStrings.Export.Title] = "匯出 GEDCOM",
        [KinnectStrings.Export.Hint] = "勾選的部分會從 Kinnect 更新為最新內容。匯入檔案中的其餘內容（包括 Kinnect 不使用的標籤）會保留。",
        [KinnectStrings.Export.Format] = "格式",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X 是家譜的轉換結果。Kinnect 不使用的標籤不會複製進去。",
        [KinnectStrings.Export.NamesAndSex] = "姓名和性別",
        [KinnectStrings.Export.Families] = "家庭",
        [KinnectStrings.Export.IncludePrivate] = "包含私密父母關聯",
        [KinnectStrings.Export.IncludePrivateHint] = "僅管理員或僅該子女可見的父母。除非勾選此項，否則不會包含。",
        [KinnectStrings.Export.GedcomXMedia] = "相片、影片和文件會與 GEDCOM X 文件一起打包到 zip 檔案中。",
        [KinnectStrings.Export.GedzipMedia] = "相片、影片和文件會與 GEDCOM 一起打包到 GEDZIP 檔案（.gdz）中。這是普通的 zip 壓縮檔。若要自行開啟，請將副檔名改為 .zip，並用任意 zip 工具解壓。",
        [KinnectStrings.Export.Start] = "匯出",
        [KinnectStrings.Export.Ready] = "檔案已準備好。",
        [KinnectStrings.Export.Download] = "下載",
        [KinnectStrings.Export.Preparing] = "正在準備匯出…",
        [KinnectStrings.Export.Writing] = "正在寫入檔案…",
        [KinnectStrings.Export.Failed] = "GEDCOM 匯出失敗。",
        [KinnectStrings.Upload.Failed] = "上傳失敗。",
        [KinnectStrings.Upload.SearchPlace] = "搜尋地點",
        [KinnectStrings.Upload.Place] = "地點",
        [KinnectStrings.Lightbox.ShowAnnotations] = "顯示標註",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "這張相片中的人物",
        [KinnectStrings.Lightbox.NobodyTagged] = "還沒有標記任何人。",
        [KinnectStrings.Lightbox.RemoveTag] = "移除標記",
        [KinnectStrings.Lightbox.TagPlaceholder] = "輸入姓名以標記...",
        [KinnectStrings.Lightbox.Annotations] = "標註",
        [KinnectStrings.Lightbox.Rectangle] = "矩形",
        [KinnectStrings.Lightbox.Polygon] = "多邊形",
        [KinnectStrings.Lightbox.EditText] = "編輯文字",
        [KinnectStrings.Lightbox.DeleteSelected] = "刪除所選",
        [KinnectStrings.Lightbox.SaveAnnotations] = "儲存標註",
        [KinnectStrings.Lightbox.ReadOnly] = "唯讀",
        [KinnectStrings.Lightbox.SelectAnnotation] = "請先選擇一個標註。",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "標註已儲存。",
        [KinnectStrings.Lightbox.UnsavedClose] = "標註尚未儲存。確定要關閉編輯器嗎？",
        [KinnectStrings.Identity.SignIn] = "登入",
        [KinnectStrings.Identity.SignInHint] = "使用你的 Kinnect 帳戶繼續。",
        [KinnectStrings.Identity.RememberMe] = "記住我",
        [KinnectStrings.Identity.ForgotPassword] = "忘記密碼？",
        [KinnectStrings.Identity.RegisterNew] = "註冊為新使用者",
        [KinnectStrings.Identity.ResendConfirmation] = "重新傳送確認郵件",
        [KinnectStrings.Identity.Locked] = "此帳戶已鎖定。如果你剛剛註冊，管理員仍需核准。",
        [KinnectStrings.Identity.InvalidLogin] = "登入嘗試無效。",
        [KinnectStrings.Identity.Password] = "密碼",
        [KinnectStrings.Identity.Register] = "註冊",
        [KinnectStrings.Identity.RegisterHint] = "註冊後，管理員會審核你的帳戶，然後你才能登入。",
        [KinnectStrings.Identity.ConfirmPassword] = "確認密碼",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "已有帳戶？登入",
        [KinnectStrings.Identity.PasswordLength] = "{0} 必須至少 {2} 個字元，最多 {1} 個字元。",
        [KinnectStrings.Identity.PasswordMismatch] = "密碼與確認密碼不一致。",
        [KinnectStrings.Identity.EmailInvalid] = "{0} 欄位不是有效的電子郵件地址。",
        [KinnectStrings.Identity.Required] = "{0} 欄位為必填。",
        [KinnectStrings.Identity.RegistrationSubmitted] = "註冊已提交",
        [KinnectStrings.Identity.RegistrationBody] = "你的帳戶已建立，正在等待管理員核准。管理員會審核你的申請，並將帳戶連結到家族成員記錄。帳戶獲准後即可登入。",
        [KinnectStrings.Identity.GoToLogin] = "前往登入",
        [KinnectStrings.Identity.SignOut] = "登出",
        [KinnectStrings.Identity.SignOutHint] = "登出 Kinnect 並返回登入頁。",
        [KinnectStrings.Api.AlreadyLinked] = "該人物已連結帳戶。",
        [KinnectStrings.Api.EmailRequired] = "必須填寫電子郵件地址。",
        [KinnectStrings.Api.InviteFailed] = "無法傳送邀請郵件。請檢查 SMTP 設定。",
        [KinnectStrings.Api.FileTypeNotAllowed] = "不允許檔案類型 '{0}'。允許的類型：{1}",
        [KinnectStrings.Api.FileTooLarge] = "檔案大小超過允許的最大值 {0} MB。",
        [KinnectStrings.Api.AdminOnlyImport] = "只有管理員可以匯入 GEDCOM。",
        [KinnectStrings.Api.ImportOnce] = "GEDCOM 匯入僅在首次設定時可用一次。",
        [KinnectStrings.Api.SelectGedcomFile] = "請選擇要匯入的 GEDCOM 檔案。",
        [KinnectStrings.Error.Title] = "錯誤",
        [KinnectStrings.NotFound.Title] = "找不到",
        [KinnectStrings.AccessDenied.Title] = "拒絕存取",
        [KinnectStrings.Me.Title] = "我的資料",
        [KinnectStrings.Messages.Title] = "訊息",
    };
}
