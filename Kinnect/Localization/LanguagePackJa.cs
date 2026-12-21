using Localize;

namespace Kinnect.Localization;

/// <summary>Japanese text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "人物を検索",
        [KinnectStrings.Shell.MyProfile] = "マイプロフィール",
        [KinnectStrings.Shell.Home] = "ホーム",
        [KinnectStrings.Shell.FamilyTree] = "家系図",
        [KinnectStrings.Shell.Map] = "地図",
        [KinnectStrings.Shell.Messages] = "メッセージ",
        [KinnectStrings.Shell.PersonBackups] = "人物バックアップ",
        [KinnectStrings.Shell.Settings] = "設定",
        [KinnectStrings.Shell.Logs] = "ログ",
        [KinnectStrings.Shell.Jobs] = "ジョブ",
        [KinnectStrings.Shell.Users] = "ユーザー",
        [KinnectStrings.Shell.Admin] = "管理",
        [KinnectStrings.Common.Loading] = "読み込み中…",
        [KinnectStrings.Common.Save] = "保存",
        [KinnectStrings.Common.Cancel] = "キャンセル",
        [KinnectStrings.Common.Edit] = "編集",
        [KinnectStrings.Common.Delete] = "削除",
        [KinnectStrings.Common.Close] = "閉じる",
        [KinnectStrings.Common.Copy] = "コピー",
        [KinnectStrings.Common.Post] = "投稿",
        [KinnectStrings.Common.Name] = "名前",
        [KinnectStrings.Common.Email] = "メール",
        [KinnectStrings.Common.Year] = "年",
        [KinnectStrings.Common.Month] = "月",
        [KinnectStrings.Common.Day] = "日",
        [KinnectStrings.Common.Title] = "タイトル",
        [KinnectStrings.Common.Description] = "説明",
        [KinnectStrings.Common.Place] = "場所",
        [KinnectStrings.Common.Tags] = "タグ",
        [KinnectStrings.Common.Male] = "男性",
        [KinnectStrings.Common.Female] = "女性",
        [KinnectStrings.Common.Unknown] = "不明",
        [KinnectStrings.Common.Sex] = "性別",
        [KinnectStrings.Common.GivenNames] = "名",
        [KinnectStrings.Common.FamilyName] = "姓",
        [KinnectStrings.Common.DateUnknown] = "日付不明",
        [KinnectStrings.Common.NoMatches] = "一致するものはありません。",
        [KinnectStrings.Common.Actions] = "操作",
        [KinnectStrings.Common.Upload] = "アップロード",
        [KinnectStrings.Common.Photo] = "写真",
        [KinnectStrings.Common.Video] = "動画",
        [KinnectStrings.Common.Document] = "ドキュメント",
        [KinnectStrings.Common.People] = "人物",
        [KinnectStrings.Common.Events] = "イベント",
        [KinnectStrings.Common.Photos] = "写真",
        [KinnectStrings.Common.Videos] = "動画",
        [KinnectStrings.Common.Documents] = "ドキュメント",
        [KinnectStrings.Common.Notes] = "メモ",
        [KinnectStrings.Common.Contacts] = "連絡先",
        [KinnectStrings.Home.Title] = "ホーム",
        [KinnectStrings.Home.NotLinked] = "アカウントはまだ人物に紐づいていません。",
        [KinnectStrings.Home.GetStarted] = "はじめる",
        [KinnectStrings.Home.LoadingFeed] = "フィードを読み込み中…",
        [KinnectStrings.Home.SharePlaceholder] = "家族に何かシェアする",
        [KinnectStrings.Home.EmptyTitle] = "まだ何もありません",
        [KinnectStrings.Home.EmptyDescription] = "家族の投稿、写真、動画がここに表示されます。",
        [KinnectStrings.People.Title] = "人物",
        [KinnectStrings.People.Searching] = "検索中…",
        [KinnectStrings.People.NoOneMatches] = "一致する人はいません",
        [KinnectStrings.People.TryDifferentName] = "別の名前で試してください。",
        [KinnectStrings.People.Deceased] = "故人",
        [KinnectStrings.Tree.Title] = "家系図",
        [KinnectStrings.Tree.People] = "人物",
        [KinnectStrings.Tree.ExportGedcom] = "GEDCOM をエクスポート",
        [KinnectStrings.Tree.FindMe] = "自分を探す",
        [KinnectStrings.Tree.Loading] = "家族を読み込み中…",
        [KinnectStrings.Tree.ViewProfile] = "プロフィールを見る",
        [KinnectStrings.Tree.NotLinked] = "誰にも紐づいていません",
        [KinnectStrings.Map.Title] = "地図",
        [KinnectStrings.Map.EmptyTitle] = "まだ場所がありません",
        [KinnectStrings.Map.EmptyDescription] = "プロフィールに場所を追加すると、ここに表示されます。",
        [KinnectStrings.Map.EventTitle] = "イベント地図",
        [KinnectStrings.Map.EventDescription] = "日付のあるイベントは古い順につながっています。",
        [KinnectStrings.Map.NoEventPlaces] = "イベントの場所がありません",
        [KinnectStrings.Map.EventsNeedLocation] = "場所のあるイベントがこの地図に表示されます。",
        [KinnectStrings.Map.WithoutLocation] = "場所なし {0} 件",
        [KinnectStrings.Map.EventsSuffix] = "{0} — イベント",
        [KinnectStrings.Map.PhotoTitle] = "写真地図",
        [KinnectStrings.Map.NoPhotoPlaces] = "写真の場所がありません",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "座標のある写真がこの地図に表示されます。",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — 写真",
        [KinnectStrings.Map.OnePhotoNoLocation] = "場所のない写真が 1 枚あります。",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "場所のない写真が {0} 枚あります。",
        [KinnectStrings.Onboarding.Title] = "ようこそ",
        [KinnectStrings.Onboarding.Welcome] = "Kinnect へようこそ",
        [KinnectStrings.Onboarding.ThisIsMe] = "これが自分です",
        [KinnectStrings.Onboarding.CreateProfile] = "プロフィールを作成",
        [KinnectStrings.Onboarding.WhichPerson] = "あなたはどの人物ですか？",
        [KinnectStrings.Onboarding.AlreadyInTree] = "すでに家系図にいます",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "この家系図はインポートされたため、アカウントはこれらの人物のいずれかである必要があります。",
        [KinnectStrings.Onboarding.SearchByName] = "名前で検索",
        [KinnectStrings.Onboarding.NoOneMatches] = "その検索に一致する人はいません。",
        [KinnectStrings.Onboarding.ImportGedcom] = "GEDCOM をインポート",
        [KinnectStrings.Onboarding.ImportHint] = "既存の家系図をインポートしてから、自分の名前を選んでください。これは一度だけ行えます。",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5、5.5.1、5.5.5、7.0 は .ged または .gedcom ファイルにできます。.zip または .gdz（GEDZIP）には写真を同梱できます。GEDCOM X は JSON、XML、またはドキュメントとメディアの zip として受け付けます。JSON または XML ファイル単体には写真は含まれません。.gdz ファイルは zip アーカイブです。自分で展開する場合は .zip に名前を変更してください。",
        [KinnectStrings.Onboarding.ImportButton] = "GEDCOM をインポート",
        [KinnectStrings.Onboarding.ImportSummary] = "インポートの概要",
        [KinnectStrings.Onboarding.PhotosNotFound] = "写真が見つかりません",
        [KinnectStrings.Onboarding.MediaSkipped] = "メディアをスキップしました",
        [KinnectStrings.Onboarding.ChooseFromImported] = "インポートした家系図から自分の名前を選んでください。",
        [KinnectStrings.Onboarding.EnterGivenNames] = "名を入力してください。",
        [KinnectStrings.Onboarding.CannotLink] = "その人物は紐づけできません。",
        [KinnectStrings.Onboarding.ImportComplete] = "インポートが完了しました。",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "インポートが完了しました。自分の名前を選んでください。",
        [KinnectStrings.Profile.Title] = "プロフィール",
        [KinnectStrings.Profile.NotFound] = "人物が見つかりません",
        [KinnectStrings.Profile.ViewOnTree] = "家系図で見る",
        [KinnectStrings.Profile.EventMap] = "イベント地図",
        [KinnectStrings.Profile.PhotoMap] = "写真地図",
        [KinnectStrings.Profile.About] = "概要",
        [KinnectStrings.Profile.Posts] = "投稿",
        [KinnectStrings.Profile.Timeline] = "タイムライン",
        [KinnectStrings.Profile.NamePrefix] = "接頭辞",
        [KinnectStrings.Profile.Suffix] = "接尾辞",
        [KinnectStrings.Profile.FamilyNameFirst] = "姓を先に表示",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Nguyen Thanh Ha のように、姓を先に書く名前向けです。",
        [KinnectStrings.Profile.Nickname] = "ニックネーム",
        [KinnectStrings.Profile.Occupation] = "職業",
        [KinnectStrings.Profile.Education] = "学歴",
        [KinnectStrings.Profile.Religion] = "宗教",
        [KinnectStrings.Profile.Deceased] = "故人",
        [KinnectStrings.Profile.Links] = "リンク",
        [KinnectStrings.Profile.UserAccount] = "ユーザーアカウント",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "未紐づけのアカウントはありません。",
        [KinnectStrings.Profile.SelectUser] = "ユーザーを選択",
        [KinnectStrings.Profile.LinkUser] = "ユーザーを紐づける",
        [KinnectStrings.Profile.ThisIsNotMe] = "これは自分ではありません",
        [KinnectStrings.Profile.UnlinkUser] = "ユーザーの紐づけを解除",
        [KinnectStrings.Profile.ProfilePicture] = "プロフィール写真",
        [KinnectStrings.Profile.UploadPicture] = "写真をアップロード",
        [KinnectStrings.Profile.ContactInfo] = "連絡先情報",
        [KinnectStrings.Profile.Location] = "場所",
        [KinnectStrings.Profile.AddLink] = "リンクを追加",
        [KinnectStrings.Profile.RemoveLink] = "リンクを削除",
        [KinnectStrings.Profile.AddContact] = "連絡先を追加",
        [KinnectStrings.Profile.ContactPlaceholder] = "住所、番号、または URL",
        [KinnectStrings.Profile.MoveUp] = "上へ移動",
        [KinnectStrings.Profile.MoveDown] = "下へ移動",
        [KinnectStrings.Profile.RemoveContact] = "連絡先を削除",
        [KinnectStrings.Profile.WritePost] = "投稿を書く",
        [KinnectStrings.Profile.EditEvent] = "イベントを編集",
        [KinnectStrings.Profile.CopyToRelatives] = "親族にコピー",
        [KinnectStrings.Profile.DeleteEvent] = "イベントを削除",
        [KinnectStrings.Profile.AddEvent] = "イベントを追加",
        [KinnectStrings.Profile.PlaceSearch] = "場所を検索",
        [KinnectStrings.Profile.SearchMedia] = "タイトル、説明、またはタグを検索",
        [KinnectStrings.Profile.Anyone] = "誰でも",
        [KinnectStrings.Profile.LocationFromPhoto] = "場所は写真から取得され、{0}, {1} のままです。",
        [KinnectStrings.Profile.LocationValue] = "場所: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "親族にも適用しますか？",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "親族にも適用しますか？",
        [KinnectStrings.Profile.AddPhoto] = "写真を追加",
        [KinnectStrings.Profile.UploadPhoto] = "写真をアップロード",
        [KinnectStrings.Profile.EditPhoto] = "写真を編集",
        [KinnectStrings.Profile.CommaSeparated] = "カンマ区切り",
        [KinnectStrings.Profile.PhotoPlace] = "写真の場所",
        [KinnectStrings.Profile.LinkedEvents] = "関連イベント",
        [KinnectStrings.Profile.AddVideo] = "動画を追加",
        [KinnectStrings.Profile.UploadVideo] = "動画をアップロード",
        [KinnectStrings.Profile.EditVideo] = "動画を編集",
        [KinnectStrings.Profile.Processing] = "処理中…",
        [KinnectStrings.Profile.AddDocument] = "ドキュメントを追加",
        [KinnectStrings.Profile.TagsCommaSeparated] = "タグ（カンマ区切り）",
        [KinnectStrings.Profile.UploadDocument] = "ドキュメントをアップロード",
        [KinnectStrings.Profile.EditDocument] = "ドキュメントを編集",
        [KinnectStrings.Profile.KnownAs] = "{0} として知られる",
        [KinnectStrings.Profile.ToPerson] = "{0} へ",
        [KinnectStrings.Profile.FromPerson] = "{0} から",
        [KinnectStrings.Profile.Parents] = "両親",
        [KinnectStrings.Profile.NoParents] = "両親は記録されていません。",
        [KinnectStrings.Profile.Primary] = "主",
        [KinnectStrings.Profile.WhoCanSeeThis] = "これを見られる人",
        [KinnectStrings.Profile.OpenInTree] = "家系図で開く",
        [KinnectStrings.Profile.FamilyMember] = "家族の一員",
        [KinnectStrings.Profile.VisibilitySaved] = "これらの親を見られる人を保存しました。",
        [KinnectStrings.Profile.SpouseRelationships] = "配偶者関係",
        [KinnectStrings.Profile.SpouseEditHint] = "下のチェックボックスをオンにして、各カップルの婚約、結婚、離婚の詳細を記録してください。",
        [KinnectStrings.Profile.NoSpouseLinks] = "配偶者のつながりは記録されていません。",
        [KinnectStrings.Profile.AddEngagement] = "婚約を追加",
        [KinnectStrings.Profile.AddMarriage] = "結婚を追加",
        [KinnectStrings.Profile.AddDivorce] = "離婚を追加",
        [KinnectStrings.Profile.SaveDates] = "日付を保存",
        [KinnectStrings.Profile.Engaged] = "婚約: {0}",
        [KinnectStrings.Profile.Married] = "結婚: {0}",
        [KinnectStrings.Profile.Divorced] = "離婚: {0}",
        [KinnectStrings.Profile.Annotate] = "注釈",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "姓が '{0}' の直系の先祖と子孫にも、姓を先に表示しますか？",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "姓が '{0}' の直系の先祖と子孫にも、名を先に表示しますか？",
        [KinnectStrings.Profile.Saved] = "保存しました。",
        [KinnectStrings.Profile.PhotoSaved] = "写真を保存しました。",
        [KinnectStrings.Profile.VideoSaved] = "動画を保存しました。",
        [KinnectStrings.Profile.DocumentSaved] = "ドキュメントを保存しました。",
        [KinnectStrings.Profile.PictureSaved] = "画像を保存しました。",
        [KinnectStrings.Profile.SpouseDatesSaved] = "配偶者の日付を保存しました。",
        [KinnectStrings.Profile.EventSaved] = "イベントを保存しました。",
        [KinnectStrings.Profile.EventAdded] = "イベントを追加しました。",
        [KinnectStrings.Profile.DeleteNamed] = "{0} を削除しますか？",
        [KinnectStrings.Profile.PhotoDeleted] = "写真を削除しました。",
        [KinnectStrings.Profile.VideoDeleted] = "動画を削除しました。",
        [KinnectStrings.Profile.DocumentDeleted] = "ドキュメントを削除しました。",
        [KinnectStrings.Profile.ThisEvent] = "このイベント",
        [KinnectStrings.Profile.EventDeleted] = "イベントを削除しました。",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "それらの親族にはすでにこのイベントがあります。",
        [KinnectStrings.Profile.CopiedToOne] = "親族 1 人にコピーしました。",
        [KinnectStrings.Profile.CopiedToMany] = "親族 {0} 人にコピーしました。",
        [KinnectStrings.Profile.SelectUserToLink] = "紐づけるユーザーを選択してください。",
        [KinnectStrings.Profile.AccountLinked] = "アカウントを紐づけました。",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "アカウントの紐づけを解除しました。正しい人物を選んでください。",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "アカウントの紐づけを解除し、ロックしました。",
        [KinnectStrings.Profile.Event] = "イベント",
        [KinnectStrings.AdminUsers.Title] = "ユーザー",
        [KinnectStrings.AdminUsers.Role] = "役割",
        [KinnectStrings.AdminUsers.Person] = "人物",
        [KinnectStrings.AdminUsers.Unlink] = "紐づけ解除",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "未紐づけの人物はいません",
        [KinnectStrings.AdminUsers.SelectPerson] = "人物を選択",
        [KinnectStrings.AdminUsers.Link] = "紐づける",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "承認する前に人物を紐づけてください",
        [KinnectStrings.AdminUsers.Approve] = "承認",
        [KinnectStrings.AdminUsers.Lock] = "ロック",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "紐づける人物を選択してください。",
        [KinnectStrings.AdminUsers.AccountLinked] = "アカウントを紐づけました。",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "アカウントの紐づけを解除しました。正しい人物を選んでください。",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "アカウントの紐づけを解除し、ロックしました。",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "承認する前に、このアカウントを人物に紐づけてください。",
        [KinnectStrings.AdminBackups.Title] = "人物バックアップ",
        [KinnectStrings.AdminBackups.BackUpNow] = "今すぐバックアップ",
        [KinnectStrings.AdminBackups.EmptyTitle] = "まだバックアップはありません",
        [KinnectStrings.AdminBackups.EmptyDescription] = "週次ジョブがここに書き込むか、今すぐ作成できます。",
        [KinnectStrings.AdminBackups.Restore] = "復元",
        [KinnectStrings.AdminBackups.Written] = "バックアップを書き込みました。",
        [KinnectStrings.AdminBackups.Restored] = "復元しました。",
        [KinnectStrings.AdminBackups.Deleted] = "バックアップを削除しました。",
        [KinnectStrings.AdminSettings.Title] = "設定",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect はこれらをデータベースから読み取ります。セクションが一度も保存されていない場合、最初に必要になったときに appsettings.json または docker compose 環境の値が取り込まれ、その後はデータベースの値が優先されます。",
        [KinnectStrings.AdminSettings.Images] = "画像",
        [KinnectStrings.AdminSettings.Documents] = "ドキュメント",
        [KinnectStrings.AdminSettings.Videos] = "動画",
        [KinnectStrings.AdminSettings.Email] = "メール",
        [KinnectStrings.AdminSettings.FamilyTree] = "家系図",
        [KinnectStrings.AdminSettings.Backups] = "バックアップ",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "アップロード時に写真を縮小する",
        [KinnectStrings.AdminSettings.MaxWidth] = "最大幅（px）",
        [KinnectStrings.AdminSettings.MaxHeight] = "最大高さ（px）",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG 品質（1〜100）",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "サムネイルの幅（px）",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "サムネイルの高さ（px）",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "サムネイル品質（1〜100）",
        [KinnectStrings.AdminSettings.SaveImages] = "画像設定を保存",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "許可するファイル拡張子",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "先頭のドット付きでカンマ区切り。例: .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "最大アップロード（MB）",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "アップロードした画像を縮小する（PDF ファイルはそのまま）",
        [KinnectStrings.AdminSettings.SaveDocuments] = "ドキュメント設定を保存",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "FFmpeg ツールのフォルダー",
        [KinnectStrings.AdminSettings.FfmpegHint] = "ffmpeg と ffprobe があるフォルダー。空のままにすると通常の場所を探し、その後コピーをダウンロードします。",
        [KinnectStrings.AdminSettings.CompressVideos] = "アップロード後に動画を圧縮する",
        [KinnectStrings.AdminSettings.MaximumSize] = "最大サイズ",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "このサイズ以内の動画はそのまま残します。横向きの動画は縦に直し、新しいファイルがあまり大きくならない場合はそれを使います。より大きい動画は収まるように縮小し、元より小さくならない場合はその結果を破棄します。",
        [KinnectStrings.AdminSettings.Crf] = "品質（CRF、0〜51）",
        [KinnectStrings.AdminSettings.CrfHint] = "値が小さいほど高品質でファイルが大きくなります。18〜28 が妥当です。",
        [KinnectStrings.AdminSettings.AudioBitrate] = "音声ビットレート（kbps）",
        [KinnectStrings.AdminSettings.SaveVideos] = "動画設定を保存",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP ホスト",
        [KinnectStrings.AdminSettings.Port] = "ポート",
        [KinnectStrings.AdminSettings.UseSsl] = "SSL / TLS を使う",
        [KinnectStrings.AdminSettings.Username] = "ユーザー名",
        [KinnectStrings.AdminSettings.Password] = "パスワード",
        [KinnectStrings.AdminSettings.PasswordSaved] = "保存済みです。置き換えるには入力してください。",
        [KinnectStrings.AdminSettings.RemovePassword] = "保存済みパスワードを削除",
        [KinnectStrings.AdminSettings.FromAddress] = "送信元アドレス",
        [KinnectStrings.AdminSettings.FromName] = "送信元の名前",
        [KinnectStrings.AdminSettings.PasswordHint] = "パスワードは入力したままデータベースに保存され、ここでは再表示されません。",
        [KinnectStrings.AdminSettings.EmailOff] = "ホストと送信元アドレスが保存されるまで、メールはオフです。",
        [KinnectStrings.AdminSettings.SaveEmail] = "メール設定を保存",
        [KinnectStrings.AdminSettings.MaxGenerations] = "表示する最大世代数（1〜{0}）",
        [KinnectStrings.AdminSettings.GenerationsHint] = "先祖と子孫の両方に適用されます。各人はこの上限まで自分の表示数を選べます。",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "姓を大文字で表示",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "家系図、プロフィール、メッセージ、その他の Kinnect で使われます。名前はデータベースでは入力どおりのままで、編集中のプロフィールもそのように表示します。",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "名前の既定の順序",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "名を先に",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "姓を先に",
        [KinnectStrings.AdminSettings.NameOrderHint] = "これを保存したあとに追加される人物（GEDCOM インポートを含む）に使われます。各プロフィールは独自の順序を選べます。",
        [KinnectStrings.AdminSettings.SaveTree] = "家系図設定を保存",
        [KinnectStrings.AdminSettings.KeepCount] = "保持する人物バックアップ数（0〜100）",
        [KinnectStrings.AdminSettings.KeepHint] = "新しいファイルが残ります。0 はすべてのバックアップを保持します。週次バックアップと「今すぐバックアップ」は、新しいファイルを書く前に古いファイルを削除します。",
        [KinnectStrings.AdminSettings.SaveBackups] = "バックアップ設定を保存",
        [KinnectStrings.AdminSettings.ImagesSaved] = "画像設定を保存しました。",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "ドキュメント設定を保存しました。",
        [KinnectStrings.AdminSettings.VideosSaved] = "動画設定を保存しました。",
        [KinnectStrings.AdminSettings.EmailSaved] = "メール設定を保存しました。",
        [KinnectStrings.AdminSettings.TreeSaved] = "家系図設定を保存しました。",
        [KinnectStrings.AdminSettings.BackupsSaved] = "バックアップ設定を保存しました。",
        [KinnectStrings.Export.Title] = "GEDCOM をエクスポート",
        [KinnectStrings.Export.Hint] = "チェックした部分は Kinnect から最新の内容に更新されます。インポートしたファイルのそれ以外（Kinnect が使わないタグを含む）はそのまま残ります。",
        [KinnectStrings.Export.Format] = "形式",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X は家系図の変換です。Kinnect が使わないタグはコピーされません。",
        [KinnectStrings.Export.NamesAndSex] = "名前と性別",
        [KinnectStrings.Export.Families] = "家族",
        [KinnectStrings.Export.IncludePrivate] = "非公開の親リンクを含める",
        [KinnectStrings.Export.IncludePrivateHint] = "管理者だけ、または子どもだけが見られる親です。チェックしない限り含まれません。",
        [KinnectStrings.Export.GedcomXMedia] = "写真、動画、ドキュメントは GEDCOM X ドキュメントとともに zip ファイルにまとめられます。",
        [KinnectStrings.Export.GedzipMedia] = "写真、動画、ドキュメントは GEDCOM とともに GEDZIP ファイル（.gdz）にまとめられます。これは通常の zip アーカイブです。自分で開くには、拡張子を .zip に変更し、任意の zip ツールで展開してください。",
        [KinnectStrings.Export.Start] = "エクスポート",
        [KinnectStrings.Export.Ready] = "ファイルの準備ができました。",
        [KinnectStrings.Export.Download] = "ダウンロード",
        [KinnectStrings.Export.Preparing] = "エクスポートを準備中…",
        [KinnectStrings.Export.Writing] = "ファイルを書き込み中…",
        [KinnectStrings.Export.Failed] = "GEDCOM のエクスポートに失敗しました。",
        [KinnectStrings.Upload.Failed] = "アップロードに失敗しました。",
        [KinnectStrings.Upload.SearchPlace] = "場所を検索",
        [KinnectStrings.Upload.Place] = "場所",
        [KinnectStrings.Lightbox.ShowAnnotations] = "注釈を表示",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "この写真の人物",
        [KinnectStrings.Lightbox.NobodyTagged] = "まだ誰もタグ付けされていません。",
        [KinnectStrings.Lightbox.RemoveTag] = "タグを削除",
        [KinnectStrings.Lightbox.TagPlaceholder] = "名前を入力してタグ付け...",
        [KinnectStrings.Lightbox.Annotations] = "注釈",
        [KinnectStrings.Lightbox.Rectangle] = "長方形",
        [KinnectStrings.Lightbox.Polygon] = "多角形",
        [KinnectStrings.Lightbox.EditText] = "テキストを編集",
        [KinnectStrings.Lightbox.DeleteSelected] = "選択項目を削除",
        [KinnectStrings.Lightbox.SaveAnnotations] = "注釈を保存",
        [KinnectStrings.Lightbox.ReadOnly] = "読み取り専用",
        [KinnectStrings.Lightbox.SelectAnnotation] = "先に注釈を選択してください。",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "注釈を保存しました。",
        [KinnectStrings.Lightbox.UnsavedClose] = "注釈は保存されていません。エディターを閉じてもよろしいですか？",
        [KinnectStrings.Identity.SignIn] = "サインイン",
        [KinnectStrings.Identity.SignInHint] = "続行するには Kinnect アカウントを使ってください。",
        [KinnectStrings.Identity.RememberMe] = "ログイン状態を保持",
        [KinnectStrings.Identity.ForgotPassword] = "パスワードをお忘れですか？",
        [KinnectStrings.Identity.RegisterNew] = "新しいユーザーとして登録",
        [KinnectStrings.Identity.ResendConfirmation] = "確認メールを再送",
        [KinnectStrings.Identity.Locked] = "このアカウントはロックされています。登録したばかりの場合は、管理者がまだ承認する必要があります。",
        [KinnectStrings.Identity.InvalidLogin] = "ログインに失敗しました。",
        [KinnectStrings.Identity.Password] = "パスワード",
        [KinnectStrings.Identity.Register] = "登録",
        [KinnectStrings.Identity.RegisterHint] = "登録後、ログインする前に管理者がアカウントを確認します。",
        [KinnectStrings.Identity.ConfirmPassword] = "パスワードの確認",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "すでにアカウントをお持ちですか？ ログイン",
        [KinnectStrings.Identity.PasswordLength] = "{0} は {2} 文字以上、最大 {1} 文字である必要があります。",
        [KinnectStrings.Identity.PasswordMismatch] = "パスワードと確認用パスワードが一致しません。",
        [KinnectStrings.Identity.EmailInvalid] = "{0} フィールドは有効なメールアドレスではありません。",
        [KinnectStrings.Identity.Required] = "{0} フィールドは必須です。",
        [KinnectStrings.Identity.RegistrationSubmitted] = "登録を送信しました",
        [KinnectStrings.Identity.RegistrationBody] = "アカウントが作成され、管理者の承認待ちです。管理者が申請を確認し、アカウントを家族の人物レコードに紐づけます。承認されるとログインできます。",
        [KinnectStrings.Identity.GoToLogin] = "ログインへ",
        [KinnectStrings.Identity.SignOut] = "サインアウト",
        [KinnectStrings.Identity.SignOutHint] = "Kinnect からサインアウトしてログインページに戻ります。",
        [KinnectStrings.Api.AlreadyLinked] = "この人物にはすでにアカウントが紐づいています。",
        [KinnectStrings.Api.EmailRequired] = "メールアドレスが必要です。",
        [KinnectStrings.Api.InviteFailed] = "招待メールを送信できませんでした。SMTP 設定を確認してください。",
        [KinnectStrings.Api.FileTypeNotAllowed] = "ファイル種類 '{0}' は許可されていません。許可されている種類: {1}",
        [KinnectStrings.Api.FileTooLarge] = "ファイルサイズが許可された最大サイズ {0} MB を超えています。",
        [KinnectStrings.Api.AdminOnlyImport] = "GEDCOM をインポートできるのは管理者だけです。",
        [KinnectStrings.Api.ImportOnce] = "GEDCOM のインポートは初回セットアップ時に一度だけ利用できます。",
        [KinnectStrings.Api.SelectGedcomFile] = "インポートする GEDCOM ファイルを選択してください。",
        [KinnectStrings.Error.Title] = "エラー",
        [KinnectStrings.NotFound.Title] = "見つかりません",
        [KinnectStrings.AccessDenied.Title] = "アクセスが拒否されました",
        [KinnectStrings.Me.Title] = "マイプロフィール",
        [KinnectStrings.Messages.Title] = "メッセージ",
    };
}
