using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Swedish text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Du kan inte lägga till dig själv som make/maka.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Den relationen som make/maka finns redan.",
        [KinnectServicesStrings.Person.NotFound] = "Personen hittades inte.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Ingen personpost är kopplad till den här användaren.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Det här användarkontot är redan kopplat till en annan person.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Relationen som make/maka hittades inte.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Versionen hittades inte.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Versionsdata kunde inte läsas.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Välj en kontakttyp.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Kontaktvärden får vara högst {0} tecken.",
        [KinnectServicesStrings.Person.TooManyContacts] = "En profil kan ha högst {0} kontakter.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Ge länken ett namn.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Länknamn får vara högst {0} tecken.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Länkar behöver en http- eller https-adress.",
        [KinnectServicesStrings.Person.TooManyLinks] = "En profil kan ha högst {0} länkar.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Meddelandeinnehåll krävs.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Mottagande användare hittades inte.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Rumsnamn krävs.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Ett rum med det namnet finns redan.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Rummet hittades inte.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Meddelandet hittades inte.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Användaren hittades inte.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Ogiltig säkerhetskopiefil.",
        [KinnectServicesStrings.Backup.Unreadable] = "Säkerhetskopiefilen kunde inte läsas eller tolkas.",
        [KinnectServicesStrings.Backup.Unsupported] = "Säkerhetskopiefilen stöds inte eller är tom.",
        [KinnectServicesStrings.Backup.NoPeople] = "Säkerhetskopian innehåller inga personer.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Återställningen misslyckades. Inga ändringar tillämpades.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Filnamn krävs.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Ogiltigt filnamn.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Inte en igenkänd säkerhetskopiefil.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Ogiltig sökväg.",
        [KinnectServicesStrings.Backup.NotFound] = "Säkerhetskopiefilen hittades inte.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "De personerna finns inte i Kinnect ännu.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "Arkivet innehåller varken en GEDCOM (.ged eller .gedcom) eller ett GEDCOM X-dokument.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Filen kunde inte läsas som GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "GEDCOM-importen misslyckades: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: födelselänken till familj {1} hoppades över. En person kan bara ha ett par biologiska föräldrar.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: länken till familj {1} hoppades över eftersom härstamningen '{2}' inte stöds. Endast födelse, adoption och foster stöds.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: länken till familj {1} hoppades över eftersom den familjen inte finns i filen.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: länken till familj {1} hoppades över eftersom den saknar föräldrar i filen.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: {1}-länken till familj {2} hoppades över. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Hoppade över \"{0}\": länkar till webbsidor och e-postadresser importeras inte.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Hoppade över \"{0}\": den anger en mapp, inte en fil.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" hittades inte i zip-filen.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Hoppade över \"{0}\": filen är större än {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Hoppade över \"{0}\": filen kunde inte läsas.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM hänvisar till {0} mediefil(er), men bara .ged-filen laddades upp. Ladda upp en .zip eller .gdz som innehåller GEDCOM-filen och dess mediemappar för att importera dem.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} fler medievarning(ar) visas inte.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Ett föräldrapar behöver en eller två personer.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} anger samma förälder två gånger.",
        [KinnectServicesStrings.Parents.OwnParent] = "En person kan inte vara sin egen förälder.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Det skulle göra {0} till sin egen förfader.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} kan inte födas före {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "{0}s föräldrar kan inte dateras före födelsen.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Den personen",
        [KinnectServicesStrings.Parents.Hidden] = "De föräldrarna kan inte läggas till.",
        [KinnectServicesStrings.Parents.ChooseType] = "Välj födelse, adoption eller foster.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Ett föräldrapar behöver en far, en mor eller båda.",
        [KinnectServicesStrings.Parents.PersonGone] = "Den personen finns inte längre i familjen.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Använd ett riktigt datum, till exempel 1987, 1987-06 eller 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} har redan biologiska föräldrar.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} har redan det föräldraparet.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Bara en administratör eller personen själv kan begränsa vem som ser dessa föräldrar.",
        [KinnectServicesStrings.Parents.Gone] = "De föräldrarna finns inte längre.",
        [KinnectServicesStrings.Event.NotFound] = "Händelsen hittades inte.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} kan bara läggas till en gång.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Välj minst en släkting.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} tillhör en person och kan inte kopieras.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Välj make/maka, förälder, syskon eller barn.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Den här händelsetypen lagras inte på tidslinjen.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Författarpersonen hittades inte.",
        [KinnectServicesStrings.Post.NotFound] = "Inlägget hittades inte.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Ogiltigt värde.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Tillåt minst ett filnamnstillägg.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' är inte en videostorlek som FFmpeg känner till. Prova Hd720 eller Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Det är inte en giltig e-postadress.",
        [KinnectServicesStrings.Video.NotFound] = "Videon hittades inte.",
        [KinnectServicesStrings.Video.FileOpen] = "Videofilen är fortfarande öppen i ett annat program och kunde därför inte tas bort.",
        [KinnectServicesStrings.Photo.NotFound] = "Fotot hittades inte.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Det skapade fotot kunde inte läsas in.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Det här fotot har GPS-koordinater från EXIF, så platsändringar är inte tillåtna.",
        [KinnectServicesStrings.Document.NotFound] = "Dokumentet hittades inte.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Du nämndes på Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Du har ett oläst meddelande på Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Du har {0} olästa meddelanden på Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Du nämndes på Kinnect ({0} oläst meddelande{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Du har {0} oläst meddelande{1} på Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = "n",
        [KinnectServicesStrings.Email.Body] = "Hej {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nLogga in för att läsa och svara.\r\n\r\n— Kinnect-teamet",
    };
}
