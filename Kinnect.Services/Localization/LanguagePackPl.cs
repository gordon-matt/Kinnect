using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Polish text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Nie można dodać siebie jako małżonka.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Relacja małżeńska już istnieje.",
        [KinnectServicesStrings.Person.NotFound] = "Nie znaleziono osoby.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Do tego użytkownika nie jest przypisana żadna osoba.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "To konto użytkownika jest już powiązane z inną osobą.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Nie znaleziono relacji małżeńskiej.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Nie znaleziono wersji.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Nie udało się odczytać danych wersji.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Wybierz rodzaj kontaktu.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Wartości kontaktu mogą mieć najwyżej {0} znaków.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Profil może mieć najwyżej {0} kontaktów.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Nadaj łączu nazwę.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Nazwy łączy mogą mieć najwyżej {0} znaków.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Łącza wymagają adresu http lub https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Profil może mieć najwyżej {0} łączy.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Treść wiadomości jest wymagana.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Nie znaleziono odbiorcy.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Nazwa pokoju jest wymagana.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Pokój o tej nazwie już istnieje.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Nie znaleziono pokoju.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Nie znaleziono wiadomości.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Nie znaleziono użytkownika.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Nieprawidłowy plik kopii zapasowej.",
        [KinnectServicesStrings.Backup.Unreadable] = "Nie udało się odczytać ani przeanalizować pliku kopii zapasowej.",
        [KinnectServicesStrings.Backup.Unsupported] = "Nieobsługiwany lub pusty plik kopii zapasowej.",
        [KinnectServicesStrings.Backup.NoPeople] = "Kopia zapasowa nie zawiera osób.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Przywracanie nie powiodło się. Nie zastosowano żadnych zmian.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Nazwa pliku jest wymagana.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Nieprawidłowa nazwa pliku.",
        [KinnectServicesStrings.Backup.NotRecognized] = "To nie jest rozpoznany plik kopii zapasowej.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Nieprawidłowa ścieżka.",
        [KinnectServicesStrings.Backup.NotFound] = "Nie znaleziono pliku kopii zapasowej.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Tych osób nie ma jeszcze w Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "Archiwum nie zawiera dokumentu GEDCOM (.ged lub .gedcom) ani GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Nie udało się odczytać pliku jako GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "Import GEDCOM nie powiódł się: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: pominięto powiązanie urodzenia z rodziną {1}. Osoba może mieć tylko jeden zestaw rodziców biologicznych.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: pominięto powiązanie z rodziną {1}, ponieważ rodowód „{2}” nie jest obsługiwany. Obsługiwane są tylko urodzenie, adopcja i piecza zastępcza.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: pominięto powiązanie z rodziną {1}, ponieważ tej rodziny nie ma w pliku.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: pominięto powiązanie z rodziną {1}, ponieważ w pliku nie ma jej rodziców.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: pominięto powiązanie {1} z rodziną {2}. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Pominięto „{0}”: łącza do stron internetowych i adresów e-mail nie są importowane.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Pominięto „{0}”: to nazwa folderu, a nie pliku.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "Nie znaleziono „{0}” w pliku zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Pominięto „{0}”: plik jest większy niż {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Pominięto „{0}”: nie udało się odczytać pliku.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM odwołuje się do {0} plików multimedialnych, ale przesłano tylko .ged. Aby je zaimportować, prześlij plik .zip lub .gdz zawierający plik GEDCOM i jego foldery multimediów.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "Nie pokazano {0} kolejnych ostrzeżeń o multimediach.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Zestaw rodziców wymaga jednej lub dwóch osób.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} wymienia tego samego rodzica dwa razy.",
        [KinnectServicesStrings.Parents.OwnParent] = "Osoba nie może być własnym rodzicem.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "To sprawiłoby, że {0} byłby własnym przodkiem.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} nie może urodzić się przed {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Rodziców osoby {0} nie można datować przed jej urodzeniem.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Ta osoba",
        [KinnectServicesStrings.Parents.Hidden] = "Tych rodziców nie można dodać.",
        [KinnectServicesStrings.Parents.ChooseType] = "Wybierz urodzenie, adopcję lub pieczę zastępczą.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Zestaw rodziców wymaga ojca, matki albo obojga.",
        [KinnectServicesStrings.Parents.PersonGone] = "Tej osoby nie ma już w rodzinie.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Użyj prawdziwej daty, na przykład 1987, 1987-06 lub 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} ma już rodziców biologicznych.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} ma już ten zestaw rodziców.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Tylko administrator lub sama osoba może ograniczyć, kto widzi tych rodziców.",
        [KinnectServicesStrings.Parents.Gone] = "Tych rodziców już nie ma.",
        [KinnectServicesStrings.Event.NotFound] = "Nie znaleziono zdarzenia.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} można dodać tylko raz.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Wybierz co najmniej jednego krewnego.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} należy do jednej osoby i nie można tego skopiować.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Wybierz małżonka, rodzica, rodzeństwo lub dziecko.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Ten rodzaj zdarzenia nie jest zapisywany na osi czasu.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Nie znaleziono autora wpisu.",
        [KinnectServicesStrings.Post.NotFound] = "Nie znaleziono wpisu.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Nieprawidłowa wartość.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Zezwól na co najmniej jedno rozszerzenie pliku.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "„{0}” nie jest rozmiarem wideo znanym FFmpeg. Spróbuj Hd720 lub Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "To nie jest prawidłowy adres e-mail.",
        [KinnectServicesStrings.Video.NotFound] = "Nie znaleziono wideo.",
        [KinnectServicesStrings.Video.FileOpen] = "Plik wideo jest nadal otwarty w innym programie, więc nie można go usunąć.",
        [KinnectServicesStrings.Photo.NotFound] = "Nie znaleziono zdjęcia.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Nie udało się wczytać utworzonego zdjęcia.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "To zdjęcie ma współrzędne GPS z EXIF i edycja lokalizacji nie jest dozwolona.",
        [KinnectServicesStrings.Document.NotFound] = "Nie znaleziono dokumentu.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Wspomniano o Tobie w Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Masz nieprzeczytaną wiadomość w Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Masz {0} nieprzeczytanych wiadomości w Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Wspomniano o Tobie w Kinnect ({0} nieprzeczytana wiadomość{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "W Kinnect czeka na Ciebie {0} nieprzeczytana wiadomość{1}.",
        [KinnectServicesStrings.Email.PluralS] = "i",
        [KinnectServicesStrings.Email.Body] = "Cześć {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nZaloguj się, aby przeczytać i odpowiedzieć.\r\n\r\n— Zespół Kinnect",
    };
}
