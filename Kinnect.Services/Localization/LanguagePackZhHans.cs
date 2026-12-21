using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Simplified Chinese text for service messages, GEDCOM warnings, and emails.</summary>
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
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "不能将自己添加为配偶。",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "配偶关系已存在。",
        [KinnectServicesStrings.Person.NotFound] = "未找到该人物。",
        [KinnectServicesStrings.Person.NoPersonLinked] = "此用户未关联人物记录。",
        [KinnectServicesStrings.Person.AlreadyLinked] = "此用户账户已关联到另一人物。",
        [KinnectServicesStrings.Person.SpouseNotFound] = "未找到配偶关系。",
        [KinnectServicesStrings.Person.VersionNotFound] = "未找到该版本。",
        [KinnectServicesStrings.Person.VersionUnreadable] = "无法读取版本数据。",
        [KinnectServicesStrings.Person.ChooseContactType] = "请选择联系方式类型。",
        [KinnectServicesStrings.Person.ContactTooLong] = "联系方式最多 {0} 个字符。",
        [KinnectServicesStrings.Person.TooManyContacts] = "一个资料最多可有 {0} 个联系方式。",
        [KinnectServicesStrings.Person.LinkNeedsName] = "请为链接填写名称。",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "链接名称最多 {0} 个字符。",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "链接需要 http 或 https 地址。",
        [KinnectServicesStrings.Person.TooManyLinks] = "一个资料最多可有 {0} 个链接。",
        [KinnectServicesStrings.Chat.MessageRequired] = "必须填写消息内容。",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "未找到收件用户。",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "必须填写房间名称。",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "已存在同名房间。",
        [KinnectServicesStrings.Chat.RoomNotFound] = "未找到该房间。",
        [KinnectServicesStrings.Chat.MessageNotFound] = "未找到该消息。",
        [KinnectServicesStrings.Chat.UserNotFound] = "未找到该用户。",
        [KinnectServicesStrings.Backup.InvalidFile] = "备份文件无效。",
        [KinnectServicesStrings.Backup.Unreadable] = "无法读取或解析备份文件。",
        [KinnectServicesStrings.Backup.Unsupported] = "备份文件不受支持或为空。",
        [KinnectServicesStrings.Backup.NoPeople] = "备份中没有任何人物。",
        [KinnectServicesStrings.Backup.RestoreFailed] = "恢复失败。未应用任何更改。",
        [KinnectServicesStrings.Backup.FileNameRequired] = "必须填写文件名。",
        [KinnectServicesStrings.Backup.InvalidFileName] = "文件名无效。",
        [KinnectServicesStrings.Backup.NotRecognized] = "不是可识别的备份文件。",
        [KinnectServicesStrings.Backup.InvalidPath] = "路径无效。",
        [KinnectServicesStrings.Backup.NotFound] = "未找到备份文件。",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "这些人还不在 Kinnect 中。",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "压缩包中没有 GEDCOM（.ged 或 .gedcom）或 GEDCOM X 文档。",
        [KinnectServicesStrings.Gedcom.Unreadable] = "无法将该文件作为 GEDCOM 读取。",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "GEDCOM 导入失败：{0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}：已跳过与家庭 {1} 的出生关联。一个人只能有一组亲生父母。",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}：因谱系 '{2}' 不受支持，已跳过与家庭 {1} 的关联。仅支持出生、收养和寄养。",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}：文件中没有该家庭，已跳过与家庭 {1} 的关联。",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}：文件中该家庭没有父母，已跳过与家庭 {1} 的关联。",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}：已跳过与家庭 {2} 的 {1} 关联。{3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "已跳过“{0}”：不会导入指向网页和电子邮箱的链接。",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "已跳过“{0}”：它指向的是文件夹，不是文件。",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "在 zip 文件中未找到“{0}”。",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "已跳过“{0}”：文件大于 {1} MB。",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "已跳过“{0}”：无法读取该文件。",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM 引用了 {0} 个媒体文件，但只上传了 .ged。要导入它们，请上传包含 GEDCOM 文件及其媒体文件夹的 .zip 或 .gdz。",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "还有 {0} 条媒体警告未显示。",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "一组父母需要一人或两人。",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} 将同一位父母列出了两次。",
        [KinnectServicesStrings.Parents.OwnParent] = "一个人不能成为自己的父母。",
        [KinnectServicesStrings.Parents.OwnAncestor] = "那样会让 {0} 成为自己的祖先。",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} 不能出生在 {1} 之前。",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "{0} 的父母日期不能早于其出生日期。",
        [KinnectServicesStrings.Parents.ThatPerson] = "该人物",
        [KinnectServicesStrings.Parents.Hidden] = "无法添加这些父母。",
        [KinnectServicesStrings.Parents.ChooseType] = "请选择出生、收养或寄养。",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "一组父母需要父亲、母亲或两者。",
        [KinnectServicesStrings.Parents.PersonGone] = "该人物已不在家族中。",
        [KinnectServicesStrings.Parents.NeedRealDate] = "请使用真实日期，例如 1987、1987-06 或 1987-06-14。",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} 已有亲生父母。",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} 已有该组父母。",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "只有管理员或本人可以限制谁能看到这些父母。",
        [KinnectServicesStrings.Parents.Gone] = "这些父母已不存在。",
        [KinnectServicesStrings.Event.NotFound] = "未找到该事件。",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} 只能添加一次。",
        [KinnectServicesStrings.Event.ChooseRelative] = "请至少选择一位亲属。",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} 属于一个人，无法复制。",
        [KinnectServicesStrings.Event.ChooseRelation] = "请选择配偶、父母、兄弟姐妹或子女。",
        [KinnectServicesStrings.Event.NotOnTimeline] = "此事件类型不会保存在时间线上。",
        [KinnectServicesStrings.Post.AuthorNotFound] = "未找到作者人物。",
        [KinnectServicesStrings.Post.NotFound] = "未找到该帖子。",
        [KinnectServicesStrings.Settings.InvalidValue] = "值无效。",
        [KinnectServicesStrings.Settings.NeedExtension] = "请至少允许一种文件扩展名。",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' 不是 FFmpeg 支持的视频尺寸。请尝试 Hd720 或 Hd1080。",
        [KinnectServicesStrings.Settings.InvalidEmail] = "这不是有效的电子邮箱地址。",
        [KinnectServicesStrings.Video.NotFound] = "未找到该视频。",
        [KinnectServicesStrings.Video.FileOpen] = "视频文件仍在其他程序中打开，因此无法删除。",
        [KinnectServicesStrings.Photo.NotFound] = "未找到该照片。",
        [KinnectServicesStrings.Photo.LoadFailed] = "无法加载已创建的照片。",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "此照片含有来自 EXIF 的 GPS 坐标，不允许修改位置。",
        [KinnectServicesStrings.Document.NotFound] = "未找到该文档。",
        [KinnectServicesStrings.Email.MentionedSubject] = "有人在 Kinnect 上提到了你",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "你在 Kinnect 上有一条未读消息",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "你在 Kinnect 上有 {0} 条未读消息",
        [KinnectServicesStrings.Email.MentionedWaiting] = "有人在 Kinnect 上提到了你（未读消息 {0}{1}）。",
        [KinnectServicesStrings.Email.UnreadWaiting] = "你在 Kinnect 上有未读消息 {0}{1} 待查看。",
        [KinnectServicesStrings.Email.PluralS] = "条",
        [KinnectServicesStrings.Email.Body] = "{0}，你好：\r\n\r\n{1}\r\n\r\n{2}\r\n\r\n请登录以阅读并回复。\r\n\r\n— Kinnect 团队",
    };
}
