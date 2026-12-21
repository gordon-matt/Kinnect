using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Vietnamese text for life-event labels.</summary>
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
        [KinnectModelStrings.Event.Birth] = "Khai sinh",
        [KinnectModelStrings.Event.Death] = "Qua đời",
        [KinnectModelStrings.Event.Burial] = "An táng",
        [KinnectModelStrings.Event.Cremation] = "Hỏa táng",
        [KinnectModelStrings.Event.Christening] = "Lễ rửa tội trẻ em",
        [KinnectModelStrings.Event.Baptism] = "Rửa tội",
        [KinnectModelStrings.Event.BarMitzvah] = "Bar Mitzvah (lễ trưởng thành nam)",
        [KinnectModelStrings.Event.BasMitzvah] = "Bas Mitzvah (lễ trưởng thành nữ)",
        [KinnectModelStrings.Event.Blessing] = "Ban phước",
        [KinnectModelStrings.Event.AdultChristening] = "Rửa tội người lớn",
        [KinnectModelStrings.Event.Confirmation] = "Thêm sức",
        [KinnectModelStrings.Event.FirstCommunion] = "Rước lễ lần đầu",
        [KinnectModelStrings.Event.Ordination] = "Thụ phong",
        [KinnectModelStrings.Event.Adoption] = "Nhận nuôi",
        [KinnectModelStrings.Event.Marriage] = "Kết hôn",
        [KinnectModelStrings.Event.Divorce] = "Ly hôn",
        [KinnectModelStrings.Event.DivorceFiled] = "Nộp đơn ly hôn",
        [KinnectModelStrings.Event.Annulment] = "Hủy hôn",
        [KinnectModelStrings.Event.Engagement] = "Đính hôn",
        [KinnectModelStrings.Event.MarriageBanns] = "Rao hôn phối",
        [KinnectModelStrings.Event.MarriageContract] = "Hợp đồng hôn nhân",
        [KinnectModelStrings.Event.MarriageLicense] = "Giấy phép kết hôn",
        [KinnectModelStrings.Event.MarriageSettlement] = "Thỏa thuận hôn nhân",
        [KinnectModelStrings.Event.Naturalization] = "Nhập quốc tịch",
        [KinnectModelStrings.Event.Emigration] = "Di cư ra nước ngoài",
        [KinnectModelStrings.Event.Immigration] = "Nhập cư",
        [KinnectModelStrings.Event.Census] = "Điều tra dân số",
        [KinnectModelStrings.Event.Probate] = "Chứng thực di chúc",
        [KinnectModelStrings.Event.Will] = "Di chúc",
        [KinnectModelStrings.Event.Graduation] = "Tốt nghiệp",
        [KinnectModelStrings.Event.Retirement] = "Nghỉ hưu",
        [KinnectModelStrings.Event.Occupation] = "Nghề nghiệp",
        [KinnectModelStrings.Event.Education] = "Học vấn",
        [KinnectModelStrings.Event.Religion] = "Tôn giáo",
        [KinnectModelStrings.Event.Residence] = "Nơi cư trú",
        [KinnectModelStrings.Event.Caste] = "Đẳng cấp",
        [KinnectModelStrings.Event.PhysicalDescription] = "Mô tả ngoại hình",
        [KinnectModelStrings.Event.IdentificationNumber] = "Số định danh",
        [KinnectModelStrings.Event.Nationality] = "Quốc tịch",
        [KinnectModelStrings.Event.NumberOfChildren] = "Số con",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Số lần kết hôn",
        [KinnectModelStrings.Event.Property] = "Tài sản",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Số an sinh xã hội",
        [KinnectModelStrings.Event.Title] = "Danh xưng",
        [KinnectModelStrings.Event.Fact] = "Sự kiện",
        [KinnectModelStrings.Event.Custom] = "Sự kiện tùy chỉnh",
        [KinnectModelStrings.Event.CustomWithTag] = "Sự kiện tùy chỉnh ({0})",
    };
}
