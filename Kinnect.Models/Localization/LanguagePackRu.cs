using Localize;

namespace Kinnect.Models.Localization;

/// <summary>Russian text for life-event labels.</summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectModelStrings.Event.Birth] = "Рождение",
        [KinnectModelStrings.Event.Death] = "Смерть",
        [KinnectModelStrings.Event.Burial] = "Погребение",
        [KinnectModelStrings.Event.Cremation] = "Кремация",
        [KinnectModelStrings.Event.Christening] = "Крещение",
        [KinnectModelStrings.Event.Baptism] = "Крещение",
        [KinnectModelStrings.Event.BarMitzvah] = "Бар-мицва",
        [KinnectModelStrings.Event.BasMitzvah] = "Бат-мицва",
        [KinnectModelStrings.Event.Blessing] = "Благословение",
        [KinnectModelStrings.Event.AdultChristening] = "Крещение взрослых",
        [KinnectModelStrings.Event.Confirmation] = "Конфирмация",
        [KinnectModelStrings.Event.FirstCommunion] = "Первое причастие",
        [KinnectModelStrings.Event.Ordination] = "Рукоположение",
        [KinnectModelStrings.Event.Adoption] = "Усыновление",
        [KinnectModelStrings.Event.Marriage] = "Брак",
        [KinnectModelStrings.Event.Divorce] = "Развод",
        [KinnectModelStrings.Event.DivorceFiled] = "Подача на развод",
        [KinnectModelStrings.Event.Annulment] = "Аннулирование",
        [KinnectModelStrings.Event.Engagement] = "Помолвка",
        [KinnectModelStrings.Event.MarriageBanns] = "Оглашение брака",
        [KinnectModelStrings.Event.MarriageContract] = "Брачный договор",
        [KinnectModelStrings.Event.MarriageLicense] = "Разрешение на брак",
        [KinnectModelStrings.Event.MarriageSettlement] = "Брачное соглашение",
        [KinnectModelStrings.Event.Naturalization] = "Натурализация",
        [KinnectModelStrings.Event.Emigration] = "Эмиграция",
        [KinnectModelStrings.Event.Immigration] = "Иммиграция",
        [KinnectModelStrings.Event.Census] = "Перепись",
        [KinnectModelStrings.Event.Probate] = "Утверждение завещания",
        [KinnectModelStrings.Event.Will] = "Завещание",
        [KinnectModelStrings.Event.Graduation] = "Окончание учёбы",
        [KinnectModelStrings.Event.Retirement] = "Выход на пенсию",
        [KinnectModelStrings.Event.Occupation] = "Профессия",
        [KinnectModelStrings.Event.Education] = "Образование",
        [KinnectModelStrings.Event.Religion] = "Религия",
        [KinnectModelStrings.Event.Residence] = "Место жительства",
        [KinnectModelStrings.Event.Caste] = "Каста",
        [KinnectModelStrings.Event.PhysicalDescription] = "Внешность",
        [KinnectModelStrings.Event.IdentificationNumber] = "Идентификационный номер",
        [KinnectModelStrings.Event.Nationality] = "Гражданство",
        [KinnectModelStrings.Event.NumberOfChildren] = "Число детей",
        [KinnectModelStrings.Event.NumberOfMarriages] = "Число браков",
        [KinnectModelStrings.Event.Property] = "Имущество",
        [KinnectModelStrings.Event.SocialSecurityNumber] = "Номер социального страхования",
        [KinnectModelStrings.Event.Title] = "Титул",
        [KinnectModelStrings.Event.Fact] = "Факт",
        [KinnectModelStrings.Event.Custom] = "Пользовательское событие",
        [KinnectModelStrings.Event.CustomWithTag] = "Пользовательское событие ({0})",
    };
}
