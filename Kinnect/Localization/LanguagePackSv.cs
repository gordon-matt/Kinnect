using Localize;

namespace Kinnect.Localization;

/// <summary>Swedish text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Sök personer",
        [KinnectStrings.Shell.MyProfile] = "Min profil",
        [KinnectStrings.Shell.Home] = "Hem",
        [KinnectStrings.Shell.FamilyTree] = "Släktträd",
        [KinnectStrings.Shell.Map] = "Karta",
        [KinnectStrings.Shell.Messages] = "Meddelanden",
        [KinnectStrings.Shell.PersonBackups] = "Personsäkerhetskopior",
        [KinnectStrings.Shell.Settings] = "Inställningar",
        [KinnectStrings.Shell.Logs] = "Loggar",
        [KinnectStrings.Shell.Jobs] = "Jobb",
        [KinnectStrings.Shell.Users] = "Användare",
        [KinnectStrings.Shell.Admin] = "Administration",
        [KinnectStrings.Common.Loading] = "Läser in…",
        [KinnectStrings.Common.Save] = "Spara",
        [KinnectStrings.Common.Cancel] = "Avbryt",
        [KinnectStrings.Common.Edit] = "Redigera",
        [KinnectStrings.Common.Delete] = "Ta bort",
        [KinnectStrings.Common.Close] = "Stäng",
        [KinnectStrings.Common.Copy] = "Kopiera",
        [KinnectStrings.Common.Post] = "Inlägg",
        [KinnectStrings.Common.Name] = "Namn",
        [KinnectStrings.Common.Email] = "E-post",
        [KinnectStrings.Common.Year] = "År",
        [KinnectStrings.Common.Month] = "Månad",
        [KinnectStrings.Common.Day] = "Dag",
        [KinnectStrings.Common.Title] = "Titel",
        [KinnectStrings.Common.Description] = "Beskrivning",
        [KinnectStrings.Common.Place] = "Plats",
        [KinnectStrings.Common.Tags] = "Taggar",
        [KinnectStrings.Common.Male] = "Man",
        [KinnectStrings.Common.Female] = "Kvinna",
        [KinnectStrings.Common.Unknown] = "Okänt",
        [KinnectStrings.Common.Sex] = "Kön",
        [KinnectStrings.Common.GivenNames] = "Förnamn",
        [KinnectStrings.Common.FamilyName] = "Efternamn",
        [KinnectStrings.Common.DateUnknown] = "Datum okänt",
        [KinnectStrings.Common.NoMatches] = "Inga träffar.",
        [KinnectStrings.Common.Actions] = "Åtgärder",
        [KinnectStrings.Common.Upload] = "Ladda upp",
        [KinnectStrings.Common.Photo] = "Foto",
        [KinnectStrings.Common.Video] = "Video",
        [KinnectStrings.Common.Document] = "Dokument",
        [KinnectStrings.Common.People] = "Personer",
        [KinnectStrings.Common.Events] = "Händelser",
        [KinnectStrings.Common.Photos] = "Foton",
        [KinnectStrings.Common.Videos] = "Videor",
        [KinnectStrings.Common.Documents] = "Dokument",
        [KinnectStrings.Common.Notes] = "Anteckningar",
        [KinnectStrings.Common.Contacts] = "Kontakter",
        [KinnectStrings.Home.Title] = "Hem",
        [KinnectStrings.Home.NotLinked] = "Ditt konto är inte kopplat till en person ännu.",
        [KinnectStrings.Home.GetStarted] = "Kom igång",
        [KinnectStrings.Home.LoadingFeed] = "Flödet läses in…",
        [KinnectStrings.Home.SharePlaceholder] = "Dela något med familjen",
        [KinnectStrings.Home.EmptyTitle] = "Inget här ännu",
        [KinnectStrings.Home.EmptyDescription] = "Inlägg, foton och videor från familjen visas här.",
        [KinnectStrings.People.Title] = "Personer",
        [KinnectStrings.People.Searching] = "Söker…",
        [KinnectStrings.People.NoOneMatches] = "Ingen matchar",
        [KinnectStrings.People.TryDifferentName] = "Prova ett annat namn.",
        [KinnectStrings.People.Deceased] = "avliden",
        [KinnectStrings.Tree.Title] = "Släktträd",
        [KinnectStrings.Tree.People] = "Personer",
        [KinnectStrings.Tree.ExportGedcom] = "Exportera GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Hitta mig",
        [KinnectStrings.Tree.Loading] = "Familjen läses in…",
        [KinnectStrings.Tree.ViewProfile] = "Visa profil",
        [KinnectStrings.Tree.NotLinked] = "Inte kopplad till någon",
        [KinnectStrings.Map.Title] = "Karta",
        [KinnectStrings.Map.EmptyTitle] = "Inga platser ännu",
        [KinnectStrings.Map.EmptyDescription] = "Lägg till en plats på en profil så visas den här.",
        [KinnectStrings.Map.EventTitle] = "Händelsekarta",
        [KinnectStrings.Map.EventDescription] = "Daterade händelser kopplas från äldst till nyast.",
        [KinnectStrings.Map.NoEventPlaces] = "Inga händelseplatser",
        [KinnectStrings.Map.EventsNeedLocation] = "Händelser med en plats visas på den här kartan.",
        [KinnectStrings.Map.WithoutLocation] = "{0} utan plats",
        [KinnectStrings.Map.EventsSuffix] = "{0} — händelser",
        [KinnectStrings.Map.PhotoTitle] = "Fotokarta",
        [KinnectStrings.Map.NoPhotoPlaces] = "Inga fotoplatser",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Foton med koordinater visas på den här kartan.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — foton",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 foto saknar plats.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} foton saknar plats.",
        [KinnectStrings.Onboarding.Title] = "Välkommen",
        [KinnectStrings.Onboarding.Welcome] = "Välkommen till Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Det här är jag",
        [KinnectStrings.Onboarding.CreateProfile] = "Skapa min profil",
        [KinnectStrings.Onboarding.WhichPerson] = "Vilken person är du?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Jag finns redan i trädet",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Det här trädet importerades, så ditt konto måste vara en av dessa personer.",
        [KinnectStrings.Onboarding.SearchByName] = "Sök efter namn",
        [KinnectStrings.Onboarding.NoOneMatches] = "Ingen matchar den sökningen.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Importera en GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Importera ditt befintliga träd och välj sedan ditt namn. Det kan bara göras en gång.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 och 7.0 kan vara en .ged- eller .gedcom-fil. En .zip eller .gdz (GEDZIP) kan innehålla fotona bredvid. GEDCOM X godtas som JSON, XML eller en zip av dokumentet och dess media. En JSON- eller XML-fil ensam innehåller inte bilderna. En .gdz-fil är ett zip-arkiv; byt namn till .zip om du vill packa upp den själv.",
        [KinnectStrings.Onboarding.ImportButton] = "Importera GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Importsammanfattning",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Foton hittades inte",
        [KinnectStrings.Onboarding.MediaSkipped] = "Media hoppades över",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Välj ditt namn från det importerade trädet.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Ange dina förnamn.",
        [KinnectStrings.Onboarding.CannotLink] = "Den personen kan inte kopplas.",
        [KinnectStrings.Onboarding.ImportComplete] = "Importen är klar.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Importen är klar. Välj ditt namn.",
        [KinnectStrings.Profile.Title] = "Profil",
        [KinnectStrings.Profile.NotFound] = "Personen hittades inte",
        [KinnectStrings.Profile.ViewOnTree] = "Visa i trädet",
        [KinnectStrings.Profile.EventMap] = "Händelsekarta",
        [KinnectStrings.Profile.PhotoMap] = "Fotokarta",
        [KinnectStrings.Profile.About] = "Om",
        [KinnectStrings.Profile.Posts] = "Inlägg",
        [KinnectStrings.Profile.Timeline] = "Tidslinje",
        [KinnectStrings.Profile.NamePrefix] = "Namnprefix",
        [KinnectStrings.Profile.Suffix] = "Namnsuffix",
        [KinnectStrings.Profile.FamilyNameFirst] = "Efternamnet kommer först",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "För namn som skrivs med efternamnet först, till exempel Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Smeknamn",
        [KinnectStrings.Profile.Occupation] = "Yrke",
        [KinnectStrings.Profile.Education] = "Utbildning",
        [KinnectStrings.Profile.Religion] = "Religion",
        [KinnectStrings.Profile.Deceased] = "Avliden",
        [KinnectStrings.Profile.Links] = "Länkar",
        [KinnectStrings.Profile.UserAccount] = "Användarkonto",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Inga okopplade konton.",
        [KinnectStrings.Profile.SelectUser] = "Välj en användare",
        [KinnectStrings.Profile.LinkUser] = "Koppla användare",
        [KinnectStrings.Profile.ThisIsNotMe] = "Det här är inte jag",
        [KinnectStrings.Profile.UnlinkUser] = "Koppla från användare",
        [KinnectStrings.Profile.ProfilePicture] = "Profilbild",
        [KinnectStrings.Profile.UploadPicture] = "Ladda upp bild",
        [KinnectStrings.Profile.ContactInfo] = "Kontaktuppgifter",
        [KinnectStrings.Profile.Location] = "Plats",
        [KinnectStrings.Profile.AddLink] = "Lägg till länk",
        [KinnectStrings.Profile.RemoveLink] = "Ta bort länk",
        [KinnectStrings.Profile.AddContact] = "Lägg till kontakt",
        [KinnectStrings.Profile.ContactPlaceholder] = "Adress, nummer eller URL",
        [KinnectStrings.Profile.MoveUp] = "Flytta upp",
        [KinnectStrings.Profile.MoveDown] = "Flytta ner",
        [KinnectStrings.Profile.RemoveContact] = "Ta bort kontakt",
        [KinnectStrings.Profile.WritePost] = "Skriv ett inlägg",
        [KinnectStrings.Profile.EditEvent] = "Redigera händelse",
        [KinnectStrings.Profile.CopyToRelatives] = "Kopiera till släktingar",
        [KinnectStrings.Profile.DeleteEvent] = "Ta bort händelse",
        [KinnectStrings.Profile.AddEvent] = "Lägg till händelse",
        [KinnectStrings.Profile.PlaceSearch] = "Platssökning",
        [KinnectStrings.Profile.SearchMedia] = "Sök titel, beskrivning eller tagg",
        [KinnectStrings.Profile.Anyone] = "Vem som helst",
        [KinnectStrings.Profile.LocationFromPhoto] = "Platsen kommer från fotot och förblir {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Plats: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Tillämpa på släktingar?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Tillämpa på släktingar?",
        [KinnectStrings.Profile.AddPhoto] = "Lägg till foto",
        [KinnectStrings.Profile.UploadPhoto] = "Ladda upp foto",
        [KinnectStrings.Profile.EditPhoto] = "Redigera foto",
        [KinnectStrings.Profile.CommaSeparated] = "Kommaseparerat",
        [KinnectStrings.Profile.PhotoPlace] = "Fotoplats",
        [KinnectStrings.Profile.LinkedEvents] = "Kopplade händelser",
        [KinnectStrings.Profile.AddVideo] = "Lägg till video",
        [KinnectStrings.Profile.UploadVideo] = "Ladda upp video",
        [KinnectStrings.Profile.EditVideo] = "Redigera video",
        [KinnectStrings.Profile.Processing] = "Bearbetar…",
        [KinnectStrings.Profile.AddDocument] = "Lägg till dokument",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Taggar, kommaseparerade",
        [KinnectStrings.Profile.UploadDocument] = "Ladda upp dokument",
        [KinnectStrings.Profile.EditDocument] = "Redigera dokument",
        [KinnectStrings.Profile.KnownAs] = "Känd som {0}",
        [KinnectStrings.Profile.ToPerson] = "Till {0}",
        [KinnectStrings.Profile.FromPerson] = "Från {0}",
        [KinnectStrings.Profile.Parents] = "Föräldrar",
        [KinnectStrings.Profile.NoParents] = "Inga föräldrar registrerade.",
        [KinnectStrings.Profile.Primary] = "Primär",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Vem som kan se detta",
        [KinnectStrings.Profile.OpenInTree] = "Öppna i släktträdet",
        [KinnectStrings.Profile.FamilyMember] = "Familjemedlem",
        [KinnectStrings.Profile.VisibilitySaved] = "Sparade vem som kan se dessa föräldrar.",
        [KinnectStrings.Profile.SpouseRelationships] = "Relationer som make/maka",
        [KinnectStrings.Profile.SpouseEditHint] = "Kryssa i rutorna nedan för att registrera förlovning, giftermål eller skilsmässa för varje par.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Inga kopplingar som make/maka registrerade.",
        [KinnectStrings.Profile.AddEngagement] = "Lägg till förlovning",
        [KinnectStrings.Profile.AddMarriage] = "Lägg till giftermål",
        [KinnectStrings.Profile.AddDivorce] = "Lägg till skilsmässa",
        [KinnectStrings.Profile.SaveDates] = "Spara datum",
        [KinnectStrings.Profile.Engaged] = "Förlovad: {0}",
        [KinnectStrings.Profile.Married] = "Gift: {0}",
        [KinnectStrings.Profile.Divorced] = "Skild: {0}",
        [KinnectStrings.Profile.Annotate] = "Annotera",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Visa också efternamnet först för direkta förfäder och ättlingar med efternamnet '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Visa också förnamnen först för direkta förfäder och ättlingar med efternamnet '{0}'?",
        [KinnectStrings.Profile.Saved] = "Sparat.",
        [KinnectStrings.Profile.PhotoSaved] = "Fotot sparades.",
        [KinnectStrings.Profile.VideoSaved] = "Videon sparades.",
        [KinnectStrings.Profile.DocumentSaved] = "Dokumentet sparades.",
        [KinnectStrings.Profile.PictureSaved] = "Bilden sparades.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Datum för make/maka sparades.",
        [KinnectStrings.Profile.EventSaved] = "Händelsen sparades.",
        [KinnectStrings.Profile.EventAdded] = "Händelsen lades till.",
        [KinnectStrings.Profile.DeleteNamed] = "Ta bort {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Fotot togs bort.",
        [KinnectStrings.Profile.VideoDeleted] = "Videon togs bort.",
        [KinnectStrings.Profile.DocumentDeleted] = "Dokumentet togs bort.",
        [KinnectStrings.Profile.ThisEvent] = "den här händelsen",
        [KinnectStrings.Profile.EventDeleted] = "Händelsen togs bort.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "De släktingarna har redan den här händelsen.",
        [KinnectStrings.Profile.CopiedToOne] = "Kopierades till 1 släkting.",
        [KinnectStrings.Profile.CopiedToMany] = "Kopierades till {0} släktingar.",
        [KinnectStrings.Profile.SelectUserToLink] = "Välj en användare att koppla.",
        [KinnectStrings.Profile.AccountLinked] = "Kontot kopplades.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Kontot kopplades från. Välj rätt person.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Kontot kopplades från och låstes.",
        [KinnectStrings.Profile.Event] = "Händelse",
        [KinnectStrings.AdminUsers.Title] = "Användare",
        [KinnectStrings.AdminUsers.Role] = "Roll",
        [KinnectStrings.AdminUsers.Person] = "Person",
        [KinnectStrings.AdminUsers.Unlink] = "Koppla från",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Inga okopplade personer",
        [KinnectStrings.AdminUsers.SelectPerson] = "Välj en person",
        [KinnectStrings.AdminUsers.Link] = "Koppla",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Koppla en person innan du godkänner",
        [KinnectStrings.AdminUsers.Approve] = "Godkänn",
        [KinnectStrings.AdminUsers.Lock] = "Lås",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Välj en person att koppla.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Kontot kopplades.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Kontot kopplades från. Välj rätt person.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Kontot kopplades från och låstes.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Koppla det här kontot till en person innan du godkänner det.",
        [KinnectStrings.AdminBackups.Title] = "Personsäkerhetskopior",
        [KinnectStrings.AdminBackups.BackUpNow] = "Säkerhetskopiera nu",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Inga säkerhetskopior ännu",
        [KinnectStrings.AdminBackups.EmptyDescription] = "Det veckovisa jobbet skriver en här, eller så kan du ta en nu.",
        [KinnectStrings.AdminBackups.Restore] = "Återställ",
        [KinnectStrings.AdminBackups.Written] = "Säkerhetskopian skrevs.",
        [KinnectStrings.AdminBackups.Restored] = "Återställd.",
        [KinnectStrings.AdminBackups.Deleted] = "Säkerhetskopian togs bort.",
        [KinnectStrings.AdminSettings.Title] = "Inställningar",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect läser dessa från databasen. Om ett avsnitt aldrig har sparats importeras värdena från appsettings.json eller docker compose-miljön första gången de behövs, och därefter gäller databasen.",
        [KinnectStrings.AdminSettings.Images] = "Bilder",
        [KinnectStrings.AdminSettings.Documents] = "Dokument",
        [KinnectStrings.AdminSettings.Videos] = "Videor",
        [KinnectStrings.AdminSettings.Email] = "E-post",
        [KinnectStrings.AdminSettings.FamilyTree] = "Släktträd",
        [KinnectStrings.AdminSettings.Backups] = "Säkerhetskopior",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Förminska foton när de laddas upp",
        [KinnectStrings.AdminSettings.MaxWidth] = "Maxbredd (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Maxhöjd (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG-kvalitet (1 till 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Miniatyrbredd (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Miniatyrhöjd (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Miniatyrkvalitet (1 till 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Spara bildinställningar",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Tillåtna filnamnstillägg",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Kommaseparerat, med inledande punkt, till exempel .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Största uppladdning (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Förminska uppladdade bilder (PDF-filer lämnas orörda)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Spara dokumentinställningar",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Mapp för FFmpeg-verktyg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Mapp som innehåller ffmpeg och ffprobe. Lämna tom för att söka på vanliga platser och sedan ladda ner en kopia.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Komprimera videor efter att de har laddats upp",
        [KinnectStrings.AdminSettings.MaximumSize] = "Maximal storlek",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Videor som redan ryms i den här storleken lämnas som de är. En sidvänd video vänds upprätt och behålls när den nya filen inte är mycket större. Större videor förminskas så att de får plats, och resultatet kastas om det inte är mindre än originalet.",
        [KinnectStrings.AdminSettings.Crf] = "Kvalitet (CRF, 0 till 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Lägre ger bättre kvalitet och en större fil. 18 till 28 är rimligt.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Ljudbithastighet (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Spara videoinställningar",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP-värd",
        [KinnectStrings.AdminSettings.Port] = "Port",
        [KinnectStrings.AdminSettings.UseSsl] = "Använd SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Användarnamn",
        [KinnectStrings.AdminSettings.Password] = "Lösenord",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Sparat. Skriv för att ersätta det.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Ta bort det sparade lösenordet",
        [KinnectStrings.AdminSettings.FromAddress] = "Avsändaradress",
        [KinnectStrings.AdminSettings.FromName] = "Avsändarnamn",
        [KinnectStrings.AdminSettings.PasswordHint] = "Lösenordet sparas i databasen som det skrevs och visas aldrig igen här.",
        [KinnectStrings.AdminSettings.EmailOff] = "E-post är av tills en värd och en avsändaradress har sparats.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Spara e-postinställningar",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Flest generationer att visa (1 till {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Gäller förfäder och ättlingar. Varje person väljer fortfarande sitt eget antal upp till den här gränsen.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Visa efternamn med versaler",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Används i trädet, profiler, meddelanden och resten av Kinnect. Namn sparas som de skrevs i databasen, och en profil som redigeras visar dem så.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Standardordning för namn",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Förnamn först",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Efternamn först",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Används för personer som läggs till efter att detta sparats, inklusive en GEDCOM-import. Varje profil kan fortfarande välja sin egen ordning.",
        [KinnectStrings.AdminSettings.SaveTree] = "Spara trädinställningar",
        [KinnectStrings.AdminSettings.KeepCount] = "Personsäkerhetskopior att behålla (0 till 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "De nyaste filerna behålls. Noll behåller varje säkerhetskopia. Den veckovisa säkerhetskopian och Säkerhetskopiera nu tar bort äldre filer innan en ny skrivs.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Spara inställningar för säkerhetskopior",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Bildinställningarna sparades.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Dokumentinställningarna sparades.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Videoinställningarna sparades.",
        [KinnectStrings.AdminSettings.EmailSaved] = "E-postinställningarna sparades.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Trädinställningarna sparades.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Inställningarna för säkerhetskopior sparades.",
        [KinnectStrings.Export.Title] = "Exportera GEDCOM",
        [KinnectStrings.Export.Hint] = "Markerade delar uppdateras från Kinnect. Allt annat i en importerad fil finns kvar, inklusive taggar som Kinnect inte använder.",
        [KinnectStrings.Export.Format] = "Format",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X är en omvandling av trädet. Taggar som Kinnect inte använder kopieras inte dit.",
        [KinnectStrings.Export.NamesAndSex] = "Namn och kön",
        [KinnectStrings.Export.Families] = "Familjer",
        [KinnectStrings.Export.IncludePrivate] = "Ta med privata föräldralänkar",
        [KinnectStrings.Export.IncludePrivateHint] = "Föräldrar som bara administratörer, eller bara barnet, kan se. Utelämnas om du inte kryssar i detta.",
        [KinnectStrings.Export.GedcomXMedia] = "Foton, videor och dokument packas med GEDCOM X-dokumentet i en zip-fil.",
        [KinnectStrings.Export.GedzipMedia] = "Foton, videor och dokument packas med GEDCOM i en GEDZIP-fil (.gdz). Det är ett vanligt zip-arkiv. Byt filändelsen till .zip och packa upp den med valfritt zip-verktyg om du vill öppna den själv.",
        [KinnectStrings.Export.Start] = "Exportera",
        [KinnectStrings.Export.Ready] = "Filen är klar.",
        [KinnectStrings.Export.Download] = "Ladda ner",
        [KinnectStrings.Export.Preparing] = "Exporten förbereds…",
        [KinnectStrings.Export.Writing] = "Filen skrivs…",
        [KinnectStrings.Export.Failed] = "GEDCOM-exporten misslyckades.",
        [KinnectStrings.Upload.Failed] = "Uppladdningen misslyckades.",
        [KinnectStrings.Upload.SearchPlace] = "Sök en plats",
        [KinnectStrings.Upload.Place] = "Plats",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Visa annoteringar",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Personer på det här fotot",
        [KinnectStrings.Lightbox.NobodyTagged] = "Ingen taggad ännu.",
        [KinnectStrings.Lightbox.RemoveTag] = "Ta bort tagg",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Skriv namn för att tagga...",
        [KinnectStrings.Lightbox.Annotations] = "Annoteringar",
        [KinnectStrings.Lightbox.Rectangle] = "Rektangel",
        [KinnectStrings.Lightbox.Polygon] = "Polygon",
        [KinnectStrings.Lightbox.EditText] = "Redigera text",
        [KinnectStrings.Lightbox.DeleteSelected] = "Ta bort markerat",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Spara annoteringar",
        [KinnectStrings.Lightbox.ReadOnly] = "Skrivskyddad",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Välj en annotering först.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Annoteringarna sparades.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Annoteringarna har inte sparats. Är du säker på att du vill stänga redigeraren?",
        [KinnectStrings.Identity.SignIn] = "Logga in",
        [KinnectStrings.Identity.SignInHint] = "Använd ditt Kinnect-konto för att fortsätta.",
        [KinnectStrings.Identity.RememberMe] = "Kom ihåg mig",
        [KinnectStrings.Identity.ForgotPassword] = "Glömt lösenordet?",
        [KinnectStrings.Identity.RegisterNew] = "Registrera dig som ny användare",
        [KinnectStrings.Identity.ResendConfirmation] = "Skicka e-postbekräftelsen igen",
        [KinnectStrings.Identity.Locked] = "Det här kontot är låst. Om du just registrerade dig måste en administratör fortfarande godkänna det.",
        [KinnectStrings.Identity.InvalidLogin] = "Ogiltigt inloggningsförsök.",
        [KinnectStrings.Identity.Password] = "Lösenord",
        [KinnectStrings.Identity.Register] = "Registrera",
        [KinnectStrings.Identity.RegisterHint] = "Efter registreringen granskas ditt konto av en administratör innan du kan logga in.",
        [KinnectStrings.Identity.ConfirmPassword] = "Bekräfta lösenord",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Har du redan ett konto? Logga in",
        [KinnectStrings.Identity.PasswordLength] = "{0} måste vara minst {2} och högst {1} tecken långt.",
        [KinnectStrings.Identity.PasswordMismatch] = "Lösenordet och bekräftelsen stämmer inte överens.",
        [KinnectStrings.Identity.EmailInvalid] = "Fältet {0} är inte en giltig e-postadress.",
        [KinnectStrings.Identity.Required] = "Fältet {0} är obligatoriskt.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Registreringen skickades",
        [KinnectStrings.Identity.RegistrationBody] = "Ditt konto har skapats och väntar på godkännande från en administratör. En administratör granskar din begäran och kopplar ditt konto till en familjemedlemspost. Du kan logga in när ditt konto har godkänts.",
        [KinnectStrings.Identity.GoToLogin] = "Gå till inloggning",
        [KinnectStrings.Identity.SignOut] = "Logga ut",
        [KinnectStrings.Identity.SignOutHint] = "Logga ut från Kinnect och återgå till inloggningssidan.",
        [KinnectStrings.Api.AlreadyLinked] = "Den här personen har redan ett kopplat konto.",
        [KinnectStrings.Api.EmailRequired] = "E-postadress krävs.",
        [KinnectStrings.Api.InviteFailed] = "Inbjudningsmejlet kunde inte skickas. Kontrollera SMTP-inställningarna.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Filtypen '{0}' är inte tillåten. Tillåtna typer: {1}",
        [KinnectStrings.Api.FileTooLarge] = "Filstorleken överskrider den högsta tillåtna storleken på {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Bara en administratör kan importera en GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "GEDCOM-import är bara tillgänglig en gång vid första installationen.",
        [KinnectStrings.Api.SelectGedcomFile] = "Välj en GEDCOM-fil att importera.",
        [KinnectStrings.Error.Title] = "Fel",
        [KinnectStrings.NotFound.Title] = "Hittades inte",
        [KinnectStrings.AccessDenied.Title] = "Åtkomst nekad",
        [KinnectStrings.Me.Title] = "Min profil",
        [KinnectStrings.Messages.Title] = "Meddelanden",
    };
}
