using Localize;

namespace Kinnect.Localization;

/// <summary>Vietnamese text for Kinnect pages, navigation, and sign-in.</summary>
[LocalizePack]
public sealed class LanguagePackVi : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "vi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectStrings.Shell.SearchPeople] = "Tìm người",
        [KinnectStrings.Shell.MyProfile] = "Hồ sơ của tôi",
        [KinnectStrings.Shell.Home] = "Trang chủ",
        [KinnectStrings.Shell.FamilyTree] = "Cây gia phả",
        [KinnectStrings.Shell.Map] = "Bản đồ",
        [KinnectStrings.Shell.Messages] = "Tin nhắn",
        [KinnectStrings.Shell.PersonBackups] = "Sao lưu người",
        [KinnectStrings.Shell.Settings] = "Cài đặt",
        [KinnectStrings.Shell.Logs] = "Nhật ký",
        [KinnectStrings.Shell.Jobs] = "Tác vụ",
        [KinnectStrings.Shell.Users] = "Người dùng",
        [KinnectStrings.Shell.Admin] = "Quản trị",
        [KinnectStrings.Common.Loading] = "Đang tải…",
        [KinnectStrings.Common.Save] = "Lưu",
        [KinnectStrings.Common.Cancel] = "Hủy",
        [KinnectStrings.Common.Edit] = "Sửa",
        [KinnectStrings.Common.Delete] = "Xóa",
        [KinnectStrings.Common.Close] = "Đóng",
        [KinnectStrings.Common.Copy] = "Sao chép",
        [KinnectStrings.Common.Post] = "Đăng",
        [KinnectStrings.Common.Name] = "Tên",
        [KinnectStrings.Common.Email] = "Email",
        [KinnectStrings.Common.Year] = "Năm",
        [KinnectStrings.Common.Month] = "Tháng",
        [KinnectStrings.Common.Day] = "Ngày",
        [KinnectStrings.Common.Title] = "Tiêu đề",
        [KinnectStrings.Common.Description] = "Mô tả",
        [KinnectStrings.Common.Place] = "Nơi",
        [KinnectStrings.Common.Tags] = "Thẻ",
        [KinnectStrings.Common.Male] = "Nam",
        [KinnectStrings.Common.Female] = "Nữ",
        [KinnectStrings.Common.Unknown] = "Không rõ",
        [KinnectStrings.Common.Sex] = "Giới tính",
        [KinnectStrings.Common.GivenNames] = "Tên",
        [KinnectStrings.Common.FamilyName] = "Họ",
        [KinnectStrings.Common.DateUnknown] = "Không rõ ngày",
        [KinnectStrings.Common.NoMatches] = "Không có kết quả.",
        [KinnectStrings.Common.Actions] = "Thao tác",
        [KinnectStrings.Common.Upload] = "Tải lên",
        [KinnectStrings.Common.Photo] = "Ảnh",
        [KinnectStrings.Common.Video] = "Video",
        [KinnectStrings.Common.Document] = "Tài liệu",
        [KinnectStrings.Common.People] = "Người",
        [KinnectStrings.Common.Events] = "Sự kiện",
        [KinnectStrings.Common.Photos] = "Ảnh",
        [KinnectStrings.Common.Videos] = "Video",
        [KinnectStrings.Common.Documents] = "Tài liệu",
        [KinnectStrings.Common.Notes] = "Ghi chú",
        [KinnectStrings.Common.Contacts] = "Liên hệ",
        [KinnectStrings.Home.Title] = "Trang chủ",
        [KinnectStrings.Home.NotLinked] = "Tài khoản của bạn chưa được liên kết với một người.",
        [KinnectStrings.Home.GetStarted] = "Bắt đầu",
        [KinnectStrings.Home.LoadingFeed] = "Đang tải bảng tin…",
        [KinnectStrings.Home.SharePlaceholder] = "Chia sẻ điều gì đó với gia đình",
        [KinnectStrings.Home.EmptyTitle] = "Chưa có gì ở đây",
        [KinnectStrings.Home.EmptyDescription] = "Bài viết, ảnh và video từ gia đình sẽ hiện ở đây.",
        [KinnectStrings.People.Title] = "Người",
        [KinnectStrings.People.Searching] = "Đang tìm…",
        [KinnectStrings.People.NoOneMatches] = "Không ai khớp",
        [KinnectStrings.People.TryDifferentName] = "Hãy thử tên khác.",
        [KinnectStrings.People.Deceased] = "đã mất",
        [KinnectStrings.Tree.Title] = "Cây gia phả",
        [KinnectStrings.Tree.People] = "Người",
        [KinnectStrings.Tree.ExportGedcom] = "Xuất GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Tìm tôi",
        [KinnectStrings.Tree.Loading] = "Đang tải gia đình…",
        [KinnectStrings.Tree.ViewProfile] = "Xem hồ sơ",
        [KinnectStrings.Tree.NotLinked] = "Chưa liên kết với ai",
        [KinnectStrings.Map.Title] = "Bản đồ",
        [KinnectStrings.Map.EmptyTitle] = "Chưa có địa điểm",
        [KinnectStrings.Map.EmptyDescription] = "Thêm vị trí trên hồ sơ và nó sẽ hiện ở đây.",
        [KinnectStrings.Map.EventTitle] = "Bản đồ sự kiện",
        [KinnectStrings.Map.EventDescription] = "Các sự kiện có ngày được nối từ cũ nhất đến mới nhất.",
        [KinnectStrings.Map.NoEventPlaces] = "Không có địa điểm sự kiện",
        [KinnectStrings.Map.EventsNeedLocation] = "Sự kiện có vị trí sẽ hiện trên bản đồ này.",
        [KinnectStrings.Map.WithoutLocation] = "{0} không có vị trí",
        [KinnectStrings.Map.EventsSuffix] = "{0} — sự kiện",
        [KinnectStrings.Map.PhotoTitle] = "Bản đồ ảnh",
        [KinnectStrings.Map.NoPhotoPlaces] = "Không có địa điểm ảnh",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Ảnh có tọa độ sẽ hiện trên bản đồ này.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — ảnh",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 ảnh không có vị trí.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} ảnh không có vị trí.",
        [KinnectStrings.Onboarding.Title] = "Chào mừng",
        [KinnectStrings.Onboarding.Welcome] = "Chào mừng đến với Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Đây là tôi",
        [KinnectStrings.Onboarding.CreateProfile] = "Tạo hồ sơ của tôi",
        [KinnectStrings.Onboarding.WhichPerson] = "Bạn là người nào?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Tôi đã có trong cây",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Cây này đã được nhập, nên tài khoản của bạn phải là một trong những người này.",
        [KinnectStrings.Onboarding.SearchByName] = "Tìm theo tên",
        [KinnectStrings.Onboarding.NoOneMatches] = "Không ai khớp với tìm kiếm đó.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Nhập GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Nhập cây hiện có, rồi chọn tên của bạn. Việc này chỉ làm được một lần.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 và 7.0 có thể là tệp .ged hoặc .gedcom. Tệp .zip hoặc .gdz (GEDZIP) có thể kèm ảnh bên cạnh. GEDCOM X được chấp nhận dưới dạng JSON, XML, hoặc zip của tài liệu và phương tiện. Tệp JSON hoặc XML riêng không kèm ảnh. Tệp .gdz là kho lưu trữ zip; hãy đổi đuôi thành .zip nếu bạn muốn tự giải nén.",
        [KinnectStrings.Onboarding.ImportButton] = "Nhập GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Tóm tắt nhập",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Không tìm thấy ảnh",
        [KinnectStrings.Onboarding.MediaSkipped] = "Đã bỏ qua phương tiện",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Hãy chọn tên của bạn từ cây đã nhập.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Nhập tên của bạn.",
        [KinnectStrings.Onboarding.CannotLink] = "Không thể liên kết người đó.",
        [KinnectStrings.Onboarding.ImportComplete] = "Nhập xong.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Nhập xong. Hãy chọn tên của bạn.",
        [KinnectStrings.Profile.Title] = "Hồ sơ",
        [KinnectStrings.Profile.NotFound] = "Không tìm thấy người",
        [KinnectStrings.Profile.ViewOnTree] = "Xem trên cây",
        [KinnectStrings.Profile.EventMap] = "Bản đồ sự kiện",
        [KinnectStrings.Profile.PhotoMap] = "Bản đồ ảnh",
        [KinnectStrings.Profile.About] = "Giới thiệu",
        [KinnectStrings.Profile.Posts] = "Bài viết",
        [KinnectStrings.Profile.Timeline] = "Dòng thời gian",
        [KinnectStrings.Profile.NamePrefix] = "Tiền tố",
        [KinnectStrings.Profile.Suffix] = "Hậu tố",
        [KinnectStrings.Profile.FamilyNameFirst] = "Họ đứng trước",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Dành cho tên viết họ trước, ví dụ Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Biệt danh",
        [KinnectStrings.Profile.Occupation] = "Nghề nghiệp",
        [KinnectStrings.Profile.Education] = "Học vấn",
        [KinnectStrings.Profile.Religion] = "Tôn giáo",
        [KinnectStrings.Profile.Deceased] = "Đã mất",
        [KinnectStrings.Profile.Links] = "Liên kết",
        [KinnectStrings.Profile.UserAccount] = "Tài khoản người dùng",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Không có tài khoản chưa liên kết.",
        [KinnectStrings.Profile.SelectUser] = "Chọn người dùng",
        [KinnectStrings.Profile.LinkUser] = "Liên kết người dùng",
        [KinnectStrings.Profile.ThisIsNotMe] = "Đây không phải tôi",
        [KinnectStrings.Profile.UnlinkUser] = "Hủy liên kết người dùng",
        [KinnectStrings.Profile.ProfilePicture] = "Ảnh hồ sơ",
        [KinnectStrings.Profile.UploadPicture] = "Tải ảnh lên",
        [KinnectStrings.Profile.ContactInfo] = "Thông tin liên hệ",
        [KinnectStrings.Profile.Location] = "Vị trí",
        [KinnectStrings.Profile.AddLink] = "Thêm liên kết",
        [KinnectStrings.Profile.RemoveLink] = "Xóa liên kết",
        [KinnectStrings.Profile.AddContact] = "Thêm liên hệ",
        [KinnectStrings.Profile.ContactPlaceholder] = "Địa chỉ, số hoặc URL",
        [KinnectStrings.Profile.MoveUp] = "Chuyển lên",
        [KinnectStrings.Profile.MoveDown] = "Chuyển xuống",
        [KinnectStrings.Profile.RemoveContact] = "Xóa liên hệ",
        [KinnectStrings.Profile.WritePost] = "Viết bài",
        [KinnectStrings.Profile.EditEvent] = "Sửa sự kiện",
        [KinnectStrings.Profile.CopyToRelatives] = "Sao chép cho người thân",
        [KinnectStrings.Profile.DeleteEvent] = "Xóa sự kiện",
        [KinnectStrings.Profile.AddEvent] = "Thêm sự kiện",
        [KinnectStrings.Profile.PlaceSearch] = "Tìm nơi",
        [KinnectStrings.Profile.SearchMedia] = "Tìm tiêu đề, mô tả hoặc thẻ",
        [KinnectStrings.Profile.Anyone] = "Bất kỳ ai",
        [KinnectStrings.Profile.LocationFromPhoto] = "Vị trí lấy từ ảnh và giữ nguyên {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Vị trí: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Áp dụng cho người thân?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Áp dụng cho người thân?",
        [KinnectStrings.Profile.AddPhoto] = "Thêm ảnh",
        [KinnectStrings.Profile.UploadPhoto] = "Tải ảnh lên",
        [KinnectStrings.Profile.EditPhoto] = "Sửa ảnh",
        [KinnectStrings.Profile.CommaSeparated] = "Cách nhau bằng dấu phẩy",
        [KinnectStrings.Profile.PhotoPlace] = "Nơi chụp ảnh",
        [KinnectStrings.Profile.LinkedEvents] = "Sự kiện đã liên kết",
        [KinnectStrings.Profile.AddVideo] = "Thêm video",
        [KinnectStrings.Profile.UploadVideo] = "Tải video lên",
        [KinnectStrings.Profile.EditVideo] = "Sửa video",
        [KinnectStrings.Profile.Processing] = "Đang xử lý…",
        [KinnectStrings.Profile.AddDocument] = "Thêm tài liệu",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Thẻ, cách nhau bằng dấu phẩy",
        [KinnectStrings.Profile.UploadDocument] = "Tải tài liệu lên",
        [KinnectStrings.Profile.EditDocument] = "Sửa tài liệu",
        [KinnectStrings.Profile.KnownAs] = "Được biết với tên {0}",
        [KinnectStrings.Profile.ToPerson] = "Gửi {0}",
        [KinnectStrings.Profile.FromPerson] = "Từ {0}",
        [KinnectStrings.Profile.Parents] = "Cha mẹ",
        [KinnectStrings.Profile.NoParents] = "Chưa ghi cha mẹ.",
        [KinnectStrings.Profile.Primary] = "Chính",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Ai có thể xem mục này",
        [KinnectStrings.Profile.OpenInTree] = "Mở trên cây gia phả",
        [KinnectStrings.Profile.FamilyMember] = "Thành viên gia đình",
        [KinnectStrings.Profile.VisibilitySaved] = "Đã lưu ai được xem những cha mẹ này.",
        [KinnectStrings.Profile.SpouseRelationships] = "Quan hệ vợ/chồng",
        [KinnectStrings.Profile.SpouseEditHint] = "Đánh dấu các ô bên dưới để ghi đính hôn, kết hôn hoặc ly hôn cho từng cặp.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Chưa ghi liên kết vợ/chồng.",
        [KinnectStrings.Profile.AddEngagement] = "Thêm đính hôn",
        [KinnectStrings.Profile.AddMarriage] = "Thêm kết hôn",
        [KinnectStrings.Profile.AddDivorce] = "Thêm ly hôn",
        [KinnectStrings.Profile.SaveDates] = "Lưu ngày",
        [KinnectStrings.Profile.Engaged] = "Đã đính hôn: {0}",
        [KinnectStrings.Profile.Married] = "Đã kết hôn: {0}",
        [KinnectStrings.Profile.Divorced] = "Đã ly hôn: {0}",
        [KinnectStrings.Profile.Annotate] = "Chú thích",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Cũng hiện họ trước cho tổ tiên và hậu duệ trực tiếp có họ '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Cũng hiện tên trước cho tổ tiên và hậu duệ trực tiếp có họ '{0}'?",
        [KinnectStrings.Profile.Saved] = "Đã lưu.",
        [KinnectStrings.Profile.PhotoSaved] = "Đã lưu ảnh.",
        [KinnectStrings.Profile.VideoSaved] = "Đã lưu video.",
        [KinnectStrings.Profile.DocumentSaved] = "Đã lưu tài liệu.",
        [KinnectStrings.Profile.PictureSaved] = "Đã lưu hình.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Đã lưu ngày vợ/chồng.",
        [KinnectStrings.Profile.EventSaved] = "Đã lưu sự kiện.",
        [KinnectStrings.Profile.EventAdded] = "Đã thêm sự kiện.",
        [KinnectStrings.Profile.DeleteNamed] = "Xóa {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Đã xóa ảnh.",
        [KinnectStrings.Profile.VideoDeleted] = "Đã xóa video.",
        [KinnectStrings.Profile.DocumentDeleted] = "Đã xóa tài liệu.",
        [KinnectStrings.Profile.ThisEvent] = "sự kiện này",
        [KinnectStrings.Profile.EventDeleted] = "Đã xóa sự kiện.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Những người thân đó đã có sự kiện này.",
        [KinnectStrings.Profile.CopiedToOne] = "Đã sao chép cho 1 người thân.",
        [KinnectStrings.Profile.CopiedToMany] = "Đã sao chép cho {0} người thân.",
        [KinnectStrings.Profile.SelectUserToLink] = "Chọn người dùng để liên kết.",
        [KinnectStrings.Profile.AccountLinked] = "Đã liên kết tài khoản.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Đã hủy liên kết tài khoản. Hãy chọn đúng người.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Đã hủy liên kết và khóa tài khoản.",
        [KinnectStrings.Profile.Event] = "Sự kiện",
        [KinnectStrings.AdminUsers.Title] = "Người dùng",
        [KinnectStrings.AdminUsers.Role] = "Vai trò",
        [KinnectStrings.AdminUsers.Person] = "Người",
        [KinnectStrings.AdminUsers.Unlink] = "Hủy liên kết",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Không có người chưa liên kết",
        [KinnectStrings.AdminUsers.SelectPerson] = "Chọn một người",
        [KinnectStrings.AdminUsers.Link] = "Liên kết",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Hãy liên kết một người trước khi duyệt",
        [KinnectStrings.AdminUsers.Approve] = "Duyệt",
        [KinnectStrings.AdminUsers.Lock] = "Khóa",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Chọn một người để liên kết.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Đã liên kết tài khoản.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Đã hủy liên kết tài khoản. Hãy chọn đúng người.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Đã hủy liên kết và khóa tài khoản.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Hãy liên kết tài khoản này với một người trước khi duyệt.",
        [KinnectStrings.AdminBackups.Title] = "Sao lưu người",
        [KinnectStrings.AdminBackups.BackUpNow] = "Sao lưu ngay",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Chưa có bản sao lưu",
        [KinnectStrings.AdminBackups.EmptyDescription] = "Tác vụ hàng tuần ghi một bản ở đây, hoặc bạn có thể tạo ngay.",
        [KinnectStrings.AdminBackups.Restore] = "Khôi phục",
        [KinnectStrings.AdminBackups.Written] = "Đã ghi bản sao lưu.",
        [KinnectStrings.AdminBackups.Restored] = "Đã khôi phục.",
        [KinnectStrings.AdminBackups.Deleted] = "Đã xóa bản sao lưu.",
        [KinnectStrings.AdminSettings.Title] = "Cài đặt",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect đọc các giá trị này từ cơ sở dữ liệu. Nếu một mục chưa từng được lưu, giá trị từ appsettings.json hoặc môi trường docker compose sẽ được nhập lần đầu khi cần, và sau đó cơ sở dữ liệu được ưu tiên.",
        [KinnectStrings.AdminSettings.Images] = "Hình ảnh",
        [KinnectStrings.AdminSettings.Documents] = "Tài liệu",
        [KinnectStrings.AdminSettings.Videos] = "Video",
        [KinnectStrings.AdminSettings.Email] = "Email",
        [KinnectStrings.AdminSettings.FamilyTree] = "Cây gia phả",
        [KinnectStrings.AdminSettings.Backups] = "Sao lưu",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Thu nhỏ ảnh khi tải lên",
        [KinnectStrings.AdminSettings.MaxWidth] = "Chiều rộng tối đa (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Chiều cao tối đa (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Chất lượng JPEG (1 đến 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Chiều rộng ảnh thu nhỏ (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Chiều cao ảnh thu nhỏ (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Chất lượng ảnh thu nhỏ (1 đến 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Lưu cài đặt hình ảnh",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Phần mở rộng tệp được phép",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Cách nhau bằng dấu phẩy, có dấu chấm ở đầu, ví dụ .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Tệp tải lên lớn nhất (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Thu nhỏ ảnh đã tải lên (tệp PDF được giữ nguyên)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Lưu cài đặt tài liệu",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Thư mục công cụ FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Thư mục chứa ffmpeg và ffprobe. Để trống để tìm ở các vị trí thường dùng, rồi tải một bản sao.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Nén video sau khi tải lên",
        [KinnectStrings.AdminSettings.MaximumSize] = "Kích thước tối đa",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Video đã nằm trong kích thước này được giữ nguyên. Video nằm ngang được xoay đứng và giữ lại khi tệp mới không lớn hơn nhiều. Video lớn hơn được thu nhỏ cho vừa, và kết quả bị bỏ nếu không nhỏ hơn bản gốc.",
        [KinnectStrings.AdminSettings.Crf] = "Chất lượng (CRF, 0 đến 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Giá trị thấp hơn cho chất lượng tốt hơn và tệp lớn hơn. 18 đến 28 là hợp lý.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Tốc độ bit âm thanh (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Lưu cài đặt video",
        [KinnectStrings.AdminSettings.SmtpHost] = "Máy chủ SMTP",
        [KinnectStrings.AdminSettings.Port] = "Cổng",
        [KinnectStrings.AdminSettings.UseSsl] = "Dùng SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Tên đăng nhập",
        [KinnectStrings.AdminSettings.Password] = "Mật khẩu",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Đã lưu. Gõ để thay thế.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Xóa mật khẩu đã lưu",
        [KinnectStrings.AdminSettings.FromAddress] = "Địa chỉ người gửi",
        [KinnectStrings.AdminSettings.FromName] = "Tên người gửi",
        [KinnectStrings.AdminSettings.PasswordHint] = "Mật khẩu được giữ trong cơ sở dữ liệu đúng như đã gõ và không bao giờ hiện lại ở đây.",
        [KinnectStrings.AdminSettings.EmailOff] = "Email tắt cho đến khi lưu máy chủ và địa chỉ người gửi.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Lưu cài đặt email",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Số thế hệ tối đa để hiện (1 đến {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Áp dụng cho tổ tiên và hậu duệ. Mỗi người vẫn chọn số riêng trong giới hạn này.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Hiện họ bằng chữ in hoa",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Dùng trên cây, hồ sơ, tin nhắn và phần còn lại của Kinnect. Tên vẫn giữ như đã gõ trong cơ sở dữ liệu, và hồ sơ đang sửa hiện chúng như vậy.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Thứ tự tên mặc định",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Tên trước",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Họ trước",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Dùng cho người được thêm sau khi lưu mục này, kể cả khi nhập GEDCOM. Mỗi hồ sơ vẫn có thể chọn thứ tự riêng.",
        [KinnectStrings.AdminSettings.SaveTree] = "Lưu cài đặt cây",
        [KinnectStrings.AdminSettings.KeepCount] = "Số bản sao lưu người cần giữ (0 đến 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Các tệp mới nhất được giữ. Số không giữ mọi bản sao lưu. Sao lưu hàng tuần và Sao lưu ngay xóa tệp cũ trước khi ghi bản mới.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Lưu cài đặt sao lưu",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Đã lưu cài đặt hình ảnh.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Đã lưu cài đặt tài liệu.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Đã lưu cài đặt video.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Đã lưu cài đặt email.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Đã lưu cài đặt cây.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Đã lưu cài đặt sao lưu.",
        [KinnectStrings.Export.Title] = "Xuất GEDCOM",
        [KinnectStrings.Export.Hint] = "Các phần được chọn được cập nhật từ Kinnect. Mọi thứ khác trong tệp đã nhập vẫn giữ, kể cả thẻ mà Kinnect không dùng.",
        [KinnectStrings.Export.Format] = "Định dạng",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X là bản chuyển đổi của cây. Các thẻ mà Kinnect không dùng không được sao chép vào đó.",
        [KinnectStrings.Export.NamesAndSex] = "Tên và giới tính",
        [KinnectStrings.Export.Families] = "Gia đình",
        [KinnectStrings.Export.IncludePrivate] = "Bao gồm liên kết cha mẹ riêng tư",
        [KinnectStrings.Export.IncludePrivateHint] = "Cha mẹ mà chỉ quản trị viên, hoặc chỉ người con, có thể xem. Bỏ qua trừ khi bạn đánh dấu mục này.",
        [KinnectStrings.Export.GedcomXMedia] = "Ảnh, video và tài liệu được đóng gói cùng tài liệu GEDCOM X vào một tệp zip.",
        [KinnectStrings.Export.GedzipMedia] = "Ảnh, video và tài liệu được đóng gói cùng GEDCOM vào tệp GEDZIP (.gdz). Đó là kho lưu trữ zip thông thường. Để tự mở, hãy đổi đuôi thành .zip và giải nén bằng bất kỳ công cụ zip nào.",
        [KinnectStrings.Export.Start] = "Xuất",
        [KinnectStrings.Export.Ready] = "Tệp đã sẵn sàng.",
        [KinnectStrings.Export.Download] = "Tải xuống",
        [KinnectStrings.Export.Preparing] = "Đang chuẩn bị xuất…",
        [KinnectStrings.Export.Writing] = "Đang ghi tệp…",
        [KinnectStrings.Export.Failed] = "Xuất GEDCOM thất bại.",
        [KinnectStrings.Upload.Failed] = "Tải lên thất bại.",
        [KinnectStrings.Upload.SearchPlace] = "Tìm một nơi",
        [KinnectStrings.Upload.Place] = "Nơi",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Hiện chú thích",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Người trong ảnh này",
        [KinnectStrings.Lightbox.NobodyTagged] = "Chưa gắn thẻ ai.",
        [KinnectStrings.Lightbox.RemoveTag] = "Gỡ thẻ",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Gõ tên để gắn thẻ...",
        [KinnectStrings.Lightbox.Annotations] = "Chú thích",
        [KinnectStrings.Lightbox.Rectangle] = "Hình chữ nhật",
        [KinnectStrings.Lightbox.Polygon] = "Đa giác",
        [KinnectStrings.Lightbox.EditText] = "Sửa văn bản",
        [KinnectStrings.Lightbox.DeleteSelected] = "Xóa mục đã chọn",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Lưu chú thích",
        [KinnectStrings.Lightbox.ReadOnly] = "Chỉ đọc",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Hãy chọn một chú thích trước.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Đã lưu chú thích.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Chú thích chưa được lưu. Bạn có chắc muốn đóng trình sửa?",
        [KinnectStrings.Identity.SignIn] = "Đăng nhập",
        [KinnectStrings.Identity.SignInHint] = "Dùng tài khoản Kinnect của bạn để tiếp tục.",
        [KinnectStrings.Identity.RememberMe] = "Ghi nhớ tôi",
        [KinnectStrings.Identity.ForgotPassword] = "Quên mật khẩu?",
        [KinnectStrings.Identity.RegisterNew] = "Đăng ký người dùng mới",
        [KinnectStrings.Identity.ResendConfirmation] = "Gửi lại xác nhận email",
        [KinnectStrings.Identity.Locked] = "Tài khoản này đã bị khóa. Nếu bạn vừa đăng ký, quản trị viên vẫn cần duyệt.",
        [KinnectStrings.Identity.InvalidLogin] = "Đăng nhập không hợp lệ.",
        [KinnectStrings.Identity.Password] = "Mật khẩu",
        [KinnectStrings.Identity.Register] = "Đăng ký",
        [KinnectStrings.Identity.RegisterHint] = "Sau khi đăng ký, tài khoản của bạn sẽ được quản trị viên xem xét trước khi bạn có thể đăng nhập.",
        [KinnectStrings.Identity.ConfirmPassword] = "Xác nhận mật khẩu",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Đã có tài khoản? Đăng nhập",
        [KinnectStrings.Identity.PasswordLength] = "{0} phải dài ít nhất {2} và tối đa {1} ký tự.",
        [KinnectStrings.Identity.PasswordMismatch] = "Mật khẩu và mật khẩu xác nhận không khớp.",
        [KinnectStrings.Identity.EmailInvalid] = "Trường {0} không phải địa chỉ email hợp lệ.",
        [KinnectStrings.Identity.Required] = "Trường {0} là bắt buộc.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Đã gửi đăng ký",
        [KinnectStrings.Identity.RegistrationBody] = "Tài khoản của bạn đã được tạo và đang chờ quản trị viên duyệt. Quản trị viên sẽ xem yêu cầu và liên kết tài khoản với hồ sơ thành viên gia đình. Bạn có thể đăng nhập khi tài khoản được duyệt.",
        [KinnectStrings.Identity.GoToLogin] = "Đến trang đăng nhập",
        [KinnectStrings.Identity.SignOut] = "Đăng xuất",
        [KinnectStrings.Identity.SignOutHint] = "Đăng xuất khỏi Kinnect và trở về trang đăng nhập.",
        [KinnectStrings.Api.AlreadyLinked] = "Người này đã có tài khoản được liên kết.",
        [KinnectStrings.Api.EmailRequired] = "Địa chỉ email là bắt buộc.",
        [KinnectStrings.Api.InviteFailed] = "Không gửi được email mời. Hãy kiểm tra cài đặt SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Loại tệp '{0}' không được phép. Loại được phép: {1}",
        [KinnectStrings.Api.FileTooLarge] = "Kích thước tệp vượt quá mức tối đa cho phép là {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Chỉ quản trị viên mới có thể nhập GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "Nhập GEDCOM chỉ dùng được một lần khi thiết lập lần đầu.",
        [KinnectStrings.Api.SelectGedcomFile] = "Hãy chọn tệp GEDCOM để nhập.",
        [KinnectStrings.Error.Title] = "Lỗi",
        [KinnectStrings.NotFound.Title] = "Không tìm thấy",
        [KinnectStrings.AccessDenied.Title] = "Truy cập bị từ chối",
        [KinnectStrings.Me.Title] = "Hồ sơ của tôi",
        [KinnectStrings.Messages.Title] = "Tin nhắn",
    };
}
