using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Japanese text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "自分自身を配偶者として追加することはできません。",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "配偶者関係はすでに存在します。",
        [KinnectServicesStrings.Person.NotFound] = "人物が見つかりません。",
        [KinnectServicesStrings.Person.NoPersonLinked] = "このユーザーに紐づく人物レコードがありません。",
        [KinnectServicesStrings.Person.AlreadyLinked] = "このユーザーアカウントはすでに別の人物に紐づいています。",
        [KinnectServicesStrings.Person.SpouseNotFound] = "配偶者関係が見つかりません。",
        [KinnectServicesStrings.Person.VersionNotFound] = "バージョンが見つかりません。",
        [KinnectServicesStrings.Person.VersionUnreadable] = "バージョンデータを読み取れませんでした。",
        [KinnectServicesStrings.Person.ChooseContactType] = "連絡先の種類を選んでください。",
        [KinnectServicesStrings.Person.ContactTooLong] = "連絡先の値は最大 {0} 文字です。",
        [KinnectServicesStrings.Person.TooManyContacts] = "プロフィールに登録できる連絡先は最大 {0} 件です。",
        [KinnectServicesStrings.Person.LinkNeedsName] = "リンクに名前を付けてください。",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "リンク名は最大 {0} 文字です。",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "リンクには http または https のアドレスが必要です。",
        [KinnectServicesStrings.Person.TooManyLinks] = "プロフィールに登録できるリンクは最大 {0} 件です。",
        [KinnectServicesStrings.Chat.MessageRequired] = "メッセージ本文が必要です。",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "宛先のユーザーが見つかりません。",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "ルーム名が必要です。",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "その名前のルームはすでに存在します。",
        [KinnectServicesStrings.Chat.RoomNotFound] = "ルームが見つかりません。",
        [KinnectServicesStrings.Chat.MessageNotFound] = "メッセージが見つかりません。",
        [KinnectServicesStrings.Chat.UserNotFound] = "ユーザーが見つかりません。",
        [KinnectServicesStrings.Backup.InvalidFile] = "バックアップファイルが無効です。",
        [KinnectServicesStrings.Backup.Unreadable] = "バックアップファイルを読み取れませんでした。",
        [KinnectServicesStrings.Backup.Unsupported] = "対応していないか、空のバックアップファイルです。",
        [KinnectServicesStrings.Backup.NoPeople] = "バックアップに人物が含まれていません。",
        [KinnectServicesStrings.Backup.RestoreFailed] = "復元に失敗しました。変更は適用されていません。",
        [KinnectServicesStrings.Backup.FileNameRequired] = "ファイル名が必要です。",
        [KinnectServicesStrings.Backup.InvalidFileName] = "ファイル名が無効です。",
        [KinnectServicesStrings.Backup.NotRecognized] = "認識できるバックアップファイルではありません。",
        [KinnectServicesStrings.Backup.InvalidPath] = "パスが無効です。",
        [KinnectServicesStrings.Backup.NotFound] = "バックアップファイルが見つかりません。",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "それらの人物はまだ Kinnect にいません。",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "アーカイブに GEDCOM（.ged または .gedcom）または GEDCOM X ドキュメントが含まれていません。",
        [KinnectServicesStrings.Gedcom.Unreadable] = "ファイルを GEDCOM として読み取れませんでした。",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "GEDCOM のインポートに失敗しました: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: 家族 {1} への出生リンクをスキップしました。出生時の両親は1組だけです。",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: 続柄 '{2}' はサポートされていないため、家族 {1} へのリンクをスキップしました。対応しているのは出生、養子、里子のみです。",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: その家族がファイルにないため、家族 {1} へのリンクをスキップしました。",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: ファイルに両親がいないため、家族 {1} へのリンクをスキップしました。",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: 家族 {2} への {1} リンクをスキップしました。{3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "「{0}」をスキップしました: ウェブページやメールアドレスへのリンクはインポートされません。",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "「{0}」をスキップしました: ファイルではなくフォルダーを指しています。",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "「{0}」は zip ファイル内に見つかりませんでした。",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "「{0}」をスキップしました: ファイルが {1} MB を超えています。",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "「{0}」をスキップしました: ファイルを読み取れませんでした。",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM は {0} 件のメディアファイルを参照していますが、アップロードされたのは .ged だけです。インポートするには、GEDCOM ファイルとメディアフォルダーを含む .zip または .gdz をアップロードしてください。",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "表示していないメディア警告があと {0} 件あります。",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "両親の組には1人または2人が必要です。",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} に同じ親が2回記載されています。",
        [KinnectServicesStrings.Parents.OwnParent] = "自分自身を親にすることはできません。",
        [KinnectServicesStrings.Parents.OwnAncestor] = "それでは {0} が自分自身の祖先になってしまいます。",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} は {1} より前に生まれることはできません。",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "{0} の両親の日付を、本人の出生より前にすることはできません。",
        [KinnectServicesStrings.Parents.ThatPerson] = "その人物",
        [KinnectServicesStrings.Parents.Hidden] = "それらの親は追加できません。",
        [KinnectServicesStrings.Parents.ChooseType] = "出生、養子、里子のいずれかを選んでください。",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "両親の組には父、母、またはその両方が必要です。",
        [KinnectServicesStrings.Parents.PersonGone] = "その人物はもう家族にいません。",
        [KinnectServicesStrings.Parents.NeedRealDate] = "1987、1987-06、1987-06-14 のような実際の日付を使ってください。",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} にはすでに出生時の両親がいます。",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} にはすでにその両親の組があります。",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "これらの親を誰が見られるかを制限できるのは、管理者または本人だけです。",
        [KinnectServicesStrings.Parents.Gone] = "それらの親はもういません。",
        [KinnectServicesStrings.Event.NotFound] = "イベントが見つかりません。",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} は1回しか追加できません。",
        [KinnectServicesStrings.Event.ChooseRelative] = "親族を少なくとも1人選んでください。",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} は1人の人物に属するため、コピーできません。",
        [KinnectServicesStrings.Event.ChooseRelation] = "配偶者、親、兄弟姉妹、または子を選んでください。",
        [KinnectServicesStrings.Event.NotOnTimeline] = "このイベント種類はタイムラインに保存されません。",
        [KinnectServicesStrings.Post.AuthorNotFound] = "投稿者の人物が見つかりません。",
        [KinnectServicesStrings.Post.NotFound] = "投稿が見つかりません。",
        [KinnectServicesStrings.Settings.InvalidValue] = "値が無効です。",
        [KinnectServicesStrings.Settings.NeedExtension] = "ファイル拡張子を少なくとも1つ許可してください。",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' は FFmpeg が認識する動画サイズではありません。Hd720 または Hd1080 を試してください。",
        [KinnectServicesStrings.Settings.InvalidEmail] = "有効なメールアドレスではありません。",
        [KinnectServicesStrings.Video.NotFound] = "動画が見つかりません。",
        [KinnectServicesStrings.Video.FileOpen] = "動画ファイルが別のプログラムで開いたままのため、削除できませんでした。",
        [KinnectServicesStrings.Photo.NotFound] = "写真が見つかりません。",
        [KinnectServicesStrings.Photo.LoadFailed] = "作成した写真を読み込めませんでした。",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "この写真には EXIF の GPS 座標があるため、場所の編集はできません。",
        [KinnectServicesStrings.Document.NotFound] = "ドキュメントが見つかりません。",
        [KinnectServicesStrings.Email.MentionedSubject] = "Kinnect であなたがメンションされました",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Kinnect に未読メッセージがあります",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Kinnect に未読メッセージが {0} 件あります",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Kinnect であなたがメンションされました（未読メッセージ {0}{1}）。",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Kinnect に未読メッセージ（{0}{1}）が届いています。",
        [KinnectServicesStrings.Email.PluralS] = "件",
        [KinnectServicesStrings.Email.Body] = "{0} さん、こんにちは。\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nログインして内容を確認し、返信してください。\r\n\r\n— Kinnect チーム",
    };
}
