using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Portuguese (Portugal) text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Não é possível adicionar-se a si próprio como cônjuge.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "A relação de cônjuge já existe.",
        [KinnectServicesStrings.Person.NotFound] = "Pessoa não encontrada.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Nenhum registo de pessoa associado a este utilizador.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Esta conta de utilizador já está associada a outra pessoa.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Relação de cônjuge não encontrada.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Versão não encontrada.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Falha ao ler os dados da versão.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Escolha um tipo de contacto.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Os valores de contacto podem ter no máximo {0} caracteres.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Um perfil pode ter no máximo {0} contactos.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Dê um nome à ligação.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Os nomes das ligações podem ter no máximo {0} caracteres.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "As ligações precisam de um endereço http ou https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Um perfil pode ter no máximo {0} ligações.",
        [KinnectServicesStrings.Chat.MessageRequired] = "O conteúdo da mensagem é obrigatório.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Utilizador destinatário não encontrado.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "O nome da sala é obrigatório.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Já existe uma sala com esse nome.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Sala não encontrada.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Mensagem não encontrada.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Utilizador não encontrado.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Ficheiro de cópia de segurança inválido.",
        [KinnectServicesStrings.Backup.Unreadable] = "Não foi possível ler ou interpretar o ficheiro de cópia de segurança.",
        [KinnectServicesStrings.Backup.Unsupported] = "Ficheiro de cópia de segurança vazio ou não suportado.",
        [KinnectServicesStrings.Backup.NoPeople] = "A cópia de segurança não contém pessoas.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "O restauro falhou. Não foi aplicada qualquer alteração.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "O nome do ficheiro é obrigatório.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Nome de ficheiro inválido.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Não é um ficheiro de cópia de segurança reconhecido.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Caminho inválido.",
        [KinnectServicesStrings.Backup.NotFound] = "Ficheiro de cópia de segurança não encontrado.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Essas pessoas ainda não estão no Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "O arquivo não contém um GEDCOM (.ged ou .gedcom) nem um documento GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "O ficheiro não pôde ser lido como GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "A importação GEDCOM falhou: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: a ligação de nascimento à família {1} foi ignorada. Uma pessoa só pode ter um conjunto de pais biológicos.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: a ligação à família {1} foi ignorada porque o parentesco '{2}' não é suportado. Apenas nascimento, adotado e acolhimento são aceites.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: a ligação à família {1} foi ignorada porque essa família não está no ficheiro.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: a ligação à família {1} foi ignorada porque não tem pais no ficheiro.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: a ligação {1} à família {2} foi ignorada. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Ignorado \"{0}\": as ligações para páginas Web e endereços de correio eletrónico não são importadas.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Ignorado \"{0}\": indica uma pasta, não um ficheiro.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" não foi encontrado no ficheiro zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Ignorado \"{0}\": o ficheiro é maior do que {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Ignorado \"{0}\": o ficheiro não pôde ser lido.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "O GEDCOM refere {0} ficheiro(s) de multimédia, mas só o .ged foi carregado. Para os importar, carregue um .zip ou .gdz com o ficheiro GEDCOM e as respetivas pastas de multimédia.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} outro(s) aviso(s) de multimédia não mostrado(s).",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Um conjunto de pais precisa de uma ou duas pessoas.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} indica o mesmo progenitor duas vezes.",
        [KinnectServicesStrings.Parents.OwnParent] = "Uma pessoa não pode ser progenitora de si própria.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Isso tornaria {0} ancestral de si próprio.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} não pode nascer antes de {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Os pais de {0} não podem ser datados antes do nascimento.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Essa pessoa",
        [KinnectServicesStrings.Parents.Hidden] = "Esses pais não podem ser adicionados.",
        [KinnectServicesStrings.Parents.ChooseType] = "Escolha nascimento, adotado ou acolhimento.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Um conjunto de pais precisa de um pai, uma mãe ou ambos.",
        [KinnectServicesStrings.Parents.PersonGone] = "Essa pessoa já não está na família.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Utilize uma data real, como 1987, 1987-06 ou 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} já tem pais biológicos.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} já tem esse conjunto de pais.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Apenas um administrador ou a própria pessoa pode limitar quem vê estes pais.",
        [KinnectServicesStrings.Parents.Gone] = "Esses pais já não estão lá.",
        [KinnectServicesStrings.Event.NotFound] = "Evento não encontrado.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} só pode ser adicionado uma vez.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Escolha pelo menos um familiar.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} pertence a uma única pessoa e não pode ser copiado.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Escolha um cônjuge, um progenitor, um irmão ou um filho.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Este tipo de evento não é guardado na cronologia.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Autor não encontrado.",
        [KinnectServicesStrings.Post.NotFound] = "Publicação não encontrada.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Valor inválido.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Permita pelo menos uma extensão de ficheiro.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' não é um tamanho de vídeo que o FFmpeg reconheça. Experimente Hd720 ou Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Esse não é um endereço de correio eletrónico válido.",
        [KinnectServicesStrings.Video.NotFound] = "Vídeo não encontrado.",
        [KinnectServicesStrings.Video.FileOpen] = "O ficheiro de vídeo ainda está aberto noutro programa, pelo que não pôde ser removido.",
        [KinnectServicesStrings.Photo.NotFound] = "Fotografia não encontrada.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Falha ao carregar a fotografia criada.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Esta fotografia tem coordenadas GPS do EXIF e não é permitido editar o local.",
        [KinnectServicesStrings.Document.NotFound] = "Documento não encontrado.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Foi mencionado no Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Tem um recado por ler no Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Tem {0} recados por ler no Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Foi mencionado no Kinnect ({0} recado{1} por ler).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Tem {0} recado{1} por ler à sua espera no Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = "s",
        [KinnectServicesStrings.Email.Body] = "Olá {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nInicie sessão para ler e responder.\r\n\r\n— A equipa Kinnect",
    };
}
