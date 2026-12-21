using Localize;

namespace Kinnect.Localization;

/// <summary>Russian text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Поиск людей",
        [KinnectStrings.Shell.MyProfile] = "Мой профиль",
        [KinnectStrings.Shell.Home] = "Главная",
        [KinnectStrings.Shell.FamilyTree] = "Семейное древо",
        [KinnectStrings.Shell.Map] = "Карта",
        [KinnectStrings.Shell.Messages] = "Сообщения",
        [KinnectStrings.Shell.PersonBackups] = "Резервные копии людей",
        [KinnectStrings.Shell.Settings] = "Настройки",
        [KinnectStrings.Shell.Logs] = "Журналы",
        [KinnectStrings.Shell.Jobs] = "Задания",
        [KinnectStrings.Shell.Users] = "Пользователи",
        [KinnectStrings.Shell.Admin] = "Администрирование",
        [KinnectStrings.Common.Loading] = "Загрузка…",
        [KinnectStrings.Common.Save] = "Сохранить",
        [KinnectStrings.Common.Cancel] = "Отмена",
        [KinnectStrings.Common.Edit] = "Изменить",
        [KinnectStrings.Common.Delete] = "Удалить",
        [KinnectStrings.Common.Close] = "Закрыть",
        [KinnectStrings.Common.Copy] = "Копировать",
        [KinnectStrings.Common.Post] = "Опубликовать",
        [KinnectStrings.Common.Name] = "Имя",
        [KinnectStrings.Common.Email] = "Эл. почта",
        [KinnectStrings.Common.Year] = "Год",
        [KinnectStrings.Common.Month] = "Месяц",
        [KinnectStrings.Common.Day] = "День",
        [KinnectStrings.Common.Title] = "Заголовок",
        [KinnectStrings.Common.Description] = "Описание",
        [KinnectStrings.Common.Place] = "Место",
        [KinnectStrings.Common.Tags] = "Метки",
        [KinnectStrings.Common.Male] = "Мужской",
        [KinnectStrings.Common.Female] = "Женский",
        [KinnectStrings.Common.Unknown] = "Неизвестно",
        [KinnectStrings.Common.Sex] = "Пол",
        [KinnectStrings.Common.GivenNames] = "Имена",
        [KinnectStrings.Common.FamilyName] = "Фамилия",
        [KinnectStrings.Common.DateUnknown] = "Дата неизвестна",
        [KinnectStrings.Common.NoMatches] = "Нет совпадений.",
        [KinnectStrings.Common.Actions] = "Действия",
        [KinnectStrings.Common.Upload] = "Загрузить",
        [KinnectStrings.Common.Photo] = "Фото",
        [KinnectStrings.Common.Video] = "Видео",
        [KinnectStrings.Common.Document] = "Документ",
        [KinnectStrings.Common.People] = "Люди",
        [KinnectStrings.Common.Events] = "События",
        [KinnectStrings.Common.Photos] = "Фотографии",
        [KinnectStrings.Common.Videos] = "Видео",
        [KinnectStrings.Common.Documents] = "Документы",
        [KinnectStrings.Common.Notes] = "Заметки",
        [KinnectStrings.Common.Contacts] = "Контакты",
        [KinnectStrings.Home.Title] = "Главная",
        [KinnectStrings.Home.NotLinked] = "Ваша учётная запись ещё не связана с человеком.",
        [KinnectStrings.Home.GetStarted] = "Начать",
        [KinnectStrings.Home.LoadingFeed] = "Загрузка ленты…",
        [KinnectStrings.Home.SharePlaceholder] = "Поделитесь чем-нибудь с семьёй",
        [KinnectStrings.Home.EmptyTitle] = "Пока здесь ничего нет",
        [KinnectStrings.Home.EmptyDescription] = "Записи, фото и видео семьи появятся здесь.",
        [KinnectStrings.People.Title] = "Люди",
        [KinnectStrings.People.Searching] = "Поиск…",
        [KinnectStrings.People.NoOneMatches] = "Никто не найден",
        [KinnectStrings.People.TryDifferentName] = "Попробуйте другое имя.",
        [KinnectStrings.People.Deceased] = "умер",
        [KinnectStrings.Tree.Title] = "Семейное древо",
        [KinnectStrings.Tree.People] = "Люди",
        [KinnectStrings.Tree.ExportGedcom] = "Экспорт GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Найти меня",
        [KinnectStrings.Tree.Loading] = "Загрузка семьи…",
        [KinnectStrings.Tree.ViewProfile] = "Открыть профиль",
        [KinnectStrings.Tree.NotLinked] = "Не связан ни с кем",
        [KinnectStrings.Map.Title] = "Карта",
        [KinnectStrings.Map.EmptyTitle] = "Пока нет мест",
        [KinnectStrings.Map.EmptyDescription] = "Добавьте место в профиле, и оно появится здесь.",
        [KinnectStrings.Map.EventTitle] = "Карта событий",
        [KinnectStrings.Map.EventDescription] = "События с датой соединены от самых ранних к самым поздним.",
        [KinnectStrings.Map.NoEventPlaces] = "Нет мест событий",
        [KinnectStrings.Map.EventsNeedLocation] = "События с местом появятся на этой карте.",
        [KinnectStrings.Map.WithoutLocation] = "{0} без места",
        [KinnectStrings.Map.EventsSuffix] = "{0} — события",
        [KinnectStrings.Map.PhotoTitle] = "Карта фото",
        [KinnectStrings.Map.NoPhotoPlaces] = "Нет мест фото",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Фото с координатами появятся на этой карте.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — фото",
        [KinnectStrings.Map.OnePhotoNoLocation] = "У 1 фото нет места.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "У {0} фото нет места.",
        [KinnectStrings.Onboarding.Title] = "Добро пожаловать",
        [KinnectStrings.Onboarding.Welcome] = "Добро пожаловать в Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Это я",
        [KinnectStrings.Onboarding.CreateProfile] = "Создать мой профиль",
        [KinnectStrings.Onboarding.WhichPerson] = "Кто вы из этих людей?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Я уже есть в древе",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Это древо было импортировано, поэтому ваша учётная запись должна быть одним из этих людей.",
        [KinnectStrings.Onboarding.SearchByName] = "Поиск по имени",
        [KinnectStrings.Onboarding.NoOneMatches] = "Никто не соответствует этому поиску.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Импортировать GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Импортируйте существующее древо, затем выберите своё имя. Это можно сделать только один раз.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 и 7.0 могут быть файлом .ged или .gedcom. Файл .zip или .gdz (GEDZIP) может включать фото рядом с ним. GEDCOM X принимается как JSON, XML или zip документа и его медиа. Отдельный файл JSON или XML не содержит изображений. Файл .gdz — это zip-архив; переименуйте его в .zip, если хотите распаковать самостоятельно.",
        [KinnectStrings.Onboarding.ImportButton] = "Импортировать GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Сводка импорта",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Фото не найдены",
        [KinnectStrings.Onboarding.MediaSkipped] = "Медиа пропущены",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Выберите своё имя из импортированного древа.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Введите свои имена.",
        [KinnectStrings.Onboarding.CannotLink] = "Этого человека нельзя связать.",
        [KinnectStrings.Onboarding.ImportComplete] = "Импорт завершён.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Импорт завершён. Выберите своё имя.",
        [KinnectStrings.Profile.Title] = "Профиль",
        [KinnectStrings.Profile.NotFound] = "Человек не найден",
        [KinnectStrings.Profile.ViewOnTree] = "Показать на древе",
        [KinnectStrings.Profile.EventMap] = "Карта событий",
        [KinnectStrings.Profile.PhotoMap] = "Карта фото",
        [KinnectStrings.Profile.About] = "О человеке",
        [KinnectStrings.Profile.Posts] = "Записи",
        [KinnectStrings.Profile.Timeline] = "Шкала времени",
        [KinnectStrings.Profile.NamePrefix] = "Префикс",
        [KinnectStrings.Profile.Suffix] = "Суффикс",
        [KinnectStrings.Profile.FamilyNameFirst] = "Фамилия пишется первой",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Для имён, где фамилия пишется первой, например Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Прозвище",
        [KinnectStrings.Profile.Occupation] = "Профессия",
        [KinnectStrings.Profile.Education] = "Образование",
        [KinnectStrings.Profile.Religion] = "Религия",
        [KinnectStrings.Profile.Deceased] = "Умер",
        [KinnectStrings.Profile.Links] = "Ссылки",
        [KinnectStrings.Profile.UserAccount] = "Учётная запись",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Нет несвязанных учётных записей.",
        [KinnectStrings.Profile.SelectUser] = "Выберите пользователя",
        [KinnectStrings.Profile.LinkUser] = "Связать пользователя",
        [KinnectStrings.Profile.ThisIsNotMe] = "Это не я",
        [KinnectStrings.Profile.UnlinkUser] = "Отвязать пользователя",
        [KinnectStrings.Profile.ProfilePicture] = "Фото профиля",
        [KinnectStrings.Profile.UploadPicture] = "Загрузить фото",
        [KinnectStrings.Profile.ContactInfo] = "Контактные данные",
        [KinnectStrings.Profile.Location] = "Местоположение",
        [KinnectStrings.Profile.AddLink] = "Добавить ссылку",
        [KinnectStrings.Profile.RemoveLink] = "Удалить ссылку",
        [KinnectStrings.Profile.AddContact] = "Добавить контакт",
        [KinnectStrings.Profile.ContactPlaceholder] = "Адрес, номер или URL",
        [KinnectStrings.Profile.MoveUp] = "Переместить вверх",
        [KinnectStrings.Profile.MoveDown] = "Переместить вниз",
        [KinnectStrings.Profile.RemoveContact] = "Удалить контакт",
        [KinnectStrings.Profile.WritePost] = "Написать запись",
        [KinnectStrings.Profile.EditEvent] = "Изменить событие",
        [KinnectStrings.Profile.CopyToRelatives] = "Копировать родственникам",
        [KinnectStrings.Profile.DeleteEvent] = "Удалить событие",
        [KinnectStrings.Profile.AddEvent] = "Добавить событие",
        [KinnectStrings.Profile.PlaceSearch] = "Поиск места",
        [KinnectStrings.Profile.SearchMedia] = "Поиск по заголовку, описанию или метке",
        [KinnectStrings.Profile.Anyone] = "Любой",
        [KinnectStrings.Profile.LocationFromPhoto] = "Место берётся из фото и остаётся {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Место: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Применить к родственникам?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Применить к родственникам?",
        [KinnectStrings.Profile.AddPhoto] = "Добавить фото",
        [KinnectStrings.Profile.UploadPhoto] = "Загрузить фото",
        [KinnectStrings.Profile.EditPhoto] = "Изменить фото",
        [KinnectStrings.Profile.CommaSeparated] = "Через запятую",
        [KinnectStrings.Profile.PhotoPlace] = "Место фото",
        [KinnectStrings.Profile.LinkedEvents] = "Связанные события",
        [KinnectStrings.Profile.AddVideo] = "Добавить видео",
        [KinnectStrings.Profile.UploadVideo] = "Загрузить видео",
        [KinnectStrings.Profile.EditVideo] = "Изменить видео",
        [KinnectStrings.Profile.Processing] = "Обработка…",
        [KinnectStrings.Profile.AddDocument] = "Добавить документ",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Метки через запятую",
        [KinnectStrings.Profile.UploadDocument] = "Загрузить документ",
        [KinnectStrings.Profile.EditDocument] = "Изменить документ",
        [KinnectStrings.Profile.KnownAs] = "Известен как {0}",
        [KinnectStrings.Profile.ToPerson] = "Кому: {0}",
        [KinnectStrings.Profile.FromPerson] = "От: {0}",
        [KinnectStrings.Profile.Parents] = "Родители",
        [KinnectStrings.Profile.NoParents] = "Родители не указаны.",
        [KinnectStrings.Profile.Primary] = "Основные",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Кто может это видеть",
        [KinnectStrings.Profile.OpenInTree] = "Открыть в семейном древе",
        [KinnectStrings.Profile.FamilyMember] = "Член семьи",
        [KinnectStrings.Profile.VisibilitySaved] = "Сохранено, кто может видеть этих родителей.",
        [KinnectStrings.Profile.SpouseRelationships] = "Супружеские связи",
        [KinnectStrings.Profile.SpouseEditHint] = "Отметьте поля ниже, чтобы записать помолвку, брак или развод для каждой пары.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Супружеские связи не указаны.",
        [KinnectStrings.Profile.AddEngagement] = "Добавить помолвку",
        [KinnectStrings.Profile.AddMarriage] = "Добавить брак",
        [KinnectStrings.Profile.AddDivorce] = "Добавить развод",
        [KinnectStrings.Profile.SaveDates] = "Сохранить даты",
        [KinnectStrings.Profile.Engaged] = "Помолвка: {0}",
        [KinnectStrings.Profile.Married] = "Брак: {0}",
        [KinnectStrings.Profile.Divorced] = "Развод: {0}",
        [KinnectStrings.Profile.Annotate] = "Аннотировать",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Также показывать фамилию первой у прямых предков и потомков с фамилией «{0}»?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Также показывать имена первыми у прямых предков и потомков с фамилией «{0}»?",
        [KinnectStrings.Profile.Saved] = "Сохранено.",
        [KinnectStrings.Profile.PhotoSaved] = "Фото сохранено.",
        [KinnectStrings.Profile.VideoSaved] = "Видео сохранено.",
        [KinnectStrings.Profile.DocumentSaved] = "Документ сохранён.",
        [KinnectStrings.Profile.PictureSaved] = "Фото профиля сохранено.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Даты супругов сохранены.",
        [KinnectStrings.Profile.EventSaved] = "Событие сохранено.",
        [KinnectStrings.Profile.EventAdded] = "Событие добавлено.",
        [KinnectStrings.Profile.DeleteNamed] = "Удалить {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Фото удалено.",
        [KinnectStrings.Profile.VideoDeleted] = "Видео удалено.",
        [KinnectStrings.Profile.DocumentDeleted] = "Документ удалён.",
        [KinnectStrings.Profile.ThisEvent] = "это событие",
        [KinnectStrings.Profile.EventDeleted] = "Событие удалено.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "У этих родственников уже есть это событие.",
        [KinnectStrings.Profile.CopiedToOne] = "Скопировано 1 родственнику.",
        [KinnectStrings.Profile.CopiedToMany] = "Скопировано {0} родственникам.",
        [KinnectStrings.Profile.SelectUserToLink] = "Выберите пользователя для связи.",
        [KinnectStrings.Profile.AccountLinked] = "Учётная запись связана.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Учётная запись отвязана. Выберите нужного человека.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Учётная запись отвязана и заблокирована.",
        [KinnectStrings.Profile.Event] = "Событие",
        [KinnectStrings.AdminUsers.Title] = "Пользователи",
        [KinnectStrings.AdminUsers.Role] = "Роль",
        [KinnectStrings.AdminUsers.Person] = "Человек",
        [KinnectStrings.AdminUsers.Unlink] = "Отвязать",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Нет несвязанных людей",
        [KinnectStrings.AdminUsers.SelectPerson] = "Выберите человека",
        [KinnectStrings.AdminUsers.Link] = "Связать",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Свяжите человека перед одобрением",
        [KinnectStrings.AdminUsers.Approve] = "Одобрить",
        [KinnectStrings.AdminUsers.Lock] = "Заблокировать",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Выберите человека для связи.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Учётная запись связана.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Учётная запись отвязана. Выберите нужного человека.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Учётная запись отвязана и заблокирована.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Свяжите эту учётную запись с человеком перед одобрением.",
        [KinnectStrings.AdminBackups.Title] = "Резервные копии людей",
        [KinnectStrings.AdminBackups.BackUpNow] = "Создать копию сейчас",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Пока нет резервных копий",
        [KinnectStrings.AdminBackups.EmptyDescription] = "Еженедельное задание запишет копию сюда, или вы можете создать её сейчас.",
        [KinnectStrings.AdminBackups.Restore] = "Восстановить",
        [KinnectStrings.AdminBackups.Written] = "Резервная копия записана.",
        [KinnectStrings.AdminBackups.Restored] = "Восстановлено.",
        [KinnectStrings.AdminBackups.Deleted] = "Резервная копия удалена.",
        [KinnectStrings.AdminSettings.Title] = "Настройки",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect читает их из базы данных. Если раздел ещё ни разу не сохраняли, значения из appsettings.json или окружения docker compose импортируются при первом обращении, а затем приоритет у базы данных.",
        [KinnectStrings.AdminSettings.Images] = "Изображения",
        [KinnectStrings.AdminSettings.Documents] = "Документы",
        [KinnectStrings.AdminSettings.Videos] = "Видео",
        [KinnectStrings.AdminSettings.Email] = "Эл. почта",
        [KinnectStrings.AdminSettings.FamilyTree] = "Семейное древо",
        [KinnectStrings.AdminSettings.Backups] = "Резервные копии",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Уменьшать фото при загрузке",
        [KinnectStrings.AdminSettings.MaxWidth] = "Макс. ширина (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Макс. высота (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Качество JPEG (от 1 до 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Ширина миниатюры (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Высота миниатюры (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Качество миниатюры (от 1 до 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Сохранить настройки изображений",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Разрешённые расширения файлов",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Через запятую, с точкой в начале, например .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Максимальный размер загрузки (МБ)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Уменьшать загруженные изображения (файлы PDF не изменяются)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Сохранить настройки документов",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Папка инструментов FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Папка с ffmpeg и ffprobe. Оставьте пустым, чтобы искать в обычных местах, затем скачать копию.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Сжимать видео после загрузки",
        [KinnectStrings.AdminSettings.MaximumSize] = "Максимальный размер",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Видео, уже подходящие по размеру, остаются как есть. Перевёрнутое видео ставится вертикально и сохраняется, если новый файл ненамного больше. Более крупные видео уменьшаются, и результат отбрасывается, если он не меньше исходного.",
        [KinnectStrings.AdminSettings.Crf] = "Качество (CRF, от 0 до 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Меньшее значение — лучше качество и больше файл. Разумно от 18 до 28.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Битрейт звука (кбит/с)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Сохранить настройки видео",
        [KinnectStrings.AdminSettings.SmtpHost] = "Узел SMTP",
        [KinnectStrings.AdminSettings.Port] = "Порт",
        [KinnectStrings.AdminSettings.UseSsl] = "Использовать SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Имя пользователя",
        [KinnectStrings.AdminSettings.Password] = "Пароль",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Сохранено. Введите, чтобы заменить.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Удалить сохранённый пароль",
        [KinnectStrings.AdminSettings.FromAddress] = "Адрес отправителя",
        [KinnectStrings.AdminSettings.FromName] = "Имя отправителя",
        [KinnectStrings.AdminSettings.PasswordHint] = "Пароль хранится в базе как введён и больше здесь не показывается.",
        [KinnectStrings.AdminSettings.EmailOff] = "Почта выключена, пока не сохранены узел и адрес отправителя.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Сохранить настройки почты",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Сколько поколений показывать (от 1 до {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Применяется к предкам и потомкам. Каждый человек по-прежнему выбирает своё число в пределах этого лимита.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Показывать фамилии заглавными буквами",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Используется на древе, в профилях, сообщениях и в остальной части Kinnect. Имена в базе остаются как введены, и редактируемый профиль показывает их так же.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Порядок имени по умолчанию",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Сначала имена",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Сначала фамилия",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Используется для людей, добавленных после сохранения, включая импорт GEDCOM. Каждый профиль всё равно может выбрать свой порядок.",
        [KinnectStrings.AdminSettings.SaveTree] = "Сохранить настройки древа",
        [KinnectStrings.AdminSettings.KeepCount] = "Сколько резервных копий людей хранить (от 0 до 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Хранятся самые новые файлы. Ноль сохраняет каждую копию. Еженедельная копия и «Создать копию сейчас» удаляют старые файлы перед записью новой.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Сохранить настройки копий",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Настройки изображений сохранены.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Настройки документов сохранены.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Настройки видео сохранены.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Настройки почты сохранены.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Настройки древа сохранены.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Настройки копий сохранены.",
        [KinnectStrings.Export.Title] = "Экспорт GEDCOM",
        [KinnectStrings.Export.Hint] = "Отмеченные части обновляются из Kinnect. Всё остальное в импортированном файле сохраняется, включая метки, которые Kinnect не использует.",
        [KinnectStrings.Export.Format] = "Формат",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X — это преобразование древа. Метки, которые Kinnect не использует, в него не копируются.",
        [KinnectStrings.Export.NamesAndSex] = "Имена и пол",
        [KinnectStrings.Export.Families] = "Семьи",
        [KinnectStrings.Export.IncludePrivate] = "Включить частные связи родителей",
        [KinnectStrings.Export.IncludePrivateHint] = "Родители, которых видят только администраторы или только ребёнок. Не включаются, если это не отметить.",
        [KinnectStrings.Export.GedcomXMedia] = "Фото, видео и документы упаковываются вместе с документом GEDCOM X в zip-файл.",
        [KinnectStrings.Export.GedzipMedia] = "Фото, видео и документы упаковываются вместе с GEDCOM в файл GEDZIP (.gdz). Это обычный zip-архив. Чтобы открыть его самостоятельно, переименуйте расширение в .zip и распакуйте любой программой для zip.",
        [KinnectStrings.Export.Start] = "Экспорт",
        [KinnectStrings.Export.Ready] = "Файл готов.",
        [KinnectStrings.Export.Download] = "Скачать",
        [KinnectStrings.Export.Preparing] = "Подготовка экспорта…",
        [KinnectStrings.Export.Writing] = "Запись файла…",
        [KinnectStrings.Export.Failed] = "Экспорт GEDCOM не удался.",
        [KinnectStrings.Upload.Failed] = "Загрузка не удалась.",
        [KinnectStrings.Upload.SearchPlace] = "Найти место",
        [KinnectStrings.Upload.Place] = "Место",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Показать аннотации",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Люди на этом фото",
        [KinnectStrings.Lightbox.NobodyTagged] = "Пока никто не отмечен.",
        [KinnectStrings.Lightbox.RemoveTag] = "Удалить метку",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Введите имя, чтобы отметить...",
        [KinnectStrings.Lightbox.Annotations] = "Аннотации",
        [KinnectStrings.Lightbox.Rectangle] = "Прямоугольник",
        [KinnectStrings.Lightbox.Polygon] = "Многоугольник",
        [KinnectStrings.Lightbox.EditText] = "Изменить текст",
        [KinnectStrings.Lightbox.DeleteSelected] = "Удалить выбранное",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Сохранить аннотации",
        [KinnectStrings.Lightbox.ReadOnly] = "Только чтение",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Сначала выберите аннотацию.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Аннотации сохранены.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Аннотации не сохранены. Вы уверены, что хотите закрыть редактор?",
        [KinnectStrings.Identity.SignIn] = "Войти",
        [KinnectStrings.Identity.SignInHint] = "Используйте учётную запись Kinnect, чтобы продолжить.",
        [KinnectStrings.Identity.RememberMe] = "Запомнить меня",
        [KinnectStrings.Identity.ForgotPassword] = "Забыли пароль?",
        [KinnectStrings.Identity.RegisterNew] = "Зарегистрироваться как новый пользователь",
        [KinnectStrings.Identity.ResendConfirmation] = "Отправить подтверждение эл. почты ещё раз",
        [KinnectStrings.Identity.Locked] = "Эта учётная запись заблокирована. Если вы только что зарегистрировались, администратор ещё должен её одобрить.",
        [KinnectStrings.Identity.InvalidLogin] = "Неудачная попытка входа.",
        [KinnectStrings.Identity.Password] = "Пароль",
        [KinnectStrings.Identity.Register] = "Регистрация",
        [KinnectStrings.Identity.RegisterHint] = "После регистрации учётную запись проверит администратор, прежде чем вы сможете войти.",
        [KinnectStrings.Identity.ConfirmPassword] = "Подтвердите пароль",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Уже есть учётная запись? Войти",
        [KinnectStrings.Identity.PasswordLength] = "{0} должен содержать не менее {2} и не более {1} символов.",
        [KinnectStrings.Identity.PasswordMismatch] = "Пароль и подтверждение пароля не совпадают.",
        [KinnectStrings.Identity.EmailInvalid] = "Поле {0} не является действительным адресом эл. почты.",
        [KinnectStrings.Identity.Required] = "Поле {0} обязательно.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Регистрация отправлена",
        [KinnectStrings.Identity.RegistrationBody] = "Ваша учётная запись создана и ожидает одобрения администратора. Администратор рассмотрит запрос и свяжет учётную запись с записью члена семьи. Вы сможете войти, когда учётная запись будет одобрена.",
        [KinnectStrings.Identity.GoToLogin] = "Перейти ко входу",
        [KinnectStrings.Identity.SignOut] = "Выйти",
        [KinnectStrings.Identity.SignOutHint] = "Выйти из Kinnect и вернуться на страницу входа.",
        [KinnectStrings.Api.AlreadyLinked] = "У этого человека уже есть связанная учётная запись.",
        [KinnectStrings.Api.EmailRequired] = "Адрес эл. почты обязателен.",
        [KinnectStrings.Api.InviteFailed] = "Не удалось отправить письмо с приглашением. Проверьте настройки SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Тип файла «{0}» не разрешён. Разрешённые типы: {1}",
        [KinnectStrings.Api.FileTooLarge] = "Размер файла превышает максимально допустимый размер {0} МБ.",
        [KinnectStrings.Api.AdminOnlyImport] = "Только администратор может импортировать GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "Импорт GEDCOM доступен только один раз при первой настройке.",
        [KinnectStrings.Api.SelectGedcomFile] = "Выберите файл GEDCOM для импорта.",
        [KinnectStrings.Error.Title] = "Ошибка",
        [KinnectStrings.NotFound.Title] = "Не найдено",
        [KinnectStrings.AccessDenied.Title] = "Доступ запрещён",
        [KinnectStrings.Me.Title] = "Мой профиль",
        [KinnectStrings.Messages.Title] = "Сообщения",
    };
}
