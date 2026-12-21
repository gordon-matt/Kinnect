using Localize;

namespace Kinnect.Localization;

/// <summary>Austrian German text for Kinnect pages, navigation, and sign-in.</summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectStrings.Shell.SearchPeople] = "Personen suchen",
        [KinnectStrings.Shell.MyProfile] = "Mein Profil",
        [KinnectStrings.Shell.Home] = "Startseite",
        [KinnectStrings.Shell.FamilyTree] = "Stammbaum",
        [KinnectStrings.Shell.Map] = "Karte",
        [KinnectStrings.Shell.Messages] = "Nachrichten",
        [KinnectStrings.Shell.PersonBackups] = "Personensicherungen",
        [KinnectStrings.Shell.Settings] = "Einstellungen",
        [KinnectStrings.Shell.Logs] = "Protokolle",
        [KinnectStrings.Shell.Jobs] = "Aufträge",
        [KinnectStrings.Shell.Users] = "Benutzer",
        [KinnectStrings.Shell.Admin] = "Verwaltung",
        [KinnectStrings.Common.Loading] = "Wird geladen…",
        [KinnectStrings.Common.Save] = "Speichern",
        [KinnectStrings.Common.Cancel] = "Abbrechen",
        [KinnectStrings.Common.Edit] = "Bearbeiten",
        [KinnectStrings.Common.Delete] = "Löschen",
        [KinnectStrings.Common.Close] = "Schließen",
        [KinnectStrings.Common.Copy] = "Kopieren",
        [KinnectStrings.Common.Post] = "Beitrag",
        [KinnectStrings.Common.Name] = "Name",
        [KinnectStrings.Common.Email] = "E-Mail-Adresse",
        [KinnectStrings.Common.Year] = "Jahr",
        [KinnectStrings.Common.Month] = "Monat",
        [KinnectStrings.Common.Day] = "Tag",
        [KinnectStrings.Common.Title] = "Titel",
        [KinnectStrings.Common.Description] = "Beschreibung",
        [KinnectStrings.Common.Place] = "Ort",
        [KinnectStrings.Common.Tags] = "Schlagwörter",
        [KinnectStrings.Common.Male] = "Männlich",
        [KinnectStrings.Common.Female] = "Weiblich",
        [KinnectStrings.Common.Unknown] = "Unbekannt",
        [KinnectStrings.Common.Sex] = "Geschlecht",
        [KinnectStrings.Common.GivenNames] = "Vornamen",
        [KinnectStrings.Common.FamilyName] = "Familienname",
        [KinnectStrings.Common.DateUnknown] = "Datum unbekannt",
        [KinnectStrings.Common.NoMatches] = "Keine Treffer.",
        [KinnectStrings.Common.Actions] = "Aktionen",
        [KinnectStrings.Common.Upload] = "Hochladen",
        [KinnectStrings.Common.Photo] = "Foto",
        [KinnectStrings.Common.Video] = "Video",
        [KinnectStrings.Common.Document] = "Dokument",
        [KinnectStrings.Common.People] = "Personen",
        [KinnectStrings.Common.Events] = "Ereignisse",
        [KinnectStrings.Common.Photos] = "Fotos",
        [KinnectStrings.Common.Videos] = "Videos",
        [KinnectStrings.Common.Documents] = "Dokumente",
        [KinnectStrings.Common.Notes] = "Notizen",
        [KinnectStrings.Common.Contacts] = "Kontakte",
        [KinnectStrings.Home.Title] = "Startseite",
        [KinnectStrings.Home.NotLinked] = "Ihr Konto ist noch mit keiner Person verknüpft.",
        [KinnectStrings.Home.GetStarted] = "Loslegen",
        [KinnectStrings.Home.LoadingFeed] = "Die Neuigkeiten werden geladen…",
        [KinnectStrings.Home.SharePlaceholder] = "Teilen Sie etwas mit der Familie",
        [KinnectStrings.Home.EmptyTitle] = "Hier ist noch nichts",
        [KinnectStrings.Home.EmptyDescription] = "Beiträge, Fotos und Videos der Familie erscheinen hier.",
        [KinnectStrings.People.Title] = "Personen",
        [KinnectStrings.People.Searching] = "Suche läuft…",
        [KinnectStrings.People.NoOneMatches] = "Niemand passt",
        [KinnectStrings.People.TryDifferentName] = "Versuchen Sie einen anderen Namen.",
        [KinnectStrings.People.Deceased] = "verstorben",
        [KinnectStrings.Tree.Title] = "Stammbaum",
        [KinnectStrings.Tree.People] = "Personen",
        [KinnectStrings.Tree.ExportGedcom] = "GEDCOM exportieren",
        [KinnectStrings.Tree.FindMe] = "Mich finden",
        [KinnectStrings.Tree.Loading] = "Die Familie wird geladen…",
        [KinnectStrings.Tree.ViewProfile] = "Profil anzeigen",
        [KinnectStrings.Tree.NotLinked] = "Mit niemandem verknüpft",
        [KinnectStrings.Map.Title] = "Karte",
        [KinnectStrings.Map.EmptyTitle] = "Noch keine Orte",
        [KinnectStrings.Map.EmptyDescription] = "Fügen Sie einem Profil einen Standort hinzu, dann erscheint er hier.",
        [KinnectStrings.Map.EventTitle] = "Ereigniskarte",
        [KinnectStrings.Map.EventDescription] = "Datierte Ereignisse sind vom ältesten zum neuesten verbunden.",
        [KinnectStrings.Map.NoEventPlaces] = "Keine Ereignisorte",
        [KinnectStrings.Map.EventsNeedLocation] = "Ereignisse mit einem Standort erscheinen auf dieser Karte.",
        [KinnectStrings.Map.WithoutLocation] = "{0} ohne Standort",
        [KinnectStrings.Map.EventsSuffix] = "{0} — Ereignisse",
        [KinnectStrings.Map.PhotoTitle] = "Fotokarte",
        [KinnectStrings.Map.NoPhotoPlaces] = "Keine Fotoorte",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Fotos mit Koordinaten erscheinen auf dieser Karte.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — Fotos",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 Foto hat keinen Standort.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} Fotos haben keinen Standort.",
        [KinnectStrings.Onboarding.Title] = "Willkommen",
        [KinnectStrings.Onboarding.Welcome] = "Willkommen bei Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Das bin ich",
        [KinnectStrings.Onboarding.CreateProfile] = "Mein Profil erstellen",
        [KinnectStrings.Onboarding.WhichPerson] = "Welche Person sind Sie?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Ich bin bereits im Stammbaum",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Dieser Stammbaum wurde importiert, daher muss Ihr Konto eine dieser Personen sein.",
        [KinnectStrings.Onboarding.SearchByName] = "Nach Namen suchen",
        [KinnectStrings.Onboarding.NoOneMatches] = "Niemand passt zu dieser Suche.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Eine GEDCOM importieren",
        [KinnectStrings.Onboarding.ImportHint] = "Importieren Sie Ihren vorhandenen Stammbaum und wählen Sie dann Ihren Namen. Das geht nur einmal.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 und 7.0 können eine .ged- oder .gedcom-Datei sein. Eine .zip oder .gdz (GEDZIP) kann die Fotos daneben enthalten. GEDCOM X wird als JSON, XML oder als Zip des Dokuments und seiner Medien akzeptiert. Eine JSON- oder XML-Datei allein enthält die Bilder nicht. Eine .gdz-Datei ist ein Zip-Archiv; benennen Sie sie in .zip um, wenn Sie sie selbst entpacken möchten.",
        [KinnectStrings.Onboarding.ImportButton] = "GEDCOM importieren",
        [KinnectStrings.Onboarding.ImportSummary] = "Importübersicht",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Fotos nicht gefunden",
        [KinnectStrings.Onboarding.MediaSkipped] = "Medien übersprungen",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Wählen Sie Ihren Namen aus dem importierten Stammbaum.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Geben Sie Ihre Vornamen ein.",
        [KinnectStrings.Onboarding.CannotLink] = "Diese Person kann nicht verknüpft werden.",
        [KinnectStrings.Onboarding.ImportComplete] = "Importieren abgeschlossen.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Importieren abgeschlossen. Wählen Sie Ihren Namen.",
        [KinnectStrings.Profile.Title] = "Profil",
        [KinnectStrings.Profile.NotFound] = "Person nicht gefunden",
        [KinnectStrings.Profile.ViewOnTree] = "Im Stammbaum anzeigen",
        [KinnectStrings.Profile.EventMap] = "Ereigniskarte",
        [KinnectStrings.Profile.PhotoMap] = "Fotokarte",
        [KinnectStrings.Profile.About] = "Über",
        [KinnectStrings.Profile.Posts] = "Beiträge",
        [KinnectStrings.Profile.Timeline] = "Zeitleiste",
        [KinnectStrings.Profile.NamePrefix] = "Präfix",
        [KinnectStrings.Profile.Suffix] = "Suffix",
        [KinnectStrings.Profile.FamilyNameFirst] = "Familienname steht zuerst",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Für Namen, die mit dem Familiennamen zuerst geschrieben werden, etwa Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Spitzname",
        [KinnectStrings.Profile.Occupation] = "Beruf",
        [KinnectStrings.Profile.Education] = "Ausbildung",
        [KinnectStrings.Profile.Religion] = "Religion",
        [KinnectStrings.Profile.Deceased] = "Verstorben",
        [KinnectStrings.Profile.Links] = "Links",
        [KinnectStrings.Profile.UserAccount] = "Benutzerkonto",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Keine unverknüpften Konten.",
        [KinnectStrings.Profile.SelectUser] = "Benutzer auswählen",
        [KinnectStrings.Profile.LinkUser] = "Benutzer verknüpfen",
        [KinnectStrings.Profile.ThisIsNotMe] = "Das bin ich nicht",
        [KinnectStrings.Profile.UnlinkUser] = "Benutzer lösen",
        [KinnectStrings.Profile.ProfilePicture] = "Profilbild",
        [KinnectStrings.Profile.UploadPicture] = "Bild hochladen",
        [KinnectStrings.Profile.ContactInfo] = "Kontaktdaten",
        [KinnectStrings.Profile.Location] = "Standort",
        [KinnectStrings.Profile.AddLink] = "Link hinzufügen",
        [KinnectStrings.Profile.RemoveLink] = "Link entfernen",
        [KinnectStrings.Profile.AddContact] = "Kontakt hinzufügen",
        [KinnectStrings.Profile.ContactPlaceholder] = "Adresse, Nummer oder URL",
        [KinnectStrings.Profile.MoveUp] = "Nach oben",
        [KinnectStrings.Profile.MoveDown] = "Nach unten",
        [KinnectStrings.Profile.RemoveContact] = "Kontakt entfernen",
        [KinnectStrings.Profile.WritePost] = "Einen Beitrag schreiben",
        [KinnectStrings.Profile.EditEvent] = "Ereignis bearbeiten",
        [KinnectStrings.Profile.CopyToRelatives] = "Auf Verwandte kopieren",
        [KinnectStrings.Profile.DeleteEvent] = "Ereignis löschen",
        [KinnectStrings.Profile.AddEvent] = "Ereignis hinzufügen",
        [KinnectStrings.Profile.PlaceSearch] = "Ortssuche",
        [KinnectStrings.Profile.SearchMedia] = "Titel, Beschreibung oder Schlagwort suchen",
        [KinnectStrings.Profile.Anyone] = "Beliebig",
        [KinnectStrings.Profile.LocationFromPhoto] = "Der Standort stammt vom Foto und bleibt {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Standort: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Auf Verwandte anwenden?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Auf Verwandte anwenden?",
        [KinnectStrings.Profile.AddPhoto] = "Foto hinzufügen",
        [KinnectStrings.Profile.UploadPhoto] = "Foto hochladen",
        [KinnectStrings.Profile.EditPhoto] = "Foto bearbeiten",
        [KinnectStrings.Profile.CommaSeparated] = "Durch Kommas getrennt",
        [KinnectStrings.Profile.PhotoPlace] = "Fotoort",
        [KinnectStrings.Profile.LinkedEvents] = "Verknüpfte Ereignisse",
        [KinnectStrings.Profile.AddVideo] = "Video hinzufügen",
        [KinnectStrings.Profile.UploadVideo] = "Video hochladen",
        [KinnectStrings.Profile.EditVideo] = "Video bearbeiten",
        [KinnectStrings.Profile.Processing] = "Wird verarbeitet…",
        [KinnectStrings.Profile.AddDocument] = "Dokument hinzufügen",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Schlagwörter, durch Kommas getrennt",
        [KinnectStrings.Profile.UploadDocument] = "Dokument hochladen",
        [KinnectStrings.Profile.EditDocument] = "Dokument bearbeiten",
        [KinnectStrings.Profile.KnownAs] = "Bekannt als {0}",
        [KinnectStrings.Profile.ToPerson] = "An {0}",
        [KinnectStrings.Profile.FromPerson] = "Von {0}",
        [KinnectStrings.Profile.Parents] = "Eltern",
        [KinnectStrings.Profile.NoParents] = "Keine Eltern erfasst.",
        [KinnectStrings.Profile.Primary] = "Primär",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Wer das sehen kann",
        [KinnectStrings.Profile.OpenInTree] = "Im Stammbaum öffnen",
        [KinnectStrings.Profile.FamilyMember] = "Familienmitglied",
        [KinnectStrings.Profile.VisibilitySaved] = "Gespeichert, wer diese Eltern sehen kann.",
        [KinnectStrings.Profile.SpouseRelationships] = "Ehepartnerbeziehungen",
        [KinnectStrings.Profile.SpouseEditHint] = "Haken Sie die Kästchen unten an, um Verlobung, Heirat oder Scheidung für jedes Paar zu erfassen.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Keine Ehepartnerverknüpfungen erfasst.",
        [KinnectStrings.Profile.AddEngagement] = "Verlobung hinzufügen",
        [KinnectStrings.Profile.AddMarriage] = "Heirat hinzufügen",
        [KinnectStrings.Profile.AddDivorce] = "Scheidung hinzufügen",
        [KinnectStrings.Profile.SaveDates] = "Daten speichern",
        [KinnectStrings.Profile.Engaged] = "Verlobt: {0}",
        [KinnectStrings.Profile.Married] = "Verheiratet: {0}",
        [KinnectStrings.Profile.Divorced] = "Geschieden: {0}",
        [KinnectStrings.Profile.Annotate] = "Beschriften",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Den Familiennamen auch bei direkten Vorfahren und Nachkommen mit dem Familiennamen '{0}' zuerst anzeigen?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Die Vornamen auch bei direkten Vorfahren und Nachkommen mit dem Familiennamen '{0}' zuerst anzeigen?",
        [KinnectStrings.Profile.Saved] = "Gespeichert.",
        [KinnectStrings.Profile.PhotoSaved] = "Foto gespeichert.",
        [KinnectStrings.Profile.VideoSaved] = "Video gespeichert.",
        [KinnectStrings.Profile.DocumentSaved] = "Dokument gespeichert.",
        [KinnectStrings.Profile.PictureSaved] = "Bild gespeichert.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Ehepartnerdaten gespeichert.",
        [KinnectStrings.Profile.EventSaved] = "Ereignis gespeichert.",
        [KinnectStrings.Profile.EventAdded] = "Ereignis hinzugefügt.",
        [KinnectStrings.Profile.DeleteNamed] = "{0} löschen?",
        [KinnectStrings.Profile.PhotoDeleted] = "Foto gelöscht.",
        [KinnectStrings.Profile.VideoDeleted] = "Video gelöscht.",
        [KinnectStrings.Profile.DocumentDeleted] = "Dokument gelöscht.",
        [KinnectStrings.Profile.ThisEvent] = "dieses Ereignis",
        [KinnectStrings.Profile.EventDeleted] = "Ereignis gelöscht.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Diese Verwandten haben dieses Ereignis bereits.",
        [KinnectStrings.Profile.CopiedToOne] = "Auf 1 Verwandten kopiert.",
        [KinnectStrings.Profile.CopiedToMany] = "Auf {0} Verwandte kopiert.",
        [KinnectStrings.Profile.SelectUserToLink] = "Wählen Sie einen Benutzer zum Verknüpfen.",
        [KinnectStrings.Profile.AccountLinked] = "Konto verknüpft.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Konto gelöst. Wählen Sie die richtige Person.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Konto gelöst und gesperrt.",
        [KinnectStrings.Profile.Event] = "Ereignis",
        [KinnectStrings.AdminUsers.Title] = "Benutzer",
        [KinnectStrings.AdminUsers.Role] = "Rolle",
        [KinnectStrings.AdminUsers.Person] = "Person",
        [KinnectStrings.AdminUsers.Unlink] = "Lösen",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Keine unverknüpften Personen",
        [KinnectStrings.AdminUsers.SelectPerson] = "Person auswählen",
        [KinnectStrings.AdminUsers.Link] = "Verknüpfen",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Vor dem Freigeben eine Person verknüpfen",
        [KinnectStrings.AdminUsers.Approve] = "Freigeben",
        [KinnectStrings.AdminUsers.Lock] = "Sperren",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Wählen Sie eine Person zum Verknüpfen.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Konto verknüpft.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Konto gelöst. Wählen Sie die richtige Person.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Konto gelöst und gesperrt.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Verknüpfen Sie dieses Konto mit einer Person, bevor Sie es freigeben.",
        [KinnectStrings.AdminBackups.Title] = "Personensicherungen",
        [KinnectStrings.AdminBackups.BackUpNow] = "Jetzt sichern",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Noch keine Sicherungen",
        [KinnectStrings.AdminBackups.EmptyDescription] = "Der wöchentliche Auftrag schreibt hier eine, oder Sie können jetzt eine erstellen.",
        [KinnectStrings.AdminBackups.Restore] = "Wiederherstellen",
        [KinnectStrings.AdminBackups.Written] = "Sicherung geschrieben.",
        [KinnectStrings.AdminBackups.Restored] = "Wiederhergestellt.",
        [KinnectStrings.AdminBackups.Deleted] = "Sicherung gelöscht.",
        [KinnectStrings.AdminSettings.Title] = "Einstellungen",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect liest diese Werte aus der Datenbank. Wurde ein Abschnitt noch nie gespeichert, werden die Werte aus appsettings.json oder der docker compose-Umgebung beim ersten Bedarf importiert; danach gilt die Datenbank.",
        [KinnectStrings.AdminSettings.Images] = "Bilder",
        [KinnectStrings.AdminSettings.Documents] = "Dokumente",
        [KinnectStrings.AdminSettings.Videos] = "Videos",
        [KinnectStrings.AdminSettings.Email] = "E-Mail-Adresse",
        [KinnectStrings.AdminSettings.FamilyTree] = "Stammbaum",
        [KinnectStrings.AdminSettings.Backups] = "Sicherungen",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Fotos beim Hochladen verkleinern",
        [KinnectStrings.AdminSettings.MaxWidth] = "Maximale Breite (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Maximale Höhe (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG-Qualität (1 bis 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Vorschaubildbreite (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Vorschaubildhöhe (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Vorschaubildqualität (1 bis 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Bildeinstellungen speichern",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Erlaubte Dateiendungen",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Durch Kommas getrennt, mit führendem Punkt, zum Beispiel .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Größte hochladbare Datei (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Hochgeladene Bilder verkleinern (PDF-Dateien bleiben unverändert)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Dokumenteinstellungen speichern",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Ordner der FFmpeg-Werkzeuge",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Ordner mit ffmpeg und ffprobe. Leer lassen, um an den üblichen Orten zu suchen und dann eine Kopie herunterzuladen.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Videos nach dem Hochladen komprimieren",
        [KinnectStrings.AdminSettings.MaximumSize] = "Maximale Größe",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Videos, die bereits in diese Größe passen, bleiben unverändert. Ein seitliches Video wird aufgerichtet und behalten, wenn die neue Datei nicht viel größer ist. Größere Videos werden passend verkleinert, und das Ergebnis wird verworfen, wenn es nicht kleiner als das Original ist.",
        [KinnectStrings.AdminSettings.Crf] = "Qualität (CRF, 0 bis 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Niedriger bedeutet bessere Qualität und eine größere Datei. 18 bis 28 ist sinnvoll.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Audio-Bitrate (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Videoeinstellungen speichern",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP-Host",
        [KinnectStrings.AdminSettings.Port] = "Port",
        [KinnectStrings.AdminSettings.UseSsl] = "SSL / TLS verwenden",
        [KinnectStrings.AdminSettings.Username] = "Benutzername",
        [KinnectStrings.AdminSettings.Password] = "Passwort",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Gespeichert. Tippen Sie, um es zu ersetzen.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Gespeichertes Passwort entfernen",
        [KinnectStrings.AdminSettings.FromAddress] = "Absenderadresse",
        [KinnectStrings.AdminSettings.FromName] = "Absendername",
        [KinnectStrings.AdminSettings.PasswordHint] = "Das Passwort wird so gespeichert, wie es eingegeben wurde, und hier nie wieder angezeigt.",
        [KinnectStrings.AdminSettings.EmailOff] = "E-Mail ist aus, bis ein Host und eine Absenderadresse gespeichert sind.",
        [KinnectStrings.AdminSettings.SaveEmail] = "E-Mail-Einstellungen speichern",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Höchstens anzuzeigende Generationen (1 bis {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Gilt für Vorfahren und Nachkommen. Jede Person wählt weiterhin ihre eigene Zahl bis zu dieser Grenze.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Familiennamen in Großbuchstaben anzeigen",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Wird im Stammbaum, in Profilen, Nachrichten und im übrigen Kinnect verwendet. Namen bleiben in der Datenbank so, wie sie eingegeben wurden, und ein Profil in Bearbeitung zeigt sie so an.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Standard-Namensreihenfolge",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Vornamen zuerst",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Familienname zuerst",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Gilt für Personen, die nach dem Speichern hinzugefügt werden, einschließlich eines GEDCOM-Imports. Jedes Profil kann weiterhin seine eigene Reihenfolge wählen.",
        [KinnectStrings.AdminSettings.SaveTree] = "Stammbaumeinstellungen speichern",
        [KinnectStrings.AdminSettings.KeepCount] = "Aufzubewahrende Personensicherungen (0 bis 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Die neuesten Dateien bleiben erhalten. Null behält jede Sicherung. Die wöchentliche Sicherung und Jetzt sichern entfernen ältere Dateien, bevor eine neue geschrieben wird.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Sicherungseinstellungen speichern",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Bildeinstellungen gespeichert.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Dokumenteinstellungen gespeichert.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Videoeinstellungen gespeichert.",
        [KinnectStrings.AdminSettings.EmailSaved] = "E-Mail-Einstellungen gespeichert.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Stammbaumeinstellungen gespeichert.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Sicherungseinstellungen gespeichert.",
        [KinnectStrings.Export.Title] = "GEDCOM exportieren",
        [KinnectStrings.Export.Hint] = "Markierte Teile werden aus Kinnect aktualisiert. Alles andere in einer importierten Datei bleibt erhalten, einschließlich Schlagwörtern, die Kinnect nicht verwendet.",
        [KinnectStrings.Export.Format] = "Format",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X ist eine Umwandlung des Stammbaums. Schlagwörter, die Kinnect nicht verwendet, werden nicht übernommen.",
        [KinnectStrings.Export.NamesAndSex] = "Namen und Geschlecht",
        [KinnectStrings.Export.Families] = "Familien",
        [KinnectStrings.Export.IncludePrivate] = "Private Elternverknüpfungen einschließen",
        [KinnectStrings.Export.IncludePrivateHint] = "Eltern, die nur Administratoren oder nur das Kind sehen können. Ohne dieses Häkchen werden sie ausgelassen.",
        [KinnectStrings.Export.GedcomXMedia] = "Fotos, Videos und Dokumente werden mit dem GEDCOM X-Dokument in eine Zip-Datei gepackt.",
        [KinnectStrings.Export.GedzipMedia] = "Fotos, Videos und Dokumente werden mit der GEDCOM in eine GEDZIP-Datei (.gdz) gepackt. Das ist ein normales Zip-Archiv. Zum selbst Öffnen benennen Sie die Endung in .zip um und entpacken Sie sie mit einem beliebigen Zip-Werkzeug.",
        [KinnectStrings.Export.Start] = "Exportieren",
        [KinnectStrings.Export.Ready] = "Die Datei ist bereit.",
        [KinnectStrings.Export.Download] = "Herunterladen",
        [KinnectStrings.Export.Preparing] = "Exportieren wird vorbereitet…",
        [KinnectStrings.Export.Writing] = "Datei wird geschrieben…",
        [KinnectStrings.Export.Failed] = "Der GEDCOM-Export ist fehlgeschlagen.",
        [KinnectStrings.Upload.Failed] = "Hochladen fehlgeschlagen.",
        [KinnectStrings.Upload.SearchPlace] = "Einen Ort suchen",
        [KinnectStrings.Upload.Place] = "Ort",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Beschriftungen anzeigen",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Personen auf diesem Foto",
        [KinnectStrings.Lightbox.NobodyTagged] = "Noch niemand markiert.",
        [KinnectStrings.Lightbox.RemoveTag] = "Markierung entfernen",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Namen eingeben zum Markieren...",
        [KinnectStrings.Lightbox.Annotations] = "Beschriftungen",
        [KinnectStrings.Lightbox.Rectangle] = "Rechteck",
        [KinnectStrings.Lightbox.Polygon] = "Vieleck",
        [KinnectStrings.Lightbox.EditText] = "Text bearbeiten",
        [KinnectStrings.Lightbox.DeleteSelected] = "Auswahl löschen",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Beschriftungen speichern",
        [KinnectStrings.Lightbox.ReadOnly] = "Schreibgeschützt",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Wählen Sie zuerst eine Beschriftung.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Beschriftungen gespeichert.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Die Beschriftungen wurden nicht gespeichert. Möchten Sie den Editor wirklich schließen?",
        [KinnectStrings.Identity.SignIn] = "Anmelden",
        [KinnectStrings.Identity.SignInHint] = "Verwenden Sie Ihr Kinnect-Konto, um fortzufahren.",
        [KinnectStrings.Identity.RememberMe] = "Angemeldet bleiben",
        [KinnectStrings.Identity.ForgotPassword] = "Passwort vergessen?",
        [KinnectStrings.Identity.RegisterNew] = "Als neuer Benutzer registrieren",
        [KinnectStrings.Identity.ResendConfirmation] = "Bestätigung der E-Mail-Adresse erneut senden",
        [KinnectStrings.Identity.Locked] = "Dieses Konto ist gesperrt. Wenn Sie sich gerade registriert haben, muss ein Administrator es noch freigeben.",
        [KinnectStrings.Identity.InvalidLogin] = "Ungültiger Anmeldeversuch.",
        [KinnectStrings.Identity.Password] = "Passwort",
        [KinnectStrings.Identity.Register] = "Registrieren",
        [KinnectStrings.Identity.RegisterHint] = "Nach der Registrierung prüft ein Administrator Ihr Konto, bevor Sie sich anmelden können.",
        [KinnectStrings.Identity.ConfirmPassword] = "Passwort bestätigen",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Sie haben bereits ein Konto? Anmelden",
        [KinnectStrings.Identity.PasswordLength] = "{0} muss mindestens {2} und höchstens {1} Zeichen lang sein.",
        [KinnectStrings.Identity.PasswordMismatch] = "Das Passwort und die Passwortbestätigung stimmen nicht überein.",
        [KinnectStrings.Identity.EmailInvalid] = "Das Feld {0} ist keine gültige E-Mail-Adresse.",
        [KinnectStrings.Identity.Required] = "Das Feld {0} ist erforderlich.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Registrierung eingereicht",
        [KinnectStrings.Identity.RegistrationBody] = "Ihr Konto wurde erstellt und wartet auf die Freigabe durch einen Administrator. Ein Administrator prüft Ihre Anfrage und verknüpft Ihr Konto mit einem Familiendatensatz. Sie können sich anmelden, sobald Ihr Konto freigegeben ist.",
        [KinnectStrings.Identity.GoToLogin] = "Zur Anmeldung",
        [KinnectStrings.Identity.SignOut] = "Abmelden",
        [KinnectStrings.Identity.SignOutHint] = "Von Kinnect abmelden und zur Anmeldeseite zurückkehren.",
        [KinnectStrings.Api.AlreadyLinked] = "Diese Person hat bereits ein verknüpftes Konto.",
        [KinnectStrings.Api.EmailRequired] = "Eine E-Mail-Adresse ist erforderlich.",
        [KinnectStrings.Api.InviteFailed] = "Die Einladungs-E-Mail konnte nicht gesendet werden. Bitte prüfen Sie die SMTP-Einstellungen.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Dateityp '{0}' ist nicht erlaubt. Erlaubte Typen: {1}",
        [KinnectStrings.Api.FileTooLarge] = "Die Dateigröße überschreitet die maximal erlaubte Größe von {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Nur ein Administrator kann eine GEDCOM importieren.",
        [KinnectStrings.Api.ImportOnce] = "Der GEDCOM-Import ist nur einmal bei der Ersteinrichtung möglich.",
        [KinnectStrings.Api.SelectGedcomFile] = "Bitte wählen Sie eine GEDCOM-Datei zum Importieren.",
        [KinnectStrings.Error.Title] = "Fehler",
        [KinnectStrings.NotFound.Title] = "Nicht gefunden",
        [KinnectStrings.AccessDenied.Title] = "Zugriff verweigert",
        [KinnectStrings.Me.Title] = "Mein Profil",
        [KinnectStrings.Messages.Title] = "Nachrichten",
    };
}
