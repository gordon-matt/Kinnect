using Localize;

namespace Kinnect.Localization;

/// <summary>Simplified Chinese text for Kinnect pages, navigation, and sign-in.</summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectStrings.Shell.SearchPeople] = "搜索人物",
        [KinnectStrings.Shell.MyProfile] = "我的资料",
        [KinnectStrings.Shell.Home] = "首页",
        [KinnectStrings.Shell.FamilyTree] = "家谱",
        [KinnectStrings.Shell.Map] = "地图",
        [KinnectStrings.Shell.Messages] = "消息",
        [KinnectStrings.Shell.PersonBackups] = "人物备份",
        [KinnectStrings.Shell.Settings] = "设置",
        [KinnectStrings.Shell.Logs] = "日志",
        [KinnectStrings.Shell.Jobs] = "作业",
        [KinnectStrings.Shell.Users] = "用户",
        [KinnectStrings.Shell.Admin] = "管理",
        [KinnectStrings.Common.Loading] = "正在加载…",
        [KinnectStrings.Common.Save] = "保存",
        [KinnectStrings.Common.Cancel] = "取消",
        [KinnectStrings.Common.Edit] = "编辑",
        [KinnectStrings.Common.Delete] = "删除",
        [KinnectStrings.Common.Close] = "关闭",
        [KinnectStrings.Common.Copy] = "复制",
        [KinnectStrings.Common.Post] = "发布",
        [KinnectStrings.Common.Name] = "姓名",
        [KinnectStrings.Common.Email] = "电子邮箱",
        [KinnectStrings.Common.Year] = "年",
        [KinnectStrings.Common.Month] = "月",
        [KinnectStrings.Common.Day] = "日",
        [KinnectStrings.Common.Title] = "标题",
        [KinnectStrings.Common.Description] = "描述",
        [KinnectStrings.Common.Place] = "地点",
        [KinnectStrings.Common.Tags] = "标签",
        [KinnectStrings.Common.Male] = "男",
        [KinnectStrings.Common.Female] = "女",
        [KinnectStrings.Common.Unknown] = "未知",
        [KinnectStrings.Common.Sex] = "性别",
        [KinnectStrings.Common.GivenNames] = "名",
        [KinnectStrings.Common.FamilyName] = "姓",
        [KinnectStrings.Common.DateUnknown] = "日期未知",
        [KinnectStrings.Common.NoMatches] = "没有匹配项。",
        [KinnectStrings.Common.Actions] = "操作",
        [KinnectStrings.Common.Upload] = "上传",
        [KinnectStrings.Common.Photo] = "照片",
        [KinnectStrings.Common.Video] = "视频",
        [KinnectStrings.Common.Document] = "文档",
        [KinnectStrings.Common.People] = "人物",
        [KinnectStrings.Common.Events] = "事件",
        [KinnectStrings.Common.Photos] = "照片",
        [KinnectStrings.Common.Videos] = "视频",
        [KinnectStrings.Common.Documents] = "文档",
        [KinnectStrings.Common.Notes] = "备注",
        [KinnectStrings.Common.Contacts] = "联系方式",
        [KinnectStrings.Home.Title] = "首页",
        [KinnectStrings.Home.NotLinked] = "你的账户尚未关联到人物。",
        [KinnectStrings.Home.GetStarted] = "开始使用",
        [KinnectStrings.Home.LoadingFeed] = "正在加载动态…",
        [KinnectStrings.Home.SharePlaceholder] = "和家人分享一些内容",
        [KinnectStrings.Home.EmptyTitle] = "这里还没有内容",
        [KinnectStrings.Home.EmptyDescription] = "家人的帖子、照片和视频会显示在这里。",
        [KinnectStrings.People.Title] = "人物",
        [KinnectStrings.People.Searching] = "正在搜索…",
        [KinnectStrings.People.NoOneMatches] = "没有匹配的人",
        [KinnectStrings.People.TryDifferentName] = "请尝试其他姓名。",
        [KinnectStrings.People.Deceased] = "已故",
        [KinnectStrings.Tree.Title] = "家谱",
        [KinnectStrings.Tree.People] = "人物",
        [KinnectStrings.Tree.ExportGedcom] = "导出 GEDCOM",
        [KinnectStrings.Tree.FindMe] = "找到我",
        [KinnectStrings.Tree.Loading] = "正在加载家族…",
        [KinnectStrings.Tree.ViewProfile] = "查看资料",
        [KinnectStrings.Tree.NotLinked] = "未关联到任何人",
        [KinnectStrings.Map.Title] = "地图",
        [KinnectStrings.Map.EmptyTitle] = "还没有地点",
        [KinnectStrings.Map.EmptyDescription] = "在资料中添加位置后，会显示在这里。",
        [KinnectStrings.Map.EventTitle] = "事件地图",
        [KinnectStrings.Map.EventDescription] = "有日期的事件按从早到晚连接。",
        [KinnectStrings.Map.NoEventPlaces] = "没有事件地点",
        [KinnectStrings.Map.EventsNeedLocation] = "带有位置的事件会显示在此地图上。",
        [KinnectStrings.Map.WithoutLocation] = "{0} 个没有位置",
        [KinnectStrings.Map.EventsSuffix] = "{0} — 事件",
        [KinnectStrings.Map.PhotoTitle] = "照片地图",
        [KinnectStrings.Map.NoPhotoPlaces] = "没有照片地点",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "带有坐标的照片会显示在此地图上。",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — 照片",
        [KinnectStrings.Map.OnePhotoNoLocation] = "有 1 张照片没有位置。",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "有 {0} 张照片没有位置。",
        [KinnectStrings.Onboarding.Title] = "欢迎",
        [KinnectStrings.Onboarding.Welcome] = "欢迎使用 Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "这是我",
        [KinnectStrings.Onboarding.CreateProfile] = "创建我的资料",
        [KinnectStrings.Onboarding.WhichPerson] = "你是哪一位？",
        [KinnectStrings.Onboarding.AlreadyInTree] = "我已经在家谱中",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "这家谱是导入的，因此你的账户必须是这些人之一。",
        [KinnectStrings.Onboarding.SearchByName] = "按姓名搜索",
        [KinnectStrings.Onboarding.NoOneMatches] = "没有人符合该搜索。",
        [KinnectStrings.Onboarding.ImportGedcom] = "导入 GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "导入现有家谱，然后选择你的姓名。此操作只能进行一次。",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5、5.5.1、5.5.5 和 7.0 可以是 .ged 或 .gedcom 文件。.zip 或 .gdz（GEDZIP）可以附带照片。GEDCOM X 可以是 JSON、XML，或文档及其媒体的 zip。单独的 JSON 或 XML 文件不包含图片。.gdz 文件是 zip 压缩包；若要自行解压，请将其重命名为 .zip。",
        [KinnectStrings.Onboarding.ImportButton] = "导入 GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "导入摘要",
        [KinnectStrings.Onboarding.PhotosNotFound] = "未找到照片",
        [KinnectStrings.Onboarding.MediaSkipped] = "已跳过媒体",
        [KinnectStrings.Onboarding.ChooseFromImported] = "请从导入的家谱中选择你的姓名。",
        [KinnectStrings.Onboarding.EnterGivenNames] = "请输入你的名。",
        [KinnectStrings.Onboarding.CannotLink] = "无法关联该人物。",
        [KinnectStrings.Onboarding.ImportComplete] = "导入完成。",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "导入完成。请选择你的姓名。",
        [KinnectStrings.Profile.Title] = "资料",
        [KinnectStrings.Profile.NotFound] = "未找到该人物",
        [KinnectStrings.Profile.ViewOnTree] = "在家谱中查看",
        [KinnectStrings.Profile.EventMap] = "事件地图",
        [KinnectStrings.Profile.PhotoMap] = "照片地图",
        [KinnectStrings.Profile.About] = "关于",
        [KinnectStrings.Profile.Posts] = "帖子",
        [KinnectStrings.Profile.Timeline] = "时间线",
        [KinnectStrings.Profile.NamePrefix] = "前缀",
        [KinnectStrings.Profile.Suffix] = "后缀",
        [KinnectStrings.Profile.FamilyNameFirst] = "姓氏在前",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "适用于姓在前的姓名，例如 Nguyen Thanh Ha。",
        [KinnectStrings.Profile.Nickname] = "昵称",
        [KinnectStrings.Profile.Occupation] = "职业",
        [KinnectStrings.Profile.Education] = "教育",
        [KinnectStrings.Profile.Religion] = "宗教",
        [KinnectStrings.Profile.Deceased] = "已故",
        [KinnectStrings.Profile.Links] = "链接",
        [KinnectStrings.Profile.UserAccount] = "用户账户",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "没有未关联的账户。",
        [KinnectStrings.Profile.SelectUser] = "选择用户",
        [KinnectStrings.Profile.LinkUser] = "关联用户",
        [KinnectStrings.Profile.ThisIsNotMe] = "这不是我",
        [KinnectStrings.Profile.UnlinkUser] = "取消关联用户",
        [KinnectStrings.Profile.ProfilePicture] = "头像",
        [KinnectStrings.Profile.UploadPicture] = "上传头像",
        [KinnectStrings.Profile.ContactInfo] = "联系信息",
        [KinnectStrings.Profile.Location] = "位置",
        [KinnectStrings.Profile.AddLink] = "添加链接",
        [KinnectStrings.Profile.RemoveLink] = "移除链接",
        [KinnectStrings.Profile.AddContact] = "添加联系方式",
        [KinnectStrings.Profile.ContactPlaceholder] = "地址、号码或 URL",
        [KinnectStrings.Profile.MoveUp] = "上移",
        [KinnectStrings.Profile.MoveDown] = "下移",
        [KinnectStrings.Profile.RemoveContact] = "移除联系方式",
        [KinnectStrings.Profile.WritePost] = "写帖子",
        [KinnectStrings.Profile.EditEvent] = "编辑事件",
        [KinnectStrings.Profile.CopyToRelatives] = "复制给亲属",
        [KinnectStrings.Profile.DeleteEvent] = "删除事件",
        [KinnectStrings.Profile.AddEvent] = "添加事件",
        [KinnectStrings.Profile.PlaceSearch] = "搜索地点",
        [KinnectStrings.Profile.SearchMedia] = "搜索标题、描述或标签",
        [KinnectStrings.Profile.Anyone] = "任何人",
        [KinnectStrings.Profile.LocationFromPhoto] = "位置来自照片，并保持为 {0}, {1}。",
        [KinnectStrings.Profile.LocationValue] = "位置：{0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "应用到亲属？",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "应用到亲属？",
        [KinnectStrings.Profile.AddPhoto] = "添加照片",
        [KinnectStrings.Profile.UploadPhoto] = "上传照片",
        [KinnectStrings.Profile.EditPhoto] = "编辑照片",
        [KinnectStrings.Profile.CommaSeparated] = "用逗号分隔",
        [KinnectStrings.Profile.PhotoPlace] = "照片地点",
        [KinnectStrings.Profile.LinkedEvents] = "关联事件",
        [KinnectStrings.Profile.AddVideo] = "添加视频",
        [KinnectStrings.Profile.UploadVideo] = "上传视频",
        [KinnectStrings.Profile.EditVideo] = "编辑视频",
        [KinnectStrings.Profile.Processing] = "正在处理…",
        [KinnectStrings.Profile.AddDocument] = "添加文档",
        [KinnectStrings.Profile.TagsCommaSeparated] = "标签，用逗号分隔",
        [KinnectStrings.Profile.UploadDocument] = "上传文档",
        [KinnectStrings.Profile.EditDocument] = "编辑文档",
        [KinnectStrings.Profile.KnownAs] = "又名 {0}",
        [KinnectStrings.Profile.ToPerson] = "发给 {0}",
        [KinnectStrings.Profile.FromPerson] = "来自 {0}",
        [KinnectStrings.Profile.Parents] = "父母",
        [KinnectStrings.Profile.NoParents] = "没有记录父母。",
        [KinnectStrings.Profile.Primary] = "主要",
        [KinnectStrings.Profile.WhoCanSeeThis] = "谁可以查看",
        [KinnectStrings.Profile.OpenInTree] = "在家谱中打开",
        [KinnectStrings.Profile.FamilyMember] = "家族成员",
        [KinnectStrings.Profile.VisibilitySaved] = "已保存谁可以查看这些父母。",
        [KinnectStrings.Profile.SpouseRelationships] = "配偶关系",
        [KinnectStrings.Profile.SpouseEditHint] = "勾选下方复选框，为每对伴侣记录订婚、结婚或离婚详情。",
        [KinnectStrings.Profile.NoSpouseLinks] = "没有记录配偶关联。",
        [KinnectStrings.Profile.AddEngagement] = "添加订婚",
        [KinnectStrings.Profile.AddMarriage] = "添加结婚",
        [KinnectStrings.Profile.AddDivorce] = "添加离婚",
        [KinnectStrings.Profile.SaveDates] = "保存日期",
        [KinnectStrings.Profile.Engaged] = "订婚：{0}",
        [KinnectStrings.Profile.Married] = "结婚：{0}",
        [KinnectStrings.Profile.Divorced] = "离婚：{0}",
        [KinnectStrings.Profile.Annotate] = "标注",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "是否也对姓为 '{0}' 的直系祖先和后代将姓氏显示在前？",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "是否也对姓为 '{0}' 的直系祖先和后代将名字显示在前？",
        [KinnectStrings.Profile.Saved] = "已保存。",
        [KinnectStrings.Profile.PhotoSaved] = "照片已保存。",
        [KinnectStrings.Profile.VideoSaved] = "视频已保存。",
        [KinnectStrings.Profile.DocumentSaved] = "文档已保存。",
        [KinnectStrings.Profile.PictureSaved] = "头像已保存。",
        [KinnectStrings.Profile.SpouseDatesSaved] = "配偶日期已保存。",
        [KinnectStrings.Profile.EventSaved] = "事件已保存。",
        [KinnectStrings.Profile.EventAdded] = "事件已添加。",
        [KinnectStrings.Profile.DeleteNamed] = "删除 {0}？",
        [KinnectStrings.Profile.PhotoDeleted] = "照片已删除。",
        [KinnectStrings.Profile.VideoDeleted] = "视频已删除。",
        [KinnectStrings.Profile.DocumentDeleted] = "文档已删除。",
        [KinnectStrings.Profile.ThisEvent] = "此事件",
        [KinnectStrings.Profile.EventDeleted] = "事件已删除。",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "那些亲属已经有此事件。",
        [KinnectStrings.Profile.CopiedToOne] = "已复制给 1 位亲属。",
        [KinnectStrings.Profile.CopiedToMany] = "已复制给 {0} 位亲属。",
        [KinnectStrings.Profile.SelectUserToLink] = "请选择要关联的用户。",
        [KinnectStrings.Profile.AccountLinked] = "账户已关联。",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "账户已取消关联。请选择正确的人物。",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "账户已取消关联并锁定。",
        [KinnectStrings.Profile.Event] = "事件",
        [KinnectStrings.AdminUsers.Title] = "用户",
        [KinnectStrings.AdminUsers.Role] = "角色",
        [KinnectStrings.AdminUsers.Person] = "人物",
        [KinnectStrings.AdminUsers.Unlink] = "取消关联",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "没有未关联的人物",
        [KinnectStrings.AdminUsers.SelectPerson] = "选择人物",
        [KinnectStrings.AdminUsers.Link] = "关联",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "批准前请先关联人物",
        [KinnectStrings.AdminUsers.Approve] = "批准",
        [KinnectStrings.AdminUsers.Lock] = "锁定",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "请选择要关联的人物。",
        [KinnectStrings.AdminUsers.AccountLinked] = "账户已关联。",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "账户已取消关联。请选择正确的人物。",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "账户已取消关联并锁定。",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "批准前请先将此账户关联到人物。",
        [KinnectStrings.AdminBackups.Title] = "人物备份",
        [KinnectStrings.AdminBackups.BackUpNow] = "立即备份",
        [KinnectStrings.AdminBackups.EmptyTitle] = "还没有备份",
        [KinnectStrings.AdminBackups.EmptyDescription] = "每周作业会在此写入一份，你也可以现在创建。",
        [KinnectStrings.AdminBackups.Restore] = "恢复",
        [KinnectStrings.AdminBackups.Written] = "备份已写入。",
        [KinnectStrings.AdminBackups.Restored] = "已恢复。",
        [KinnectStrings.AdminBackups.Deleted] = "备份已删除。",
        [KinnectStrings.AdminSettings.Title] = "设置",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect 从数据库读取这些设置。如果某个部分从未保存过，首次需要时会导入 appsettings.json 或 docker compose 环境中的值，之后以数据库为准。",
        [KinnectStrings.AdminSettings.Images] = "图像",
        [KinnectStrings.AdminSettings.Documents] = "文档",
        [KinnectStrings.AdminSettings.Videos] = "视频",
        [KinnectStrings.AdminSettings.Email] = "电子邮箱",
        [KinnectStrings.AdminSettings.FamilyTree] = "家谱",
        [KinnectStrings.AdminSettings.Backups] = "备份",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "上传时缩小照片",
        [KinnectStrings.AdminSettings.MaxWidth] = "最大宽度（px）",
        [KinnectStrings.AdminSettings.MaxHeight] = "最大高度（px）",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG 质量（1 到 100）",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "缩略图宽度（px）",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "缩略图高度（px）",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "缩略图质量（1 到 100）",
        [KinnectStrings.AdminSettings.SaveImages] = "保存图像设置",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "允许的文件扩展名",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "用逗号分隔并带上前导点，例如 .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "最大上传（MB）",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "缩小上传的图像（PDF 文件保持不变）",
        [KinnectStrings.AdminSettings.SaveDocuments] = "保存文档设置",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "FFmpeg 工具文件夹",
        [KinnectStrings.AdminSettings.FfmpegHint] = "存放 ffmpeg 和 ffprobe 的文件夹。留空则先在常见位置查找，然后下载一份。",
        [KinnectStrings.AdminSettings.CompressVideos] = "上传后压缩视频",
        [KinnectStrings.AdminSettings.MaximumSize] = "最大尺寸",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "已在此尺寸内的视频保持原样。横置的视频会转为正向，且在新文件没有明显变大时保留。更大的视频会缩小以适应，若结果不比原文件更小则丢弃。",
        [KinnectStrings.AdminSettings.Crf] = "质量（CRF，0 到 51）",
        [KinnectStrings.AdminSettings.CrfHint] = "数值越低质量越好、文件越大。18 到 28 比较合适。",
        [KinnectStrings.AdminSettings.AudioBitrate] = "音频比特率（kbps）",
        [KinnectStrings.AdminSettings.SaveVideos] = "保存视频设置",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP 主机",
        [KinnectStrings.AdminSettings.Port] = "端口",
        [KinnectStrings.AdminSettings.UseSsl] = "使用 SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "用户名",
        [KinnectStrings.AdminSettings.Password] = "密码",
        [KinnectStrings.AdminSettings.PasswordSaved] = "已保存。输入即可替换。",
        [KinnectStrings.AdminSettings.RemovePassword] = "删除已保存的密码",
        [KinnectStrings.AdminSettings.FromAddress] = "发件地址",
        [KinnectStrings.AdminSettings.FromName] = "发件人名称",
        [KinnectStrings.AdminSettings.PasswordHint] = "密码按输入内容保存在数据库中，不会在此再次显示。",
        [KinnectStrings.AdminSettings.EmailOff] = "在保存主机和发件地址之前，电子邮件处于关闭状态。",
        [KinnectStrings.AdminSettings.SaveEmail] = "保存电子邮件设置",
        [KinnectStrings.AdminSettings.MaxGenerations] = "最多显示的世代数（1 到 {0}）",
        [KinnectStrings.AdminSettings.GenerationsHint] = "同时适用于祖先和后代。每个人仍可在此上限内选择自己的数量。",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "以大写显示姓氏",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "用于家谱、资料、消息以及 Kinnect 的其余部分。姓名在数据库中保持输入原样，正在编辑的资料也会这样显示。",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "默认姓名顺序",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "名字在前",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "姓氏在前",
        [KinnectStrings.AdminSettings.NameOrderHint] = "用于保存此设置之后添加的人物，包括 GEDCOM 导入。每个资料仍可选择自己的顺序。",
        [KinnectStrings.AdminSettings.SaveTree] = "保存家谱设置",
        [KinnectStrings.AdminSettings.KeepCount] = "保留的人物备份数量（0 到 100）",
        [KinnectStrings.AdminSettings.KeepHint] = "保留最新的文件。零表示保留全部备份。每周备份和“立即备份”会在写入新文件前删除较旧的文件。",
        [KinnectStrings.AdminSettings.SaveBackups] = "保存备份设置",
        [KinnectStrings.AdminSettings.ImagesSaved] = "图像设置已保存。",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "文档设置已保存。",
        [KinnectStrings.AdminSettings.VideosSaved] = "视频设置已保存。",
        [KinnectStrings.AdminSettings.EmailSaved] = "电子邮件设置已保存。",
        [KinnectStrings.AdminSettings.TreeSaved] = "家谱设置已保存。",
        [KinnectStrings.AdminSettings.BackupsSaved] = "备份设置已保存。",
        [KinnectStrings.Export.Title] = "导出 GEDCOM",
        [KinnectStrings.Export.Hint] = "勾选的部分会从 Kinnect 更新为最新内容。导入文件中的其余内容（包括 Kinnect 不使用的标签）会保留。",
        [KinnectStrings.Export.Format] = "格式",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X 是家谱的转换结果。Kinnect 不使用的标签不会复制进去。",
        [KinnectStrings.Export.NamesAndSex] = "姓名和性别",
        [KinnectStrings.Export.Families] = "家庭",
        [KinnectStrings.Export.IncludePrivate] = "包含私密父母关联",
        [KinnectStrings.Export.IncludePrivateHint] = "仅管理员或仅该子女可见的父母。除非勾选此项，否则不会包含。",
        [KinnectStrings.Export.GedcomXMedia] = "照片、视频和文档会与 GEDCOM X 文档一起打包到 zip 文件中。",
        [KinnectStrings.Export.GedzipMedia] = "照片、视频和文档会与 GEDCOM 一起打包到 GEDZIP 文件（.gdz）中。这是普通的 zip 压缩包。若要自行打开，请将扩展名改为 .zip，并用任意 zip 工具解压。",
        [KinnectStrings.Export.Start] = "导出",
        [KinnectStrings.Export.Ready] = "文件已准备好。",
        [KinnectStrings.Export.Download] = "下载",
        [KinnectStrings.Export.Preparing] = "正在准备导出…",
        [KinnectStrings.Export.Writing] = "正在写入文件…",
        [KinnectStrings.Export.Failed] = "GEDCOM 导出失败。",
        [KinnectStrings.Upload.Failed] = "上传失败。",
        [KinnectStrings.Upload.SearchPlace] = "搜索地点",
        [KinnectStrings.Upload.Place] = "地点",
        [KinnectStrings.Lightbox.ShowAnnotations] = "显示标注",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "这张照片中的人物",
        [KinnectStrings.Lightbox.NobodyTagged] = "还没有标记任何人。",
        [KinnectStrings.Lightbox.RemoveTag] = "移除标记",
        [KinnectStrings.Lightbox.TagPlaceholder] = "输入姓名以标记...",
        [KinnectStrings.Lightbox.Annotations] = "标注",
        [KinnectStrings.Lightbox.Rectangle] = "矩形",
        [KinnectStrings.Lightbox.Polygon] = "多边形",
        [KinnectStrings.Lightbox.EditText] = "编辑文本",
        [KinnectStrings.Lightbox.DeleteSelected] = "删除所选",
        [KinnectStrings.Lightbox.SaveAnnotations] = "保存标注",
        [KinnectStrings.Lightbox.ReadOnly] = "只读",
        [KinnectStrings.Lightbox.SelectAnnotation] = "请先选择一个标注。",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "标注已保存。",
        [KinnectStrings.Lightbox.UnsavedClose] = "标注尚未保存。确定要关闭编辑器吗？",
        [KinnectStrings.Identity.SignIn] = "登录",
        [KinnectStrings.Identity.SignInHint] = "使用你的 Kinnect 账户继续。",
        [KinnectStrings.Identity.RememberMe] = "记住我",
        [KinnectStrings.Identity.ForgotPassword] = "忘记密码？",
        [KinnectStrings.Identity.RegisterNew] = "注册为新用户",
        [KinnectStrings.Identity.ResendConfirmation] = "重新发送确认邮件",
        [KinnectStrings.Identity.Locked] = "此账户已锁定。如果你刚刚注册，管理员仍需批准。",
        [KinnectStrings.Identity.InvalidLogin] = "登录尝试无效。",
        [KinnectStrings.Identity.Password] = "密码",
        [KinnectStrings.Identity.Register] = "注册",
        [KinnectStrings.Identity.RegisterHint] = "注册后，管理员会审核你的账户，然后你才能登录。",
        [KinnectStrings.Identity.ConfirmPassword] = "确认密码",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "已有账户？登录",
        [KinnectStrings.Identity.PasswordLength] = "{0} 必须至少 {2} 个字符，最多 {1} 个字符。",
        [KinnectStrings.Identity.PasswordMismatch] = "密码与确认密码不一致。",
        [KinnectStrings.Identity.EmailInvalid] = "{0} 字段不是有效的电子邮箱地址。",
        [KinnectStrings.Identity.Required] = "{0} 字段为必填项。",
        [KinnectStrings.Identity.RegistrationSubmitted] = "注册已提交",
        [KinnectStrings.Identity.RegistrationBody] = "你的账户已创建，正在等待管理员批准。管理员会审核你的申请，并将账户关联到家族成员记录。账户获批后即可登录。",
        [KinnectStrings.Identity.GoToLogin] = "前往登录",
        [KinnectStrings.Identity.SignOut] = "退出登录",
        [KinnectStrings.Identity.SignOutHint] = "退出 Kinnect 并返回登录页。",
        [KinnectStrings.Api.AlreadyLinked] = "该人物已关联账户。",
        [KinnectStrings.Api.EmailRequired] = "必须填写电子邮箱地址。",
        [KinnectStrings.Api.InviteFailed] = "无法发送邀请邮件。请检查 SMTP 设置。",
        [KinnectStrings.Api.FileTypeNotAllowed] = "不允许文件类型 '{0}'。允许的类型：{1}",
        [KinnectStrings.Api.FileTooLarge] = "文件大小超过允许的最大值 {0} MB。",
        [KinnectStrings.Api.AdminOnlyImport] = "只有管理员可以导入 GEDCOM。",
        [KinnectStrings.Api.ImportOnce] = "GEDCOM 导入仅在首次设置时可用一次。",
        [KinnectStrings.Api.SelectGedcomFile] = "请选择要导入的 GEDCOM 文件。",
        [KinnectStrings.Error.Title] = "错误",
        [KinnectStrings.NotFound.Title] = "未找到",
        [KinnectStrings.AccessDenied.Title] = "拒绝访问",
        [KinnectStrings.Me.Title] = "我的资料",
        [KinnectStrings.Messages.Title] = "消息",
    };
}
