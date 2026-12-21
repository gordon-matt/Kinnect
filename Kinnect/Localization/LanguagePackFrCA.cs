using Localize;

namespace Kinnect.Localization;

/// <summary>French (Canada) text for Kinnect pages, navigation, and sign-in.</summary>
[LocalizePack]
public sealed class LanguagePackFrCA : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "fr-CA";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectStrings.Shell.SearchPeople] = "Rechercher des personnes",
        [KinnectStrings.Shell.MyProfile] = "Mon profil",
        [KinnectStrings.Shell.Home] = "Accueil",
        [KinnectStrings.Shell.FamilyTree] = "Arbre généalogique",
        [KinnectStrings.Shell.Map] = "Carte",
        [KinnectStrings.Shell.Messages] = "Messages",
        [KinnectStrings.Shell.PersonBackups] = "Sauvegardes des personnes",
        [KinnectStrings.Shell.Settings] = "Paramètres",
        [KinnectStrings.Shell.Logs] = "Journaux",
        [KinnectStrings.Shell.Jobs] = "Tâches",
        [KinnectStrings.Shell.Users] = "Utilisateurs",
        [KinnectStrings.Shell.Admin] = "Administration",
        [KinnectStrings.Common.Loading] = "Chargement…",
        [KinnectStrings.Common.Save] = "Enregistrer",
        [KinnectStrings.Common.Cancel] = "Annuler",
        [KinnectStrings.Common.Edit] = "Modifier",
        [KinnectStrings.Common.Delete] = "Supprimer",
        [KinnectStrings.Common.Close] = "Fermer",
        [KinnectStrings.Common.Copy] = "Copier",
        [KinnectStrings.Common.Post] = "Publier",
        [KinnectStrings.Common.Name] = "Nom",
        [KinnectStrings.Common.Email] = "Courriel",
        [KinnectStrings.Common.Year] = "Année",
        [KinnectStrings.Common.Month] = "Mois",
        [KinnectStrings.Common.Day] = "Jour",
        [KinnectStrings.Common.Title] = "Titre",
        [KinnectStrings.Common.Description] = "Description",
        [KinnectStrings.Common.Place] = "Lieu",
        [KinnectStrings.Common.Tags] = "Étiquettes",
        [KinnectStrings.Common.Male] = "Homme",
        [KinnectStrings.Common.Female] = "Femme",
        [KinnectStrings.Common.Unknown] = "Inconnu",
        [KinnectStrings.Common.Sex] = "Sexe",
        [KinnectStrings.Common.GivenNames] = "Prénoms",
        [KinnectStrings.Common.FamilyName] = "Nom de famille",
        [KinnectStrings.Common.DateUnknown] = "Date inconnue",
        [KinnectStrings.Common.NoMatches] = "Aucun résultat.",
        [KinnectStrings.Common.Actions] = "Actions",
        [KinnectStrings.Common.Upload] = "Téléverser",
        [KinnectStrings.Common.Photo] = "Photo",
        [KinnectStrings.Common.Video] = "Vidéo",
        [KinnectStrings.Common.Document] = "Document",
        [KinnectStrings.Common.People] = "Personnes",
        [KinnectStrings.Common.Events] = "Événements",
        [KinnectStrings.Common.Photos] = "Photos",
        [KinnectStrings.Common.Videos] = "Vidéos",
        [KinnectStrings.Common.Documents] = "Documents",
        [KinnectStrings.Common.Notes] = "Notes",
        [KinnectStrings.Common.Contacts] = "Contacts",
        [KinnectStrings.Home.Title] = "Accueil",
        [KinnectStrings.Home.NotLinked] = "Votre compte n'est pas encore lié à une personne.",
        [KinnectStrings.Home.GetStarted] = "Commencer",
        [KinnectStrings.Home.LoadingFeed] = "Chargement du fil…",
        [KinnectStrings.Home.SharePlaceholder] = "Partagez quelque chose avec la famille",
        [KinnectStrings.Home.EmptyTitle] = "Rien ici pour le moment",
        [KinnectStrings.Home.EmptyDescription] = "Les publications, photos et vidéos de la famille apparaîtront ici.",
        [KinnectStrings.People.Title] = "Personnes",
        [KinnectStrings.People.Searching] = "Recherche…",
        [KinnectStrings.People.NoOneMatches] = "Personne ne correspond",
        [KinnectStrings.People.TryDifferentName] = "Essayez un autre nom.",
        [KinnectStrings.People.Deceased] = "décédé",
        [KinnectStrings.Tree.Title] = "Arbre généalogique",
        [KinnectStrings.Tree.People] = "Personnes",
        [KinnectStrings.Tree.ExportGedcom] = "Exporter GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Me trouver",
        [KinnectStrings.Tree.Loading] = "Chargement de la famille…",
        [KinnectStrings.Tree.ViewProfile] = "Voir le profil",
        [KinnectStrings.Tree.NotLinked] = "Lié à personne",
        [KinnectStrings.Map.Title] = "Carte",
        [KinnectStrings.Map.EmptyTitle] = "Aucun lieu pour le moment",
        [KinnectStrings.Map.EmptyDescription] = "Ajoutez un lieu sur un profil et il apparaîtra ici.",
        [KinnectStrings.Map.EventTitle] = "Carte des événements",
        [KinnectStrings.Map.EventDescription] = "Les événements datés sont reliés du plus ancien au plus récent.",
        [KinnectStrings.Map.NoEventPlaces] = "Aucun lieu d'événement",
        [KinnectStrings.Map.EventsNeedLocation] = "Les événements avec un lieu apparaîtront sur cette carte.",
        [KinnectStrings.Map.WithoutLocation] = "{0} sans lieu",
        [KinnectStrings.Map.EventsSuffix] = "{0} — événements",
        [KinnectStrings.Map.PhotoTitle] = "Carte des photos",
        [KinnectStrings.Map.NoPhotoPlaces] = "Aucun lieu de photo",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Les photos avec des coordonnées apparaîtront sur cette carte.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — photos",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 photo n'a pas de lieu.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} photos n'ont pas de lieu.",
        [KinnectStrings.Onboarding.Title] = "Bienvenue",
        [KinnectStrings.Onboarding.Welcome] = "Bienvenue sur Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "C'est moi",
        [KinnectStrings.Onboarding.CreateProfile] = "Créer mon profil",
        [KinnectStrings.Onboarding.WhichPerson] = "Quelle personne êtes-vous?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Je suis déjà dans l'arbre",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Cet arbre a été importé, votre compte doit donc correspondre à l'une de ces personnes.",
        [KinnectStrings.Onboarding.SearchByName] = "Rechercher par nom",
        [KinnectStrings.Onboarding.NoOneMatches] = "Personne ne correspond à cette recherche.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Importer un GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Importez votre arbre existant, puis choisissez votre nom. Cela ne peut être fait qu'une seule fois.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 et 7.0 peuvent être un fichier .ged ou .gedcom. Un .zip ou .gdz (GEDZIP) peut inclure les photos à côté. GEDCOM X est accepté en JSON, XML, ou sous forme d'archive zip du document et de ses médias. Un fichier JSON ou XML seul n'inclut pas les images. Un fichier .gdz est une archive zip; renommez-le en .zip si vous voulez l'extraire vous-même.",
        [KinnectStrings.Onboarding.ImportButton] = "Importer GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Résumé de l'importation",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Photos introuvables",
        [KinnectStrings.Onboarding.MediaSkipped] = "Médias ignorés",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Choisissez votre nom dans l'arbre importé.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Saisissez vos prénoms.",
        [KinnectStrings.Onboarding.CannotLink] = "Cette personne ne peut pas être liée.",
        [KinnectStrings.Onboarding.ImportComplete] = "Importation terminée.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Importation terminée. Choisissez votre nom.",
        [KinnectStrings.Profile.Title] = "Profil",
        [KinnectStrings.Profile.NotFound] = "Personne introuvable",
        [KinnectStrings.Profile.ViewOnTree] = "Voir dans l'arbre",
        [KinnectStrings.Profile.EventMap] = "Carte des événements",
        [KinnectStrings.Profile.PhotoMap] = "Carte des photos",
        [KinnectStrings.Profile.About] = "À propos",
        [KinnectStrings.Profile.Posts] = "Publications",
        [KinnectStrings.Profile.Timeline] = "Chronologie",
        [KinnectStrings.Profile.NamePrefix] = "Préfixe",
        [KinnectStrings.Profile.Suffix] = "Suffixe",
        [KinnectStrings.Profile.FamilyNameFirst] = "Le nom de famille vient en premier",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Pour les noms écrits avec le nom de famille en premier, comme Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Surnom",
        [KinnectStrings.Profile.Occupation] = "Profession",
        [KinnectStrings.Profile.Education] = "Études",
        [KinnectStrings.Profile.Religion] = "Religion",
        [KinnectStrings.Profile.Deceased] = "Décédé",
        [KinnectStrings.Profile.Links] = "Liens",
        [KinnectStrings.Profile.UserAccount] = "Compte utilisateur",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Aucun compte non lié.",
        [KinnectStrings.Profile.SelectUser] = "Sélectionner un utilisateur",
        [KinnectStrings.Profile.LinkUser] = "Lier l'utilisateur",
        [KinnectStrings.Profile.ThisIsNotMe] = "Ce n'est pas moi",
        [KinnectStrings.Profile.UnlinkUser] = "Délier l'utilisateur",
        [KinnectStrings.Profile.ProfilePicture] = "Photo de profil",
        [KinnectStrings.Profile.UploadPicture] = "Téléverser une photo",
        [KinnectStrings.Profile.ContactInfo] = "Coordonnées",
        [KinnectStrings.Profile.Location] = "Lieu",
        [KinnectStrings.Profile.AddLink] = "Ajouter un lien",
        [KinnectStrings.Profile.RemoveLink] = "Retirer le lien",
        [KinnectStrings.Profile.AddContact] = "Ajouter un contact",
        [KinnectStrings.Profile.ContactPlaceholder] = "Adresse, numéro ou URL",
        [KinnectStrings.Profile.MoveUp] = "Monter",
        [KinnectStrings.Profile.MoveDown] = "Descendre",
        [KinnectStrings.Profile.RemoveContact] = "Retirer le contact",
        [KinnectStrings.Profile.WritePost] = "Rédiger une publication",
        [KinnectStrings.Profile.EditEvent] = "Modifier l'événement",
        [KinnectStrings.Profile.CopyToRelatives] = "Copier vers les proches",
        [KinnectStrings.Profile.DeleteEvent] = "Supprimer l'événement",
        [KinnectStrings.Profile.AddEvent] = "Ajouter un événement",
        [KinnectStrings.Profile.PlaceSearch] = "Recherche de lieu",
        [KinnectStrings.Profile.SearchMedia] = "Rechercher un titre, une description ou une étiquette",
        [KinnectStrings.Profile.Anyone] = "Tout le monde",
        [KinnectStrings.Profile.LocationFromPhoto] = "Le lieu vient de la photo et reste {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Lieu : {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Appliquer aux proches?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Appliquer aux proches?",
        [KinnectStrings.Profile.AddPhoto] = "Ajouter une photo",
        [KinnectStrings.Profile.UploadPhoto] = "Téléverser une photo",
        [KinnectStrings.Profile.EditPhoto] = "Modifier la photo",
        [KinnectStrings.Profile.CommaSeparated] = "Séparés par des virgules",
        [KinnectStrings.Profile.PhotoPlace] = "Lieu de la photo",
        [KinnectStrings.Profile.LinkedEvents] = "Événements liés",
        [KinnectStrings.Profile.AddVideo] = "Ajouter une vidéo",
        [KinnectStrings.Profile.UploadVideo] = "Téléverser une vidéo",
        [KinnectStrings.Profile.EditVideo] = "Modifier la vidéo",
        [KinnectStrings.Profile.Processing] = "Traitement…",
        [KinnectStrings.Profile.AddDocument] = "Ajouter un document",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Étiquettes, séparées par des virgules",
        [KinnectStrings.Profile.UploadDocument] = "Téléverser un document",
        [KinnectStrings.Profile.EditDocument] = "Modifier le document",
        [KinnectStrings.Profile.KnownAs] = "Connu sous le nom de {0}",
        [KinnectStrings.Profile.ToPerson] = "À {0}",
        [KinnectStrings.Profile.FromPerson] = "De {0}",
        [KinnectStrings.Profile.Parents] = "Parents",
        [KinnectStrings.Profile.NoParents] = "Aucun parent enregistré.",
        [KinnectStrings.Profile.Primary] = "Principal",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Qui peut voir ceci",
        [KinnectStrings.Profile.OpenInTree] = "Ouvrir dans l'arbre généalogique",
        [KinnectStrings.Profile.FamilyMember] = "Membre de la famille",
        [KinnectStrings.Profile.VisibilitySaved] = "Les personnes autorisées à voir ces parents ont été enregistrées.",
        [KinnectStrings.Profile.SpouseRelationships] = "Relations de conjoint",
        [KinnectStrings.Profile.SpouseEditHint] = "Cochez les cases ci-dessous pour noter les fiançailles, le mariage ou le divorce de chaque couple.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Aucun lien de conjoint enregistré.",
        [KinnectStrings.Profile.AddEngagement] = "Ajouter des fiançailles",
        [KinnectStrings.Profile.AddMarriage] = "Ajouter un mariage",
        [KinnectStrings.Profile.AddDivorce] = "Ajouter un divorce",
        [KinnectStrings.Profile.SaveDates] = "Enregistrer les dates",
        [KinnectStrings.Profile.Engaged] = "Fiancé : {0}",
        [KinnectStrings.Profile.Married] = "Marié : {0}",
        [KinnectStrings.Profile.Divorced] = "Divorcé : {0}",
        [KinnectStrings.Profile.Annotate] = "Annoter",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Afficher aussi le nom de famille en premier pour les ancêtres et descendants directs portant le nom de famille « {0} »?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Afficher aussi les prénoms en premier pour les ancêtres et descendants directs portant le nom de famille « {0} »?",
        [KinnectStrings.Profile.Saved] = "Enregistré.",
        [KinnectStrings.Profile.PhotoSaved] = "Photo enregistrée.",
        [KinnectStrings.Profile.VideoSaved] = "Vidéo enregistrée.",
        [KinnectStrings.Profile.DocumentSaved] = "Document enregistré.",
        [KinnectStrings.Profile.PictureSaved] = "Photo enregistrée.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Dates de conjoint enregistrées.",
        [KinnectStrings.Profile.EventSaved] = "Événement enregistré.",
        [KinnectStrings.Profile.EventAdded] = "Événement ajouté.",
        [KinnectStrings.Profile.DeleteNamed] = "Supprimer {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Photo supprimée.",
        [KinnectStrings.Profile.VideoDeleted] = "Vidéo supprimée.",
        [KinnectStrings.Profile.DocumentDeleted] = "Document supprimé.",
        [KinnectStrings.Profile.ThisEvent] = "cet événement",
        [KinnectStrings.Profile.EventDeleted] = "Événement supprimé.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Ces proches ont déjà cet événement.",
        [KinnectStrings.Profile.CopiedToOne] = "Copié vers 1 proche.",
        [KinnectStrings.Profile.CopiedToMany] = "Copié vers {0} proches.",
        [KinnectStrings.Profile.SelectUserToLink] = "Sélectionnez un utilisateur à lier.",
        [KinnectStrings.Profile.AccountLinked] = "Compte lié.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Compte délié. Choisissez la bonne personne.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Compte délié et verrouillé.",
        [KinnectStrings.Profile.Event] = "Événement",
        [KinnectStrings.AdminUsers.Title] = "Utilisateurs",
        [KinnectStrings.AdminUsers.Role] = "Rôle",
        [KinnectStrings.AdminUsers.Person] = "Personne",
        [KinnectStrings.AdminUsers.Unlink] = "Délier",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Aucune personne non liée",
        [KinnectStrings.AdminUsers.SelectPerson] = "Sélectionner une personne",
        [KinnectStrings.AdminUsers.Link] = "Lier",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Liez une personne avant d'approuver",
        [KinnectStrings.AdminUsers.Approve] = "Approuver",
        [KinnectStrings.AdminUsers.Lock] = "Verrouiller",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Sélectionnez une personne à lier.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Compte lié.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Compte délié. Choisissez la bonne personne.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Compte délié et verrouillé.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Liez ce compte à une personne avant de l'approuver.",
        [KinnectStrings.AdminBackups.Title] = "Sauvegardes des personnes",
        [KinnectStrings.AdminBackups.BackUpNow] = "Sauvegarder maintenant",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Aucune sauvegarde pour le moment",
        [KinnectStrings.AdminBackups.EmptyDescription] = "La tâche hebdomadaire en écrit une ici, ou vous pouvez en créer une maintenant.",
        [KinnectStrings.AdminBackups.Restore] = "Restaurer",
        [KinnectStrings.AdminBackups.Written] = "Sauvegarde écrite.",
        [KinnectStrings.AdminBackups.Restored] = "Restauré.",
        [KinnectStrings.AdminBackups.Deleted] = "Sauvegarde supprimée.",
        [KinnectStrings.AdminSettings.Title] = "Paramètres",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect lit ces valeurs dans la base de données. Si une section n'a jamais été enregistrée, les valeurs de appsettings.json ou de l'environnement docker compose sont importées la première fois qu'elles sont nécessaires, puis la base de données prévaut.",
        [KinnectStrings.AdminSettings.Images] = "Images",
        [KinnectStrings.AdminSettings.Documents] = "Documents",
        [KinnectStrings.AdminSettings.Videos] = "Vidéos",
        [KinnectStrings.AdminSettings.Email] = "Courriel",
        [KinnectStrings.AdminSettings.FamilyTree] = "Arbre généalogique",
        [KinnectStrings.AdminSettings.Backups] = "Sauvegardes",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Réduire les photos lors du téléversement",
        [KinnectStrings.AdminSettings.MaxWidth] = "Largeur max. (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Hauteur max. (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Qualité JPEG (1 à 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Largeur de la miniature (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Hauteur de la miniature (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Qualité de la miniature (1 à 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Enregistrer les paramètres d'image",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Extensions de fichier autorisées",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Séparées par des virgules, avec le point initial, par exemple .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Téléversement le plus volumineux (Mo)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Réduire les images téléversées (les fichiers PDF ne sont pas modifiés)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Enregistrer les paramètres de document",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Dossier des outils FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Dossier contenant ffmpeg et ffprobe. Laissez vide pour chercher aux emplacements habituels, puis télécharger une copie.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Compresser les vidéos après leur téléversement",
        [KinnectStrings.AdminSettings.MaximumSize] = "Taille maximale",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Les vidéos déjà dans cette taille restent telles quelles. Une vidéo couchée est redressée et conservée si le nouveau fichier n'est pas beaucoup plus volumineux. Les vidéos plus grandes sont réduites pour tenir, et ce résultat est écarté s'il n'est pas plus petit que l'original.",
        [KinnectStrings.AdminSettings.Crf] = "Qualité (CRF, 0 à 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Plus la valeur est basse, meilleure est la qualité et plus le fichier est volumineux. 18 à 28 est raisonnable.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Débit audio (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Enregistrer les paramètres vidéo",
        [KinnectStrings.AdminSettings.SmtpHost] = "Hôte SMTP",
        [KinnectStrings.AdminSettings.Port] = "Port",
        [KinnectStrings.AdminSettings.UseSsl] = "Utiliser SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Nom d'utilisateur",
        [KinnectStrings.AdminSettings.Password] = "Mot de passe",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Enregistré. Saisissez pour le remplacer.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Supprimer le mot de passe enregistré",
        [KinnectStrings.AdminSettings.FromAddress] = "Adresse d'expédition",
        [KinnectStrings.AdminSettings.FromName] = "Nom d'expédition",
        [KinnectStrings.AdminSettings.PasswordHint] = "Le mot de passe est conservé dans la base de données tel que saisi et n'est plus jamais affiché ici.",
        [KinnectStrings.AdminSettings.EmailOff] = "Le courriel est désactivé tant qu'un hôte et une adresse d'expédition ne sont pas enregistrés.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Enregistrer les paramètres de courriel",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Nombre maximal de générations à afficher (1 à {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "S'applique aux ancêtres et aux descendants. Chaque personne choisit encore son propre nombre jusqu'à cette limite.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Afficher les noms de famille en capitales",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Utilisé sur l'arbre, les profils, les messages et le reste de Kinnect. Les noms restent tels que saisis dans la base de données, et un profil en cours de modification les affiche ainsi.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Ordre des noms par défaut",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Prénoms d'abord",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Nom de famille d'abord",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Utilisé pour les personnes ajoutées après cet enregistrement, y compris une importation GEDCOM. Chaque profil peut encore choisir son propre ordre.",
        [KinnectStrings.AdminSettings.SaveTree] = "Enregistrer les paramètres de l'arbre",
        [KinnectStrings.AdminSettings.KeepCount] = "Sauvegardes de personnes à conserver (0 à 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Les fichiers les plus récents sont conservés. Zéro conserve toutes les sauvegardes. La sauvegarde hebdomadaire, et Sauvegarder maintenant, suppriment les fichiers plus anciens avant d'en écrire une nouvelle.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Enregistrer les paramètres de sauvegarde",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Paramètres d'image enregistrés.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Paramètres de document enregistrés.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Paramètres vidéo enregistrés.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Paramètres de courriel enregistrés.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Paramètres de l'arbre enregistrés.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Paramètres de sauvegarde enregistrés.",
        [KinnectStrings.Export.Title] = "Exporter GEDCOM",
        [KinnectStrings.Export.Hint] = "Les parties cochées sont mises à jour depuis Kinnect. Tout le reste d'un fichier importé est conservé, y compris les étiquettes que Kinnect n'utilise pas.",
        [KinnectStrings.Export.Format] = "Format",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X est une conversion de l'arbre. Les étiquettes que Kinnect n'utilise pas n'y sont pas copiées.",
        [KinnectStrings.Export.NamesAndSex] = "Noms et sexe",
        [KinnectStrings.Export.Families] = "Familles",
        [KinnectStrings.Export.IncludePrivate] = "Inclure les liens parentaux privés",
        [KinnectStrings.Export.IncludePrivateHint] = "Parents que seuls les administrateurs, ou seul l'enfant, peuvent voir. Exclus sauf si vous cochez cette case.",
        [KinnectStrings.Export.GedcomXMedia] = "Les photos, vidéos et documents sont regroupés avec le document GEDCOM X dans un fichier zip.",
        [KinnectStrings.Export.GedzipMedia] = "Les photos, vidéos et documents sont regroupés avec le GEDCOM dans un fichier GEDZIP (.gdz). C'est une archive zip normale. Pour l'ouvrir vous-même, renommez l'extension en .zip et extrayez-la avec n'importe quel outil zip.",
        [KinnectStrings.Export.Start] = "Exporter",
        [KinnectStrings.Export.Ready] = "Le fichier est prêt.",
        [KinnectStrings.Export.Download] = "Télécharger",
        [KinnectStrings.Export.Preparing] = "Préparation de l'exportation…",
        [KinnectStrings.Export.Writing] = "Écriture du fichier…",
        [KinnectStrings.Export.Failed] = "L'exportation GEDCOM a échoué.",
        [KinnectStrings.Upload.Failed] = "Le téléversement a échoué.",
        [KinnectStrings.Upload.SearchPlace] = "Rechercher un lieu",
        [KinnectStrings.Upload.Place] = "Lieu",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Afficher les annotations",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Personnes sur cette photo",
        [KinnectStrings.Lightbox.NobodyTagged] = "Personne n'est encore identifié.",
        [KinnectStrings.Lightbox.RemoveTag] = "Retirer l'étiquette",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Saisir un nom à identifier...",
        [KinnectStrings.Lightbox.Annotations] = "Annotations",
        [KinnectStrings.Lightbox.Rectangle] = "Rectangle",
        [KinnectStrings.Lightbox.Polygon] = "Polygone",
        [KinnectStrings.Lightbox.EditText] = "Modifier le texte",
        [KinnectStrings.Lightbox.DeleteSelected] = "Supprimer la sélection",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Enregistrer les annotations",
        [KinnectStrings.Lightbox.ReadOnly] = "Lecture seule",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Sélectionnez d'abord une annotation.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Annotations enregistrées.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Les annotations n'ont pas été enregistrées. Voulez-vous vraiment fermer l'éditeur?",
        [KinnectStrings.Identity.SignIn] = "Ouvrir une session",
        [KinnectStrings.Identity.SignInHint] = "Utilisez votre compte Kinnect pour continuer.",
        [KinnectStrings.Identity.RememberMe] = "Se souvenir de moi",
        [KinnectStrings.Identity.ForgotPassword] = "Mot de passe oublié?",
        [KinnectStrings.Identity.RegisterNew] = "S'inscrire comme nouvel utilisateur",
        [KinnectStrings.Identity.ResendConfirmation] = "Renvoyer le courriel de confirmation",
        [KinnectStrings.Identity.Locked] = "Ce compte est verrouillé. Si vous venez de vous inscrire, un administrateur doit encore l'approuver.",
        [KinnectStrings.Identity.InvalidLogin] = "Tentative d'ouverture de session non valide.",
        [KinnectStrings.Identity.Password] = "Mot de passe",
        [KinnectStrings.Identity.Register] = "S'inscrire",
        [KinnectStrings.Identity.RegisterHint] = "Après l'inscription, votre compte sera examiné par un administrateur avant que vous puissiez ouvrir une session.",
        [KinnectStrings.Identity.ConfirmPassword] = "Confirmer le mot de passe",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Vous avez déjà un compte? Ouvrez une session",
        [KinnectStrings.Identity.PasswordLength] = "Le {0} doit contenir au moins {2} et au plus {1} caractères.",
        [KinnectStrings.Identity.PasswordMismatch] = "Le mot de passe et la confirmation ne correspondent pas.",
        [KinnectStrings.Identity.EmailInvalid] = "Le champ {0} n'est pas une adresse de courriel valide.",
        [KinnectStrings.Identity.Required] = "Le champ {0} est obligatoire.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Inscription envoyée",
        [KinnectStrings.Identity.RegistrationBody] = "Votre compte a été créé et attend l'approbation d'un administrateur. Un administrateur examinera votre demande et liera votre compte à un dossier de membre de la famille. Vous pourrez ouvrir une session une fois le compte approuvé.",
        [KinnectStrings.Identity.GoToLogin] = "Aller à l'ouverture de session",
        [KinnectStrings.Identity.SignOut] = "Fermer la session",
        [KinnectStrings.Identity.SignOutHint] = "Fermer la session Kinnect et revenir à la page d'ouverture de session.",
        [KinnectStrings.Api.AlreadyLinked] = "Cette personne a déjà un compte lié.",
        [KinnectStrings.Api.EmailRequired] = "L'adresse de courriel est obligatoire.",
        [KinnectStrings.Api.InviteFailed] = "Impossible d'envoyer le courriel d'invitation. Vérifiez les paramètres SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "Le type de fichier '{0}' n'est pas autorisé. Types autorisés : {1}",
        [KinnectStrings.Api.FileTooLarge] = "La taille du fichier dépasse la taille maximale autorisée de {0} Mo.",
        [KinnectStrings.Api.AdminOnlyImport] = "Seul un administrateur peut importer un GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "L'importation GEDCOM n'est disponible qu'une fois, lors de la première configuration.",
        [KinnectStrings.Api.SelectGedcomFile] = "Veuillez sélectionner un fichier GEDCOM à importer.",
        [KinnectStrings.Error.Title] = "Erreur",
        [KinnectStrings.NotFound.Title] = "Introuvable",
        [KinnectStrings.AccessDenied.Title] = "Accès refusé",
        [KinnectStrings.Me.Title] = "Mon profil",
        [KinnectStrings.Messages.Title] = "Messages",
    };
}
