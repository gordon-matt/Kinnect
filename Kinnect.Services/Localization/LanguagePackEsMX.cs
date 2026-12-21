using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Spanish (Mexico) text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackEsMX : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "es-MX";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "No puedes agregarte a ti mismo como cónyuge.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "La relación de cónyuge ya existe.",
        [KinnectServicesStrings.Person.NotFound] = "Persona no encontrada.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "No hay ningún registro de persona vinculado a este usuario.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Esta cuenta de usuario ya está vinculada a otra persona.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Relación de cónyuge no encontrada.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Versión no encontrada.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "No se pudieron leer los datos de la versión.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Elige un tipo de contacto.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Los valores de contacto pueden tener como máximo {0} caracteres.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Un perfil puede tener como máximo {0} contactos.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Asigna un nombre al enlace.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Los nombres de enlace pueden tener como máximo {0} caracteres.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Los enlaces necesitan una dirección http o https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Un perfil puede tener como máximo {0} enlaces.",
        [KinnectServicesStrings.Chat.MessageRequired] = "El contenido del mensaje es obligatorio.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Usuario destinatario no encontrado.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "El nombre de la sala es obligatorio.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Ya existe una sala con ese nombre.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Sala no encontrada.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Mensaje no encontrado.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Usuario no encontrado.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Archivo de respaldo no válido.",
        [KinnectServicesStrings.Backup.Unreadable] = "No se pudo leer o interpretar el archivo de respaldo.",
        [KinnectServicesStrings.Backup.Unsupported] = "Archivo de respaldo vacío o no compatible.",
        [KinnectServicesStrings.Backup.NoPeople] = "El respaldo no contiene personas.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "La restauración falló. No se aplicó ningún cambio.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "El nombre del archivo es obligatorio.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Nombre de archivo no válido.",
        [KinnectServicesStrings.Backup.NotRecognized] = "No es un archivo de respaldo reconocido.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Ruta no válida.",
        [KinnectServicesStrings.Backup.NotFound] = "Archivo de respaldo no encontrado.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Esas personas aún no están en Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "El archivo no contiene un GEDCOM (.ged o .gedcom) ni un documento GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "El archivo no se pudo leer como GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "La importación GEDCOM falló: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: se omitió el vínculo de nacimiento con la familia {1}. Una persona solo puede tener un conjunto de padres biológicos.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: se omitió el vínculo con la familia {1} porque el parentesco '{2}' no es compatible. Solo lo son nacimiento, adoptado y hogar temporal.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: se omitió el vínculo con la familia {1} porque esa familia no está en el archivo.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: se omitió el vínculo con la familia {1} porque no tiene padres en el archivo.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: se omitió el vínculo {1} con la familia {2}. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Se omitió \"{0}\": no se importan enlaces a páginas web ni direcciones de correo.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Se omitió \"{0}\": nombra una carpeta, no un archivo.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "No se encontró \"{0}\" en el archivo zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Se omitió \"{0}\": el archivo supera {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Se omitió \"{0}\": no se pudo leer el archivo.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "El GEDCOM hace referencia a {0} archivo(s) multimedia, pero solo se cargó el .ged. Para importarlos, carga un .zip o .gdz que contenga el archivo GEDCOM y sus carpetas multimedia.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} aviso(s) multimedia más no mostrado(s).",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Un conjunto de padres necesita una o dos personas.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} indica el mismo padre o madre dos veces.",
        [KinnectServicesStrings.Parents.OwnParent] = "Una persona no puede ser su propio padre o madre.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Eso convertiría a {0} en su propio antepasado.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} no puede nacer antes que {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Los padres de {0} no pueden fecharse antes de su nacimiento.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Esa persona",
        [KinnectServicesStrings.Parents.Hidden] = "Esos padres no se pueden agregar.",
        [KinnectServicesStrings.Parents.ChooseType] = "Elige nacimiento, adoptado u hogar temporal.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Un conjunto de padres necesita un padre, una madre o ambos.",
        [KinnectServicesStrings.Parents.PersonGone] = "Esa persona ya no está en la familia.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Usa una fecha real, como 1987, 1987-06 o 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} ya tiene padres biológicos.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} ya tiene ese conjunto de padres.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Solo un administrador o la propia persona puede limitar quién ve a estos padres.",
        [KinnectServicesStrings.Parents.Gone] = "Esos padres ya no están.",
        [KinnectServicesStrings.Event.NotFound] = "Evento no encontrado.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} solo se puede agregar una vez.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Elige al menos un familiar.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} pertenece a una sola persona y no se puede copiar.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Elige un cónyuge, un padre o madre, un hermano o un hijo.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Este tipo de evento no se guarda en la cronología.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Autor no encontrado.",
        [KinnectServicesStrings.Post.NotFound] = "Publicación no encontrada.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Valor no válido.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Permite al menos una extensión de archivo.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' no es un tamaño de video que FFmpeg conozca. Prueba Hd720 o Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Esa no es una dirección de correo válida.",
        [KinnectServicesStrings.Video.NotFound] = "Video no encontrado.",
        [KinnectServicesStrings.Video.FileOpen] = "El archivo de video sigue abierto en otro programa, así que no se pudo eliminar.",
        [KinnectServicesStrings.Photo.NotFound] = "Foto no encontrada.",
        [KinnectServicesStrings.Photo.LoadFailed] = "No se pudo cargar la foto creada.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Esta foto tiene coordenadas GPS de EXIF y no se permite editar la ubicación.",
        [KinnectServicesStrings.Document.NotFound] = "Documento no encontrado.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Te mencionaron en Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Tienes un mensaje sin leer en Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Tienes {0} mensajes sin leer en Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Te mencionaron en Kinnect ({0} mensaje{1} sin leer).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Tienes {0} mensaje{1} sin leer esperándote en Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = "s",
        [KinnectServicesStrings.Email.Body] = "Hola {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nInicia sesión para leer y responder.\r\n\r\n— El equipo de Kinnect",
    };
}
