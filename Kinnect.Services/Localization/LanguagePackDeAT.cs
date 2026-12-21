using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Austrian German text for service messages, GEDCOM warnings, and emails.</summary>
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
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Sie können sich nicht selbst als Ehepartner hinzufügen.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Diese Ehepartnerbeziehung besteht bereits.",
        [KinnectServicesStrings.Person.NotFound] = "Person wurde nicht gefunden.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Mit diesem Benutzer ist kein Personendatensatz verknüpft.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Dieses Benutzerkonto ist bereits mit einer anderen Person verknüpft.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Ehepartnerbeziehung nicht gefunden.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Version nicht gefunden.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Die Versionsdaten konnten nicht gelesen werden.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Wählen Sie einen Kontakttyp.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Kontaktwerte dürfen höchstens {0} Zeichen lang sein.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Ein Profil darf höchstens {0} Kontakte haben.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Geben Sie dem Link einen Namen.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Linknamen dürfen höchstens {0} Zeichen lang sein.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Links benötigen eine http- oder https-Adresse.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Ein Profil darf höchstens {0} Links haben.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Der Nachrichteninhalt ist erforderlich.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Empfängerbenutzer nicht gefunden.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Der Raumname ist erforderlich.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Ein Raum mit diesem Namen existiert bereits.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Raum nicht gefunden.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Nachricht nicht gefunden.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Benutzer nicht gefunden.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Ungültige Sicherungsdatei.",
        [KinnectServicesStrings.Backup.Unreadable] = "Die Sicherungsdatei konnte nicht gelesen oder ausgewertet werden.",
        [KinnectServicesStrings.Backup.Unsupported] = "Nicht unterstützte oder leere Sicherungsdatei.",
        [KinnectServicesStrings.Backup.NoPeople] = "Die Sicherung enthält keine Personen.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Wiederherstellung fehlgeschlagen. Es wurden keine Änderungen übernommen.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Der Dateiname ist erforderlich.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Ungültiger Dateiname.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Keine erkannte Sicherungsdatei.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Ungültiger Pfad.",
        [KinnectServicesStrings.Backup.NotFound] = "Sicherungsdatei nicht gefunden.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Diese Personen sind noch nicht in Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "Das Archiv enthält weder eine GEDCOM-Datei (.ged oder .gedcom) noch ein GEDCOM X-Dokument.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Die Datei konnte nicht als GEDCOM gelesen werden.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "Das Importieren der GEDCOM ist fehlgeschlagen: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: Die Geburtsverknüpfung zur Familie {1} wurde übersprungen. Eine Person kann nur ein Paar leiblicher Eltern haben.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: Die Verknüpfung zur Familie {1} wurde übersprungen, weil die Abstammung '{2}' nicht unterstützt wird. Unterstützt werden nur Geburt, Adoption und Pflege.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: Die Verknüpfung zur Familie {1} wurde übersprungen, weil diese Familie nicht in der Datei steht.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: Die Verknüpfung zur Familie {1} wurde übersprungen, weil sie in der Datei keine Eltern hat.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: Die {1}-Verknüpfung zur Familie {2} wurde übersprungen. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "\"{0}\" übersprungen: Links zu Webseiten und E-Mail-Adressen werden nicht importiert.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "\"{0}\" übersprungen: Es bezeichnet einen Ordner, keine Datei.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" wurde in der Zip-Datei nicht gefunden.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "\"{0}\" übersprungen: Die Datei ist größer als {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "\"{0}\" übersprungen: Die Datei konnte nicht gelesen werden.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "Die GEDCOM verweist auf {0} Mediendatei(en), aber nur die .ged wurde hochgeladen. Laden Sie zum Importieren eine .zip- oder .gdz-Datei hoch, die die GEDCOM-Datei und ihre Medienordner enthält.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} weitere Medienwarnung(en) nicht angezeigt.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Ein Elternpaar braucht eine oder zwei Personen.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} führt denselben Elternteil zweimal auf.",
        [KinnectServicesStrings.Parents.OwnParent] = "Eine Person kann nicht ihr eigener Elternteil sein.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Dadurch würde {0} zum eigenen Vorfahren.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} kann nicht vor {1} geboren sein.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Die Eltern von {0} können nicht vor deren Geburt datiert werden.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Diese Person",
        [KinnectServicesStrings.Parents.Hidden] = "Diese Eltern können nicht hinzugefügt werden.",
        [KinnectServicesStrings.Parents.ChooseType] = "Wählen Sie Geburt, Adoption oder Pflege.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Ein Elternpaar braucht einen Vater, eine Mutter oder beide.",
        [KinnectServicesStrings.Parents.PersonGone] = "Diese Person gehört nicht mehr zur Familie.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Verwenden Sie ein echtes Datum, zum Beispiel 1987, 1987-06 oder 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} hat bereits leibliche Eltern.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} hat dieses Elternpaar bereits.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Nur ein Administrator oder die Person selbst kann einschränken, wer diese Eltern sieht.",
        [KinnectServicesStrings.Parents.Gone] = "Diese Eltern sind nicht mehr vorhanden.",
        [KinnectServicesStrings.Event.NotFound] = "Ereignis nicht gefunden.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} kann nur einmal hinzugefügt werden.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Wählen Sie mindestens einen Verwandten.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} gehört zu einer Person und kann nicht kopiert werden.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Wählen Sie einen Ehepartner, einen Elternteil, ein Geschwister oder ein Kind.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Dieser Ereignistyp wird nicht auf der Zeitleiste gespeichert.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Autorperson nicht gefunden.",
        [KinnectServicesStrings.Post.NotFound] = "Beitrag nicht gefunden.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Ungültiger Wert.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Erlauben Sie mindestens eine Dateiendung.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' ist keine Videogröße, die FFmpeg kennt. Versuchen Sie Hd720 oder Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Diese E-Mail-Adresse ist ungültig.",
        [KinnectServicesStrings.Video.NotFound] = "Video nicht gefunden.",
        [KinnectServicesStrings.Video.FileOpen] = "Die Videodatei ist noch in einem anderen Programm geöffnet und konnte daher nicht entfernt werden.",
        [KinnectServicesStrings.Photo.NotFound] = "Foto nicht gefunden.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Das erstellte Foto konnte nicht geladen werden.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Dieses Foto hat GPS-Koordinaten aus EXIF, daher sind Standortänderungen nicht erlaubt.",
        [KinnectServicesStrings.Document.NotFound] = "Dokument nicht gefunden.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Sie wurden auf Kinnect erwähnt",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Sie haben eine ungelesene Nachricht auf Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Sie haben {0} ungelesene Nachrichten auf Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Sie wurden auf Kinnect erwähnt ({0} ungelesene Nachricht{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Sie haben {0} ungelesene Nachricht{1} auf Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = "en",
        [KinnectServicesStrings.Email.Body] = "Guten Tag {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nMelden Sie sich an, um die Nachricht zu lesen und zu antworten.\r\n\r\n— Ihr Kinnect-Team",
    };
}
