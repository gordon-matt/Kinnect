using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Vietnamese text for service messages, GEDCOM warnings, and emails.</summary>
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
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Không thể thêm chính mình làm vợ/chồng.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Quan hệ vợ/chồng đã tồn tại.",
        [KinnectServicesStrings.Person.NotFound] = "Không tìm thấy người.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Không có hồ sơ người nào được liên kết với người dùng này.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Tài khoản người dùng này đã được liên kết với người khác.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Không tìm thấy quan hệ vợ/chồng.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Không tìm thấy phiên bản.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Không đọc được dữ liệu phiên bản.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Hãy chọn loại liên hệ.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Giá trị liên hệ tối đa {0} ký tự.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Một hồ sơ tối đa {0} liên hệ.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Hãy đặt tên cho liên kết.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Tên liên kết tối đa {0} ký tự.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Liên kết cần địa chỉ http hoặc https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Một hồ sơ tối đa {0} liên kết.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Nội dung tin nhắn là bắt buộc.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Không tìm thấy người nhận.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Tên phòng là bắt buộc.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Đã có phòng với tên đó.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Không tìm thấy phòng.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Không tìm thấy tin nhắn.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Không tìm thấy người dùng.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Tệp sao lưu không hợp lệ.",
        [KinnectServicesStrings.Backup.Unreadable] = "Không thể đọc hoặc phân tích tệp sao lưu.",
        [KinnectServicesStrings.Backup.Unsupported] = "Tệp sao lưu không được hỗ trợ hoặc trống.",
        [KinnectServicesStrings.Backup.NoPeople] = "Bản sao lưu không chứa người nào.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Khôi phục thất bại. Không có thay đổi nào được áp dụng.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Tên tệp là bắt buộc.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Tên tệp không hợp lệ.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Không phải tệp sao lưu được nhận dạng.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Đường dẫn không hợp lệ.",
        [KinnectServicesStrings.Backup.NotFound] = "Không tìm thấy tệp sao lưu.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Những người đó chưa có trong Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "Kho lưu trữ không chứa tài liệu GEDCOM (.ged hoặc .gedcom) hoặc GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Không thể đọc tệp dưới dạng GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "Nhập GEDCOM thất bại: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: đã bỏ qua liên kết khai sinh tới gia đình {1}. Mỗi người chỉ được có một bộ cha mẹ ruột.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: đã bỏ qua liên kết tới gia đình {1} vì phả hệ '{2}' không được hỗ trợ. Chỉ hỗ trợ khai sinh, nhận nuôi và nuôi dưỡng.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: đã bỏ qua liên kết tới gia đình {1} vì gia đình đó không có trong tệp.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: đã bỏ qua liên kết tới gia đình {1} vì gia đình đó không có cha mẹ trong tệp.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: đã bỏ qua liên kết {1} tới gia đình {2}. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Đã bỏ qua \"{0}\": liên kết tới trang web và địa chỉ email không được nhập.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Đã bỏ qua \"{0}\": đó là tên thư mục, không phải tệp.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "Không tìm thấy \"{0}\" trong tệp zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Đã bỏ qua \"{0}\": tệp lớn hơn {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Đã bỏ qua \"{0}\": không thể đọc tệp.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM tham chiếu {0} tệp phương tiện, nhưng chỉ .ged được tải lên. Để nhập chúng, hãy tải lên .zip hoặc .gdz chứa tệp GEDCOM và các thư mục phương tiện.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "Còn {0} cảnh báo phương tiện chưa hiển thị.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Một bộ cha mẹ cần một hoặc hai người.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} liệt kê cùng một cha/mẹ hai lần.",
        [KinnectServicesStrings.Parents.OwnParent] = "Một người không thể là cha/mẹ của chính mình.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Điều đó sẽ khiến {0} trở thành tổ tiên của chính mình.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} không thể sinh trước {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Cha mẹ của {0} không thể được ghi ngày trước khi họ sinh ra.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Người đó",
        [KinnectServicesStrings.Parents.Hidden] = "Không thể thêm những cha mẹ đó.",
        [KinnectServicesStrings.Parents.ChooseType] = "Hãy chọn khai sinh, nhận nuôi hoặc nuôi dưỡng.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Một bộ cha mẹ cần cha, mẹ, hoặc cả hai.",
        [KinnectServicesStrings.Parents.PersonGone] = "Người đó không còn trong gia đình.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Hãy dùng ngày hợp lệ, ví dụ 1987, 1987-06 hoặc 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} đã có cha mẹ ruột.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} đã có bộ cha mẹ đó.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Chỉ quản trị viên hoặc chính người đó mới có thể giới hạn ai được xem những cha mẹ này.",
        [KinnectServicesStrings.Parents.Gone] = "Những cha mẹ đó không còn nữa.",
        [KinnectServicesStrings.Event.NotFound] = "Không tìm thấy sự kiện.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} chỉ có thể được thêm một lần.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Hãy chọn ít nhất một người thân.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} thuộc về một người và không thể sao chép.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Hãy chọn vợ/chồng, cha/mẹ, anh chị em hoặc con.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Loại sự kiện này không được lưu trên dòng thời gian.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Không tìm thấy người viết bài.",
        [KinnectServicesStrings.Post.NotFound] = "Không tìm thấy bài viết.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Giá trị không hợp lệ.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Hãy cho phép ít nhất một phần mở rộng tệp.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' không phải kích thước video mà FFmpeg biết. Hãy thử Hd720 hoặc Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Đó không phải địa chỉ email hợp lệ.",
        [KinnectServicesStrings.Video.NotFound] = "Không tìm thấy video.",
        [KinnectServicesStrings.Video.FileOpen] = "Tệp video vẫn đang mở trong chương trình khác nên không thể xóa.",
        [KinnectServicesStrings.Photo.NotFound] = "Không tìm thấy ảnh.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Không tải được ảnh vừa tạo.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Ảnh này có tọa độ GPS từ EXIF và không được phép sửa vị trí.",
        [KinnectServicesStrings.Document.NotFound] = "Không tìm thấy tài liệu.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Bạn được nhắc đến trên Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Bạn có một tin nhắn chưa đọc trên Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Bạn có {0} tin nhắn chưa đọc trên Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Bạn được nhắc đến trên Kinnect ({0} tin nhắn chưa đọc{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Bạn có {0} tin nhắn chưa đọc{1} đang chờ trên Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = " (số nhiều)",
        [KinnectServicesStrings.Email.Body] = "Xin chào {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nĐăng nhập để đọc và trả lời.\r\n\r\n— Đội ngũ Kinnect",
    };
}
