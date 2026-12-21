using Localize;

namespace Kinnect.Services.Localization;

/// <summary>French (Canada) text for service messages, GEDCOM warnings, and emails.</summary>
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
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Impossible de s'ajouter soi-même comme conjoint.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Cette relation de conjoint existe déjà.",
        [KinnectServicesStrings.Person.NotFound] = "Personne introuvable.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Aucun dossier de personne n'est lié à cet utilisateur.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Ce compte utilisateur est déjà lié à une autre personne.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Relation de conjoint introuvable.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Version introuvable.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Impossible de lire les données de version.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Choisissez un type de contact.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Les valeurs de contact peuvent contenir au plus {0} caractères.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Un profil peut avoir au plus {0} contacts.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Donnez un nom au lien.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Les noms de lien peuvent contenir au plus {0} caractères.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Les liens doivent avoir une adresse http ou https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Un profil peut avoir au plus {0} liens.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Le contenu du message est obligatoire.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Destinataire introuvable.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Le nom du salon de clavardage est obligatoire.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Un salon de clavardage portant ce nom existe déjà.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Salon de clavardage introuvable.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Message introuvable.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Utilisateur introuvable.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Fichier de sauvegarde non valide.",
        [KinnectServicesStrings.Backup.Unreadable] = "Impossible de lire ou d'analyser le fichier de sauvegarde.",
        [KinnectServicesStrings.Backup.Unsupported] = "Fichier de sauvegarde non pris en charge ou vide.",
        [KinnectServicesStrings.Backup.NoPeople] = "La sauvegarde ne contient aucune personne.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "La restauration a échoué. Aucune modification n'a été appliquée.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Le nom de fichier est obligatoire.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Nom de fichier non valide.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Fichier de sauvegarde non reconnu.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Chemin non valide.",
        [KinnectServicesStrings.Backup.NotFound] = "Fichier de sauvegarde introuvable.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Ces personnes ne sont pas encore dans Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "L'archive ne contient pas de GEDCOM (.ged ou .gedcom) ni de document GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Le fichier n'a pas pu être lu comme GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "L'importation GEDCOM a échoué : {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0} : le lien de naissance vers la famille {1} a été ignoré. Une personne ne peut avoir qu'un seul couple de parents biologiques.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0} : le lien vers la famille {1} a été ignoré, car la filiation '{2}' n'est pas prise en charge. Seuls naissance, adopté et famille d'accueil le sont.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0} : le lien vers la famille {1} a été ignoré, car cette famille n'est pas dans le fichier.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0} : le lien vers la famille {1} a été ignoré, car elle n'a pas de parents dans le fichier.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0} : le lien {1} vers la famille {2} a été ignoré. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "« {0} » ignoré : les liens vers des pages Web et des adresses de courriel ne sont pas importés.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "« {0} » ignoré : cela désigne un dossier, pas un fichier.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "« {0} » est introuvable dans le fichier zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "« {0} » ignoré : le fichier dépasse {1} Mo.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "« {0} » ignoré : le fichier n'a pas pu être lu.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "Le GEDCOM fait référence à {0} fichier(s) média, mais seul le .ged a été téléversé. Pour les importer, téléversez un .zip ou .gdz contenant le fichier GEDCOM et ses dossiers média.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} autre(s) avertissement(s) média non affiché(s).",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Un couple de parents doit compter une ou deux personnes.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} indique deux fois le même parent.",
        [KinnectServicesStrings.Parents.OwnParent] = "Une personne ne peut pas être son propre parent.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Cela ferait de {0} son propre ancêtre.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} ne peut pas naître avant {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Les parents de {0} ne peuvent pas être datés avant sa naissance.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Cette personne",
        [KinnectServicesStrings.Parents.Hidden] = "Ces parents ne peuvent pas être ajoutés.",
        [KinnectServicesStrings.Parents.ChooseType] = "Choisissez naissance, adopté ou famille d'accueil.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Un couple de parents doit avoir un père, une mère, ou les deux.",
        [KinnectServicesStrings.Parents.PersonGone] = "Cette personne ne fait plus partie de la famille.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Utilisez une date réelle, par exemple 1987, 1987-06 ou 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} a déjà des parents biologiques.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} a déjà ce couple de parents.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Seul un administrateur ou la personne elle-même peut limiter qui voit ces parents.",
        [KinnectServicesStrings.Parents.Gone] = "Ces parents ne sont plus là.",
        [KinnectServicesStrings.Event.NotFound] = "Événement introuvable.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} ne peut être ajouté qu'une seule fois.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Choisissez au moins un proche.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} appartient à une seule personne et ne peut pas être copié.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Choisissez un conjoint, un parent, un frère ou une sœur, ou un enfant.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Ce type d'événement n'est pas enregistré sur la chronologie.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Auteur introuvable.",
        [KinnectServicesStrings.Post.NotFound] = "Publication introuvable.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Valeur non valide.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Autorisez au moins une extension de fichier.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' n'est pas une taille vidéo connue de FFmpeg. Essayez Hd720 ou Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Ce n'est pas une adresse de courriel valide.",
        [KinnectServicesStrings.Video.NotFound] = "Vidéo introuvable.",
        [KinnectServicesStrings.Video.FileOpen] = "Le fichier vidéo est encore ouvert dans un autre programme, il n'a donc pas pu être supprimé.",
        [KinnectServicesStrings.Photo.NotFound] = "Photo introuvable.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Impossible de charger la photo créée.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Cette photo contient des coordonnées GPS issues de l'EXIF ; la modification du lieu n'est pas autorisée.",
        [KinnectServicesStrings.Document.NotFound] = "Document introuvable.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Vous avez été mentionné sur Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Vous avez un message non lu sur Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Vous avez {0} messages non lus sur Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Vous avez été mentionné sur Kinnect ({0} message{1} à lire).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Vous avez {0} message{1} à lire en attente sur Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = "s",
        [KinnectServicesStrings.Email.Body] = "Bonjour {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nOuvrez une session pour lire et répondre.\r\n\r\n— L'équipe Kinnect",
    };
}
