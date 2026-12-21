using Localize;

namespace Kinnect.Localization;

/// <summary>Korean text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "인물 검색",
        [KinnectStrings.Shell.MyProfile] = "내 프로필",
        [KinnectStrings.Shell.Home] = "홈",
        [KinnectStrings.Shell.FamilyTree] = "가족 나무",
        [KinnectStrings.Shell.Map] = "지도",
        [KinnectStrings.Shell.Messages] = "메시지",
        [KinnectStrings.Shell.PersonBackups] = "인물 백업",
        [KinnectStrings.Shell.Settings] = "설정",
        [KinnectStrings.Shell.Logs] = "로그",
        [KinnectStrings.Shell.Jobs] = "작업",
        [KinnectStrings.Shell.Users] = "사용자",
        [KinnectStrings.Shell.Admin] = "관리",
        [KinnectStrings.Common.Loading] = "불러오는 중…",
        [KinnectStrings.Common.Save] = "저장",
        [KinnectStrings.Common.Cancel] = "취소",
        [KinnectStrings.Common.Edit] = "편집",
        [KinnectStrings.Common.Delete] = "삭제",
        [KinnectStrings.Common.Close] = "닫기",
        [KinnectStrings.Common.Copy] = "복사",
        [KinnectStrings.Common.Post] = "게시",
        [KinnectStrings.Common.Name] = "이름",
        [KinnectStrings.Common.Email] = "이메일",
        [KinnectStrings.Common.Year] = "연",
        [KinnectStrings.Common.Month] = "월",
        [KinnectStrings.Common.Day] = "일",
        [KinnectStrings.Common.Title] = "제목",
        [KinnectStrings.Common.Description] = "설명",
        [KinnectStrings.Common.Place] = "장소",
        [KinnectStrings.Common.Tags] = "태그",
        [KinnectStrings.Common.Male] = "남성",
        [KinnectStrings.Common.Female] = "여성",
        [KinnectStrings.Common.Unknown] = "알 수 없음",
        [KinnectStrings.Common.Sex] = "성별",
        [KinnectStrings.Common.GivenNames] = "이름",
        [KinnectStrings.Common.FamilyName] = "성",
        [KinnectStrings.Common.DateUnknown] = "날짜 알 수 없음",
        [KinnectStrings.Common.NoMatches] = "일치하는 항목이 없습니다.",
        [KinnectStrings.Common.Actions] = "작업",
        [KinnectStrings.Common.Upload] = "업로드",
        [KinnectStrings.Common.Photo] = "사진",
        [KinnectStrings.Common.Video] = "동영상",
        [KinnectStrings.Common.Document] = "문서",
        [KinnectStrings.Common.People] = "인물",
        [KinnectStrings.Common.Events] = "이벤트",
        [KinnectStrings.Common.Photos] = "사진",
        [KinnectStrings.Common.Videos] = "동영상",
        [KinnectStrings.Common.Documents] = "문서",
        [KinnectStrings.Common.Notes] = "메모",
        [KinnectStrings.Common.Contacts] = "연락처",
        [KinnectStrings.Home.Title] = "홈",
        [KinnectStrings.Home.NotLinked] = "계정이 아직 인물에 연결되지 않았습니다.",
        [KinnectStrings.Home.GetStarted] = "시작하기",
        [KinnectStrings.Home.LoadingFeed] = "피드를 불러오는 중…",
        [KinnectStrings.Home.SharePlaceholder] = "가족과 무언가를 공유하세요",
        [KinnectStrings.Home.EmptyTitle] = "아직 아무것도 없습니다",
        [KinnectStrings.Home.EmptyDescription] = "가족의 게시물, 사진, 동영상이 여기에 표시됩니다.",
        [KinnectStrings.People.Title] = "인물",
        [KinnectStrings.People.Searching] = "검색 중…",
        [KinnectStrings.People.NoOneMatches] = "일치하는 사람이 없습니다",
        [KinnectStrings.People.TryDifferentName] = "다른 이름으로 시도해 보세요.",
        [KinnectStrings.People.Deceased] = "고인",
        [KinnectStrings.Tree.Title] = "가족 나무",
        [KinnectStrings.Tree.People] = "인물",
        [KinnectStrings.Tree.ExportGedcom] = "GEDCOM 내보내기",
        [KinnectStrings.Tree.FindMe] = "나 찾기",
        [KinnectStrings.Tree.Loading] = "가족을 불러오는 중…",
        [KinnectStrings.Tree.ViewProfile] = "프로필 보기",
        [KinnectStrings.Tree.NotLinked] = "누구와도 연결되지 않음",
        [KinnectStrings.Map.Title] = "지도",
        [KinnectStrings.Map.EmptyTitle] = "아직 장소가 없습니다",
        [KinnectStrings.Map.EmptyDescription] = "프로필에 위치를 추가하면 여기에 표시됩니다.",
        [KinnectStrings.Map.EventTitle] = "이벤트 지도",
        [KinnectStrings.Map.EventDescription] = "날짜가 있는 이벤트는 오래된 것부터 최신 순으로 연결됩니다.",
        [KinnectStrings.Map.NoEventPlaces] = "이벤트 장소 없음",
        [KinnectStrings.Map.EventsNeedLocation] = "위치가 있는 이벤트가 이 지도에 표시됩니다.",
        [KinnectStrings.Map.WithoutLocation] = "위치 없음 {0}개",
        [KinnectStrings.Map.EventsSuffix] = "{0} — 이벤트",
        [KinnectStrings.Map.PhotoTitle] = "사진 지도",
        [KinnectStrings.Map.NoPhotoPlaces] = "사진 장소 없음",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "좌표가 있는 사진이 이 지도에 표시됩니다.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — 사진",
        [KinnectStrings.Map.OnePhotoNoLocation] = "위치가 없는 사진이 1장 있습니다.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "위치가 없는 사진이 {0}장 있습니다.",
        [KinnectStrings.Onboarding.Title] = "환영합니다",
        [KinnectStrings.Onboarding.Welcome] = "Kinnect에 오신 것을 환영합니다",
        [KinnectStrings.Onboarding.ThisIsMe] = "제가 이 사람입니다",
        [KinnectStrings.Onboarding.CreateProfile] = "내 프로필 만들기",
        [KinnectStrings.Onboarding.WhichPerson] = "어떤 인물이신가요?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "이미 가족 나무에 있습니다",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "이 나무는 가져왔으므로 계정은 이 인물 중 하나여야 합니다.",
        [KinnectStrings.Onboarding.SearchByName] = "이름으로 검색",
        [KinnectStrings.Onboarding.NoOneMatches] = "그 검색과 일치하는 사람이 없습니다.",
        [KinnectStrings.Onboarding.ImportGedcom] = "GEDCOM 가져오기",
        [KinnectStrings.Onboarding.ImportHint] = "기존 나무를 가져온 다음 이름을 선택하세요. 이 작업은 한 번만 할 수 있습니다.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 및 7.0은 .ged 또는 .gedcom 파일일 수 있습니다. .zip 또는 .gdz(GEDZIP)에는 사진을 함께 넣을 수 있습니다. GEDCOM X는 JSON, XML 또는 문서와 미디어의 zip으로 받습니다. JSON 또는 XML 파일만으로는 사진이 포함되지 않습니다. .gdz 파일은 zip 보관 파일입니다. 직접 압축을 풀려면 이름을 .zip으로 바꾸세요.",
        [KinnectStrings.Onboarding.ImportButton] = "GEDCOM 가져오기",
        [KinnectStrings.Onboarding.ImportSummary] = "가져오기 요약",
        [KinnectStrings.Onboarding.PhotosNotFound] = "사진을 찾을 수 없음",
        [KinnectStrings.Onboarding.MediaSkipped] = "미디어를 건너뜀",
        [KinnectStrings.Onboarding.ChooseFromImported] = "가져온 나무에서 이름을 선택하세요.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "이름을 입력하세요.",
        [KinnectStrings.Onboarding.CannotLink] = "그 인물은 연결할 수 없습니다.",
        [KinnectStrings.Onboarding.ImportComplete] = "가져오기가 완료되었습니다.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "가져오기가 완료되었습니다. 이름을 선택하세요.",
        [KinnectStrings.Profile.Title] = "프로필",
        [KinnectStrings.Profile.NotFound] = "인물을 찾을 수 없음",
        [KinnectStrings.Profile.ViewOnTree] = "나무에서 보기",
        [KinnectStrings.Profile.EventMap] = "이벤트 지도",
        [KinnectStrings.Profile.PhotoMap] = "사진 지도",
        [KinnectStrings.Profile.About] = "소개",
        [KinnectStrings.Profile.Posts] = "게시물",
        [KinnectStrings.Profile.Timeline] = "타임라인",
        [KinnectStrings.Profile.NamePrefix] = "접두어",
        [KinnectStrings.Profile.Suffix] = "접미어",
        [KinnectStrings.Profile.FamilyNameFirst] = "성을 먼저 표시",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Nguyen Thanh Ha처럼 성을 먼저 쓰는 이름에 사용합니다.",
        [KinnectStrings.Profile.Nickname] = "별명",
        [KinnectStrings.Profile.Occupation] = "직업",
        [KinnectStrings.Profile.Education] = "학력",
        [KinnectStrings.Profile.Religion] = "종교",
        [KinnectStrings.Profile.Deceased] = "고인",
        [KinnectStrings.Profile.Links] = "링크",
        [KinnectStrings.Profile.UserAccount] = "사용자 계정",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "연결되지 않은 계정이 없습니다.",
        [KinnectStrings.Profile.SelectUser] = "사용자 선택",
        [KinnectStrings.Profile.LinkUser] = "사용자 연결",
        [KinnectStrings.Profile.ThisIsNotMe] = "제가 아닙니다",
        [KinnectStrings.Profile.UnlinkUser] = "사용자 연결 해제",
        [KinnectStrings.Profile.ProfilePicture] = "프로필 사진",
        [KinnectStrings.Profile.UploadPicture] = "사진 업로드",
        [KinnectStrings.Profile.ContactInfo] = "연락처 정보",
        [KinnectStrings.Profile.Location] = "위치",
        [KinnectStrings.Profile.AddLink] = "링크 추가",
        [KinnectStrings.Profile.RemoveLink] = "링크 제거",
        [KinnectStrings.Profile.AddContact] = "연락처 추가",
        [KinnectStrings.Profile.ContactPlaceholder] = "주소, 번호 또는 URL",
        [KinnectStrings.Profile.MoveUp] = "위로 이동",
        [KinnectStrings.Profile.MoveDown] = "아래로 이동",
        [KinnectStrings.Profile.RemoveContact] = "연락처 제거",
        [KinnectStrings.Profile.WritePost] = "게시물 작성",
        [KinnectStrings.Profile.EditEvent] = "이벤트 편집",
        [KinnectStrings.Profile.CopyToRelatives] = "친척에게 복사",
        [KinnectStrings.Profile.DeleteEvent] = "이벤트 삭제",
        [KinnectStrings.Profile.AddEvent] = "이벤트 추가",
        [KinnectStrings.Profile.PlaceSearch] = "장소 검색",
        [KinnectStrings.Profile.SearchMedia] = "제목, 설명 또는 태그 검색",
        [KinnectStrings.Profile.Anyone] = "누구나",
        [KinnectStrings.Profile.LocationFromPhoto] = "위치는 사진에서 가져오며 {0}, {1}(으)로 유지됩니다.",
        [KinnectStrings.Profile.LocationValue] = "위치: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "친척에게도 적용할까요?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "친척에게도 적용할까요?",
        [KinnectStrings.Profile.AddPhoto] = "사진 추가",
        [KinnectStrings.Profile.UploadPhoto] = "사진 업로드",
        [KinnectStrings.Profile.EditPhoto] = "사진 편집",
        [KinnectStrings.Profile.CommaSeparated] = "쉼표로 구분",
        [KinnectStrings.Profile.PhotoPlace] = "사진 장소",
        [KinnectStrings.Profile.LinkedEvents] = "연결된 이벤트",
        [KinnectStrings.Profile.AddVideo] = "동영상 추가",
        [KinnectStrings.Profile.UploadVideo] = "동영상 업로드",
        [KinnectStrings.Profile.EditVideo] = "동영상 편집",
        [KinnectStrings.Profile.Processing] = "처리 중…",
        [KinnectStrings.Profile.AddDocument] = "문서 추가",
        [KinnectStrings.Profile.TagsCommaSeparated] = "태그, 쉼표로 구분",
        [KinnectStrings.Profile.UploadDocument] = "문서 업로드",
        [KinnectStrings.Profile.EditDocument] = "문서 편집",
        [KinnectStrings.Profile.KnownAs] = "{0}(으)로 알려짐",
        [KinnectStrings.Profile.ToPerson] = "{0}에게",
        [KinnectStrings.Profile.FromPerson] = "{0}부터",
        [KinnectStrings.Profile.Parents] = "부모",
        [KinnectStrings.Profile.NoParents] = "기록된 부모가 없습니다.",
        [KinnectStrings.Profile.Primary] = "기본",
        [KinnectStrings.Profile.WhoCanSeeThis] = "누가 볼 수 있는지",
        [KinnectStrings.Profile.OpenInTree] = "가족 나무에서 열기",
        [KinnectStrings.Profile.FamilyMember] = "가족 구성원",
        [KinnectStrings.Profile.VisibilitySaved] = "이 부모를 누가 볼 수 있는지 저장했습니다.",
        [KinnectStrings.Profile.SpouseRelationships] = "배우자 관계",
        [KinnectStrings.Profile.SpouseEditHint] = "아래 상자를 선택하여 각 커플의 약혼, 결혼 또는 이혼 세부 정보를 기록하세요.",
        [KinnectStrings.Profile.NoSpouseLinks] = "기록된 배우자 연결이 없습니다.",
        [KinnectStrings.Profile.AddEngagement] = "약혼 추가",
        [KinnectStrings.Profile.AddMarriage] = "결혼 추가",
        [KinnectStrings.Profile.AddDivorce] = "이혼 추가",
        [KinnectStrings.Profile.SaveDates] = "날짜 저장",
        [KinnectStrings.Profile.Engaged] = "약혼: {0}",
        [KinnectStrings.Profile.Married] = "결혼: {0}",
        [KinnectStrings.Profile.Divorced] = "이혼: {0}",
        [KinnectStrings.Profile.Annotate] = "주석",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "성이 '{0}'인 직계 조상과 자손에게도 성을 먼저 표시할까요?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "성이 '{0}'인 직계 조상과 자손에게도 이름을 먼저 표시할까요?",
        [KinnectStrings.Profile.Saved] = "저장했습니다.",
        [KinnectStrings.Profile.PhotoSaved] = "사진을 저장했습니다.",
        [KinnectStrings.Profile.VideoSaved] = "동영상을 저장했습니다.",
        [KinnectStrings.Profile.DocumentSaved] = "문서를 저장했습니다.",
        [KinnectStrings.Profile.PictureSaved] = "사진을 저장했습니다.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "배우자 날짜를 저장했습니다.",
        [KinnectStrings.Profile.EventSaved] = "이벤트를 저장했습니다.",
        [KinnectStrings.Profile.EventAdded] = "이벤트를 추가했습니다.",
        [KinnectStrings.Profile.DeleteNamed] = "{0}을(를) 삭제할까요?",
        [KinnectStrings.Profile.PhotoDeleted] = "사진을 삭제했습니다.",
        [KinnectStrings.Profile.VideoDeleted] = "동영상을 삭제했습니다.",
        [KinnectStrings.Profile.DocumentDeleted] = "문서를 삭제했습니다.",
        [KinnectStrings.Profile.ThisEvent] = "이 이벤트",
        [KinnectStrings.Profile.EventDeleted] = "이벤트를 삭제했습니다.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "그 친척들에게는 이미 이 이벤트가 있습니다.",
        [KinnectStrings.Profile.CopiedToOne] = "친척 1명에게 복사했습니다.",
        [KinnectStrings.Profile.CopiedToMany] = "친척 {0}명에게 복사했습니다.",
        [KinnectStrings.Profile.SelectUserToLink] = "연결할 사용자를 선택하세요.",
        [KinnectStrings.Profile.AccountLinked] = "계정을 연결했습니다.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "계정 연결을 해제했습니다. 올바른 인물을 선택하세요.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "계정 연결을 해제하고 잠갔습니다.",
        [KinnectStrings.Profile.Event] = "이벤트",
        [KinnectStrings.AdminUsers.Title] = "사용자",
        [KinnectStrings.AdminUsers.Role] = "역할",
        [KinnectStrings.AdminUsers.Person] = "인물",
        [KinnectStrings.AdminUsers.Unlink] = "연결 해제",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "연결되지 않은 인물 없음",
        [KinnectStrings.AdminUsers.SelectPerson] = "인물 선택",
        [KinnectStrings.AdminUsers.Link] = "연결",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "승인하기 전에 인물을 연결하세요",
        [KinnectStrings.AdminUsers.Approve] = "승인",
        [KinnectStrings.AdminUsers.Lock] = "잠금",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "연결할 인물을 선택하세요.",
        [KinnectStrings.AdminUsers.AccountLinked] = "계정을 연결했습니다.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "계정 연결을 해제했습니다. 올바른 인물을 선택하세요.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "계정 연결을 해제하고 잠갔습니다.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "승인하기 전에 이 계정을 인물에 연결하세요.",
        [KinnectStrings.AdminBackups.Title] = "인물 백업",
        [KinnectStrings.AdminBackups.BackUpNow] = "지금 백업",
        [KinnectStrings.AdminBackups.EmptyTitle] = "아직 백업이 없습니다",
        [KinnectStrings.AdminBackups.EmptyDescription] = "주간 작업이 여기에 기록하거나, 지금 만들 수 있습니다.",
        [KinnectStrings.AdminBackups.Restore] = "복원",
        [KinnectStrings.AdminBackups.Written] = "백업을 기록했습니다.",
        [KinnectStrings.AdminBackups.Restored] = "복원했습니다.",
        [KinnectStrings.AdminBackups.Deleted] = "백업을 삭제했습니다.",
        [KinnectStrings.AdminSettings.Title] = "설정",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect는 이를 데이터베이스에서 읽습니다. 섹션이 한 번도 저장되지 않았다면 처음 필요할 때 appsettings.json 또는 docker compose 환경 값을 가져오며, 그 이후에는 데이터베이스 값이 우선합니다.",
        [KinnectStrings.AdminSettings.Images] = "이미지",
        [KinnectStrings.AdminSettings.Documents] = "문서",
        [KinnectStrings.AdminSettings.Videos] = "동영상",
        [KinnectStrings.AdminSettings.Email] = "이메일",
        [KinnectStrings.AdminSettings.FamilyTree] = "가족 나무",
        [KinnectStrings.AdminSettings.Backups] = "백업",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "업로드할 때 사진 축소",
        [KinnectStrings.AdminSettings.MaxWidth] = "최대 너비(px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "최대 높이(px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG 품질(1~100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "썸네일 너비(px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "썸네일 높이(px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "썸네일 품질(1~100)",
        [KinnectStrings.AdminSettings.SaveImages] = "이미지 설정 저장",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "허용된 파일 확장자",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "앞의 점을 포함해 쉼표로 구분합니다. 예: .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "최대 업로드(MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "업로드한 이미지 축소(PDF 파일은 그대로 둠)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "문서 설정 저장",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "FFmpeg 도구 폴더",
        [KinnectStrings.AdminSettings.FfmpegHint] = "ffmpeg와 ffprobe가 있는 폴더입니다. 비워 두면 일반적인 위치를 찾은 다음 복사본을 다운로드합니다.",
        [KinnectStrings.AdminSettings.CompressVideos] = "업로드 후 동영상 압축",
        [KinnectStrings.AdminSettings.MaximumSize] = "최대 크기",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "이 크기 안의 동영상은 그대로 둡니다. 옆으로 누운 동영상은 바로 세우고, 새 파일이 크게 커지지 않으면 유지합니다. 더 큰 동영상은 맞게 줄이며, 원본보다 작지 않으면 그 결과를 버립니다.",
        [KinnectStrings.AdminSettings.Crf] = "품질(CRF, 0~51)",
        [KinnectStrings.AdminSettings.CrfHint] = "값이 낮을수록 품질이 좋고 파일이 커집니다. 18~28이 적당합니다.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "오디오 비트레이트(kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "동영상 설정 저장",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP 호스트",
        [KinnectStrings.AdminSettings.Port] = "포트",
        [KinnectStrings.AdminSettings.UseSsl] = "SSL / TLS 사용",
        [KinnectStrings.AdminSettings.Username] = "사용자 이름",
        [KinnectStrings.AdminSettings.Password] = "비밀번호",
        [KinnectStrings.AdminSettings.PasswordSaved] = "저장됨. 바꾸려면 입력하세요.",
        [KinnectStrings.AdminSettings.RemovePassword] = "저장된 비밀번호 제거",
        [KinnectStrings.AdminSettings.FromAddress] = "보내는 주소",
        [KinnectStrings.AdminSettings.FromName] = "보내는 이름",
        [KinnectStrings.AdminSettings.PasswordHint] = "비밀번호는 입력한 그대로 데이터베이스에 보관되며 여기에는 다시 표시되지 않습니다.",
        [KinnectStrings.AdminSettings.EmailOff] = "호스트와 보내는 주소가 저장될 때까지 이메일은 꺼져 있습니다.",
        [KinnectStrings.AdminSettings.SaveEmail] = "이메일 설정 저장",
        [KinnectStrings.AdminSettings.MaxGenerations] = "표시할 최대 세대 수(1~{0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "조상과 자손 모두에 적용됩니다. 각 사람은 이 한도까지 자신의 숫자를 고를 수 있습니다.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "성을 대문자로 표시",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "나무, 프로필, 메시지 및 Kinnect의 나머지에서 사용됩니다. 이름은 데이터베이스에 입력한 대로 유지되며, 편집 중인 프로필도 그렇게 표시합니다.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "기본 이름 순서",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "이름 먼저",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "성 먼저",
        [KinnectStrings.AdminSettings.NameOrderHint] = "이것을 저장한 뒤에 추가되는 사람(GEDCOM 가져오기 포함)에 사용됩니다. 각 프로필은 여전히 자체 순서를 선택할 수 있습니다.",
        [KinnectStrings.AdminSettings.SaveTree] = "나무 설정 저장",
        [KinnectStrings.AdminSettings.KeepCount] = "보관할 인물 백업 수(0~100)",
        [KinnectStrings.AdminSettings.KeepHint] = "가장 최근 파일이 유지됩니다. 0이면 모든 백업을 보관합니다. 주간 백업과 지금 백업은 새 파일을 쓰기 전에 오래된 파일을 제거합니다.",
        [KinnectStrings.AdminSettings.SaveBackups] = "백업 설정 저장",
        [KinnectStrings.AdminSettings.ImagesSaved] = "이미지 설정을 저장했습니다.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "문서 설정을 저장했습니다.",
        [KinnectStrings.AdminSettings.VideosSaved] = "동영상 설정을 저장했습니다.",
        [KinnectStrings.AdminSettings.EmailSaved] = "이메일 설정을 저장했습니다.",
        [KinnectStrings.AdminSettings.TreeSaved] = "나무 설정을 저장했습니다.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "백업 설정을 저장했습니다.",
        [KinnectStrings.Export.Title] = "GEDCOM 내보내기",
        [KinnectStrings.Export.Hint] = "선택한 부분은 Kinnect에서 최신 내용으로 맞춰집니다. 가져온 파일의 나머지(Kinnect가 사용하지 않는 태그 포함)는 그대로 남습니다.",
        [KinnectStrings.Export.Format] = "형식",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X는 나무의 변환입니다. Kinnect가 사용하지 않는 태그는 복사되지 않습니다.",
        [KinnectStrings.Export.NamesAndSex] = "이름과 성별",
        [KinnectStrings.Export.Families] = "가족",
        [KinnectStrings.Export.IncludePrivate] = "비공개 부모 연결 포함",
        [KinnectStrings.Export.IncludePrivateHint] = "관리자만 또는 자녀만 볼 수 있는 부모입니다. 이 항목을 선택하지 않으면 빠집니다.",
        [KinnectStrings.Export.GedcomXMedia] = "사진, 동영상, 문서는 GEDCOM X 문서와 함께 zip 파일로 묶입니다.",
        [KinnectStrings.Export.GedzipMedia] = "사진, 동영상, 문서는 GEDCOM과 함께 GEDZIP 파일(.gdz)로 묶입니다. 일반 zip 보관 파일입니다. 직접 열려면 확장자를 .zip으로 바꾸고 아무 zip 도구로 압축을 푸세요.",
        [KinnectStrings.Export.Start] = "내보내기",
        [KinnectStrings.Export.Ready] = "파일이 준비되었습니다.",
        [KinnectStrings.Export.Download] = "다운로드",
        [KinnectStrings.Export.Preparing] = "내보내기를 준비하는 중…",
        [KinnectStrings.Export.Writing] = "파일을 쓰는 중…",
        [KinnectStrings.Export.Failed] = "GEDCOM 내보내기에 실패했습니다.",
        [KinnectStrings.Upload.Failed] = "업로드에 실패했습니다.",
        [KinnectStrings.Upload.SearchPlace] = "장소 검색",
        [KinnectStrings.Upload.Place] = "장소",
        [KinnectStrings.Lightbox.ShowAnnotations] = "주석 표시",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "이 사진의 인물",
        [KinnectStrings.Lightbox.NobodyTagged] = "아직 태그된 사람이 없습니다.",
        [KinnectStrings.Lightbox.RemoveTag] = "태그 제거",
        [KinnectStrings.Lightbox.TagPlaceholder] = "이름을 입력해 태그...",
        [KinnectStrings.Lightbox.Annotations] = "주석",
        [KinnectStrings.Lightbox.Rectangle] = "사각형",
        [KinnectStrings.Lightbox.Polygon] = "다각형",
        [KinnectStrings.Lightbox.EditText] = "텍스트 편집",
        [KinnectStrings.Lightbox.DeleteSelected] = "선택 항목 삭제",
        [KinnectStrings.Lightbox.SaveAnnotations] = "주석 저장",
        [KinnectStrings.Lightbox.ReadOnly] = "읽기 전용",
        [KinnectStrings.Lightbox.SelectAnnotation] = "먼저 주석을 선택하세요.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "주석을 저장했습니다.",
        [KinnectStrings.Lightbox.UnsavedClose] = "주석이 저장되지 않았습니다. 편집기를 닫으시겠습니까?",
        [KinnectStrings.Identity.SignIn] = "로그인",
        [KinnectStrings.Identity.SignInHint] = "계속하려면 Kinnect 계정을 사용하세요.",
        [KinnectStrings.Identity.RememberMe] = "로그인 상태 유지",
        [KinnectStrings.Identity.ForgotPassword] = "비밀번호를 잊으셨나요?",
        [KinnectStrings.Identity.RegisterNew] = "새 사용자로 등록",
        [KinnectStrings.Identity.ResendConfirmation] = "확인 이메일 다시 보내기",
        [KinnectStrings.Identity.Locked] = "이 계정은 잠겨 있습니다. 방금 등록했다면 관리자가 아직 승인해야 합니다.",
        [KinnectStrings.Identity.InvalidLogin] = "로그인 시도가 올바르지 않습니다.",
        [KinnectStrings.Identity.Password] = "비밀번호",
        [KinnectStrings.Identity.Register] = "등록",
        [KinnectStrings.Identity.RegisterHint] = "등록 후 로그인하기 전에 관리자가 계정을 검토합니다.",
        [KinnectStrings.Identity.ConfirmPassword] = "비밀번호 확인",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "이미 계정이 있나요? 로그인",
        [KinnectStrings.Identity.PasswordLength] = "{0}은(는) 최소 {2}자, 최대 {1}자여야 합니다.",
        [KinnectStrings.Identity.PasswordMismatch] = "비밀번호와 확인 비밀번호가 일치하지 않습니다.",
        [KinnectStrings.Identity.EmailInvalid] = "{0} 필드는 올바른 이메일 주소가 아닙니다.",
        [KinnectStrings.Identity.Required] = "{0} 필드는 필수입니다.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "등록이 제출되었습니다",
        [KinnectStrings.Identity.RegistrationBody] = "계정이 만들어졌으며 관리자 승인을 기다리고 있습니다. 관리자가 요청을 검토하고 계정을 가족 구성원 기록에 연결합니다. 계정이 승인되면 로그인할 수 있습니다.",
        [KinnectStrings.Identity.GoToLogin] = "로그인으로 이동",
        [KinnectStrings.Identity.SignOut] = "로그아웃",
        [KinnectStrings.Identity.SignOutHint] = "Kinnect에서 로그아웃하고 로그인 페이지로 돌아갑니다.",
        [KinnectStrings.Api.AlreadyLinked] = "이 인물에는 이미 계정이 연결되어 있습니다.",
        [KinnectStrings.Api.EmailRequired] = "이메일 주소가 필요합니다.",
        [KinnectStrings.Api.InviteFailed] = "초대 이메일을 보내지 못했습니다. SMTP 설정을 확인하세요.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "파일 형식 '{0}'은(는) 허용되지 않습니다. 허용된 형식: {1}",
        [KinnectStrings.Api.FileTooLarge] = "파일 크기가 허용된 최대 크기 {0} MB를 초과합니다.",
        [KinnectStrings.Api.AdminOnlyImport] = "GEDCOM은 관리자만 가져올 수 있습니다.",
        [KinnectStrings.Api.ImportOnce] = "GEDCOM 가져오기는 처음 설정할 때 한 번만 사용할 수 있습니다.",
        [KinnectStrings.Api.SelectGedcomFile] = "가져올 GEDCOM 파일을 선택하세요.",
        [KinnectStrings.Error.Title] = "오류",
        [KinnectStrings.NotFound.Title] = "찾을 수 없음",
        [KinnectStrings.AccessDenied.Title] = "액세스가 거부됨",
        [KinnectStrings.Me.Title] = "내 프로필",
        [KinnectStrings.Messages.Title] = "메시지",
    };
}
