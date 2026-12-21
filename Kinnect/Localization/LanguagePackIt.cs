using Localize;

namespace Kinnect.Localization;

/// <summary>Italian text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Cerca persone",
        [KinnectStrings.Shell.MyProfile] = "Il mio profilo",
        [KinnectStrings.Shell.Home] = "Inizio",
        [KinnectStrings.Shell.FamilyTree] = "Albero genealogico",
        [KinnectStrings.Shell.Map] = "Mappa",
        [KinnectStrings.Shell.Messages] = "Messaggi",
        [KinnectStrings.Shell.PersonBackups] = "Backup delle persone",
        [KinnectStrings.Shell.Settings] = "Impostazioni",
        [KinnectStrings.Shell.Logs] = "Registri",
        [KinnectStrings.Shell.Jobs] = "Attività",
        [KinnectStrings.Shell.Users] = "Utenti",
        [KinnectStrings.Shell.Admin] = "Amministrazione",
        [KinnectStrings.Common.Loading] = "Caricamento…",
        [KinnectStrings.Common.Save] = "Salva",
        [KinnectStrings.Common.Cancel] = "Annulla",
        [KinnectStrings.Common.Edit] = "Modifica",
        [KinnectStrings.Common.Delete] = "Elimina",
        [KinnectStrings.Common.Close] = "Chiudi",
        [KinnectStrings.Common.Copy] = "Copia",
        [KinnectStrings.Common.Post] = "Pubblica",
        [KinnectStrings.Common.Name] = "Nome",
        [KinnectStrings.Common.Email] = "Email",
        [KinnectStrings.Common.Year] = "Anno",
        [KinnectStrings.Common.Month] = "Mese",
        [KinnectStrings.Common.Day] = "Giorno",
        [KinnectStrings.Common.Title] = "Titolo",
        [KinnectStrings.Common.Description] = "Descrizione",
        [KinnectStrings.Common.Place] = "Luogo",
        [KinnectStrings.Common.Tags] = "Etichette",
        [KinnectStrings.Common.Male] = "Maschio",
        [KinnectStrings.Common.Female] = "Femmina",
        [KinnectStrings.Common.Unknown] = "Sconosciuto",
        [KinnectStrings.Common.Sex] = "Sesso",
        [KinnectStrings.Common.GivenNames] = "Nomi",
        [KinnectStrings.Common.FamilyName] = "Cognome",
        [KinnectStrings.Common.DateUnknown] = "Data sconosciuta",
        [KinnectStrings.Common.NoMatches] = "Nessuna corrispondenza.",
        [KinnectStrings.Common.Actions] = "Azioni",
        [KinnectStrings.Common.Upload] = "Carica",
        [KinnectStrings.Common.Photo] = "Foto",
        [KinnectStrings.Common.Video] = "Video",
        [KinnectStrings.Common.Document] = "Documento",
        [KinnectStrings.Common.People] = "Persone",
        [KinnectStrings.Common.Events] = "Eventi",
        [KinnectStrings.Common.Photos] = "Foto",
        [KinnectStrings.Common.Videos] = "Video",
        [KinnectStrings.Common.Documents] = "Documenti",
        [KinnectStrings.Common.Notes] = "Note",
        [KinnectStrings.Common.Contacts] = "Contatti",
        [KinnectStrings.Home.Title] = "Inizio",
        [KinnectStrings.Home.NotLinked] = "Il tuo account non è ancora collegato a una persona.",
        [KinnectStrings.Home.GetStarted] = "Inizia",
        [KinnectStrings.Home.LoadingFeed] = "Caricamento della bacheca…",
        [KinnectStrings.Home.SharePlaceholder] = "Condividi qualcosa con la famiglia",
        [KinnectStrings.Home.EmptyTitle] = "Qui non c'è ancora nulla",
        [KinnectStrings.Home.EmptyDescription] = "Pubblicazioni, foto e video della famiglia compariranno qui.",
        [KinnectStrings.People.Title] = "Persone",
        [KinnectStrings.People.Searching] = "Ricerca…",
        [KinnectStrings.People.NoOneMatches] = "Nessuno corrisponde",
        [KinnectStrings.People.TryDifferentName] = "Prova un altro nome.",
        [KinnectStrings.People.Deceased] = "deceduto",
        [KinnectStrings.Tree.Title] = "Albero genealogico",
        [KinnectStrings.Tree.People] = "Persone",
        [KinnectStrings.Tree.ExportGedcom] = "Esporta GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Trovami",
        [KinnectStrings.Tree.Loading] = "Caricamento della famiglia…",
        [KinnectStrings.Tree.ViewProfile] = "Vedi profilo",
        [KinnectStrings.Tree.NotLinked] = "Non collegato a nessuno",
        [KinnectStrings.Map.Title] = "Mappa",
        [KinnectStrings.Map.EmptyTitle] = "Nessun luogo ancora",
        [KinnectStrings.Map.EmptyDescription] = "Aggiungi una posizione su un profilo e comparirà qui.",
        [KinnectStrings.Map.EventTitle] = "Mappa degli eventi",
        [KinnectStrings.Map.EventDescription] = "Gli eventi datati sono collegati dal più vecchio al più recente.",
        [KinnectStrings.Map.NoEventPlaces] = "Nessun luogo di evento",
        [KinnectStrings.Map.EventsNeedLocation] = "Gli eventi con una posizione compariranno su questa mappa.",
        [KinnectStrings.Map.WithoutLocation] = "{0} senza posizione",
        [KinnectStrings.Map.EventsSuffix] = "{0} — eventi",
        [KinnectStrings.Map.PhotoTitle] = "Mappa delle foto",
        [KinnectStrings.Map.NoPhotoPlaces] = "Nessun luogo di foto",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Le foto con coordinate compariranno su questa mappa.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — foto",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 foto non ha una posizione.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} foto non hanno una posizione.",
        [KinnectStrings.Onboarding.Title] = "Benvenuto",
        [KinnectStrings.Onboarding.Welcome] = "Benvenuto su Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Questa persona sono io",
        [KinnectStrings.Onboarding.CreateProfile] = "Crea il mio profilo",
        [KinnectStrings.Onboarding.WhichPerson] = "Quale persona sei?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Sono già nell'albero",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Questo albero è stato importato, quindi il tuo account deve essere una di queste persone.",
        [KinnectStrings.Onboarding.SearchByName] = "Cerca per nome",
        [KinnectStrings.Onboarding.NoOneMatches] = "Nessuno corrisponde a quella ricerca.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Importa un GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Importa l'albero esistente, poi scegli il tuo nome. Questa operazione si può fare una sola volta.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 e 7.0 possono essere un file .ged o .gedcom. Un .zip o .gdz (GEDZIP) può includere le foto accanto. GEDCOM X è accettato come JSON, XML o uno zip del documento e dei suoi media. Un file JSON o XML da solo non include le immagini. Un file .gdz è un archivio zip; rinominalo in .zip se vuoi estrarlo tu stesso.",
        [KinnectStrings.Onboarding.ImportButton] = "Importa GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Riepilogo dell'importazione",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Foto non trovate",
        [KinnectStrings.Onboarding.MediaSkipped] = "Media saltati",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Scegli il tuo nome dall'albero importato.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Inserisci i tuoi nomi.",
        [KinnectStrings.Onboarding.CannotLink] = "Quella persona non può essere collegata.",
        [KinnectStrings.Onboarding.ImportComplete] = "Importazione completata.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Importazione completata. Scegli il tuo nome.",
        [KinnectStrings.Profile.Title] = "Profilo",
        [KinnectStrings.Profile.NotFound] = "Persona non trovata",
        [KinnectStrings.Profile.ViewOnTree] = "Vedi sull'albero",
        [KinnectStrings.Profile.EventMap] = "Mappa degli eventi",
        [KinnectStrings.Profile.PhotoMap] = "Mappa delle foto",
        [KinnectStrings.Profile.About] = "Informazioni",
        [KinnectStrings.Profile.Posts] = "Pubblicazioni",
        [KinnectStrings.Profile.Timeline] = "Cronologia",
        [KinnectStrings.Profile.NamePrefix] = "Prefisso",
        [KinnectStrings.Profile.Suffix] = "Suffisso",
        [KinnectStrings.Profile.FamilyNameFirst] = "Il cognome viene prima",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Per i nomi scritti con il cognome prima, come Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Soprannome",
        [KinnectStrings.Profile.Occupation] = "Occupazione",
        [KinnectStrings.Profile.Education] = "Istruzione",
        [KinnectStrings.Profile.Religion] = "Religione",
        [KinnectStrings.Profile.Deceased] = "Deceduto",
        [KinnectStrings.Profile.Links] = "Collegamenti",
        [KinnectStrings.Profile.UserAccount] = "Account utente",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Nessun account non collegato.",
        [KinnectStrings.Profile.SelectUser] = "Seleziona un utente",
        [KinnectStrings.Profile.LinkUser] = "Collega utente",
        [KinnectStrings.Profile.ThisIsNotMe] = "Questa persona non sono io",
        [KinnectStrings.Profile.UnlinkUser] = "Scollega utente",
        [KinnectStrings.Profile.ProfilePicture] = "Foto del profilo",
        [KinnectStrings.Profile.UploadPicture] = "Carica foto",
        [KinnectStrings.Profile.ContactInfo] = "Dati di contatto",
        [KinnectStrings.Profile.Location] = "Posizione",
        [KinnectStrings.Profile.AddLink] = "Aggiungi collegamento",
        [KinnectStrings.Profile.RemoveLink] = "Rimuovi collegamento",
        [KinnectStrings.Profile.AddContact] = "Aggiungi contatto",
        [KinnectStrings.Profile.ContactPlaceholder] = "Indirizzo, numero o URL",
        [KinnectStrings.Profile.MoveUp] = "Sposta su",
        [KinnectStrings.Profile.MoveDown] = "Sposta giù",
        [KinnectStrings.Profile.RemoveContact] = "Rimuovi contatto",
        [KinnectStrings.Profile.WritePost] = "Scrivi una pubblicazione",
        [KinnectStrings.Profile.EditEvent] = "Modifica evento",
        [KinnectStrings.Profile.CopyToRelatives] = "Copia sui parenti",
        [KinnectStrings.Profile.DeleteEvent] = "Elimina evento",
        [KinnectStrings.Profile.AddEvent] = "Aggiungi evento",
        [KinnectStrings.Profile.PlaceSearch] = "Ricerca luogo",
        [KinnectStrings.Profile.SearchMedia] = "Cerca titolo, descrizione o etichetta",
        [KinnectStrings.Profile.Anyone] = "Chiunque",
        [KinnectStrings.Profile.LocationFromPhoto] = "La posizione proviene dalla foto e resta {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Posizione: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Applicare ai parenti?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Applicare ai parenti?",
        [KinnectStrings.Profile.AddPhoto] = "Aggiungi foto",
        [KinnectStrings.Profile.UploadPhoto] = "Carica foto",
        [KinnectStrings.Profile.EditPhoto] = "Modifica foto",
        [KinnectStrings.Profile.CommaSeparated] = "Separati da virgole",
        [KinnectStrings.Profile.PhotoPlace] = "Luogo della foto",
        [KinnectStrings.Profile.LinkedEvents] = "Eventi collegati",
        [KinnectStrings.Profile.AddVideo] = "Aggiungi video",
        [KinnectStrings.Profile.UploadVideo] = "Carica video",
        [KinnectStrings.Profile.EditVideo] = "Modifica video",
        [KinnectStrings.Profile.Processing] = "Elaborazione…",
        [KinnectStrings.Profile.AddDocument] = "Aggiungi documento",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Etichette, separate da virgole",
        [KinnectStrings.Profile.UploadDocument] = "Carica documento",
        [KinnectStrings.Profile.EditDocument] = "Modifica documento",
        [KinnectStrings.Profile.KnownAs] = "Conosciuto come {0}",
        [KinnectStrings.Profile.ToPerson] = "A {0}",
        [KinnectStrings.Profile.FromPerson] = "Da {0}",
        [KinnectStrings.Profile.Parents] = "Genitori",
        [KinnectStrings.Profile.NoParents] = "Nessun genitore registrato.",
        [KinnectStrings.Profile.Primary] = "Principale",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Chi può vedere questo",
        [KinnectStrings.Profile.OpenInTree] = "Apri nell'albero genealogico",
        [KinnectStrings.Profile.FamilyMember] = "Membro della famiglia",
        [KinnectStrings.Profile.VisibilitySaved] = "Salvato chi può vedere questi genitori.",
        [KinnectStrings.Profile.SpouseRelationships] = "Relazioni di coniuge",
        [KinnectStrings.Profile.SpouseEditHint] = "Seleziona le caselle sotto per registrare fidanzamento, matrimonio o divorzio di ogni coppia.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Nessun collegamento di coniuge registrato.",
        [KinnectStrings.Profile.AddEngagement] = "Aggiungi fidanzamento",
        [KinnectStrings.Profile.AddMarriage] = "Aggiungi matrimonio",
        [KinnectStrings.Profile.AddDivorce] = "Aggiungi divorzio",
        [KinnectStrings.Profile.SaveDates] = "Salva date",
        [KinnectStrings.Profile.Engaged] = "Fidanzato: {0}",
        [KinnectStrings.Profile.Married] = "Sposato: {0}",
        [KinnectStrings.Profile.Divorced] = "Divorziato: {0}",
        [KinnectStrings.Profile.Annotate] = "Annota",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Mostrare anche il cognome prima per gli antenati e i discendenti diretti con cognome '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Mostrare anche i nomi prima per gli antenati e i discendenti diretti con cognome '{0}'?",
        [KinnectStrings.Profile.Saved] = "Salvato.",
        [KinnectStrings.Profile.PhotoSaved] = "Foto salvata.",
        [KinnectStrings.Profile.VideoSaved] = "Video salvato.",
        [KinnectStrings.Profile.DocumentSaved] = "Documento salvato.",
        [KinnectStrings.Profile.PictureSaved] = "Immagine salvata.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Date del coniuge salvate.",
        [KinnectStrings.Profile.EventSaved] = "Evento salvato.",
        [KinnectStrings.Profile.EventAdded] = "Evento aggiunto.",
        [KinnectStrings.Profile.DeleteNamed] = "Eliminare {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Foto eliminata.",
        [KinnectStrings.Profile.VideoDeleted] = "Video eliminato.",
        [KinnectStrings.Profile.DocumentDeleted] = "Documento eliminato.",
        [KinnectStrings.Profile.ThisEvent] = "questo evento",
        [KinnectStrings.Profile.EventDeleted] = "Evento eliminato.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Quei parenti hanno già questo evento.",
        [KinnectStrings.Profile.CopiedToOne] = "Copiato su 1 parente.",
        [KinnectStrings.Profile.CopiedToMany] = "Copiato su {0} parenti.",
        [KinnectStrings.Profile.SelectUserToLink] = "Seleziona un utente da collegare.",
        [KinnectStrings.Profile.AccountLinked] = "Account collegato.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Account scollegato. Scegli la persona giusta.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Account scollegato e bloccato.",
        [KinnectStrings.Profile.Event] = "Evento",
        [KinnectStrings.AdminUsers.Title] = "Utenti",
        [KinnectStrings.AdminUsers.Role] = "Ruolo",
        [KinnectStrings.AdminUsers.Person] = "Persona",
        [KinnectStrings.AdminUsers.Unlink] = "Scollega",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Nessuna persona non collegata",
        [KinnectStrings.AdminUsers.SelectPerson] = "Seleziona una persona",
        [KinnectStrings.AdminUsers.Link] = "Collega",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Collega una persona prima di approvare",
        [KinnectStrings.AdminUsers.Approve] = "Approva",
        [KinnectStrings.AdminUsers.Lock] = "Blocca",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Seleziona una persona da collegare.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Account collegato.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Account scollegato. Scegli la persona giusta.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Account scollegato e bloccato.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Collega questo account a una persona prima di approvarlo.",
        [KinnectStrings.AdminBackups.Title] = "Backup delle persone",
        [KinnectStrings.AdminBackups.BackUpNow] = "Esegui backup ora",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Nessun backup ancora",
        [KinnectStrings.AdminBackups.EmptyDescription] = "L'attività settimanale ne scrive uno qui, oppure puoi crearne uno ora.",
        [KinnectStrings.AdminBackups.Restore] = "Ripristina",
        [KinnectStrings.AdminBackups.Written] = "Backup scritto.",
        [KinnectStrings.AdminBackups.Restored] = "Ripristinato.",
        [KinnectStrings.AdminBackups.Deleted] = "Backup eliminato.",
        [KinnectStrings.AdminSettings.Title] = "Impostazioni",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect legge questi valori dal database. Se una sezione non è mai stata salvata, i valori di appsettings.json o dell'ambiente docker compose vengono importati la prima volta che servono, e dopo prevale il database.",
        [KinnectStrings.AdminSettings.Images] = "Immagini",
        [KinnectStrings.AdminSettings.Documents] = "Documenti",
        [KinnectStrings.AdminSettings.Videos] = "Video",
        [KinnectStrings.AdminSettings.Email] = "Email",
        [KinnectStrings.AdminSettings.FamilyTree] = "Albero genealogico",
        [KinnectStrings.AdminSettings.Backups] = "Backup",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Riduci le foto quando vengono caricate",
        [KinnectStrings.AdminSettings.MaxWidth] = "Larghezza massima (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Altezza massima (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Qualità JPEG (da 1 a 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Larghezza miniatura (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Altezza miniatura (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Qualità miniatura (da 1 a 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Salva impostazioni immagini",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Estensioni di file consentite",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Separate da virgole, con il punto iniziale, ad esempio .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Caricamento massimo (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Riduci le immagini caricate (i file PDF restano invariati)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Salva impostazioni documenti",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Cartella strumenti FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Cartella che contiene ffmpeg e ffprobe. Lascia vuoto per cercare nei percorsi usuali, poi scaricare una copia.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Comprimi i video dopo il caricamento",
        [KinnectStrings.AdminSettings.MaximumSize] = "Dimensione massima",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "I video già entro questa dimensione restano come sono. Uno di lato viene raddrizzato e tenuto se il nuovo file non è molto più grande. I video più grandi vengono ridotti per rientrare, e quel risultato viene scartato se non è più piccolo dell'originale.",
        [KinnectStrings.AdminSettings.Crf] = "Qualità (CRF, da 0 a 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Un valore più basso dà qualità migliore e un file più grande. Da 18 a 28 è ragionevole.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Bitrate audio (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Salva impostazioni video",
        [KinnectStrings.AdminSettings.SmtpHost] = "Server SMTP",
        [KinnectStrings.AdminSettings.Port] = "Porta",
        [KinnectStrings.AdminSettings.UseSsl] = "Usa SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Nome utente",
        [KinnectStrings.AdminSettings.Password] = "Password",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Salvata. Digita per sostituirla.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Rimuovi la password salvata",
        [KinnectStrings.AdminSettings.FromAddress] = "Indirizzo mittente",
        [KinnectStrings.AdminSettings.FromName] = "Nome mittente",
        [KinnectStrings.AdminSettings.PasswordHint] = "La password è conservata nel database così come digitata e non viene più mostrata qui.",
        [KinnectStrings.AdminSettings.EmailOff] = "L'email è disattivata finché non vengono salvati un host e un indirizzo mittente.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Salva impostazioni email",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Massimo di generazioni da mostrare (da 1 a {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Si applica agli antenati e ai discendenti. Ogni persona sceglie comunque il proprio numero fino a questo limite.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Mostra i cognomi in maiuscolo",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Usato sull'albero, sui profili, sui messaggi e nel resto di Kinnect. I nomi restano come digitati nel database, e un profilo in modifica li mostra così.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Ordine dei nomi predefinito",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Nomi prima",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Cognome prima",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Usato per le persone aggiunte dopo questo salvataggio, inclusa un'importazione GEDCOM. Ogni profilo può comunque scegliere il proprio ordine.",
        [KinnectStrings.AdminSettings.SaveTree] = "Salva impostazioni albero",
        [KinnectStrings.AdminSettings.KeepCount] = "Backup delle persone da conservare (da 0 a 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Si conservano i file più recenti. Zero conserva ogni backup. Il backup settimanale, e Esegui backup ora, rimuovono i file più vecchi prima di scriverne uno nuovo.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Salva impostazioni backup",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Impostazioni immagini salvate.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Impostazioni documenti salvate.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Impostazioni video salvate.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Impostazioni email salvate.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Impostazioni albero salvate.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Impostazioni backup salvate.",
        [KinnectStrings.Export.Title] = "Esporta GEDCOM",
        [KinnectStrings.Export.Hint] = "Le parti selezionate vengono aggiornate da Kinnect. Tutto il resto di un file importato resta, comprese le etichette che Kinnect non usa.",
        [KinnectStrings.Export.Format] = "Formato",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X è una conversione dell'albero. Le etichette che Kinnect non usa non vi vengono copiate.",
        [KinnectStrings.Export.NamesAndSex] = "Nomi e sesso",
        [KinnectStrings.Export.Families] = "Famiglie",
        [KinnectStrings.Export.IncludePrivate] = "Includi collegamenti parentali privati",
        [KinnectStrings.Export.IncludePrivateHint] = "Genitori che solo gli amministratori, o solo il figlio, possono vedere. Esclusi a meno che non selezioni questa opzione.",
        [KinnectStrings.Export.GedcomXMedia] = "Foto, video e documenti vengono impacchettati con il documento GEDCOM X in un file zip.",
        [KinnectStrings.Export.GedzipMedia] = "Foto, video e documenti vengono impacchettati con il GEDCOM in un file GEDZIP (.gdz). È un normale archivio zip. Per aprirlo tu stesso, rinomina l'estensione in .zip ed estrailo con qualsiasi strumento zip.",
        [KinnectStrings.Export.Start] = "Esporta",
        [KinnectStrings.Export.Ready] = "Il file è pronto.",
        [KinnectStrings.Export.Download] = "Scarica",
        [KinnectStrings.Export.Preparing] = "Preparazione dell'esportazione…",
        [KinnectStrings.Export.Writing] = "Scrittura del file…",
        [KinnectStrings.Export.Failed] = "L'esportazione GEDCOM non è riuscita.",
        [KinnectStrings.Upload.Failed] = "Caricamento non riuscito.",
        [KinnectStrings.Upload.SearchPlace] = "Cerca un luogo",
        [KinnectStrings.Upload.Place] = "Luogo",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Mostra annotazioni",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Persone in questa foto",
        [KinnectStrings.Lightbox.NobodyTagged] = "Nessuno ancora etichettato.",
        [KinnectStrings.Lightbox.RemoveTag] = "Rimuovi etichetta",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Digita un nome da etichettare...",
        [KinnectStrings.Lightbox.Annotations] = "Annotazioni",
        [KinnectStrings.Lightbox.Rectangle] = "Rettangolo",
        [KinnectStrings.Lightbox.Polygon] = "Poligono",
        [KinnectStrings.Lightbox.EditText] = "Modifica testo",
        [KinnectStrings.Lightbox.DeleteSelected] = "Elimina selezione",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Salva annotazioni",
        [KinnectStrings.Lightbox.ReadOnly] = "Sola lettura",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Seleziona prima un'annotazione.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Annotazioni salvate.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Le annotazioni non sono state salvate. Vuoi davvero chiudere l'editor?",
        [KinnectStrings.Identity.SignIn] = "Accedi",
        [KinnectStrings.Identity.SignInHint] = "Usa il tuo account Kinnect per continuare.",
        [KinnectStrings.Identity.RememberMe] = "Ricordami",
        [KinnectStrings.Identity.ForgotPassword] = "Hai dimenticato la password?",
        [KinnectStrings.Identity.RegisterNew] = "Registrati come nuovo utente",
        [KinnectStrings.Identity.ResendConfirmation] = "Invia di nuovo la conferma email",
        [KinnectStrings.Identity.Locked] = "Questo account è bloccato. Se ti sei appena registrato, un amministratore deve ancora approvarlo.",
        [KinnectStrings.Identity.InvalidLogin] = "Tentativo di accesso non valido.",
        [KinnectStrings.Identity.Password] = "Password",
        [KinnectStrings.Identity.Register] = "Registrati",
        [KinnectStrings.Identity.RegisterHint] = "Dopo la registrazione, un amministratore esaminerà il tuo account prima che tu possa accedere.",
        [KinnectStrings.Identity.ConfirmPassword] = "Conferma password",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Hai già un account? Accedi",
        [KinnectStrings.Identity.PasswordLength] = "Il {0} deve contenere almeno {2} e al massimo {1} caratteri.",
        [KinnectStrings.Identity.PasswordMismatch] = "La password e la conferma non coincidono.",
        [KinnectStrings.Identity.EmailInvalid] = "Il campo {0} non è un indirizzo email valido.",
        [KinnectStrings.Identity.Required] = "Il campo {0} è obbligatorio.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Registrazione inviata",
        [KinnectStrings.Identity.RegistrationBody] = "Il tuo account è stato creato ed è in attesa di approvazione. Un amministratore esaminerà la richiesta e collegherà l'account a una scheda di membro della famiglia. Potrai accedere quando l'account sarà approvato.",
        [KinnectStrings.Identity.GoToLogin] = "Vai all'accesso",
        [KinnectStrings.Identity.SignOut] = "Esci",
        [KinnectStrings.Identity.SignOutHint] = "Esci da Kinnect e torna alla pagina di accesso.",
        [KinnectStrings.Api.AlreadyLinked] = "Questa persona ha già un account collegato.",
        [KinnectStrings.Api.EmailRequired] = "L'indirizzo email è obbligatorio.",
        [KinnectStrings.Api.InviteFailed] = "Invio dell'email di invito non riuscito. Controlla le impostazioni SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Il tipo di file '{0}' non è consentito. Tipi consentiti: {1}",
        [KinnectStrings.Api.FileTooLarge] = "La dimensione del file supera il massimo consentito di {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Solo un amministratore può importare un GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "L'importazione GEDCOM è disponibile una sola volta, durante la configurazione iniziale.",
        [KinnectStrings.Api.SelectGedcomFile] = "Seleziona un file GEDCOM da importare.",
        [KinnectStrings.Error.Title] = "Errore",
        [KinnectStrings.NotFound.Title] = "Non trovato",
        [KinnectStrings.AccessDenied.Title] = "Accesso negato",
        [KinnectStrings.Me.Title] = "Il mio profilo",
        [KinnectStrings.Messages.Title] = "Messaggi",
    };
}
