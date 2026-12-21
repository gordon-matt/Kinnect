using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Korean text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "자기 자신을 배우자로 추가할 수 없습니다.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "배우자 관계가 이미 있습니다.",
        [KinnectServicesStrings.Person.NotFound] = "인물을 찾을 수 없습니다.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "이 사용자에 연결된 인물 기록이 없습니다.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "이 사용자 계정은 이미 다른 인물에 연결되어 있습니다.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "배우자 관계를 찾을 수 없습니다.",
        [KinnectServicesStrings.Person.VersionNotFound] = "버전을 찾을 수 없습니다.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "버전 데이터를 읽지 못했습니다.",
        [KinnectServicesStrings.Person.ChooseContactType] = "연락처 유형을 선택하세요.",
        [KinnectServicesStrings.Person.ContactTooLong] = "연락처 값은 최대 {0}자입니다.",
        [KinnectServicesStrings.Person.TooManyContacts] = "프로필에는 연락처를 최대 {0}개까지 둘 수 있습니다.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "링크 이름을 입력하세요.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "링크 이름은 최대 {0}자입니다.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "링크에는 http 또는 https 주소가 필요합니다.",
        [KinnectServicesStrings.Person.TooManyLinks] = "프로필에는 링크를 최대 {0}개까지 둘 수 있습니다.",
        [KinnectServicesStrings.Chat.MessageRequired] = "메시지 내용이 필요합니다.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "받는 사용자를 찾을 수 없습니다.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "방 이름이 필요합니다.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "같은 이름의 방이 이미 있습니다.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "방을 찾을 수 없습니다.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "메시지를 찾을 수 없습니다.",
        [KinnectServicesStrings.Chat.UserNotFound] = "사용자를 찾을 수 없습니다.",
        [KinnectServicesStrings.Backup.InvalidFile] = "백업 파일이 올바르지 않습니다.",
        [KinnectServicesStrings.Backup.Unreadable] = "백업 파일을 읽거나 해석할 수 없습니다.",
        [KinnectServicesStrings.Backup.Unsupported] = "지원되지 않거나 비어 있는 백업 파일입니다.",
        [KinnectServicesStrings.Backup.NoPeople] = "백업에 인물이 없습니다.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "복원에 실패했습니다. 변경 사항은 적용되지 않았습니다.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "파일 이름이 필요합니다.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "파일 이름이 올바르지 않습니다.",
        [KinnectServicesStrings.Backup.NotRecognized] = "인식할 수 있는 백업 파일이 아닙니다.",
        [KinnectServicesStrings.Backup.InvalidPath] = "경로가 올바르지 않습니다.",
        [KinnectServicesStrings.Backup.NotFound] = "백업 파일을 찾을 수 없습니다.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "해당 인물들은 아직 Kinnect에 없습니다.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "보관 파일에 GEDCOM(.ged 또는 .gedcom) 또는 GEDCOM X 문서가 없습니다.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "파일을 GEDCOM으로 읽을 수 없습니다.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "GEDCOM 가져오기에 실패했습니다: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: 가족 {1}에 대한 출생 연결을 건너뛰었습니다. 한 사람은 출생 부모를 한 쌍만 가질 수 있습니다.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: 혈통 '{2}'은(는) 지원되지 않아 가족 {1}에 대한 연결을 건너뛰었습니다. 출생, 입양, 위탁만 지원됩니다.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: 해당 가족이 파일에 없어 가족 {1}에 대한 연결을 건너뛰었습니다.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: 파일에 부모가 없어 가족 {1}에 대한 연결을 건너뛰었습니다.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: 가족 {2}에 대한 {1} 연결을 건너뛰었습니다. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "\"{0}\"을(를) 건너뛰었습니다. 웹 페이지와 이메일 주소 링크는 가져오지 않습니다.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "\"{0}\"을(를) 건너뛰었습니다. 파일이 아니라 폴더를 가리킵니다.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "zip 파일에서 \"{0}\"을(를) 찾을 수 없습니다.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "\"{0}\"을(를) 건너뛰었습니다. 파일이 {1} MB보다 큽니다.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "\"{0}\"을(를) 건너뛰었습니다. 파일을 읽을 수 없습니다.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM이 미디어 파일 {0}개를 참조하지만 .ged만 업로드되었습니다. 가져오려면 GEDCOM 파일과 미디어 폴더가 들어 있는 .zip 또는 .gdz를 업로드하세요.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "표시하지 않은 미디어 경고가 {0}개 더 있습니다.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "부모는 한 명 또는 두 명이 필요합니다.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0}에 같은 부모가 두 번 있습니다.",
        [KinnectServicesStrings.Parents.OwnParent] = "자기 자신의 부모가 될 수 없습니다.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "그러면 {0}이(가) 자기 자신의 조상이 됩니다.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0}은(는) {1}보다 먼저 태어날 수 없습니다.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "{0}의 부모 날짜는 본인 출생보다 앞설 수 없습니다.",
        [KinnectServicesStrings.Parents.ThatPerson] = "그 사람",
        [KinnectServicesStrings.Parents.Hidden] = "그 부모는 추가할 수 없습니다.",
        [KinnectServicesStrings.Parents.ChooseType] = "출생, 입양 또는 위탁을 선택하세요.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "부모에는 아버지, 어머니 또는 둘 다 필요합니다.",
        [KinnectServicesStrings.Parents.PersonGone] = "그 사람은 더 이상 가족에 없습니다.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "1987, 1987-06 또는 1987-06-14처럼 실제 날짜를 사용하세요.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0}에게는 이미 출생 부모가 있습니다.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0}에게는 이미 그 부모가 있습니다.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "이 부모를 누가 볼 수 있는지는 관리자 또는 본인만 제한할 수 있습니다.",
        [KinnectServicesStrings.Parents.Gone] = "그 부모는 더 이상 없습니다.",
        [KinnectServicesStrings.Event.NotFound] = "이벤트를 찾을 수 없습니다.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0}은(는) 한 번만 추가할 수 있습니다.",
        [KinnectServicesStrings.Event.ChooseRelative] = "친척을 한 명 이상 선택하세요.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0}은(는) 한 사람에게만 속하므로 복사할 수 없습니다.",
        [KinnectServicesStrings.Event.ChooseRelation] = "배우자, 부모, 형제자매 또는 자녀를 선택하세요.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "이 이벤트 유형은 타임라인에 저장되지 않습니다.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "작성자 인물을 찾을 수 없습니다.",
        [KinnectServicesStrings.Post.NotFound] = "게시물을 찾을 수 없습니다.",
        [KinnectServicesStrings.Settings.InvalidValue] = "값이 올바르지 않습니다.",
        [KinnectServicesStrings.Settings.NeedExtension] = "파일 확장자를 하나 이상 허용하세요.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}'은(는) FFmpeg가 아는 동영상 크기가 아닙니다. Hd720 또는 Hd1080을 사용해 보세요.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "올바른 이메일 주소가 아닙니다.",
        [KinnectServicesStrings.Video.NotFound] = "동영상을 찾을 수 없습니다.",
        [KinnectServicesStrings.Video.FileOpen] = "동영상 파일이 다른 프로그램에서 열려 있어 삭제할 수 없습니다.",
        [KinnectServicesStrings.Photo.NotFound] = "사진을 찾을 수 없습니다.",
        [KinnectServicesStrings.Photo.LoadFailed] = "만든 사진을 불러오지 못했습니다.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "이 사진에는 EXIF의 GPS 좌표가 있어 위치를 수정할 수 없습니다.",
        [KinnectServicesStrings.Document.NotFound] = "문서를 찾을 수 없습니다.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Kinnect에서 회원님이 언급되었습니다",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Kinnect에 읽지 않은 메시지가 있습니다",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Kinnect에 읽지 않은 메시지가 {0}개 있습니다",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Kinnect에서 회원님이 언급되었습니다(읽지 않은 메시지 {0}{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Kinnect에 읽지 않은 메시지 {0}{1}가 있습니다.",
        [KinnectServicesStrings.Email.PluralS] = "개",
        [KinnectServicesStrings.Email.Body] = "{0}님, 안녕하세요.\r\n\r\n{1}\r\n\r\n{2}\r\n\r\n로그인하여 읽고 답장하세요.\r\n\r\n— Kinnect 팀",
    };
}
