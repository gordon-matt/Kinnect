using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Portuguese (Brazil) text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackPtBR : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "pt-BR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "Não é possível adicionar a si mesmo como cônjuge.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "O relacionamento de cônjuge já existe.",
        [KinnectServicesStrings.Person.NotFound] = "Pessoa não encontrada.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Nenhum registro de pessoa vinculado a este usuário.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Esta conta de usuário já está vinculada a outra pessoa.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Relacionamento de cônjuge não encontrado.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Versão não encontrada.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "Falha ao ler os dados da versão.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Escolha um tipo de contato.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Os valores de contato podem ter no máximo {0} caracteres.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Um perfil pode ter no máximo {0} contatos.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Dê um nome à ligação.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Os nomes de ligação podem ter no máximo {0} caracteres.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "As ligações precisam de um endereço http ou https.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Um perfil pode ter no máximo {0} ligações.",
        [KinnectServicesStrings.Chat.MessageRequired] = "O conteúdo da mensagem é obrigatório.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Usuário destinatário não encontrado.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "O nome da sala é obrigatório.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Já existe uma sala com esse nome.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Sala não encontrada.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Mensagem não encontrada.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Usuário não encontrado.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Arquivo de backup inválido.",
        [KinnectServicesStrings.Backup.Unreadable] = "Não foi possível ler ou interpretar o arquivo de backup.",
        [KinnectServicesStrings.Backup.Unsupported] = "Arquivo de backup vazio ou sem suporte.",
        [KinnectServicesStrings.Backup.NoPeople] = "O backup não contém pessoas.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "A restauração falhou. Nenhuma alteração foi aplicada.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "O nome do arquivo é obrigatório.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Nome de arquivo inválido.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Não é um arquivo de backup reconhecido.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Caminho inválido.",
        [KinnectServicesStrings.Backup.NotFound] = "Arquivo de backup não encontrado.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Essas pessoas ainda não estão no Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "O arquivo compactado não contém um GEDCOM (.ged ou .gedcom) nem um documento GEDCOM X.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "O arquivo não pôde ser lido como GEDCOM.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "A importação GEDCOM falhou: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: o vínculo de nascimento com a família {1} foi ignorado. Uma pessoa só pode ter um conjunto de pais biológicos.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: o vínculo com a família {1} foi ignorado porque o parentesco '{2}' não é suportado. Somente nascimento, adotado e acolhimento são aceitos.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: o vínculo com a família {1} foi ignorado porque essa família não está no arquivo.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: o vínculo com a família {1} foi ignorado porque ela não tem pais no arquivo.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: o vínculo {1} com a família {2} foi ignorado. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "Ignorado \"{0}\": ligações para páginas da web e endereços de e-mail não são importados.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "Ignorado \"{0}\": indica uma pasta, não um arquivo.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" não foi encontrado no arquivo zip.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "Ignorado \"{0}\": o arquivo é maior que {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "Ignorado \"{0}\": o arquivo não pôde ser lido.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "O GEDCOM faz referência a {0} arquivo(s) de mídia, mas somente o .ged foi enviado. Para importá-los, envie um .zip ou .gdz contendo o arquivo GEDCOM e suas pastas de mídia.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} outro(s) aviso(s) de mídia não exibido(s).",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Um conjunto de pais precisa de uma ou duas pessoas.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} lista o mesmo pai ou mãe duas vezes.",
        [KinnectServicesStrings.Parents.OwnParent] = "Uma pessoa não pode ser pai ou mãe de si mesma.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Isso tornaria {0} ancestral de si mesmo.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} não pode nascer antes de {1}.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "Os pais de {0} não podem ser datados antes do nascimento.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Essa pessoa",
        [KinnectServicesStrings.Parents.Hidden] = "Esses pais não podem ser adicionados.",
        [KinnectServicesStrings.Parents.ChooseType] = "Escolha nascimento, adotado ou acolhimento.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Um conjunto de pais precisa de um pai, uma mãe ou ambos.",
        [KinnectServicesStrings.Parents.PersonGone] = "Essa pessoa não está mais na família.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Use uma data real, como 1987, 1987-06 ou 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} já tem pais biológicos.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} já tem esse conjunto de pais.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Somente um administrador ou a própria pessoa pode limitar quem vê esses pais.",
        [KinnectServicesStrings.Parents.Gone] = "Esses pais não estão mais lá.",
        [KinnectServicesStrings.Event.NotFound] = "Evento não encontrado.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} só pode ser adicionado uma vez.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Escolha pelo menos um parente.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} pertence a uma única pessoa e não pode ser copiado.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Escolha um cônjuge, um pai ou mãe, um irmão ou um filho.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Este tipo de evento não é armazenado na linha do tempo.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Autor não encontrado.",
        [KinnectServicesStrings.Post.NotFound] = "Publicação não encontrada.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Valor inválido.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Permita pelo menos uma extensão de arquivo.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' não é um tamanho de vídeo que o FFmpeg reconheça. Tente Hd720 ou Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Esse não é um endereço de e-mail válido.",
        [KinnectServicesStrings.Video.NotFound] = "Vídeo não encontrado.",
        [KinnectServicesStrings.Video.FileOpen] = "O arquivo de vídeo ainda está aberto em outro programa, por isso não pôde ser removido.",
        [KinnectServicesStrings.Photo.NotFound] = "Foto não encontrada.",
        [KinnectServicesStrings.Photo.LoadFailed] = "Falha ao carregar a foto criada.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Esta foto tem coordenadas GPS do EXIF e não é permitido editar o local.",
        [KinnectServicesStrings.Document.NotFound] = "Documento não encontrado.",
        [KinnectServicesStrings.Email.MentionedSubject] = "Você foi mencionado no Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Você tem um recado não lido no Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Você tem {0} recados não lidos no Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Você foi mencionado no Kinnect ({0} recado{1} por ler).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Você tem {0} recado{1} por ler esperando por você no Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = "s",
        [KinnectServicesStrings.Email.Body] = "Olá {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nEntre para ler e responder.\r\n\r\n— A equipe Kinnect",
    };
}
