using Localize;

namespace Kinnect.Localization;

/// <summary>Portuguese (Brazil) text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Pesquisar pessoas",
        [KinnectStrings.Shell.MyProfile] = "Meu perfil",
        [KinnectStrings.Shell.Home] = "Início",
        [KinnectStrings.Shell.FamilyTree] = "Árvore genealógica",
        [KinnectStrings.Shell.Map] = "Mapa",
        [KinnectStrings.Shell.Messages] = "Mensagens",
        [KinnectStrings.Shell.PersonBackups] = "Backups de pessoas",
        [KinnectStrings.Shell.Settings] = "Configurações",
        [KinnectStrings.Shell.Logs] = "Registros",
        [KinnectStrings.Shell.Jobs] = "Tarefas",
        [KinnectStrings.Shell.Users] = "Usuários",
        [KinnectStrings.Shell.Admin] = "Administração",
        [KinnectStrings.Common.Loading] = "Carregando…",
        [KinnectStrings.Common.Save] = "Salvar",
        [KinnectStrings.Common.Cancel] = "Cancelar",
        [KinnectStrings.Common.Edit] = "Editar",
        [KinnectStrings.Common.Delete] = "Excluir",
        [KinnectStrings.Common.Close] = "Fechar",
        [KinnectStrings.Common.Copy] = "Copiar",
        [KinnectStrings.Common.Post] = "Publicar",
        [KinnectStrings.Common.Name] = "Nome",
        [KinnectStrings.Common.Email] = "E-mail",
        [KinnectStrings.Common.Year] = "Ano",
        [KinnectStrings.Common.Month] = "Mês",
        [KinnectStrings.Common.Day] = "Dia",
        [KinnectStrings.Common.Title] = "Título",
        [KinnectStrings.Common.Description] = "Descrição",
        [KinnectStrings.Common.Place] = "Local",
        [KinnectStrings.Common.Tags] = "Etiquetas",
        [KinnectStrings.Common.Male] = "Masculino",
        [KinnectStrings.Common.Female] = "Feminino",
        [KinnectStrings.Common.Unknown] = "Desconhecido",
        [KinnectStrings.Common.Sex] = "Sexo",
        [KinnectStrings.Common.GivenNames] = "Nomes",
        [KinnectStrings.Common.FamilyName] = "Sobrenome",
        [KinnectStrings.Common.DateUnknown] = "Data desconhecida",
        [KinnectStrings.Common.NoMatches] = "Nenhuma correspondência.",
        [KinnectStrings.Common.Actions] = "Ações",
        [KinnectStrings.Common.Upload] = "Enviar",
        [KinnectStrings.Common.Photo] = "Foto",
        [KinnectStrings.Common.Video] = "Vídeo",
        [KinnectStrings.Common.Document] = "Documento",
        [KinnectStrings.Common.People] = "Pessoas",
        [KinnectStrings.Common.Events] = "Eventos",
        [KinnectStrings.Common.Photos] = "Fotos",
        [KinnectStrings.Common.Videos] = "Vídeos",
        [KinnectStrings.Common.Documents] = "Documentos",
        [KinnectStrings.Common.Notes] = "Notas",
        [KinnectStrings.Common.Contacts] = "Contatos",
        [KinnectStrings.Home.Title] = "Início",
        [KinnectStrings.Home.NotLinked] = "Sua conta ainda não está vinculada a uma pessoa.",
        [KinnectStrings.Home.GetStarted] = "Começar",
        [KinnectStrings.Home.LoadingFeed] = "Carregando o mural…",
        [KinnectStrings.Home.SharePlaceholder] = "Compartilhe algo com a família",
        [KinnectStrings.Home.EmptyTitle] = "Ainda não há nada aqui",
        [KinnectStrings.Home.EmptyDescription] = "Publicações, fotos e vídeos da família aparecerão aqui.",
        [KinnectStrings.People.Title] = "Pessoas",
        [KinnectStrings.People.Searching] = "Pesquisando…",
        [KinnectStrings.People.NoOneMatches] = "Ninguém corresponde",
        [KinnectStrings.People.TryDifferentName] = "Tente um nome diferente.",
        [KinnectStrings.People.Deceased] = "falecido",
        [KinnectStrings.Tree.Title] = "Árvore genealógica",
        [KinnectStrings.Tree.People] = "Pessoas",
        [KinnectStrings.Tree.ExportGedcom] = "Exportar GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Encontrar-me",
        [KinnectStrings.Tree.Loading] = "Carregando a família…",
        [KinnectStrings.Tree.ViewProfile] = "Ver perfil",
        [KinnectStrings.Tree.NotLinked] = "Não vinculado a ninguém",
        [KinnectStrings.Map.Title] = "Mapa",
        [KinnectStrings.Map.EmptyTitle] = "Ainda não há locais",
        [KinnectStrings.Map.EmptyDescription] = "Adicione um local em um perfil e ele aparecerá aqui.",
        [KinnectStrings.Map.EventTitle] = "Mapa de eventos",
        [KinnectStrings.Map.EventDescription] = "Eventos com data são conectados do mais antigo ao mais recente.",
        [KinnectStrings.Map.NoEventPlaces] = "Nenhum local de evento",
        [KinnectStrings.Map.EventsNeedLocation] = "Eventos com um local aparecerão neste mapa.",
        [KinnectStrings.Map.WithoutLocation] = "{0} sem local",
        [KinnectStrings.Map.EventsSuffix] = "{0} — eventos",
        [KinnectStrings.Map.PhotoTitle] = "Mapa de fotos",
        [KinnectStrings.Map.NoPhotoPlaces] = "Nenhum local de foto",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "Fotos com coordenadas aparecerão neste mapa.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — fotos",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 foto não tem local.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} fotos não têm local.",
        [KinnectStrings.Onboarding.Title] = "Boas-vindas",
        [KinnectStrings.Onboarding.Welcome] = "Bem-vindo ao Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Esta pessoa sou eu",
        [KinnectStrings.Onboarding.CreateProfile] = "Criar meu perfil",
        [KinnectStrings.Onboarding.WhichPerson] = "Qual pessoa é você?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Já estou na árvore",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Esta árvore foi importada, então sua conta precisa ser uma destas pessoas.",
        [KinnectStrings.Onboarding.SearchByName] = "Pesquisar por nome",
        [KinnectStrings.Onboarding.NoOneMatches] = "Ninguém corresponde a essa pesquisa.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Importar um GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Importe sua árvore existente e depois escolha seu nome. Isso só pode ser feito uma vez.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 e 7.0 podem ser um arquivo .ged ou .gedcom. Um .zip ou .gdz (GEDZIP) pode incluir as fotos ao lado. GEDCOM X é aceito como JSON, XML ou um zip do documento e sua mídia. Um arquivo JSON ou XML sozinho não inclui as imagens. Um arquivo .gdz é um arquivo zip; renomeie-o para .zip se quiser extraí-lo você mesmo.",
        [KinnectStrings.Onboarding.ImportButton] = "Importar GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Resumo da importação",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Fotos não encontradas",
        [KinnectStrings.Onboarding.MediaSkipped] = "Mídia ignorada",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Escolha seu nome na árvore importada.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Digite seus nomes.",
        [KinnectStrings.Onboarding.CannotLink] = "Essa pessoa não pode ser vinculada.",
        [KinnectStrings.Onboarding.ImportComplete] = "Importação concluída.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Importação concluída. Escolha seu nome.",
        [KinnectStrings.Profile.Title] = "Perfil",
        [KinnectStrings.Profile.NotFound] = "Pessoa não encontrada",
        [KinnectStrings.Profile.ViewOnTree] = "Ver na árvore",
        [KinnectStrings.Profile.EventMap] = "Mapa de eventos",
        [KinnectStrings.Profile.PhotoMap] = "Mapa de fotos",
        [KinnectStrings.Profile.About] = "Sobre",
        [KinnectStrings.Profile.Posts] = "Publicações",
        [KinnectStrings.Profile.Timeline] = "Linha do tempo",
        [KinnectStrings.Profile.NamePrefix] = "Prefixo",
        [KinnectStrings.Profile.Suffix] = "Sufixo",
        [KinnectStrings.Profile.FamilyNameFirst] = "O sobrenome vem primeiro",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Para nomes escritos com o sobrenome primeiro, como Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Apelido",
        [KinnectStrings.Profile.Occupation] = "Ocupação",
        [KinnectStrings.Profile.Education] = "Educação",
        [KinnectStrings.Profile.Religion] = "Religião",
        [KinnectStrings.Profile.Deceased] = "Falecido",
        [KinnectStrings.Profile.Links] = "Ligações",
        [KinnectStrings.Profile.UserAccount] = "Conta de usuário",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Nenhuma conta desvinculada.",
        [KinnectStrings.Profile.SelectUser] = "Selecionar um usuário",
        [KinnectStrings.Profile.LinkUser] = "Vincular usuário",
        [KinnectStrings.Profile.ThisIsNotMe] = "Esta pessoa não sou eu",
        [KinnectStrings.Profile.UnlinkUser] = "Desvincular usuário",
        [KinnectStrings.Profile.ProfilePicture] = "Foto do perfil",
        [KinnectStrings.Profile.UploadPicture] = "Enviar foto",
        [KinnectStrings.Profile.ContactInfo] = "Informações de contato",
        [KinnectStrings.Profile.Location] = "Localização",
        [KinnectStrings.Profile.AddLink] = "Adicionar ligação",
        [KinnectStrings.Profile.RemoveLink] = "Remover ligação",
        [KinnectStrings.Profile.AddContact] = "Adicionar contato",
        [KinnectStrings.Profile.ContactPlaceholder] = "Endereço, número ou URL",
        [KinnectStrings.Profile.MoveUp] = "Mover para cima",
        [KinnectStrings.Profile.MoveDown] = "Mover para baixo",
        [KinnectStrings.Profile.RemoveContact] = "Remover contato",
        [KinnectStrings.Profile.WritePost] = "Escrever uma publicação",
        [KinnectStrings.Profile.EditEvent] = "Editar evento",
        [KinnectStrings.Profile.CopyToRelatives] = "Copiar para parentes",
        [KinnectStrings.Profile.DeleteEvent] = "Excluir evento",
        [KinnectStrings.Profile.AddEvent] = "Adicionar evento",
        [KinnectStrings.Profile.PlaceSearch] = "Pesquisa de local",
        [KinnectStrings.Profile.SearchMedia] = "Pesquisar título, descrição ou etiqueta",
        [KinnectStrings.Profile.Anyone] = "Qualquer pessoa",
        [KinnectStrings.Profile.LocationFromPhoto] = "A localização vem da foto e permanece como {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Localização: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Aplicar aos parentes?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Aplicar aos parentes?",
        [KinnectStrings.Profile.AddPhoto] = "Adicionar foto",
        [KinnectStrings.Profile.UploadPhoto] = "Enviar foto",
        [KinnectStrings.Profile.EditPhoto] = "Editar foto",
        [KinnectStrings.Profile.CommaSeparated] = "Separados por vírgula",
        [KinnectStrings.Profile.PhotoPlace] = "Local da foto",
        [KinnectStrings.Profile.LinkedEvents] = "Eventos vinculados",
        [KinnectStrings.Profile.AddVideo] = "Adicionar vídeo",
        [KinnectStrings.Profile.UploadVideo] = "Enviar vídeo",
        [KinnectStrings.Profile.EditVideo] = "Editar vídeo",
        [KinnectStrings.Profile.Processing] = "Processando…",
        [KinnectStrings.Profile.AddDocument] = "Adicionar documento",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Etiquetas, separadas por vírgula",
        [KinnectStrings.Profile.UploadDocument] = "Enviar documento",
        [KinnectStrings.Profile.EditDocument] = "Editar documento",
        [KinnectStrings.Profile.KnownAs] = "Conhecido como {0}",
        [KinnectStrings.Profile.ToPerson] = "Para {0}",
        [KinnectStrings.Profile.FromPerson] = "De {0}",
        [KinnectStrings.Profile.Parents] = "Pais",
        [KinnectStrings.Profile.NoParents] = "Nenhum pai registrado.",
        [KinnectStrings.Profile.Primary] = "Principal",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Quem pode ver isto",
        [KinnectStrings.Profile.OpenInTree] = "Abrir na árvore genealógica",
        [KinnectStrings.Profile.FamilyMember] = "Membro da família",
        [KinnectStrings.Profile.VisibilitySaved] = "Salvo quem pode ver estes pais.",
        [KinnectStrings.Profile.SpouseRelationships] = "Relacionamentos de cônjuge",
        [KinnectStrings.Profile.SpouseEditHint] = "Marque as caixas abaixo para registrar noivado, casamento ou divórcio de cada casal.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Nenhum vínculo de cônjuge registrado.",
        [KinnectStrings.Profile.AddEngagement] = "Adicionar noivado",
        [KinnectStrings.Profile.AddMarriage] = "Adicionar casamento",
        [KinnectStrings.Profile.AddDivorce] = "Adicionar divórcio",
        [KinnectStrings.Profile.SaveDates] = "Salvar datas",
        [KinnectStrings.Profile.Engaged] = "Noivo: {0}",
        [KinnectStrings.Profile.Married] = "Casado: {0}",
        [KinnectStrings.Profile.Divorced] = "Divorciado: {0}",
        [KinnectStrings.Profile.Annotate] = "Anotar",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Também mostrar o sobrenome primeiro para ancestrais e descendentes diretos com o sobrenome '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Também mostrar os nomes primeiro para ancestrais e descendentes diretos com o sobrenome '{0}'?",
        [KinnectStrings.Profile.Saved] = "Salvo.",
        [KinnectStrings.Profile.PhotoSaved] = "Foto salva.",
        [KinnectStrings.Profile.VideoSaved] = "Vídeo salvo.",
        [KinnectStrings.Profile.DocumentSaved] = "Documento salvo.",
        [KinnectStrings.Profile.PictureSaved] = "Foto salva.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Datas de cônjuge salvas.",
        [KinnectStrings.Profile.EventSaved] = "Evento salvo.",
        [KinnectStrings.Profile.EventAdded] = "Evento adicionado.",
        [KinnectStrings.Profile.DeleteNamed] = "Excluir {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Foto excluída.",
        [KinnectStrings.Profile.VideoDeleted] = "Vídeo excluído.",
        [KinnectStrings.Profile.DocumentDeleted] = "Documento excluído.",
        [KinnectStrings.Profile.ThisEvent] = "este evento",
        [KinnectStrings.Profile.EventDeleted] = "Evento excluído.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Esses parentes já têm este evento.",
        [KinnectStrings.Profile.CopiedToOne] = "Copiado para 1 parente.",
        [KinnectStrings.Profile.CopiedToMany] = "Copiado para {0} parentes.",
        [KinnectStrings.Profile.SelectUserToLink] = "Selecione um usuário para vincular.",
        [KinnectStrings.Profile.AccountLinked] = "Conta vinculada.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Conta desvinculada. Escolha a pessoa certa.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Conta desvinculada e bloqueada.",
        [KinnectStrings.Profile.Event] = "Evento",
        [KinnectStrings.AdminUsers.Title] = "Usuários",
        [KinnectStrings.AdminUsers.Role] = "Função",
        [KinnectStrings.AdminUsers.Person] = "Pessoa",
        [KinnectStrings.AdminUsers.Unlink] = "Desvincular",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Nenhuma pessoa desvinculada",
        [KinnectStrings.AdminUsers.SelectPerson] = "Selecionar uma pessoa",
        [KinnectStrings.AdminUsers.Link] = "Vincular",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Vincule uma pessoa antes de aprovar",
        [KinnectStrings.AdminUsers.Approve] = "Aprovar",
        [KinnectStrings.AdminUsers.Lock] = "Bloquear",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Selecione uma pessoa para vincular.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Conta vinculada.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Conta desvinculada. Escolha a pessoa certa.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Conta desvinculada e bloqueada.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Vincule esta conta a uma pessoa antes de aprová-la.",
        [KinnectStrings.AdminBackups.Title] = "Backups de pessoas",
        [KinnectStrings.AdminBackups.BackUpNow] = "Fazer backup agora",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Ainda não há backups",
        [KinnectStrings.AdminBackups.EmptyDescription] = "A tarefa semanal grava um aqui, ou você pode criar um agora.",
        [KinnectStrings.AdminBackups.Restore] = "Restaurar",
        [KinnectStrings.AdminBackups.Written] = "Backup gravado.",
        [KinnectStrings.AdminBackups.Restored] = "Restaurado.",
        [KinnectStrings.AdminBackups.Deleted] = "Backup excluído.",
        [KinnectStrings.AdminSettings.Title] = "Configurações",
        [KinnectStrings.AdminSettings.Intro] = "O Kinnect lê estes valores do banco de dados. Se uma seção nunca foi salva, os valores de appsettings.json ou do ambiente docker compose são importados na primeira vez em que são necessários, e depois o banco de dados prevalece.",
        [KinnectStrings.AdminSettings.Images] = "Imagens",
        [KinnectStrings.AdminSettings.Documents] = "Documentos",
        [KinnectStrings.AdminSettings.Videos] = "Vídeos",
        [KinnectStrings.AdminSettings.Email] = "E-mail",
        [KinnectStrings.AdminSettings.FamilyTree] = "Árvore genealógica",
        [KinnectStrings.AdminSettings.Backups] = "Backups",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Reduzir fotos quando forem enviadas",
        [KinnectStrings.AdminSettings.MaxWidth] = "Largura máxima (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Altura máxima (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Qualidade JPEG (1 a 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Largura da miniatura (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Altura da miniatura (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Qualidade da miniatura (1 a 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Salvar configurações de imagem",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Extensões de arquivo permitidas",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Separadas por vírgula, com o ponto inicial, por exemplo .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Maior envio (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Reduzir imagens enviadas (arquivos PDF não são alterados)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Salvar configurações de documento",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Pasta das ferramentas FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Pasta que contém ffmpeg e ffprobe. Deixe vazio para procurar nos locais habituais e depois baixar uma cópia.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Compactar vídeos depois que forem enviados",
        [KinnectStrings.AdminSettings.MaximumSize] = "Tamanho máximo",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Vídeos que já cabem neste tamanho permanecem como estão. Um deitado é colocado em pé e mantido quando o novo arquivo não é muito maior. Vídeos maiores são reduzidos para caber, e esse resultado é descartado se não for menor que o original.",
        [KinnectStrings.AdminSettings.Crf] = "Qualidade (CRF, 0 a 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Quanto menor, melhor a qualidade e maior o arquivo. De 18 a 28 é razoável.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Taxa de bits de áudio (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Salvar configurações de vídeo",
        [KinnectStrings.AdminSettings.SmtpHost] = "Servidor SMTP",
        [KinnectStrings.AdminSettings.Port] = "Porta",
        [KinnectStrings.AdminSettings.UseSsl] = "Usar SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Nome de usuário",
        [KinnectStrings.AdminSettings.Password] = "Senha",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Salva. Digite para substituí-la.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Remover a senha salva",
        [KinnectStrings.AdminSettings.FromAddress] = "Endereço do remetente",
        [KinnectStrings.AdminSettings.FromName] = "Nome do remetente",
        [KinnectStrings.AdminSettings.PasswordHint] = "A senha é mantida no banco de dados como foi digitada e nunca é mostrada de novo aqui.",
        [KinnectStrings.AdminSettings.EmailOff] = "O e-mail fica desligado até que um servidor e um endereço de remetente sejam salvos.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Salvar configurações de e-mail",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Máximo de gerações a mostrar (1 a {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Aplica-se a ancestrais e a descendentes. Cada pessoa ainda escolhe o próprio número até este limite.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Mostrar sobrenomes em maiúsculas",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Usado na árvore, nos perfis, nas mensagens e no restante do Kinnect. Os nomes permanecem como digitados no banco de dados, e um perfil em edição os mostra assim.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Ordem padrão dos nomes",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Nomes primeiro",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Sobrenome primeiro",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Usado para pessoas adicionadas depois que isto for salvo, inclusive uma importação GEDCOM. Cada perfil ainda pode escolher a própria ordem.",
        [KinnectStrings.AdminSettings.SaveTree] = "Salvar configurações da árvore",
        [KinnectStrings.AdminSettings.KeepCount] = "Backups de pessoas a manter (0 a 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Os arquivos mais recentes são mantidos. Zero mantém todos os backups. O backup semanal, e Fazer backup agora, removem arquivos mais antigos antes de gravar um novo.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Salvar configurações de backup",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Configurações de imagem salvas.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Configurações de documento salvas.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Configurações de vídeo salvas.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Configurações de e-mail salvas.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Configurações da árvore salvas.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Configurações de backup salvas.",
        [KinnectStrings.Export.Title] = "Exportar GEDCOM",
        [KinnectStrings.Export.Hint] = "As partes marcadas são atualizadas a partir do Kinnect. Todo o restante de um arquivo importado permanece, inclusive etiquetas que o Kinnect não usa.",
        [KinnectStrings.Export.Format] = "Formato",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X é uma conversão da árvore. Etiquetas que o Kinnect não usa não são copiadas para ele.",
        [KinnectStrings.Export.NamesAndSex] = "Nomes e sexo",
        [KinnectStrings.Export.Families] = "Famílias",
        [KinnectStrings.Export.IncludePrivate] = "Incluir vínculos parentais privados",
        [KinnectStrings.Export.IncludePrivateHint] = "Pais que somente administradores, ou somente a criança, podem ver. Ficam de fora a menos que você marque isto.",
        [KinnectStrings.Export.GedcomXMedia] = "Fotos, vídeos e documentos são empacotados com o documento GEDCOM X em um arquivo zip.",
        [KinnectStrings.Export.GedzipMedia] = "Fotos, vídeos e documentos são empacotados com o GEDCOM em um arquivo GEDZIP (.gdz). Esse é um arquivo zip normal. Para abri-lo você mesmo, renomeie a extensão para .zip e extraia com qualquer ferramenta zip.",
        [KinnectStrings.Export.Start] = "Exportar",
        [KinnectStrings.Export.Ready] = "O arquivo está pronto.",
        [KinnectStrings.Export.Download] = "Baixar",
        [KinnectStrings.Export.Preparing] = "Preparando a exportação…",
        [KinnectStrings.Export.Writing] = "Gravando o arquivo…",
        [KinnectStrings.Export.Failed] = "A exportação GEDCOM falhou.",
        [KinnectStrings.Upload.Failed] = "O envio falhou.",
        [KinnectStrings.Upload.SearchPlace] = "Pesquisar um local",
        [KinnectStrings.Upload.Place] = "Local",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Mostrar anotações",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Pessoas nesta foto",
        [KinnectStrings.Lightbox.NobodyTagged] = "Ninguém marcado ainda.",
        [KinnectStrings.Lightbox.RemoveTag] = "Remover marcação",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Digite um nome para marcar...",
        [KinnectStrings.Lightbox.Annotations] = "Anotações",
        [KinnectStrings.Lightbox.Rectangle] = "Retângulo",
        [KinnectStrings.Lightbox.Polygon] = "Polígono",
        [KinnectStrings.Lightbox.EditText] = "Editar texto",
        [KinnectStrings.Lightbox.DeleteSelected] = "Excluir seleção",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Salvar anotações",
        [KinnectStrings.Lightbox.ReadOnly] = "Somente leitura",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Selecione uma anotação primeiro.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Anotações salvas.",
        [KinnectStrings.Lightbox.UnsavedClose] = "As anotações não foram salvas. Tem certeza de que deseja fechar o editor?",
        [KinnectStrings.Identity.SignIn] = "Entrar",
        [KinnectStrings.Identity.SignInHint] = "Use sua conta Kinnect para continuar.",
        [KinnectStrings.Identity.RememberMe] = "Lembrar de mim",
        [KinnectStrings.Identity.ForgotPassword] = "Esqueceu sua senha?",
        [KinnectStrings.Identity.RegisterNew] = "Registrar-se como novo usuário",
        [KinnectStrings.Identity.ResendConfirmation] = "Reenviar confirmação de e-mail",
        [KinnectStrings.Identity.Locked] = "Esta conta está bloqueada. Se você acabou de se registrar, um administrador ainda precisa aprová-la.",
        [KinnectStrings.Identity.InvalidLogin] = "Tentativa de entrada inválida.",
        [KinnectStrings.Identity.Password] = "Senha",
        [KinnectStrings.Identity.Register] = "Registrar",
        [KinnectStrings.Identity.RegisterHint] = "Depois de se registrar, sua conta será analisada por um administrador antes que você possa entrar.",
        [KinnectStrings.Identity.ConfirmPassword] = "Confirmar senha",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Já tem uma conta? Entrar",
        [KinnectStrings.Identity.PasswordLength] = "O {0} deve ter pelo menos {2} e no máximo {1} caracteres.",
        [KinnectStrings.Identity.PasswordMismatch] = "A senha e a confirmação não coincidem.",
        [KinnectStrings.Identity.EmailInvalid] = "O campo {0} não é um endereço de e-mail válido.",
        [KinnectStrings.Identity.Required] = "O campo {0} é obrigatório.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Registro enviado",
        [KinnectStrings.Identity.RegistrationBody] = "Sua conta foi criada e está pendente de aprovação. Um administrador analisará seu pedido e vinculará sua conta a um registro de membro da família. Você poderá entrar quando a conta for aprovada.",
        [KinnectStrings.Identity.GoToLogin] = "Ir para a entrada",
        [KinnectStrings.Identity.SignOut] = "Sair",
        [KinnectStrings.Identity.SignOutHint] = "Sair do Kinnect e voltar à página de entrada.",
        [KinnectStrings.Api.AlreadyLinked] = "Esta pessoa já tem uma conta vinculada.",
        [KinnectStrings.Api.EmailRequired] = "O endereço de e-mail é obrigatório.",
        [KinnectStrings.Api.InviteFailed] = "Falha ao enviar o e-mail de convite. Verifique as configurações SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "O tipo de arquivo '{0}' não é permitido. Tipos permitidos: {1}",
        [KinnectStrings.Api.FileTooLarge] = "O tamanho do arquivo excede o máximo permitido de {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Somente um administrador pode importar um GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "A importação GEDCOM só está disponível uma vez, na configuração inicial.",
        [KinnectStrings.Api.SelectGedcomFile] = "Selecione um arquivo GEDCOM para importar.",
        [KinnectStrings.Error.Title] = "Erro",
        [KinnectStrings.NotFound.Title] = "Não encontrado",
        [KinnectStrings.AccessDenied.Title] = "Acesso negado",
        [KinnectStrings.Me.Title] = "Meu perfil",
        [KinnectStrings.Messages.Title] = "Mensagens",
    };
}
