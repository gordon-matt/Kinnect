using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Italian text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Non è possibile aggiungere se stessi come coniuge.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "La relazione di coniuge esiste già.",
        [KinnectServicesStrings.Person.NotFound] = "Persona non trovata.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Nessuna scheda persona è collegata a questo utente.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Questo account utente è già collegato a un'altra persona.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Relazione di coniuge non trovata.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Versione non trovata.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Impossibile leggere i dati della versione.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Scegli un tipo di contatto.",
        [KinnectServicesStrings.Person.ContactTooLong] = "I valori di contatto possono contenere al massimo {0} caratteri.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Un profilo può avere al massimo {0} contatti.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Assegna un nome al collegamento.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "I nomi dei collegamenti possono contenere al massimo {0} caratteri.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "I collegamenti devono avere un indirizzo http o https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Un profilo può avere al massimo {0} collegamenti.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Il contenuto del messaggio è obbligatorio.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Utente destinatario non trovato.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Il nome della stanza è obbligatorio.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Esiste già una stanza con quel nome.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Stanza non trovata.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Messaggio non trovato.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Utente non trovato.",
        [KinnectServicesStrings.Backup.InvalidFile] = "File di backup non valido.",
        [KinnectServicesStrings.Backup.Unreadable] = "Impossibile leggere o interpretare il file di backup.",
        [KinnectServicesStrings.Backup.Unsupported] = "File di backup vuoto o non supportato.",
        [KinnectServicesStrings.Backup.NoPeople] = "Il backup non contiene persone.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Ripristino non riuscito. Nessuna modifica è stata applicata.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Il nome del file è obbligatorio.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Nome file non valido.",
        [KinnectServicesStrings.Backup.NotRecognized] = "File di backup non riconosciuto.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Percorso non valido.",
        [KinnectServicesStrings.Backup.NotFound] = "File di backup non trovato.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Quelle persone non sono ancora in Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "L'archivio non contiene un GEDCOM (.ged o .gedcom) né un documento GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Il file non può essere letto come GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "Importazione GEDCOM non riuscita: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: ignorato il collegamento di nascita alla famiglia {1}. Una persona può avere un solo insieme di genitori biologici.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: ignorato il collegamento alla famiglia {1} perché la parentela '{2}' non è supportata. Sono supportati solo nascita, adottato e affido.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: ignorato il collegamento alla famiglia {1} perché quella famiglia non è nel file.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: ignorato il collegamento alla famiglia {1} perché non ha genitori nel file.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: ignorato il collegamento {1} alla famiglia {2}. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Ignorato \"{0}\": i collegamenti a pagine web e indirizzi email non vengono importati.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Ignorato \"{0}\": indica una cartella, non un file.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" non è stato trovato nel file zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Ignorato \"{0}\": il file supera {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Ignorato \"{0}\": il file non può essere letto.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "Il GEDCOM fa riferimento a {0} file multimediali, ma è stato caricato solo il .ged. Per importarli, carica un .zip o .gdz contenente il file GEDCOM e le relative cartelle multimediali.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} altro/i avviso/i multimediale/i non mostrato/i.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Un insieme di genitori richiede una o due persone.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} indica due volte lo stesso genitore.",
        [KinnectServicesStrings.Parents.OwnParent] = "Una persona non può essere genitore di se stessa.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Questo renderebbe {0} antenato di se stesso.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} non può nascere prima di {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "I genitori di {0} non possono essere datati prima della sua nascita.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Quella persona",
        [KinnectServicesStrings.Parents.Hidden] = "Quei genitori non possono essere aggiunti.",
        [KinnectServicesStrings.Parents.ChooseType] = "Scegli nascita, adottato o affido.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Un insieme di genitori richiede un padre, una madre o entrambi.",
        [KinnectServicesStrings.Parents.PersonGone] = "Quella persona non fa più parte della famiglia.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Usa una data reale, ad esempio 1987, 1987-06 o 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} ha già genitori biologici.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} ha già quell'insieme di genitori.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Solo un amministratore o la persona stessa può limitare chi vede questi genitori.",
        [KinnectServicesStrings.Parents.Gone] = "Quei genitori non ci sono più.",
        [KinnectServicesStrings.Event.NotFound] = "Evento non trovato.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} può essere aggiunto una sola volta.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Scegli almeno un parente.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} appartiene a una sola persona e non può essere copiato.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Scegli un coniuge, un genitore, un fratello o una sorella, oppure un figlio.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Questo tipo di evento non è memorizzato nella cronologia.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Autore non trovato.",
        [KinnectServicesStrings.Post.NotFound] = "Pubblicazione non trovata.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Valore non valido.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Consenti almeno un'estensione di file.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' non è una dimensione video riconosciuta da FFmpeg. Prova Hd720 o Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Questo non è un indirizzo email valido.",
        [KinnectServicesStrings.Video.NotFound] = "Video non trovato.",
        [KinnectServicesStrings.Video.FileOpen] = "Il file video è ancora aperto in un altro programma, quindi non è stato possibile rimuoverlo.",
        [KinnectServicesStrings.Photo.NotFound] = "Foto non trovata.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Impossibile caricare la foto creata.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Questa foto ha coordinate GPS da EXIF e non è consentito modificare la posizione.",
        [KinnectServicesStrings.Document.NotFound] = "Documento non trovato.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Sei stato menzionato su Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Hai un messaggio da leggere su Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Hai {0} messaggi da leggere su Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Sei stato menzionato su Kinnect ({0} messaggio{1} da leggere).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Hai {0} messaggio{1} da leggere in attesa su Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = "/i",
        [KinnectServicesStrings.Email.Body] = "Ciao {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nAccedi per leggere e rispondere.\r\n\r\n— Il team Kinnect",
    };
}
