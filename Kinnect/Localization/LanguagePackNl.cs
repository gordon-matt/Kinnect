using Localize;

namespace Kinnect.Localization;

/// <summary>Dutch text for Kinnect pages, navigation, and sign-in.</summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectStrings.Shell.SearchPeople] = "Personen zoeken",
        [KinnectStrings.Shell.MyProfile] = "Mijn profiel",
        [KinnectStrings.Shell.Home] = "Start",
        [KinnectStrings.Shell.FamilyTree] = "Stamboom",
        [KinnectStrings.Shell.Map] = "Kaart",
        [KinnectStrings.Shell.Messages] = "Berichten",
        [KinnectStrings.Shell.PersonBackups] = "Persoonsback-ups",
        [KinnectStrings.Shell.Settings] = "Instellingen",
        [KinnectStrings.Shell.Logs] = "Logboeken",
        [KinnectStrings.Shell.Jobs] = "Taken",
        [KinnectStrings.Shell.Users] = "Gebruikers",
        [KinnectStrings.Shell.Admin] = "Beheer",
        [KinnectStrings.Common.Loading] = "Laden…",
        [KinnectStrings.Common.Save] = "Opslaan",
        [KinnectStrings.Common.Cancel] = "Annuleren",
        [KinnectStrings.Common.Edit] = "Bewerken",
        [KinnectStrings.Common.Delete] = "Verwijderen",
        [KinnectStrings.Common.Close] = "Sluiten",
        [KinnectStrings.Common.Copy] = "Kopiëren",
        [KinnectStrings.Common.Post] = "Bijdrage",
        [KinnectStrings.Common.Name] = "Naam",
        [KinnectStrings.Common.Email] = "E-mail",
        [KinnectStrings.Common.Year] = "Jaar",
        [KinnectStrings.Common.Month] = "Maand",
        [KinnectStrings.Common.Day] = "Dag",
        [KinnectStrings.Common.Title] = "Titel",
        [KinnectStrings.Common.Description] = "Beschrijving",
        [KinnectStrings.Common.Place] = "Plaats",
        [KinnectStrings.Common.Tags] = "Labels",
        [KinnectStrings.Common.Male] = "Man",
        [KinnectStrings.Common.Female] = "Vrouw",
        [KinnectStrings.Common.Unknown] = "Onbekend",
        [KinnectStrings.Common.Sex] = "Geslacht",
        [KinnectStrings.Common.GivenNames] = "Voornamen",
        [KinnectStrings.Common.FamilyName] = "Achternaam",
        [KinnectStrings.Common.DateUnknown] = "Datum onbekend",
        [KinnectStrings.Common.NoMatches] = "Geen overeenkomsten.",
        [KinnectStrings.Common.Actions] = "Acties",
        [KinnectStrings.Common.Upload] = "Uploaden",
        [KinnectStrings.Common.Photo] = "Foto",
        [KinnectStrings.Common.Video] = "Video",
        [KinnectStrings.Common.Document] = "Document",
        [KinnectStrings.Common.People] = "Personen",
        [KinnectStrings.Common.Events] = "Gebeurtenissen",
        [KinnectStrings.Common.Photos] = "Foto's",
        [KinnectStrings.Common.Videos] = "Video's",
        [KinnectStrings.Common.Documents] = "Documenten",
        [KinnectStrings.Common.Notes] = "Notities",
        [KinnectStrings.Common.Contacts] = "Contacten",
        [KinnectStrings.Home.Title] = "Start",
        [KinnectStrings.Home.NotLinked] = "Uw account is nog niet aan een persoon gekoppeld.",
        [KinnectStrings.Home.GetStarted] = "Aan de slag",
        [KinnectStrings.Home.LoadingFeed] = "Het overzicht wordt geladen…",
        [KinnectStrings.Home.SharePlaceholder] = "Deel iets met de familie",
        [KinnectStrings.Home.EmptyTitle] = "Hier is nog niets",
        [KinnectStrings.Home.EmptyDescription] = "Bijdragen, foto's en video's van de familie verschijnen hier.",
        [KinnectStrings.People.Title] = "Personen",
        [KinnectStrings.People.Searching] = "Zoeken…",
        [KinnectStrings.People.NoOneMatches] = "Niemand komt overeen",
        [KinnectStrings.People.TryDifferentName] = "Probeer een andere naam.",
        [KinnectStrings.People.Deceased] = "overleden",
        [KinnectStrings.Tree.Title] = "Stamboom",
        [KinnectStrings.Tree.People] = "Personen",
        [KinnectStrings.Tree.ExportGedcom] = "GEDCOM exporteren",
        [KinnectStrings.Tree.FindMe] = "Mij vinden",
        [KinnectStrings.Tree.Loading] = "De familie wordt geladen…",
        [KinnectStrings.Tree.ViewProfile] = "Profiel bekijken",
        [KinnectStrings.Tree.NotLinked] = "Aan niemand gekoppeld",
        [KinnectStrings.Map.Title] = "Kaart",
        [KinnectStrings.Map.EmptyTitle] = "Nog geen plaatsen",
        [KinnectStrings.Map.EmptyDescription] = "Voeg een locatie toe aan een profiel, dan verschijnt die hier.",
        [KinnectStrings.Map.EventTitle] = "Gebeurteniskaart",
        [KinnectStrings.Map.EventDescription] = "Gedateerde gebeurtenissen zijn verbonden van oud naar nieuw.",
        [KinnectStrings.Map.NoEventPlaces] = "Geen gebeurtenisplaatsen",
        [KinnectStrings.Map.EventsNeedLocation] = "Gebeurtenissen met een locatie verschijnen op deze kaart.",
        [KinnectStrings.Map.WithoutLocation] = "{0} zonder locatie",
        [KinnectStrings.Map.EventsSuffix] = "{0} — gebeurtenissen",
        [KinnectStrings.Map.PhotoTitle] = "Fotokaart",
        [KinnectStrings.Map.NoPhotoPlaces] = "Geen fotoplaatsen",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Foto's met coördinaten verschijnen op deze kaart.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — foto's",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 foto heeft geen locatie.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} foto's hebben geen locatie.",
        [KinnectStrings.Onboarding.Title] = "Welkom",
        [KinnectStrings.Onboarding.Welcome] = "Welkom bij Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Dit ben ik",
        [KinnectStrings.Onboarding.CreateProfile] = "Mijn profiel maken",
        [KinnectStrings.Onboarding.WhichPerson] = "Welke persoon bent u?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Ik sta al in de stamboom",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Deze stamboom is geïmporteerd, dus uw account moet een van deze personen zijn.",
        [KinnectStrings.Onboarding.SearchByName] = "Zoeken op naam",
        [KinnectStrings.Onboarding.NoOneMatches] = "Niemand komt overeen met die zoekopdracht.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Een GEDCOM importeren",
        [KinnectStrings.Onboarding.ImportHint] = "Importeer uw bestaande stamboom en kies daarna uw naam. Dit kan maar één keer.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 en 7.0 kunnen een .ged- of .gedcom-bestand zijn. Een .zip of .gdz (GEDZIP) kan de foto's ernaast bevatten. GEDCOM X wordt aanvaard als JSON, XML of een zip van het document en de media. Een JSON- of XML-bestand alleen bevat de foto's niet. Een .gdz-bestand is een zip-archief; hernoem het naar .zip als u het zelf wilt uitpakken.",
        [KinnectStrings.Onboarding.ImportButton] = "GEDCOM importeren",
        [KinnectStrings.Onboarding.ImportSummary] = "Importoverzicht",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Foto's niet gevonden",
        [KinnectStrings.Onboarding.MediaSkipped] = "Media overgeslagen",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Kies uw naam uit de geïmporteerde stamboom.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Voer uw voornamen in.",
        [KinnectStrings.Onboarding.CannotLink] = "Die persoon kan niet worden gekoppeld.",
        [KinnectStrings.Onboarding.ImportComplete] = "Importeren voltooid.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Importeren voltooid. Kies uw naam.",
        [KinnectStrings.Profile.Title] = "Profiel",
        [KinnectStrings.Profile.NotFound] = "Persoon niet gevonden",
        [KinnectStrings.Profile.ViewOnTree] = "Bekijken in de stamboom",
        [KinnectStrings.Profile.EventMap] = "Gebeurteniskaart",
        [KinnectStrings.Profile.PhotoMap] = "Fotokaart",
        [KinnectStrings.Profile.About] = "Over",
        [KinnectStrings.Profile.Posts] = "Bijdragen",
        [KinnectStrings.Profile.Timeline] = "Tijdlijn",
        [KinnectStrings.Profile.NamePrefix] = "Voorvoegsel",
        [KinnectStrings.Profile.Suffix] = "Achtervoegsel",
        [KinnectStrings.Profile.FamilyNameFirst] = "Achternaam komt eerst",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Voor namen die met de achternaam eerst worden geschreven, zoals Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Bijnaam",
        [KinnectStrings.Profile.Occupation] = "Beroep",
        [KinnectStrings.Profile.Education] = "Opleiding",
        [KinnectStrings.Profile.Religion] = "Religie",
        [KinnectStrings.Profile.Deceased] = "Overleden",
        [KinnectStrings.Profile.Links] = "Links",
        [KinnectStrings.Profile.UserAccount] = "Gebruikersaccount",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Geen ontkoppelde accounts.",
        [KinnectStrings.Profile.SelectUser] = "Selecteer een gebruiker",
        [KinnectStrings.Profile.LinkUser] = "Gebruiker koppelen",
        [KinnectStrings.Profile.ThisIsNotMe] = "Dit ben ik niet",
        [KinnectStrings.Profile.UnlinkUser] = "Gebruiker ontkoppelen",
        [KinnectStrings.Profile.ProfilePicture] = "Profielfoto",
        [KinnectStrings.Profile.UploadPicture] = "Foto uploaden",
        [KinnectStrings.Profile.ContactInfo] = "Contactgegevens",
        [KinnectStrings.Profile.Location] = "Locatie",
        [KinnectStrings.Profile.AddLink] = "Link toevoegen",
        [KinnectStrings.Profile.RemoveLink] = "Link verwijderen",
        [KinnectStrings.Profile.AddContact] = "Contact toevoegen",
        [KinnectStrings.Profile.ContactPlaceholder] = "Adres, nummer of URL",
        [KinnectStrings.Profile.MoveUp] = "Omhoog",
        [KinnectStrings.Profile.MoveDown] = "Omlaag",
        [KinnectStrings.Profile.RemoveContact] = "Contact verwijderen",
        [KinnectStrings.Profile.WritePost] = "Een bijdrage schrijven",
        [KinnectStrings.Profile.EditEvent] = "Gebeurtenis bewerken",
        [KinnectStrings.Profile.CopyToRelatives] = "Kopiëren naar familieleden",
        [KinnectStrings.Profile.DeleteEvent] = "Gebeurtenis verwijderen",
        [KinnectStrings.Profile.AddEvent] = "Gebeurtenis toevoegen",
        [KinnectStrings.Profile.PlaceSearch] = "Plaats zoeken",
        [KinnectStrings.Profile.SearchMedia] = "Zoek op titel, beschrijving of label",
        [KinnectStrings.Profile.Anyone] = "Iedereen",
        [KinnectStrings.Profile.LocationFromPhoto] = "De locatie komt van de foto en blijft {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Locatie: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Toepassen op familieleden?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Toepassen op familieleden?",
        [KinnectStrings.Profile.AddPhoto] = "Foto toevoegen",
        [KinnectStrings.Profile.UploadPhoto] = "Foto uploaden",
        [KinnectStrings.Profile.EditPhoto] = "Foto bewerken",
        [KinnectStrings.Profile.CommaSeparated] = "Gescheiden door komma's",
        [KinnectStrings.Profile.PhotoPlace] = "Fotoplaats",
        [KinnectStrings.Profile.LinkedEvents] = "Gekoppelde gebeurtenissen",
        [KinnectStrings.Profile.AddVideo] = "Video toevoegen",
        [KinnectStrings.Profile.UploadVideo] = "Video uploaden",
        [KinnectStrings.Profile.EditVideo] = "Video bewerken",
        [KinnectStrings.Profile.Processing] = "Verwerken…",
        [KinnectStrings.Profile.AddDocument] = "Document toevoegen",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Labels, gescheiden door komma's",
        [KinnectStrings.Profile.UploadDocument] = "Document uploaden",
        [KinnectStrings.Profile.EditDocument] = "Document bewerken",
        [KinnectStrings.Profile.KnownAs] = "Bekend als {0}",
        [KinnectStrings.Profile.ToPerson] = "Aan {0}",
        [KinnectStrings.Profile.FromPerson] = "Van {0}",
        [KinnectStrings.Profile.Parents] = "Ouders",
        [KinnectStrings.Profile.NoParents] = "Geen ouders vastgelegd.",
        [KinnectStrings.Profile.Primary] = "Primair",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Wie dit kan zien",
        [KinnectStrings.Profile.OpenInTree] = "Openen in de stamboom",
        [KinnectStrings.Profile.FamilyMember] = "Familielid",
        [KinnectStrings.Profile.VisibilitySaved] = "Opgeslagen wie deze ouders kan zien.",
        [KinnectStrings.Profile.SpouseRelationships] = "Partnerrelaties",
        [KinnectStrings.Profile.SpouseEditHint] = "Vink de vakjes hieronder aan om verloving, huwelijk of echtscheiding voor elk paar vast te leggen.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Geen partnerkoppelingen vastgelegd.",
        [KinnectStrings.Profile.AddEngagement] = "Verloving toevoegen",
        [KinnectStrings.Profile.AddMarriage] = "Huwelijk toevoegen",
        [KinnectStrings.Profile.AddDivorce] = "Echtscheiding toevoegen",
        [KinnectStrings.Profile.SaveDates] = "Datums opslaan",
        [KinnectStrings.Profile.Engaged] = "Verloofd: {0}",
        [KinnectStrings.Profile.Married] = "Getrouwd: {0}",
        [KinnectStrings.Profile.Divorced] = "Gescheiden: {0}",
        [KinnectStrings.Profile.Annotate] = "Annoteren",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "De achternaam ook eerst tonen voor directe voorouders en nakomelingen met achternaam '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "De voornamen ook eerst tonen voor directe voorouders en nakomelingen met achternaam '{0}'?",
        [KinnectStrings.Profile.Saved] = "Opgeslagen.",
        [KinnectStrings.Profile.PhotoSaved] = "Foto opgeslagen.",
        [KinnectStrings.Profile.VideoSaved] = "Video opgeslagen.",
        [KinnectStrings.Profile.DocumentSaved] = "Document opgeslagen.",
        [KinnectStrings.Profile.PictureSaved] = "Afbeelding opgeslagen.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Partnerdatums opgeslagen.",
        [KinnectStrings.Profile.EventSaved] = "Gebeurtenis opgeslagen.",
        [KinnectStrings.Profile.EventAdded] = "Gebeurtenis toegevoegd.",
        [KinnectStrings.Profile.DeleteNamed] = "{0} verwijderen?",
        [KinnectStrings.Profile.PhotoDeleted] = "Foto verwijderd.",
        [KinnectStrings.Profile.VideoDeleted] = "Video verwijderd.",
        [KinnectStrings.Profile.DocumentDeleted] = "Document verwijderd.",
        [KinnectStrings.Profile.ThisEvent] = "deze gebeurtenis",
        [KinnectStrings.Profile.EventDeleted] = "Gebeurtenis verwijderd.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Die familieleden hebben deze gebeurtenis al.",
        [KinnectStrings.Profile.CopiedToOne] = "Gekopieerd naar 1 familielid.",
        [KinnectStrings.Profile.CopiedToMany] = "Gekopieerd naar {0} familieleden.",
        [KinnectStrings.Profile.SelectUserToLink] = "Selecteer een gebruiker om te koppelen.",
        [KinnectStrings.Profile.AccountLinked] = "Account gekoppeld.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Account ontkoppeld. Kies de juiste persoon.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Account ontkoppeld en vergrendeld.",
        [KinnectStrings.Profile.Event] = "Gebeurtenis",
        [KinnectStrings.AdminUsers.Title] = "Gebruikers",
        [KinnectStrings.AdminUsers.Role] = "Rol",
        [KinnectStrings.AdminUsers.Person] = "Persoon",
        [KinnectStrings.AdminUsers.Unlink] = "Ontkoppelen",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Geen ontkoppelde personen",
        [KinnectStrings.AdminUsers.SelectPerson] = "Selecteer een persoon",
        [KinnectStrings.AdminUsers.Link] = "Koppelen",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Koppel een persoon voordat u goedkeurt",
        [KinnectStrings.AdminUsers.Approve] = "Goedkeuren",
        [KinnectStrings.AdminUsers.Lock] = "Vergrendelen",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Selecteer een persoon om te koppelen.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Account gekoppeld.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Account ontkoppeld. Kies de juiste persoon.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Account ontkoppeld en vergrendeld.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Koppel dit account aan een persoon voordat u het goedkeurt.",
        [KinnectStrings.AdminBackups.Title] = "Persoonsback-ups",
        [KinnectStrings.AdminBackups.BackUpNow] = "Nu back-uppen",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Nog geen back-ups",
        [KinnectStrings.AdminBackups.EmptyDescription] = "De wekelijkse taak schrijft er hier een, of u kunt er nu een maken.",
        [KinnectStrings.AdminBackups.Restore] = "Herstellen",
        [KinnectStrings.AdminBackups.Written] = "Back-up geschreven.",
        [KinnectStrings.AdminBackups.Restored] = "Hersteld.",
        [KinnectStrings.AdminBackups.Deleted] = "Back-up verwijderd.",
        [KinnectStrings.AdminSettings.Title] = "Instellingen",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect leest deze waarden uit de database. Als een sectie nog nooit is opgeslagen, worden de waarden uit appsettings.json of de docker compose-omgeving geïmporteerd wanneer ze voor het eerst nodig zijn; daarna geldt de database.",
        [KinnectStrings.AdminSettings.Images] = "Afbeeldingen",
        [KinnectStrings.AdminSettings.Documents] = "Documenten",
        [KinnectStrings.AdminSettings.Videos] = "Video's",
        [KinnectStrings.AdminSettings.Email] = "E-mail",
        [KinnectStrings.AdminSettings.FamilyTree] = "Stamboom",
        [KinnectStrings.AdminSettings.Backups] = "Back-ups",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Foto's verkleinen bij het uploaden",
        [KinnectStrings.AdminSettings.MaxWidth] = "Maximale breedte (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Maximale hoogte (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG-kwaliteit (1 tot 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Miniatuurbreedte (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Miniatuurhoogte (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Miniatuurkwaliteit (1 tot 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Afbeeldingsinstellingen opslaan",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Toegestane bestandsextensies",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Gescheiden door komma's, met de punt ervoor, bijvoorbeeld .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Grootste bestandsgrootte (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Geüploade afbeeldingen verkleinen (PDF-bestanden blijven ongemoeid)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Documentinstellingen opslaan",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Map met FFmpeg-hulpmiddelen",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Map met ffmpeg en ffprobe. Laat leeg om op de gebruikelijke plaatsen te zoeken en daarna een kopie te downloaden.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Video's comprimeren nadat ze zijn geüpload",
        [KinnectStrings.AdminSettings.MaximumSize] = "Maximale grootte",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Video's die al binnen deze grootte vallen, blijven zoals ze zijn. Een zijwaartse video wordt rechtop gezet en behouden als het nieuwe bestand niet veel groter is. Grotere video's worden verkleind tot ze passen, en dat resultaat wordt weggegooid als het niet kleiner is dan het origineel.",
        [KinnectStrings.AdminSettings.Crf] = "Kwaliteit (CRF, 0 tot 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Lager is betere kwaliteit en een groter bestand. 18 tot 28 is verstandig.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Audiobitrate (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Video-instellingen opslaan",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP-host",
        [KinnectStrings.AdminSettings.Port] = "Poort",
        [KinnectStrings.AdminSettings.UseSsl] = "SSL / TLS gebruiken",
        [KinnectStrings.AdminSettings.Username] = "Gebruikersnaam",
        [KinnectStrings.AdminSettings.Password] = "Wachtwoord",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Opgeslagen. Typ om het te vervangen.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Het opgeslagen wachtwoord verwijderen",
        [KinnectStrings.AdminSettings.FromAddress] = "Afzenderadres",
        [KinnectStrings.AdminSettings.FromName] = "Afzendernaam",
        [KinnectStrings.AdminSettings.PasswordHint] = "Het wachtwoord wordt bewaard zoals het is getypt en wordt hier nooit meer getoond.",
        [KinnectStrings.AdminSettings.EmailOff] = "E-mail staat uit tot een host en een afzenderadres zijn opgeslagen.",
        [KinnectStrings.AdminSettings.SaveEmail] = "E-mailinstellingen opslaan",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Maximaal te tonen generaties (1 tot {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Geldt voor voorouders en nakomelingen. Elke persoon kiest nog steeds een eigen aantal tot deze limiet.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Achternamen in hoofdletters tonen",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Gebruikt in de stamboom, profielen, berichten en de rest van Kinnect. Namen blijven in de database zoals ze zijn getypt, en een profiel dat wordt bewerkt toont ze zo.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Standaard naamvolgorde",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Voornamen eerst",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Achternaam eerst",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Geldt voor personen die worden toegevoegd nadat dit is opgeslagen, inclusief een GEDCOM-import. Elk profiel kan nog steeds een eigen volgorde kiezen.",
        [KinnectStrings.AdminSettings.SaveTree] = "Stamboominstellingen opslaan",
        [KinnectStrings.AdminSettings.KeepCount] = "Te bewaren persoonsback-ups (0 tot 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "De nieuwste bestanden blijven bewaard. Nul bewaart elke back-up. De wekelijkse back-up en Nu back-uppen verwijderen oudere bestanden voordat een nieuwe wordt geschreven.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Back-upinstellingen opslaan",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Afbeeldingsinstellingen opgeslagen.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Documentinstellingen opgeslagen.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Video-instellingen opgeslagen.",
        [KinnectStrings.AdminSettings.EmailSaved] = "E-mailinstellingen opgeslagen.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Stamboominstellingen opgeslagen.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Back-upinstellingen opgeslagen.",
        [KinnectStrings.Export.Title] = "GEDCOM exporteren",
        [KinnectStrings.Export.Hint] = "Aangevinkte onderdelen worden bijgewerkt vanuit Kinnect. Al het andere in een geïmporteerd bestand blijft staan, inclusief labels die Kinnect niet gebruikt.",
        [KinnectStrings.Export.Format] = "Indeling",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X is een omzetting van de stamboom. Labels die Kinnect niet gebruikt, worden niet meegekopieerd.",
        [KinnectStrings.Export.NamesAndSex] = "Namen en geslacht",
        [KinnectStrings.Export.Families] = "Gezinnen",
        [KinnectStrings.Export.IncludePrivate] = "Privé-ouderkoppelingen opnemen",
        [KinnectStrings.Export.IncludePrivateHint] = "Ouders die alleen beheerders, of alleen het kind, kunnen zien. Worden weggelaten tenzij u dit aanvinkt.",
        [KinnectStrings.Export.GedcomXMedia] = "Foto's, video's en documenten worden samen met het GEDCOM X-document in een zip-bestand verpakt.",
        [KinnectStrings.Export.GedzipMedia] = "Foto's, video's en documenten worden samen met de GEDCOM in een GEDZIP-bestand (.gdz) verpakt. Dat is een gewoon zip-archief. Hernoem de extensie naar .zip en pak het uit met een willekeurig zip-programma als u het zelf wilt openen.",
        [KinnectStrings.Export.Start] = "Exporteren",
        [KinnectStrings.Export.Ready] = "Het bestand is klaar.",
        [KinnectStrings.Export.Download] = "Downloaden",
        [KinnectStrings.Export.Preparing] = "Exporteren wordt voorbereid…",
        [KinnectStrings.Export.Writing] = "Bestand wordt geschreven…",
        [KinnectStrings.Export.Failed] = "De GEDCOM-export is mislukt.",
        [KinnectStrings.Upload.Failed] = "Uploaden mislukt.",
        [KinnectStrings.Upload.SearchPlace] = "Een plaats zoeken",
        [KinnectStrings.Upload.Place] = "Plaats",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Annotaties tonen",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Personen op deze foto",
        [KinnectStrings.Lightbox.NobodyTagged] = "Nog niemand gelabeld.",
        [KinnectStrings.Lightbox.RemoveTag] = "Label verwijderen",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Typ een naam om te labelen...",
        [KinnectStrings.Lightbox.Annotations] = "Annotaties",
        [KinnectStrings.Lightbox.Rectangle] = "Rechthoek",
        [KinnectStrings.Lightbox.Polygon] = "Veelhoek",
        [KinnectStrings.Lightbox.EditText] = "Tekst bewerken",
        [KinnectStrings.Lightbox.DeleteSelected] = "Selectie verwijderen",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Annotaties opslaan",
        [KinnectStrings.Lightbox.ReadOnly] = "Alleen-lezen",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Selecteer eerst een annotatie.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Annotaties opgeslagen.",
        [KinnectStrings.Lightbox.UnsavedClose] = "De annotaties zijn niet opgeslagen. Weet u zeker dat u de editor wilt sluiten?",
        [KinnectStrings.Identity.SignIn] = "Aanmelden",
        [KinnectStrings.Identity.SignInHint] = "Gebruik uw Kinnect-account om verder te gaan.",
        [KinnectStrings.Identity.RememberMe] = "Onthoud mij",
        [KinnectStrings.Identity.ForgotPassword] = "Wachtwoord vergeten?",
        [KinnectStrings.Identity.RegisterNew] = "Registreren als nieuwe gebruiker",
        [KinnectStrings.Identity.ResendConfirmation] = "E-mailbevestiging opnieuw versturen",
        [KinnectStrings.Identity.Locked] = "Dit account is vergrendeld. Als u zich net hebt geregistreerd, moet een beheerder het nog goedkeuren.",
        [KinnectStrings.Identity.InvalidLogin] = "Ongeldige aanmeldpoging.",
        [KinnectStrings.Identity.Password] = "Wachtwoord",
        [KinnectStrings.Identity.Register] = "Registreren",
        [KinnectStrings.Identity.RegisterHint] = "Na registratie wordt uw account door een beheerder beoordeeld voordat u zich kunt aanmelden.",
        [KinnectStrings.Identity.ConfirmPassword] = "Wachtwoord bevestigen",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Hebt u al een account? Aanmelden",
        [KinnectStrings.Identity.PasswordLength] = "{0} moet minstens {2} en maximaal {1} tekens lang zijn.",
        [KinnectStrings.Identity.PasswordMismatch] = "Het wachtwoord en de bevestiging komen niet overeen.",
        [KinnectStrings.Identity.EmailInvalid] = "Het veld {0} is geen geldig e-mailadres.",
        [KinnectStrings.Identity.Required] = "Het veld {0} is verplicht.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Registratie ingediend",
        [KinnectStrings.Identity.RegistrationBody] = "Uw account is aangemaakt en wacht op goedkeuring van een beheerder. Een beheerder beoordeelt uw aanvraag en koppelt uw account aan een familierecord. U kunt zich aanmelden zodra uw account is goedgekeurd.",
        [KinnectStrings.Identity.GoToLogin] = "Naar aanmelden",
        [KinnectStrings.Identity.SignOut] = "Afmelden",
        [KinnectStrings.Identity.SignOutHint] = "Meld u af bij Kinnect en keer terug naar de aanmeldpagina.",
        [KinnectStrings.Api.AlreadyLinked] = "Deze persoon heeft al een gekoppeld account.",
        [KinnectStrings.Api.EmailRequired] = "E-mailadres is verplicht.",
        [KinnectStrings.Api.InviteFailed] = "De uitnodigingsmail kon niet worden verzonden. Controleer de SMTP-instellingen.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Bestandstype '{0}' is niet toegestaan. Toegestane typen: {1}",
        [KinnectStrings.Api.FileTooLarge] = "De bestandsgrootte overschrijdt de maximaal toegestane grootte van {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Alleen een beheerder kan een GEDCOM importeren.",
        [KinnectStrings.Api.ImportOnce] = "GEDCOM-import is alleen één keer beschikbaar tijdens de eerste installatie.",
        [KinnectStrings.Api.SelectGedcomFile] = "Selecteer een GEDCOM-bestand om te importeren.",
        [KinnectStrings.Error.Title] = "Fout",
        [KinnectStrings.NotFound.Title] = "Niet gevonden",
        [KinnectStrings.AccessDenied.Title] = "Toegang geweigerd",
        [KinnectStrings.Me.Title] = "Mijn profiel",
        [KinnectStrings.Messages.Title] = "Berichten",
    };
}
