using Localize;

namespace Kinnect.Localization;

/// <summary>Spanish (Mexico) text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Buscar personas",
        [KinnectStrings.Shell.MyProfile] = "Mi perfil",
        [KinnectStrings.Shell.Home] = "Inicio",
        [KinnectStrings.Shell.FamilyTree] = "Árbol familiar",
        [KinnectStrings.Shell.Map] = "Mapa",
        [KinnectStrings.Shell.Messages] = "Mensajes",
        [KinnectStrings.Shell.PersonBackups] = "Respaldos de personas",
        [KinnectStrings.Shell.Settings] = "Configuración",
        [KinnectStrings.Shell.Logs] = "Registros",
        [KinnectStrings.Shell.Jobs] = "Tareas",
        [KinnectStrings.Shell.Users] = "Usuarios",
        [KinnectStrings.Shell.Admin] = "Administración",
        [KinnectStrings.Common.Loading] = "Cargando…",
        [KinnectStrings.Common.Save] = "Guardar",
        [KinnectStrings.Common.Cancel] = "Cancelar",
        [KinnectStrings.Common.Edit] = "Editar",
        [KinnectStrings.Common.Delete] = "Eliminar",
        [KinnectStrings.Common.Close] = "Cerrar",
        [KinnectStrings.Common.Copy] = "Copiar",
        [KinnectStrings.Common.Post] = "Publicar",
        [KinnectStrings.Common.Name] = "Nombre",
        [KinnectStrings.Common.Email] = "Correo",
        [KinnectStrings.Common.Year] = "Año",
        [KinnectStrings.Common.Month] = "Mes",
        [KinnectStrings.Common.Day] = "Día",
        [KinnectStrings.Common.Title] = "Título",
        [KinnectStrings.Common.Description] = "Descripción",
        [KinnectStrings.Common.Place] = "Lugar",
        [KinnectStrings.Common.Tags] = "Etiquetas",
        [KinnectStrings.Common.Male] = "Hombre",
        [KinnectStrings.Common.Female] = "Mujer",
        [KinnectStrings.Common.Unknown] = "Desconocido",
        [KinnectStrings.Common.Sex] = "Sexo",
        [KinnectStrings.Common.GivenNames] = "Nombres",
        [KinnectStrings.Common.FamilyName] = "Apellido",
        [KinnectStrings.Common.DateUnknown] = "Fecha desconocida",
        [KinnectStrings.Common.NoMatches] = "No hay coincidencias.",
        [KinnectStrings.Common.Actions] = "Acciones",
        [KinnectStrings.Common.Upload] = "Cargar",
        [KinnectStrings.Common.Photo] = "Foto",
        [KinnectStrings.Common.Video] = "Video",
        [KinnectStrings.Common.Document] = "Documento",
        [KinnectStrings.Common.People] = "Personas",
        [KinnectStrings.Common.Events] = "Eventos",
        [KinnectStrings.Common.Photos] = "Fotos",
        [KinnectStrings.Common.Videos] = "Videos",
        [KinnectStrings.Common.Documents] = "Documentos",
        [KinnectStrings.Common.Notes] = "Notas",
        [KinnectStrings.Common.Contacts] = "Contactos",
        [KinnectStrings.Home.Title] = "Inicio",
        [KinnectStrings.Home.NotLinked] = "Tu cuenta aún no está vinculada a una persona.",
        [KinnectStrings.Home.GetStarted] = "Comenzar",
        [KinnectStrings.Home.LoadingFeed] = "Cargando el muro…",
        [KinnectStrings.Home.SharePlaceholder] = "Comparte algo con la familia",
        [KinnectStrings.Home.EmptyTitle] = "Aún no hay nada aquí",
        [KinnectStrings.Home.EmptyDescription] = "Las publicaciones, fotos y videos de la familia aparecerán aquí.",
        [KinnectStrings.People.Title] = "Personas",
        [KinnectStrings.People.Searching] = "Buscando…",
        [KinnectStrings.People.NoOneMatches] = "Nadie coincide",
        [KinnectStrings.People.TryDifferentName] = "Prueba con otro nombre.",
        [KinnectStrings.People.Deceased] = "fallecido",
        [KinnectStrings.Tree.Title] = "Árbol familiar",
        [KinnectStrings.Tree.People] = "Personas",
        [KinnectStrings.Tree.ExportGedcom] = "Exportar GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Encontrarme",
        [KinnectStrings.Tree.Loading] = "Cargando la familia…",
        [KinnectStrings.Tree.ViewProfile] = "Ver perfil",
        [KinnectStrings.Tree.NotLinked] = "No vinculado a nadie",
        [KinnectStrings.Map.Title] = "Mapa",
        [KinnectStrings.Map.EmptyTitle] = "Aún no hay lugares",
        [KinnectStrings.Map.EmptyDescription] = "Agrega una ubicación en un perfil y aparecerá aquí.",
        [KinnectStrings.Map.EventTitle] = "Mapa de eventos",
        [KinnectStrings.Map.EventDescription] = "Los eventos con fecha se conectan del más antiguo al más reciente.",
        [KinnectStrings.Map.NoEventPlaces] = "No hay lugares de eventos",
        [KinnectStrings.Map.EventsNeedLocation] = "Los eventos con ubicación aparecerán en este mapa.",
        [KinnectStrings.Map.WithoutLocation] = "{0} sin ubicación",
        [KinnectStrings.Map.EventsSuffix] = "{0} — eventos",
        [KinnectStrings.Map.PhotoTitle] = "Mapa de fotos",
        [KinnectStrings.Map.NoPhotoPlaces] = "No hay lugares de fotos",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Las fotos con coordenadas aparecerán en este mapa.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — fotos",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 foto no tiene ubicación.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} fotos no tienen ubicación.",
        [KinnectStrings.Onboarding.Title] = "Bienvenida",
        [KinnectStrings.Onboarding.Welcome] = "Bienvenido a Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Esta persona soy yo",
        [KinnectStrings.Onboarding.CreateProfile] = "Crear mi perfil",
        [KinnectStrings.Onboarding.WhichPerson] = "¿Qué persona eres?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Ya estoy en el árbol",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Este árbol se importó, así que tu cuenta tiene que ser una de estas personas.",
        [KinnectStrings.Onboarding.SearchByName] = "Buscar por nombre",
        [KinnectStrings.Onboarding.NoOneMatches] = "Nadie coincide con esa búsqueda.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Importar un GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Importa tu árbol existente y luego elige tu nombre. Esto solo se puede hacer una vez.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 y 7.0 pueden ser un archivo .ged o .gedcom. Un .zip o .gdz (GEDZIP) puede incluir las fotos junto a él. GEDCOM X se acepta como JSON, XML o un zip del documento y sus medios. Un archivo JSON o XML por sí solo no incluye las imágenes. Un archivo .gdz es un archivo zip; cámbiale la extensión a .zip si quieres extraerlo tú mismo.",
        [KinnectStrings.Onboarding.ImportButton] = "Importar GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Resumen de la importación",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Fotos no encontradas",
        [KinnectStrings.Onboarding.MediaSkipped] = "Medios omitidos",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Elige tu nombre en el árbol importado.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Escribe tus nombres.",
        [KinnectStrings.Onboarding.CannotLink] = "Esa persona no se puede vincular.",
        [KinnectStrings.Onboarding.ImportComplete] = "Importación completada.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Importación completada. Elige tu nombre.",
        [KinnectStrings.Profile.Title] = "Perfil",
        [KinnectStrings.Profile.NotFound] = "Persona no encontrada",
        [KinnectStrings.Profile.ViewOnTree] = "Ver en el árbol",
        [KinnectStrings.Profile.EventMap] = "Mapa de eventos",
        [KinnectStrings.Profile.PhotoMap] = "Mapa de fotos",
        [KinnectStrings.Profile.About] = "Acerca de",
        [KinnectStrings.Profile.Posts] = "Publicaciones",
        [KinnectStrings.Profile.Timeline] = "Cronología",
        [KinnectStrings.Profile.NamePrefix] = "Prefijo",
        [KinnectStrings.Profile.Suffix] = "Sufijo",
        [KinnectStrings.Profile.FamilyNameFirst] = "El apellido va primero",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Para nombres escritos con el apellido primero, como Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Apodo",
        [KinnectStrings.Profile.Occupation] = "Ocupación",
        [KinnectStrings.Profile.Education] = "Educación",
        [KinnectStrings.Profile.Religion] = "Religión",
        [KinnectStrings.Profile.Deceased] = "Fallecido",
        [KinnectStrings.Profile.Links] = "Enlaces",
        [KinnectStrings.Profile.UserAccount] = "Cuenta de usuario",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "No hay cuentas sin vincular.",
        [KinnectStrings.Profile.SelectUser] = "Seleccionar un usuario",
        [KinnectStrings.Profile.LinkUser] = "Vincular usuario",
        [KinnectStrings.Profile.ThisIsNotMe] = "Esta persona no soy yo",
        [KinnectStrings.Profile.UnlinkUser] = "Desvincular usuario",
        [KinnectStrings.Profile.ProfilePicture] = "Foto de perfil",
        [KinnectStrings.Profile.UploadPicture] = "Cargar foto",
        [KinnectStrings.Profile.ContactInfo] = "Datos de contacto",
        [KinnectStrings.Profile.Location] = "Ubicación",
        [KinnectStrings.Profile.AddLink] = "Agregar enlace",
        [KinnectStrings.Profile.RemoveLink] = "Quitar enlace",
        [KinnectStrings.Profile.AddContact] = "Agregar contacto",
        [KinnectStrings.Profile.ContactPlaceholder] = "Dirección, número o URL",
        [KinnectStrings.Profile.MoveUp] = "Mover arriba",
        [KinnectStrings.Profile.MoveDown] = "Mover abajo",
        [KinnectStrings.Profile.RemoveContact] = "Quitar contacto",
        [KinnectStrings.Profile.WritePost] = "Escribir una publicación",
        [KinnectStrings.Profile.EditEvent] = "Editar evento",
        [KinnectStrings.Profile.CopyToRelatives] = "Copiar a familiares",
        [KinnectStrings.Profile.DeleteEvent] = "Eliminar evento",
        [KinnectStrings.Profile.AddEvent] = "Agregar evento",
        [KinnectStrings.Profile.PlaceSearch] = "Búsqueda de lugar",
        [KinnectStrings.Profile.SearchMedia] = "Buscar título, descripción o etiqueta",
        [KinnectStrings.Profile.Anyone] = "Cualquiera",
        [KinnectStrings.Profile.LocationFromPhoto] = "La ubicación proviene de la foto y permanece como {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Ubicación: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "¿Aplicar a familiares?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "¿Aplicar a familiares?",
        [KinnectStrings.Profile.AddPhoto] = "Agregar foto",
        [KinnectStrings.Profile.UploadPhoto] = "Cargar foto",
        [KinnectStrings.Profile.EditPhoto] = "Editar foto",
        [KinnectStrings.Profile.CommaSeparated] = "Separados por comas",
        [KinnectStrings.Profile.PhotoPlace] = "Lugar de la foto",
        [KinnectStrings.Profile.LinkedEvents] = "Eventos vinculados",
        [KinnectStrings.Profile.AddVideo] = "Agregar video",
        [KinnectStrings.Profile.UploadVideo] = "Cargar video",
        [KinnectStrings.Profile.EditVideo] = "Editar video",
        [KinnectStrings.Profile.Processing] = "Procesando…",
        [KinnectStrings.Profile.AddDocument] = "Agregar documento",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Etiquetas, separadas por comas",
        [KinnectStrings.Profile.UploadDocument] = "Cargar documento",
        [KinnectStrings.Profile.EditDocument] = "Editar documento",
        [KinnectStrings.Profile.KnownAs] = "Conocido como {0}",
        [KinnectStrings.Profile.ToPerson] = "Para {0}",
        [KinnectStrings.Profile.FromPerson] = "De {0}",
        [KinnectStrings.Profile.Parents] = "Padres",
        [KinnectStrings.Profile.NoParents] = "No hay padres registrados.",
        [KinnectStrings.Profile.Primary] = "Principal",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Quién puede ver esto",
        [KinnectStrings.Profile.OpenInTree] = "Abrir en el árbol familiar",
        [KinnectStrings.Profile.FamilyMember] = "Miembro de la familia",
        [KinnectStrings.Profile.VisibilitySaved] = "Se guardó quién puede ver a estos padres.",
        [KinnectStrings.Profile.SpouseRelationships] = "Relaciones de cónyuge",
        [KinnectStrings.Profile.SpouseEditHint] = "Marca las casillas siguientes para registrar el compromiso, el matrimonio o el divorcio de cada pareja.",
        [KinnectStrings.Profile.NoSpouseLinks] = "No hay vínculos de cónyuge registrados.",
        [KinnectStrings.Profile.AddEngagement] = "Agregar compromiso",
        [KinnectStrings.Profile.AddMarriage] = "Agregar matrimonio",
        [KinnectStrings.Profile.AddDivorce] = "Agregar divorcio",
        [KinnectStrings.Profile.SaveDates] = "Guardar fechas",
        [KinnectStrings.Profile.Engaged] = "Comprometido: {0}",
        [KinnectStrings.Profile.Married] = "Casado: {0}",
        [KinnectStrings.Profile.Divorced] = "Divorciado: {0}",
        [KinnectStrings.Profile.Annotate] = "Anotar",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "¿Mostrar también el apellido primero para los antepasados y descendientes directos con el apellido '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "¿Mostrar también los nombres primero para los antepasados y descendientes directos con el apellido '{0}'?",
        [KinnectStrings.Profile.Saved] = "Guardado.",
        [KinnectStrings.Profile.PhotoSaved] = "Foto guardada.",
        [KinnectStrings.Profile.VideoSaved] = "Video guardado.",
        [KinnectStrings.Profile.DocumentSaved] = "Documento guardado.",
        [KinnectStrings.Profile.PictureSaved] = "Foto guardada.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Fechas de cónyuge guardadas.",
        [KinnectStrings.Profile.EventSaved] = "Evento guardado.",
        [KinnectStrings.Profile.EventAdded] = "Evento agregado.",
        [KinnectStrings.Profile.DeleteNamed] = "¿Eliminar {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Foto eliminada.",
        [KinnectStrings.Profile.VideoDeleted] = "Video eliminado.",
        [KinnectStrings.Profile.DocumentDeleted] = "Documento eliminado.",
        [KinnectStrings.Profile.ThisEvent] = "este evento",
        [KinnectStrings.Profile.EventDeleted] = "Evento eliminado.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Esos familiares ya tienen este evento.",
        [KinnectStrings.Profile.CopiedToOne] = "Copiado a 1 familiar.",
        [KinnectStrings.Profile.CopiedToMany] = "Copiado a {0} familiares.",
        [KinnectStrings.Profile.SelectUserToLink] = "Selecciona un usuario para vincular.",
        [KinnectStrings.Profile.AccountLinked] = "Cuenta vinculada.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Cuenta desvinculada. Elige a la persona correcta.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Cuenta desvinculada y bloqueada.",
        [KinnectStrings.Profile.Event] = "Evento",
        [KinnectStrings.AdminUsers.Title] = "Usuarios",
        [KinnectStrings.AdminUsers.Role] = "Rol",
        [KinnectStrings.AdminUsers.Person] = "Persona",
        [KinnectStrings.AdminUsers.Unlink] = "Desvincular",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "No hay personas sin vincular",
        [KinnectStrings.AdminUsers.SelectPerson] = "Seleccionar una persona",
        [KinnectStrings.AdminUsers.Link] = "Vincular",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Vincula una persona antes de aprobar",
        [KinnectStrings.AdminUsers.Approve] = "Aprobar",
        [KinnectStrings.AdminUsers.Lock] = "Bloquear",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Selecciona una persona para vincular.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Cuenta vinculada.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Cuenta desvinculada. Elige a la persona correcta.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Cuenta desvinculada y bloqueada.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Vincula esta cuenta a una persona antes de aprobarla.",
        [KinnectStrings.AdminBackups.Title] = "Respaldos de personas",
        [KinnectStrings.AdminBackups.BackUpNow] = "Respaldar ahora",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Aún no hay respaldos",
        [KinnectStrings.AdminBackups.EmptyDescription] = "La tarea semanal escribe uno aquí, o puedes crear uno ahora.",
        [KinnectStrings.AdminBackups.Restore] = "Restaurar",
        [KinnectStrings.AdminBackups.Written] = "Respaldo escrito.",
        [KinnectStrings.AdminBackups.Restored] = "Restaurado.",
        [KinnectStrings.AdminBackups.Deleted] = "Respaldo eliminado.",
        [KinnectStrings.AdminSettings.Title] = "Configuración",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect lee estos valores de la base de datos. Si una sección nunca se ha guardado, los valores de appsettings.json o del entorno de docker compose se importan la primera vez que se necesitan, y después prevalece la base de datos.",
        [KinnectStrings.AdminSettings.Images] = "Imágenes",
        [KinnectStrings.AdminSettings.Documents] = "Documentos",
        [KinnectStrings.AdminSettings.Videos] = "Videos",
        [KinnectStrings.AdminSettings.Email] = "Correo",
        [KinnectStrings.AdminSettings.FamilyTree] = "Árbol familiar",
        [KinnectStrings.AdminSettings.Backups] = "Respaldos",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Reducir las fotos al cargarlas",
        [KinnectStrings.AdminSettings.MaxWidth] = "Ancho máximo (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Alto máximo (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Calidad JPEG (1 a 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Ancho de la miniatura (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Alto de la miniatura (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Calidad de la miniatura (1 a 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Guardar configuración de imágenes",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Extensiones de archivo permitidas",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Separadas por comas, con el punto inicial, por ejemplo .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Carga máxima (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Reducir las imágenes cargadas (los archivos PDF no se modifican)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Guardar configuración de documentos",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Carpeta de herramientas FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Carpeta que contiene ffmpeg y ffprobe. Déjala vacía para buscar en los sitios habituales y luego descargar una copia.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Comprimir los videos después de cargarlos",
        [KinnectStrings.AdminSettings.MaximumSize] = "Tamaño máximo",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Los videos que ya caben en este tamaño se dejan como están. Uno de lado se pone de pie y se conserva si el archivo nuevo no es mucho más grande. Los videos más grandes se reducen para caber, y ese resultado se descarta si no es más pequeño que el original.",
        [KinnectStrings.AdminSettings.Crf] = "Calidad (CRF, 0 a 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Un valor más bajo da mejor calidad y un archivo más grande. Entre 18 y 28 es razonable.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Tasa de bits de audio (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Guardar configuración de video",
        [KinnectStrings.AdminSettings.SmtpHost] = "Servidor SMTP",
        [KinnectStrings.AdminSettings.Port] = "Puerto",
        [KinnectStrings.AdminSettings.UseSsl] = "Usar SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Nombre de usuario",
        [KinnectStrings.AdminSettings.Password] = "Contraseña",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Guardada. Escribe para reemplazarla.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Eliminar la contraseña guardada",
        [KinnectStrings.AdminSettings.FromAddress] = "Dirección de remitente",
        [KinnectStrings.AdminSettings.FromName] = "Nombre de remitente",
        [KinnectStrings.AdminSettings.PasswordHint] = "La contraseña se guarda en la base de datos tal como se escribió y nunca se vuelve a mostrar aquí.",
        [KinnectStrings.AdminSettings.EmailOff] = "El correo está desactivado hasta que se guarden un servidor y una dirección de remitente.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Guardar configuración de correo",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Máximo de generaciones a mostrar (1 a {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Se aplica a antepasados y a descendientes. Cada persona sigue eligiendo su propio número hasta este límite.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Mostrar los apellidos en mayúsculas",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Se usa en el árbol, los perfiles, los mensajes y el resto de Kinnect. Los nombres se quedan como se escribieron en la base de datos, y un perfil en edición los muestra así.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Orden de nombres predeterminado",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Nombres primero",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Apellido primero",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Se usa para las personas agregadas después de guardar esto, incluida una importación GEDCOM. Cada perfil puede seguir eligiendo su propio orden.",
        [KinnectStrings.AdminSettings.SaveTree] = "Guardar configuración del árbol",
        [KinnectStrings.AdminSettings.KeepCount] = "Respaldos de personas a conservar (0 a 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Se conservan los archivos más recientes. Cero conserva todos los respaldos. El respaldo semanal, y Respaldar ahora, eliminan los archivos más antiguos antes de escribir uno nuevo.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Guardar configuración de respaldos",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Configuración de imágenes guardada.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Configuración de documentos guardada.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Configuración de video guardada.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Configuración de correo guardada.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Configuración del árbol guardada.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Configuración de respaldos guardada.",
        [KinnectStrings.Export.Title] = "Exportar GEDCOM",
        [KinnectStrings.Export.Hint] = "Las partes marcadas se actualizan desde Kinnect. Todo lo demás de un archivo importado se conserva, incluidas las etiquetas que Kinnect no usa.",
        [KinnectStrings.Export.Format] = "Formato",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X es una conversión del árbol. Las etiquetas que Kinnect no usa no se copian en él.",
        [KinnectStrings.Export.NamesAndSex] = "Nombres y sexo",
        [KinnectStrings.Export.Families] = "Familias",
        [KinnectStrings.Export.IncludePrivate] = "Incluir vínculos parentales privados",
        [KinnectStrings.Export.IncludePrivateHint] = "Padres que solo pueden ver los administradores, o solo el hijo. Se omiten a menos que marques esto.",
        [KinnectStrings.Export.GedcomXMedia] = "Las fotos, los videos y los documentos se empaquetan con el documento GEDCOM X en un archivo zip.",
        [KinnectStrings.Export.GedzipMedia] = "Las fotos, los videos y los documentos se empaquetan con el GEDCOM en un archivo GEDZIP (.gdz). Es un archivo zip normal. Para abrirlo tú mismo, cambia la extensión a .zip y extráelo con cualquier herramienta zip.",
        [KinnectStrings.Export.Start] = "Exportar",
        [KinnectStrings.Export.Ready] = "El archivo está listo.",
        [KinnectStrings.Export.Download] = "Descargar",
        [KinnectStrings.Export.Preparing] = "Preparando la exportación…",
        [KinnectStrings.Export.Writing] = "Escribiendo el archivo…",
        [KinnectStrings.Export.Failed] = "La exportación GEDCOM falló.",
        [KinnectStrings.Upload.Failed] = "La carga falló.",
        [KinnectStrings.Upload.SearchPlace] = "Buscar un lugar",
        [KinnectStrings.Upload.Place] = "Lugar",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Mostrar anotaciones",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Personas en esta foto",
        [KinnectStrings.Lightbox.NobodyTagged] = "Nadie etiquetado todavía.",
        [KinnectStrings.Lightbox.RemoveTag] = "Quitar etiqueta",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Escribe un nombre para etiquetar...",
        [KinnectStrings.Lightbox.Annotations] = "Anotaciones",
        [KinnectStrings.Lightbox.Rectangle] = "Rectángulo",
        [KinnectStrings.Lightbox.Polygon] = "Polígono",
        [KinnectStrings.Lightbox.EditText] = "Editar texto",
        [KinnectStrings.Lightbox.DeleteSelected] = "Eliminar selección",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Guardar anotaciones",
        [KinnectStrings.Lightbox.ReadOnly] = "Solo lectura",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Selecciona primero una anotación.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Anotaciones guardadas.",
        [KinnectStrings.Lightbox.UnsavedClose] = "Las anotaciones no se han guardado. ¿Seguro que quieres cerrar el editor?",
        [KinnectStrings.Identity.SignIn] = "Iniciar sesión",
        [KinnectStrings.Identity.SignInHint] = "Usa tu cuenta de Kinnect para continuar.",
        [KinnectStrings.Identity.RememberMe] = "Recordarme",
        [KinnectStrings.Identity.ForgotPassword] = "¿Olvidaste tu contraseña?",
        [KinnectStrings.Identity.RegisterNew] = "Registrarse como usuario nuevo",
        [KinnectStrings.Identity.ResendConfirmation] = "Reenviar confirmación de correo",
        [KinnectStrings.Identity.Locked] = "Esta cuenta está bloqueada. Si acabas de registrarte, un administrador aún debe aprobarla.",
        [KinnectStrings.Identity.InvalidLogin] = "Intento de inicio de sesión no válido.",
        [KinnectStrings.Identity.Password] = "Contraseña",
        [KinnectStrings.Identity.Register] = "Registrarse",
        [KinnectStrings.Identity.RegisterHint] = "Después de registrarte, un administrador revisará tu cuenta antes de que puedas iniciar sesión.",
        [KinnectStrings.Identity.ConfirmPassword] = "Confirmar contraseña",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "¿Ya tienes una cuenta? Inicia sesión",
        [KinnectStrings.Identity.PasswordLength] = "El {0} debe tener al menos {2} y como máximo {1} caracteres.",
        [KinnectStrings.Identity.PasswordMismatch] = "La contraseña y la confirmación no coinciden.",
        [KinnectStrings.Identity.EmailInvalid] = "El campo {0} no es una dirección de correo válida.",
        [KinnectStrings.Identity.Required] = "El campo {0} es obligatorio.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Registro enviado",
        [KinnectStrings.Identity.RegistrationBody] = "Tu cuenta se creó y está pendiente de aprobación. Un administrador revisará tu solicitud y vinculará tu cuenta a un registro de miembro de la familia. Podrás iniciar sesión cuando se apruebe la cuenta.",
        [KinnectStrings.Identity.GoToLogin] = "Ir al inicio de sesión",
        [KinnectStrings.Identity.SignOut] = "Cerrar sesión",
        [KinnectStrings.Identity.SignOutHint] = "Cerrar sesión en Kinnect y volver a la página de inicio de sesión.",
        [KinnectStrings.Api.AlreadyLinked] = "Esta persona ya tiene una cuenta vinculada.",
        [KinnectStrings.Api.EmailRequired] = "La dirección de correo es obligatoria.",
        [KinnectStrings.Api.InviteFailed] = "No se pudo enviar el correo de invitación. Revisa la configuración SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "El tipo de archivo '{0}' no está permitido. Tipos permitidos: {1}",
        [KinnectStrings.Api.FileTooLarge] = "El tamaño del archivo supera el máximo permitido de {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Solo un administrador puede importar un GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "La importación GEDCOM solo está disponible una vez, durante la configuración inicial.",
        [KinnectStrings.Api.SelectGedcomFile] = "Selecciona un archivo GEDCOM para importar.",
        [KinnectStrings.Error.Title] = "Error",
        [KinnectStrings.NotFound.Title] = "No encontrado",
        [KinnectStrings.AccessDenied.Title] = "Acceso denegado",
        [KinnectStrings.Me.Title] = "Mi perfil",
        [KinnectStrings.Messages.Title] = "Mensajes",
    };
}
