using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Russian text for service messages, GEDCOM warnings, and emails.</summary>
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
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Нельзя добавить себя в качестве супруга.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Супружеская связь уже существует.",
        [KinnectServicesStrings.Person.NotFound] = "Человек не найден.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "К этому пользователю не привязана запись о человеке.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Эта учётная запись уже связана с другим человеком.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Супружеская связь не найдена.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Версия не найдена.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Не удалось прочитать данные версии.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Выберите тип контакта.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Значения контакта могут содержать не более {0} символов.",
        [KinnectServicesStrings.Person.TooManyContacts] = "В профиле может быть не более {0} контактов.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Укажите название ссылки.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Названия ссылок могут содержать не более {0} символов.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Ссылки должны начинаться с http или https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "В профиле может быть не более {0} ссылок.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Текст сообщения обязателен.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Получатель не найден.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Название комнаты обязательно.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Комната с таким названием уже существует.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Комната не найдена.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Сообщение не найдено.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Пользователь не найден.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Недопустимый файл резервной копии.",
        [KinnectServicesStrings.Backup.Unreadable] = "Не удалось прочитать или разобрать файл резервной копии.",
        [KinnectServicesStrings.Backup.Unsupported] = "Неподдерживаемый или пустой файл резервной копии.",
        [KinnectServicesStrings.Backup.NoPeople] = "В резервной копии нет людей.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Восстановление не удалось. Изменения не применены.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Имя файла обязательно.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Недопустимое имя файла.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Это не распознанный файл резервной копии.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Недопустимый путь.",
        [KinnectServicesStrings.Backup.NotFound] = "Файл резервной копии не найден.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Этих людей ещё нет в Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "В архиве нет документа GEDCOM (.ged или .gedcom) или GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Не удалось прочитать файл как GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "Импорт GEDCOM не удался: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: пропущена связь рождения с семьёй {1}. У человека может быть только один набор биологических родителей.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: пропущена связь с семьёй {1}, потому что тип родства «{2}» не поддерживается. Поддерживаются только рождение, усыновление и опека.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: пропущена связь с семьёй {1}, потому что этой семьи нет в файле.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: пропущена связь с семьёй {1}, потому что в файле у неё нет родителей.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: пропущена связь {1} с семьёй {2}. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Пропущено «{0}»: ссылки на веб-страницы и адреса эл. почты не импортируются.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Пропущено «{0}»: это имя папки, а не файла.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "«{0}» не найден в zip-файле.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Пропущено «{0}»: файл больше {1} МБ.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Пропущено «{0}»: не удалось прочитать файл.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM ссылается на {0} медиафайл(ов), но загружен только .ged. Чтобы импортировать их, загрузите .zip или .gdz с файлом GEDCOM и папками медиа.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "Ещё {0} предупреждений о медиа не показаны.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Набор родителей должен содержать одного или двух человек.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} указывает одного и того же родителя дважды.",
        [KinnectServicesStrings.Parents.OwnParent] = "Человек не может быть собственным родителем.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Тогда {0} стал бы собственным предком.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} не может родиться раньше {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Родителей {0} нельзя датировать раньше их рождения.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Этот человек",
        [KinnectServicesStrings.Parents.Hidden] = "Этих родителей нельзя добавить.",
        [KinnectServicesStrings.Parents.ChooseType] = "Выберите рождение, усыновление или опеку.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Набор родителей должен включать отца, мать или обоих.",
        [KinnectServicesStrings.Parents.PersonGone] = "Этого человека больше нет в семье.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Укажите настоящую дату, например 1987, 1987-06 или 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "У {0} уже есть биологические родители.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "У {0} уже есть этот набор родителей.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Только администратор или сам человек может ограничить, кто видит этих родителей.",
        [KinnectServicesStrings.Parents.Gone] = "Этих родителей больше нет.",
        [KinnectServicesStrings.Event.NotFound] = "Событие не найдено.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} можно добавить только один раз.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Выберите хотя бы одного родственника.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} относится к одному человеку и не может быть скопировано.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Выберите супруга, родителя, брата или сестру либо ребёнка.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Этот тип события не хранится на шкале времени.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Автор записи не найден.",
        [KinnectServicesStrings.Post.NotFound] = "Запись не найдена.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Недопустимое значение.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Разрешите хотя бы одно расширение файла.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "«{0}» — неизвестный FFmpeg размер видео. Попробуйте Hd720 или Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Это недействительный адрес эл. почты.",
        [KinnectServicesStrings.Video.NotFound] = "Видео не найдено.",
        [KinnectServicesStrings.Video.FileOpen] = "Файл видео всё ещё открыт в другой программе, поэтому его не удалось удалить.",
        [KinnectServicesStrings.Photo.NotFound] = "Фото не найдено.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Не удалось загрузить созданное фото.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "У этого фото есть координаты GPS из EXIF, изменение места запрещено.",
        [KinnectServicesStrings.Document.NotFound] = "Документ не найден.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Вас упомянули в Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "У вас есть непрочитанное сообщение в Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "У вас {0} непрочитанных сообщений в Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Вас упомянули в Kinnect ({0} непрочитанное сообщение{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "В Kinnect вас ждёт {0} непрочитанное сообщение{1}.",
        [KinnectServicesStrings.Email.PluralS] = "я",
        [KinnectServicesStrings.Email.Body] = "Здравствуйте, {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nВойдите, чтобы прочитать и ответить.\r\n\r\n— Команда Kinnect",
    };
}
