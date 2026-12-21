using Localize;

namespace Kinnect.Localization;

/// <summary>Polish text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Szukaj osób",
        [KinnectStrings.Shell.MyProfile] = "Mój profil",
        [KinnectStrings.Shell.Home] = "Strona główna",
        [KinnectStrings.Shell.FamilyTree] = "Drzewo genealogiczne",
        [KinnectStrings.Shell.Map] = "Mapa",
        [KinnectStrings.Shell.Messages] = "Wiadomości",
        [KinnectStrings.Shell.PersonBackups] = "Kopie zapasowe osób",
        [KinnectStrings.Shell.Settings] = "Ustawienia",
        [KinnectStrings.Shell.Logs] = "Dzienniki",
        [KinnectStrings.Shell.Jobs] = "Zadania",
        [KinnectStrings.Shell.Users] = "Użytkownicy",
        [KinnectStrings.Shell.Admin] = "Administracja",
        [KinnectStrings.Common.Loading] = "Ładowanie…",
        [KinnectStrings.Common.Save] = "Zapisz",
        [KinnectStrings.Common.Cancel] = "Anuluj",
        [KinnectStrings.Common.Edit] = "Edytuj",
        [KinnectStrings.Common.Delete] = "Usuń",
        [KinnectStrings.Common.Close] = "Zamknij",
        [KinnectStrings.Common.Copy] = "Kopiuj",
        [KinnectStrings.Common.Post] = "Opublikuj",
        [KinnectStrings.Common.Name] = "Imię i nazwisko",
        [KinnectStrings.Common.Email] = "E-mail",
        [KinnectStrings.Common.Year] = "Rok",
        [KinnectStrings.Common.Month] = "Miesiąc",
        [KinnectStrings.Common.Day] = "Dzień",
        [KinnectStrings.Common.Title] = "Tytuł",
        [KinnectStrings.Common.Description] = "Opis",
        [KinnectStrings.Common.Place] = "Miejsce",
        [KinnectStrings.Common.Tags] = "Tagi",
        [KinnectStrings.Common.Male] = "Mężczyzna",
        [KinnectStrings.Common.Female] = "Kobieta",
        [KinnectStrings.Common.Unknown] = "Nieznane",
        [KinnectStrings.Common.Sex] = "Płeć",
        [KinnectStrings.Common.GivenNames] = "Imiona",
        [KinnectStrings.Common.FamilyName] = "Nazwisko",
        [KinnectStrings.Common.DateUnknown] = "Data nieznana",
        [KinnectStrings.Common.NoMatches] = "Brak wyników.",
        [KinnectStrings.Common.Actions] = "Działania",
        [KinnectStrings.Common.Upload] = "Prześlij",
        [KinnectStrings.Common.Photo] = "Zdjęcie",
        [KinnectStrings.Common.Video] = "Wideo",
        [KinnectStrings.Common.Document] = "Dokument",
        [KinnectStrings.Common.People] = "Osoby",
        [KinnectStrings.Common.Events] = "Zdarzenia",
        [KinnectStrings.Common.Photos] = "Zdjęcia",
        [KinnectStrings.Common.Videos] = "Filmy",
        [KinnectStrings.Common.Documents] = "Dokumenty",
        [KinnectStrings.Common.Notes] = "Notatki",
        [KinnectStrings.Common.Contacts] = "Kontakty",
        [KinnectStrings.Home.Title] = "Strona główna",
        [KinnectStrings.Home.NotLinked] = "Twoje konto nie jest jeszcze powiązane z osobą.",
        [KinnectStrings.Home.GetStarted] = "Zacznij",
        [KinnectStrings.Home.LoadingFeed] = "Ładowanie aktualności…",
        [KinnectStrings.Home.SharePlaceholder] = "Podziel się czymś z rodziną",
        [KinnectStrings.Home.EmptyTitle] = "Na razie nic tu nie ma",
        [KinnectStrings.Home.EmptyDescription] = "Wpisy, zdjęcia i filmy od rodziny pojawią się tutaj.",
        [KinnectStrings.People.Title] = "Osoby",
        [KinnectStrings.People.Searching] = "Wyszukiwanie…",
        [KinnectStrings.People.NoOneMatches] = "Nikt nie pasuje",
        [KinnectStrings.People.TryDifferentName] = "Spróbuj innego imienia.",
        [KinnectStrings.People.Deceased] = "zmarły",
        [KinnectStrings.Tree.Title] = "Drzewo genealogiczne",
        [KinnectStrings.Tree.People] = "Osoby",
        [KinnectStrings.Tree.ExportGedcom] = "Eksportuj GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Znajdź mnie",
        [KinnectStrings.Tree.Loading] = "Ładowanie rodziny…",
        [KinnectStrings.Tree.ViewProfile] = "Zobacz profil",
        [KinnectStrings.Tree.NotLinked] = "Niepowiązane z nikim",
        [KinnectStrings.Map.Title] = "Mapa",
        [KinnectStrings.Map.EmptyTitle] = "Na razie brak miejsc",
        [KinnectStrings.Map.EmptyDescription] = "Dodaj lokalizację w profilu, a pojawi się tutaj.",
        [KinnectStrings.Map.EventTitle] = "Mapa zdarzeń",
        [KinnectStrings.Map.EventDescription] = "Zdarzenia z datą są połączone od najstarszego do najnowszego.",
        [KinnectStrings.Map.NoEventPlaces] = "Brak miejsc zdarzeń",
        [KinnectStrings.Map.EventsNeedLocation] = "Zdarzenia z lokalizacją pojawią się na tej mapie.",
        [KinnectStrings.Map.WithoutLocation] = "{0} bez lokalizacji",
        [KinnectStrings.Map.EventsSuffix] = "{0} — zdarzenia",
        [KinnectStrings.Map.PhotoTitle] = "Mapa zdjęć",
        [KinnectStrings.Map.NoPhotoPlaces] = "Brak miejsc zdjęć",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Zdjęcia ze współrzędnymi pojawią się na tej mapie.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — zdjęcia",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 zdjęcie nie ma lokalizacji.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} zdjęć nie ma lokalizacji.",
        [KinnectStrings.Onboarding.Title] = "Witamy",
        [KinnectStrings.Onboarding.Welcome] = "Witamy w Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "To ja",
        [KinnectStrings.Onboarding.CreateProfile] = "Utwórz mój profil",
        [KinnectStrings.Onboarding.WhichPerson] = "Którą osobą jesteś?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Jestem już w drzewie",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "To drzewo zostało zaimportowane, więc Twoje konto musi być jedną z tych osób.",
        [KinnectStrings.Onboarding.SearchByName] = "Szukaj według imienia",
        [KinnectStrings.Onboarding.NoOneMatches] = "Nikt nie pasuje do tego wyszukiwania.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Importuj GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Zaimportuj istniejące drzewo, a potem wybierz swoje imię. Można to zrobić tylko raz.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 i 7.0 mogą być plikiem .ged lub .gedcom. Plik .zip lub .gdz (GEDZIP) może zawierać zdjęcia obok niego. GEDCOM X jest przyjmowany jako JSON, XML albo zip dokumentu i jego multimediów. Sam plik JSON lub XML nie zawiera zdjęć. Plik .gdz to archiwum zip; zmień rozszerzenie na .zip, jeśli chcesz go samodzielnie rozpakować.",
        [KinnectStrings.Onboarding.ImportButton] = "Importuj GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Podsumowanie importu",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Nie znaleziono zdjęć",
        [KinnectStrings.Onboarding.MediaSkipped] = "Pominięte multimedia",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Wybierz swoje imię z zaimportowanego drzewa.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Wpisz swoje imiona.",
        [KinnectStrings.Onboarding.CannotLink] = "Tej osoby nie można powiązać.",
        [KinnectStrings.Onboarding.ImportComplete] = "Import zakończony.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Import zakończony. Wybierz swoje imię.",
        [KinnectStrings.Profile.Title] = "Profil",
        [KinnectStrings.Profile.NotFound] = "Nie znaleziono osoby",
        [KinnectStrings.Profile.ViewOnTree] = "Pokaż na drzewie",
        [KinnectStrings.Profile.EventMap] = "Mapa zdarzeń",
        [KinnectStrings.Profile.PhotoMap] = "Mapa zdjęć",
        [KinnectStrings.Profile.About] = "O mnie",
        [KinnectStrings.Profile.Posts] = "Wpisy",
        [KinnectStrings.Profile.Timeline] = "Oś czasu",
        [KinnectStrings.Profile.NamePrefix] = "Przedrostek",
        [KinnectStrings.Profile.Suffix] = "Przyrostek",
        [KinnectStrings.Profile.FamilyNameFirst] = "Nazwisko na początku",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Dla imion zapisywanych z nazwiskiem na początku, na przykład Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Pseudonim",
        [KinnectStrings.Profile.Occupation] = "Zawód",
        [KinnectStrings.Profile.Education] = "Wykształcenie",
        [KinnectStrings.Profile.Religion] = "Religia",
        [KinnectStrings.Profile.Deceased] = "Zmarły",
        [KinnectStrings.Profile.Links] = "Łącza",
        [KinnectStrings.Profile.UserAccount] = "Konto użytkownika",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Brak niepowiązanych kont.",
        [KinnectStrings.Profile.SelectUser] = "Wybierz użytkownika",
        [KinnectStrings.Profile.LinkUser] = "Powiąż użytkownika",
        [KinnectStrings.Profile.ThisIsNotMe] = "To nie ja",
        [KinnectStrings.Profile.UnlinkUser] = "Odłącz użytkownika",
        [KinnectStrings.Profile.ProfilePicture] = "Zdjęcie profilowe",
        [KinnectStrings.Profile.UploadPicture] = "Prześlij zdjęcie",
        [KinnectStrings.Profile.ContactInfo] = "Dane kontaktowe",
        [KinnectStrings.Profile.Location] = "Lokalizacja",
        [KinnectStrings.Profile.AddLink] = "Dodaj łącze",
        [KinnectStrings.Profile.RemoveLink] = "Usuń łącze",
        [KinnectStrings.Profile.AddContact] = "Dodaj kontakt",
        [KinnectStrings.Profile.ContactPlaceholder] = "Adres, numer lub URL",
        [KinnectStrings.Profile.MoveUp] = "Przenieś w górę",
        [KinnectStrings.Profile.MoveDown] = "Przenieś w dół",
        [KinnectStrings.Profile.RemoveContact] = "Usuń kontakt",
        [KinnectStrings.Profile.WritePost] = "Napisz wpis",
        [KinnectStrings.Profile.EditEvent] = "Edytuj zdarzenie",
        [KinnectStrings.Profile.CopyToRelatives] = "Kopiuj do krewnych",
        [KinnectStrings.Profile.DeleteEvent] = "Usuń zdarzenie",
        [KinnectStrings.Profile.AddEvent] = "Dodaj zdarzenie",
        [KinnectStrings.Profile.PlaceSearch] = "Wyszukiwanie miejsca",
        [KinnectStrings.Profile.SearchMedia] = "Szukaj tytułu, opisu lub tagu",
        [KinnectStrings.Profile.Anyone] = "Ktokolwiek",
        [KinnectStrings.Profile.LocationFromPhoto] = "Lokalizacja pochodzi ze zdjęcia i pozostaje {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Lokalizacja: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Zastosować do krewnych?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Zastosować do krewnych?",
        [KinnectStrings.Profile.AddPhoto] = "Dodaj zdjęcie",
        [KinnectStrings.Profile.UploadPhoto] = "Prześlij zdjęcie",
        [KinnectStrings.Profile.EditPhoto] = "Edytuj zdjęcie",
        [KinnectStrings.Profile.CommaSeparated] = "Rozdzielone przecinkami",
        [KinnectStrings.Profile.PhotoPlace] = "Miejsce zdjęcia",
        [KinnectStrings.Profile.LinkedEvents] = "Powiązane zdarzenia",
        [KinnectStrings.Profile.AddVideo] = "Dodaj wideo",
        [KinnectStrings.Profile.UploadVideo] = "Prześlij wideo",
        [KinnectStrings.Profile.EditVideo] = "Edytuj wideo",
        [KinnectStrings.Profile.Processing] = "Przetwarzanie…",
        [KinnectStrings.Profile.AddDocument] = "Dodaj dokument",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Tagi, rozdzielone przecinkami",
        [KinnectStrings.Profile.UploadDocument] = "Prześlij dokument",
        [KinnectStrings.Profile.EditDocument] = "Edytuj dokument",
        [KinnectStrings.Profile.KnownAs] = "Znany jako {0}",
        [KinnectStrings.Profile.ToPerson] = "Do {0}",
        [KinnectStrings.Profile.FromPerson] = "Od {0}",
        [KinnectStrings.Profile.Parents] = "Rodzice",
        [KinnectStrings.Profile.NoParents] = "Nie zapisano rodziców.",
        [KinnectStrings.Profile.Primary] = "Główne",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Kto może to zobaczyć",
        [KinnectStrings.Profile.OpenInTree] = "Otwórz w drzewie genealogicznym",
        [KinnectStrings.Profile.FamilyMember] = "Członek rodziny",
        [KinnectStrings.Profile.VisibilitySaved] = "Zapisano, kto może widzieć tych rodziców.",
        [KinnectStrings.Profile.SpouseRelationships] = "Relacje małżeńskie",
        [KinnectStrings.Profile.SpouseEditHint] = "Zaznacz pola poniżej, aby zapisać szczegóły zaręczyn, ślubu lub rozwodu dla każdej pary.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Nie zapisano powiązań małżeńskich.",
        [KinnectStrings.Profile.AddEngagement] = "Dodaj zaręczyny",
        [KinnectStrings.Profile.AddMarriage] = "Dodaj małżeństwo",
        [KinnectStrings.Profile.AddDivorce] = "Dodaj rozwód",
        [KinnectStrings.Profile.SaveDates] = "Zapisz daty",
        [KinnectStrings.Profile.Engaged] = "Zaręczeni: {0}",
        [KinnectStrings.Profile.Married] = "Małżeństwo: {0}",
        [KinnectStrings.Profile.Divorced] = "Rozwód: {0}",
        [KinnectStrings.Profile.Annotate] = "Adnotuj",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Czy pokazywać też nazwisko na początku u bezpośrednich przodków i potomków o nazwisku „{0}”?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Czy pokazywać też imiona na początku u bezpośrednich przodków i potomków o nazwisku „{0}”?",
        [KinnectStrings.Profile.Saved] = "Zapisano.",
        [KinnectStrings.Profile.PhotoSaved] = "Zapisano zdjęcie.",
        [KinnectStrings.Profile.VideoSaved] = "Zapisano wideo.",
        [KinnectStrings.Profile.DocumentSaved] = "Zapisano dokument.",
        [KinnectStrings.Profile.PictureSaved] = "Zapisano zdjęcie profilowe.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Zapisano daty małżonków.",
        [KinnectStrings.Profile.EventSaved] = "Zapisano zdarzenie.",
        [KinnectStrings.Profile.EventAdded] = "Dodano zdarzenie.",
        [KinnectStrings.Profile.DeleteNamed] = "Usunąć {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Usunięto zdjęcie.",
        [KinnectStrings.Profile.VideoDeleted] = "Usunięto wideo.",
        [KinnectStrings.Profile.DocumentDeleted] = "Usunięto dokument.",
        [KinnectStrings.Profile.ThisEvent] = "to zdarzenie",
        [KinnectStrings.Profile.EventDeleted] = "Usunięto zdarzenie.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Ci krewni już mają to zdarzenie.",
        [KinnectStrings.Profile.CopiedToOne] = "Skopiowano do 1 krewnego.",
        [KinnectStrings.Profile.CopiedToMany] = "Skopiowano do {0} krewnych.",
        [KinnectStrings.Profile.SelectUserToLink] = "Wybierz użytkownika do powiązania.",
        [KinnectStrings.Profile.AccountLinked] = "Konto powiązane.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Konto odłączone. Wybierz właściwą osobę.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Konto odłączone i zablokowane.",
        [KinnectStrings.Profile.Event] = "Zdarzenie",
        [KinnectStrings.AdminUsers.Title] = "Użytkownicy",
        [KinnectStrings.AdminUsers.Role] = "Rola",
        [KinnectStrings.AdminUsers.Person] = "Osoba",
        [KinnectStrings.AdminUsers.Unlink] = "Odłącz",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Brak niepowiązanych osób",
        [KinnectStrings.AdminUsers.SelectPerson] = "Wybierz osobę",
        [KinnectStrings.AdminUsers.Link] = "Powiąż",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Powiąż osobę przed zatwierdzeniem",
        [KinnectStrings.AdminUsers.Approve] = "Zatwierdź",
        [KinnectStrings.AdminUsers.Lock] = "Zablokuj",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Wybierz osobę do powiązania.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Konto powiązane.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Konto odłączone. Wybierz właściwą osobę.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Konto odłączone i zablokowane.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Powiąż to konto z osobą przed jego zatwierdzeniem.",
        [KinnectStrings.AdminBackups.Title] = "Kopie zapasowe osób",
        [KinnectStrings.AdminBackups.BackUpNow] = "Utwórz kopię teraz",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Na razie brak kopii zapasowych",
        [KinnectStrings.AdminBackups.EmptyDescription] = "Cotygodniowe zadanie zapisze tu kopię albo możesz utworzyć ją teraz.",
        [KinnectStrings.AdminBackups.Restore] = "Przywróć",
        [KinnectStrings.AdminBackups.Written] = "Zapisano kopię zapasową.",
        [KinnectStrings.AdminBackups.Restored] = "Przywrócono.",
        [KinnectStrings.AdminBackups.Deleted] = "Usunięto kopię zapasową.",
        [KinnectStrings.AdminSettings.Title] = "Ustawienia",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect odczytuje je z bazy danych. Jeśli sekcja nigdy nie była zapisana, wartości z appsettings.json lub środowiska docker compose są importowane przy pierwszym użyciu, a potem obowiązuje baza danych.",
        [KinnectStrings.AdminSettings.Images] = "Obrazy",
        [KinnectStrings.AdminSettings.Documents] = "Dokumenty",
        [KinnectStrings.AdminSettings.Videos] = "Filmy",
        [KinnectStrings.AdminSettings.Email] = "E-mail",
        [KinnectStrings.AdminSettings.FamilyTree] = "Drzewo genealogiczne",
        [KinnectStrings.AdminSettings.Backups] = "Kopie zapasowe",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Zmniejszaj zdjęcia przy przesyłaniu",
        [KinnectStrings.AdminSettings.MaxWidth] = "Maks. szerokość (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Maks. wysokość (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Jakość JPEG (od 1 do 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Szerokość miniatury (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Wysokość miniatury (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Jakość miniatury (od 1 do 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Zapisz ustawienia obrazów",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Dozwolone rozszerzenia plików",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Rozdzielone przecinkami, z kropką na początku, na przykład .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Największy plik (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Zmniejszaj przesłane obrazy (pliki PDF pozostają bez zmian)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Zapisz ustawienia dokumentów",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Folder narzędzi FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Folder z ffmpeg i ffprobe. Zostaw puste, aby szukać w zwykłych miejscach, a potem pobrać kopię.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Kompresuj filmy po przesłaniu",
        [KinnectStrings.AdminSettings.MaximumSize] = "Maksymalny rozmiar",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Filmy już mieszczące się w tym rozmiarze pozostają bez zmian. Film obrócony na bok jest ustawiany pionowo i zachowywany, gdy nowy plik nie jest dużo większy. Większe filmy są zmniejszane, a wynik jest odrzucany, jeśli nie jest mniejszy od oryginału.",
        [KinnectStrings.AdminSettings.Crf] = "Jakość (CRF, od 0 do 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Niższa wartość to lepsza jakość i większy plik. Rozsądny zakres to od 18 do 28.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Przepływność dźwięku (kb/s)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Zapisz ustawienia wideo",
        [KinnectStrings.AdminSettings.SmtpHost] = "Serwer SMTP",
        [KinnectStrings.AdminSettings.Port] = "Port",
        [KinnectStrings.AdminSettings.UseSsl] = "Użyj SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Nazwa użytkownika",
        [KinnectStrings.AdminSettings.Password] = "Hasło",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Zapisano. Wpisz, aby je zastąpić.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Usuń zapisane hasło",
        [KinnectStrings.AdminSettings.FromAddress] = "Adres nadawcy",
        [KinnectStrings.AdminSettings.FromName] = "Nazwa nadawcy",
        [KinnectStrings.AdminSettings.PasswordHint] = "Hasło jest przechowywane w bazie tak, jak wpisano, i nie jest tu ponownie pokazywane.",
        [KinnectStrings.AdminSettings.EmailOff] = "Poczta jest wyłączona, dopóki nie zapiszesz hosta i adresu nadawcy.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Zapisz ustawienia poczty",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Najwięcej pokoleń do pokazania (od 1 do {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Dotyczy przodków i potomków. Każda osoba nadal wybiera własną liczbę do tego limitu.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Pokazuj nazwiska wielkimi literami",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Używane na drzewie, w profilach, wiadomościach i w pozostałej części Kinnect. Nazwy pozostają w bazie tak, jak wpisano, a edytowany profil pokazuje je w ten sposób.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Domyślna kolejność imienia i nazwiska",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Najpierw imiona",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Najpierw nazwisko",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Używane dla osób dodanych po zapisaniu, w tym przy imporcie GEDCOM. Każdy profil nadal może wybrać własną kolejność.",
        [KinnectStrings.AdminSettings.SaveTree] = "Zapisz ustawienia drzewa",
        [KinnectStrings.AdminSettings.KeepCount] = "Liczba kopii zapasowych osób do zachowania (od 0 do 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Zachowywane są najnowsze pliki. Zero zachowuje każdą kopię. Cotygodniowa kopia oraz „Utwórz kopię teraz” usuwają starsze pliki przed zapisaniem nowej.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Zapisz ustawienia kopii zapasowych",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Zapisano ustawienia obrazów.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Zapisano ustawienia dokumentów.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Zapisano ustawienia wideo.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Zapisano ustawienia poczty.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Zapisano ustawienia drzewa.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Zapisano ustawienia kopii zapasowych.",
        [KinnectStrings.Export.Title] = "Eksportuj GEDCOM",
        [KinnectStrings.Export.Hint] = "Zaznaczone części są aktualizowane z Kinnect. Wszystko inne w zaimportowanym pliku zostaje, w tym tagi, których Kinnect nie używa.",
        [KinnectStrings.Export.Format] = "Format",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X to konwersja drzewa. Tagi, których Kinnect nie używa, nie są do niego kopiowane.",
        [KinnectStrings.Export.NamesAndSex] = "Imiona i płeć",
        [KinnectStrings.Export.Families] = "Rodziny",
        [KinnectStrings.Export.IncludePrivate] = "Uwzględnij prywatne powiązania rodziców",
        [KinnectStrings.Export.IncludePrivateHint] = "Rodzice, których widzą tylko administratorzy albo tylko dziecko. Pomijani, jeśli tego nie zaznaczysz.",
        [KinnectStrings.Export.GedcomXMedia] = "Zdjęcia, filmy i dokumenty są pakowane z dokumentem GEDCOM X do pliku zip.",
        [KinnectStrings.Export.GedzipMedia] = "Zdjęcia, filmy i dokumenty są pakowane z GEDCOM do pliku GEDZIP (.gdz). To zwykłe archiwum zip. Aby otworzyć je samodzielnie, zmień rozszerzenie na .zip i rozpakuj dowolnym narzędziem zip.",
        [KinnectStrings.Export.Start] = "Eksportuj",
        [KinnectStrings.Export.Ready] = "Plik jest gotowy.",
        [KinnectStrings.Export.Download] = "Pobierz",
        [KinnectStrings.Export.Preparing] = "Przygotowywanie eksportu…",
        [KinnectStrings.Export.Writing] = "Zapisywanie pliku…",
        [KinnectStrings.Export.Failed] = "Eksport GEDCOM nie powiódł się.",
        [KinnectStrings.Upload.Failed] = "Przesyłanie nie powiodło się.",
        [KinnectStrings.Upload.SearchPlace] = "Szukaj miejsca",
        [KinnectStrings.Upload.Place] = "Miejsce",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Pokaż adnotacje",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Osoby na tym zdjęciu",
        [KinnectStrings.Lightbox.NobodyTagged] = "Nikt jeszcze nie jest oznaczony.",
        [KinnectStrings.Lightbox.RemoveTag] = "Usuń tag",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Wpisz imię, aby oznaczyć...",
        [KinnectStrings.Lightbox.Annotations] = "Adnotacje",
        [KinnectStrings.Lightbox.Rectangle] = "Prostokąt",
        [KinnectStrings.Lightbox.Polygon] = "Wielokąt",
        [KinnectStrings.Lightbox.EditText] = "Edytuj tekst",
        [KinnectStrings.Lightbox.DeleteSelected] = "Usuń zaznaczone",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Zapisz adnotacje",
        [KinnectStrings.Lightbox.ReadOnly] = "Tylko do odczytu",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Najpierw wybierz adnotację.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Zapisano adnotacje.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Adnotacje nie zostały zapisane. Czy na pewno chcesz zamknąć edytor?",
        [KinnectStrings.Identity.SignIn] = "Zaloguj się",
        [KinnectStrings.Identity.SignInHint] = "Użyj konta Kinnect, aby kontynuować.",
        [KinnectStrings.Identity.RememberMe] = "Zapamiętaj mnie",
        [KinnectStrings.Identity.ForgotPassword] = "Nie pamiętasz hasła?",
        [KinnectStrings.Identity.RegisterNew] = "Zarejestruj się jako nowy użytkownik",
        [KinnectStrings.Identity.ResendConfirmation] = "Wyślij ponownie potwierdzenie e-mail",
        [KinnectStrings.Identity.Locked] = "To konto jest zablokowane. Jeśli właśnie się zarejestrowałeś, administrator musi je jeszcze zatwierdzić.",
        [KinnectStrings.Identity.InvalidLogin] = "Nieudana próba logowania.",
        [KinnectStrings.Identity.Password] = "Hasło",
        [KinnectStrings.Identity.Register] = "Zarejestruj się",
        [KinnectStrings.Identity.RegisterHint] = "Po rejestracji konto zostanie sprawdzone przez administratora, zanim będziesz mógł się zalogować.",
        [KinnectStrings.Identity.ConfirmPassword] = "Potwierdź hasło",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Masz już konto? Zaloguj się",
        [KinnectStrings.Identity.PasswordLength] = "{0} musi mieć co najmniej {2} i najwyżej {1} znaków.",
        [KinnectStrings.Identity.PasswordMismatch] = "Hasło i potwierdzenie hasła nie są takie same.",
        [KinnectStrings.Identity.EmailInvalid] = "Pole {0} nie jest prawidłowym adresem e-mail.",
        [KinnectStrings.Identity.Required] = "Pole {0} jest wymagane.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Rejestracja wysłana",
        [KinnectStrings.Identity.RegistrationBody] = "Twoje konto zostało utworzone i oczekuje na zatwierdzenie przez administratora. Administrator sprawdzi prośbę i powiąże konto z rekordem członka rodziny. Będziesz mógł się zalogować, gdy konto zostanie zatwierdzone.",
        [KinnectStrings.Identity.GoToLogin] = "Przejdź do logowania",
        [KinnectStrings.Identity.SignOut] = "Wyloguj się",
        [KinnectStrings.Identity.SignOutHint] = "Wyloguj się z Kinnect i wróć do strony logowania.",
        [KinnectStrings.Api.AlreadyLinked] = "Ta osoba ma już powiązane konto.",
        [KinnectStrings.Api.EmailRequired] = "Adres e-mail jest wymagany.",
        [KinnectStrings.Api.InviteFailed] = "Nie udało się wysłać e-maila z zaproszeniem. Sprawdź ustawienia SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Typ pliku „{0}” nie jest dozwolony. Dozwolone typy: {1}",
        [KinnectStrings.Api.FileTooLarge] = "Rozmiar pliku przekracza maksymalny dozwolony rozmiar {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Tylko administrator może zaimportować GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "Import GEDCOM jest dostępny tylko raz podczas pierwszej konfiguracji.",
        [KinnectStrings.Api.SelectGedcomFile] = "Wybierz plik GEDCOM do zaimportowania.",
        [KinnectStrings.Error.Title] = "Błąd",
        [KinnectStrings.NotFound.Title] = "Nie znaleziono",
        [KinnectStrings.AccessDenied.Title] = "Odmowa dostępu",
        [KinnectStrings.Me.Title] = "Mój profil",
        [KinnectStrings.Messages.Title] = "Wiadomości",
    };
}
