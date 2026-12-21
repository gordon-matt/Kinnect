using Localize;

namespace Kinnect.Localization;

/// <summary>Portuguese (Portugal) text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "Pesquisar pessoas",
        [KinnectStrings.Shell.MyProfile] = "O meu perfil",
        [KinnectStrings.Shell.Home] = "Início",
        [KinnectStrings.Shell.FamilyTree] = "Árvore genealógica",
        [KinnectStrings.Shell.Map] = "Mapa",
        [KinnectStrings.Shell.Messages] = "Mensagens",
        [KinnectStrings.Shell.PersonBackups] = "Cópias de segurança de pessoas",
        [KinnectStrings.Shell.Settings] = "Definições",
        [KinnectStrings.Shell.Logs] = "Registos",
        [KinnectStrings.Shell.Jobs] = "Tarefas",
        [KinnectStrings.Shell.Users] = "Utilizadores",
        [KinnectStrings.Shell.Admin] = "Administração",
        [KinnectStrings.Common.Loading] = "A carregar…",
        [KinnectStrings.Common.Save] = "Guardar",
        [KinnectStrings.Common.Cancel] = "Cancelar",
        [KinnectStrings.Common.Edit] = "Editar",
        [KinnectStrings.Common.Delete] = "Eliminar",
        [KinnectStrings.Common.Close] = "Fechar",
        [KinnectStrings.Common.Copy] = "Copiar",
        [KinnectStrings.Common.Post] = "Publicar",
        [KinnectStrings.Common.Name] = "Nome",
        [KinnectStrings.Common.Email] = "Correio eletrónico",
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
        [KinnectStrings.Common.GivenNames] = "Nomes próprios",
        [KinnectStrings.Common.FamilyName] = "Apelido",
        [KinnectStrings.Common.DateUnknown] = "Data desconhecida",
        [KinnectStrings.Common.NoMatches] = "Nenhuma correspondência.",
        [KinnectStrings.Common.Actions] = "Ações",
        [KinnectStrings.Common.Upload] = "Carregar",
        [KinnectStrings.Common.Photo] = "Fotografia",
        [KinnectStrings.Common.Video] = "Vídeo",
        [KinnectStrings.Common.Document] = "Documento",
        [KinnectStrings.Common.People] = "Pessoas",
        [KinnectStrings.Common.Events] = "Eventos",
        [KinnectStrings.Common.Photos] = "Fotografias",
        [KinnectStrings.Common.Videos] = "Vídeos",
        [KinnectStrings.Common.Documents] = "Documentos",
        [KinnectStrings.Common.Notes] = "Notas",
        [KinnectStrings.Common.Contacts] = "Contactos",
        [KinnectStrings.Home.Title] = "Início",
        [KinnectStrings.Home.NotLinked] = "A sua conta ainda não está associada a uma pessoa.",
        [KinnectStrings.Home.GetStarted] = "Começar",
        [KinnectStrings.Home.LoadingFeed] = "A carregar o mural…",
        [KinnectStrings.Home.SharePlaceholder] = "Partilhe algo com a família",
        [KinnectStrings.Home.EmptyTitle] = "Ainda não há nada aqui",
        [KinnectStrings.Home.EmptyDescription] = "Publicações, fotografias e vídeos da família aparecerão aqui.",
        [KinnectStrings.People.Title] = "Pessoas",
        [KinnectStrings.People.Searching] = "A pesquisar…",
        [KinnectStrings.People.NoOneMatches] = "Ninguém corresponde",
        [KinnectStrings.People.TryDifferentName] = "Experimente um nome diferente.",
        [KinnectStrings.People.Deceased] = "falecido",
        [KinnectStrings.Tree.Title] = "Árvore genealógica",
        [KinnectStrings.Tree.People] = "Pessoas",
        [KinnectStrings.Tree.ExportGedcom] = "Exportar GEDCOM",
        [KinnectStrings.Tree.FindMe] = "Encontrar-me",
        [KinnectStrings.Tree.Loading] = "A carregar a família…",
        [KinnectStrings.Tree.ViewProfile] = "Ver perfil",
        [KinnectStrings.Tree.NotLinked] = "Não associado a ninguém",
        [KinnectStrings.Map.Title] = "Mapa",
        [KinnectStrings.Map.EmptyTitle] = "Ainda não há locais",
        [KinnectStrings.Map.EmptyDescription] = "Adicione um local num perfil e aparecerá aqui.",
        [KinnectStrings.Map.EventTitle] = "Mapa de eventos",
        [KinnectStrings.Map.EventDescription] = "Os eventos com data são ligados do mais antigo ao mais recente.",
        [KinnectStrings.Map.NoEventPlaces] = "Nenhum local de evento",
        [KinnectStrings.Map.EventsNeedLocation] = "Os eventos com um local aparecerão neste mapa.",
        [KinnectStrings.Map.WithoutLocation] = "{0} sem local",
        [KinnectStrings.Map.EventsSuffix] = "{0} — eventos",
        [KinnectStrings.Map.PhotoTitle] = "Mapa de fotografias",
        [KinnectStrings.Map.NoPhotoPlaces] = "Nenhum local de fotografia",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "As fotografias com coordenadas aparecerão neste mapa.",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — fotografias",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 fotografia não tem local.",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} fotografias não têm local.",
        [KinnectStrings.Onboarding.Title] = "Boas-vindas",
        [KinnectStrings.Onboarding.Welcome] = "Bem-vindo ao Kinnect",
        [KinnectStrings.Onboarding.ThisIsMe] = "Esta pessoa sou eu",
        [KinnectStrings.Onboarding.CreateProfile] = "Criar o meu perfil",
        [KinnectStrings.Onboarding.WhichPerson] = "Que pessoa é?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "Já estou na árvore",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "Esta árvore foi importada, por isso a sua conta tem de ser uma destas pessoas.",
        [KinnectStrings.Onboarding.SearchByName] = "Pesquisar por nome",
        [KinnectStrings.Onboarding.NoOneMatches] = "Ninguém corresponde a essa pesquisa.",
        [KinnectStrings.Onboarding.ImportGedcom] = "Importar um GEDCOM",
        [KinnectStrings.Onboarding.ImportHint] = "Importe a sua árvore existente e depois escolha o seu nome. Isto só pode ser feito uma vez.",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 e 7.0 podem ser um ficheiro .ged ou .gedcom. Um .zip ou .gdz (GEDZIP) pode incluir as fotografias ao lado. GEDCOM X é aceite como JSON, XML ou um zip do documento e dos respetivos multimédia. Um ficheiro JSON ou XML sozinho não inclui as imagens. Um ficheiro .gdz é um arquivo zip; mude o nome para .zip se quiser extraí-lo você mesmo.",
        [KinnectStrings.Onboarding.ImportButton] = "Importar GEDCOM",
        [KinnectStrings.Onboarding.ImportSummary] = "Resumo da importação",
        [KinnectStrings.Onboarding.PhotosNotFound] = "Fotografias não encontradas",
        [KinnectStrings.Onboarding.MediaSkipped] = "Multimédia ignorado",
        [KinnectStrings.Onboarding.ChooseFromImported] = "Escolha o seu nome na árvore importada.",
        [KinnectStrings.Onboarding.EnterGivenNames] = "Introduza os seus nomes próprios.",
        [KinnectStrings.Onboarding.CannotLink] = "Essa pessoa não pode ser associada.",
        [KinnectStrings.Onboarding.ImportComplete] = "Importação concluída.",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "Importação concluída. Escolha o seu nome.",
        [KinnectStrings.Profile.Title] = "Perfil",
        [KinnectStrings.Profile.NotFound] = "Pessoa não encontrada",
        [KinnectStrings.Profile.ViewOnTree] = "Ver na árvore",
        [KinnectStrings.Profile.EventMap] = "Mapa de eventos",
        [KinnectStrings.Profile.PhotoMap] = "Mapa de fotografias",
        [KinnectStrings.Profile.About] = "Acerca de",
        [KinnectStrings.Profile.Posts] = "Publicações",
        [KinnectStrings.Profile.Timeline] = "Cronologia",
        [KinnectStrings.Profile.NamePrefix] = "Prefixo",
        [KinnectStrings.Profile.Suffix] = "Sufixo",
        [KinnectStrings.Profile.FamilyNameFirst] = "O apelido vem primeiro",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "Para nomes escritos com o apelido primeiro, como Nguyen Thanh Ha.",
        [KinnectStrings.Profile.Nickname] = "Alcunha",
        [KinnectStrings.Profile.Occupation] = "Profissão",
        [KinnectStrings.Profile.Education] = "Educação",
        [KinnectStrings.Profile.Religion] = "Religião",
        [KinnectStrings.Profile.Deceased] = "Falecido",
        [KinnectStrings.Profile.Links] = "Ligações",
        [KinnectStrings.Profile.UserAccount] = "Conta de utilizador",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "Nenhuma conta por associar.",
        [KinnectStrings.Profile.SelectUser] = "Selecionar um utilizador",
        [KinnectStrings.Profile.LinkUser] = "Associar utilizador",
        [KinnectStrings.Profile.ThisIsNotMe] = "Esta pessoa não sou eu",
        [KinnectStrings.Profile.UnlinkUser] = "Desassociar utilizador",
        [KinnectStrings.Profile.ProfilePicture] = "Fotografia de perfil",
        [KinnectStrings.Profile.UploadPicture] = "Carregar fotografia",
        [KinnectStrings.Profile.ContactInfo] = "Informações de contacto",
        [KinnectStrings.Profile.Location] = "Localização",
        [KinnectStrings.Profile.AddLink] = "Adicionar ligação",
        [KinnectStrings.Profile.RemoveLink] = "Remover ligação",
        [KinnectStrings.Profile.AddContact] = "Adicionar contacto",
        [KinnectStrings.Profile.ContactPlaceholder] = "Morada, número ou URL",
        [KinnectStrings.Profile.MoveUp] = "Mover para cima",
        [KinnectStrings.Profile.MoveDown] = "Mover para baixo",
        [KinnectStrings.Profile.RemoveContact] = "Remover contacto",
        [KinnectStrings.Profile.WritePost] = "Escrever uma publicação",
        [KinnectStrings.Profile.EditEvent] = "Editar evento",
        [KinnectStrings.Profile.CopyToRelatives] = "Copiar para familiares",
        [KinnectStrings.Profile.DeleteEvent] = "Eliminar evento",
        [KinnectStrings.Profile.AddEvent] = "Adicionar evento",
        [KinnectStrings.Profile.PlaceSearch] = "Pesquisa de local",
        [KinnectStrings.Profile.SearchMedia] = "Pesquisar título, descrição ou etiqueta",
        [KinnectStrings.Profile.Anyone] = "Qualquer pessoa",
        [KinnectStrings.Profile.LocationFromPhoto] = "A localização vem da fotografia e permanece como {0}, {1}.",
        [KinnectStrings.Profile.LocationValue] = "Localização: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "Aplicar aos familiares?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "Aplicar aos familiares?",
        [KinnectStrings.Profile.AddPhoto] = "Adicionar fotografia",
        [KinnectStrings.Profile.UploadPhoto] = "Carregar fotografia",
        [KinnectStrings.Profile.EditPhoto] = "Editar fotografia",
        [KinnectStrings.Profile.CommaSeparated] = "Separados por vírgulas",
        [KinnectStrings.Profile.PhotoPlace] = "Local da fotografia",
        [KinnectStrings.Profile.LinkedEvents] = "Eventos associados",
        [KinnectStrings.Profile.AddVideo] = "Adicionar vídeo",
        [KinnectStrings.Profile.UploadVideo] = "Carregar vídeo",
        [KinnectStrings.Profile.EditVideo] = "Editar vídeo",
        [KinnectStrings.Profile.Processing] = "A processar…",
        [KinnectStrings.Profile.AddDocument] = "Adicionar documento",
        [KinnectStrings.Profile.TagsCommaSeparated] = "Etiquetas, separadas por vírgulas",
        [KinnectStrings.Profile.UploadDocument] = "Carregar documento",
        [KinnectStrings.Profile.EditDocument] = "Editar documento",
        [KinnectStrings.Profile.KnownAs] = "Conhecido como {0}",
        [KinnectStrings.Profile.ToPerson] = "Para {0}",
        [KinnectStrings.Profile.FromPerson] = "De {0}",
        [KinnectStrings.Profile.Parents] = "Pais",
        [KinnectStrings.Profile.NoParents] = "Nenhum pai registado.",
        [KinnectStrings.Profile.Primary] = "Principal",
        [KinnectStrings.Profile.WhoCanSeeThis] = "Quem pode ver isto",
        [KinnectStrings.Profile.OpenInTree] = "Abrir na árvore genealógica",
        [KinnectStrings.Profile.FamilyMember] = "Membro da família",
        [KinnectStrings.Profile.VisibilitySaved] = "Guardado quem pode ver estes pais.",
        [KinnectStrings.Profile.SpouseRelationships] = "Relações de cônjuge",
        [KinnectStrings.Profile.SpouseEditHint] = "Assinale as caixas abaixo para registar noivado, casamento ou divórcio de cada casal.",
        [KinnectStrings.Profile.NoSpouseLinks] = "Nenhuma ligação de cônjuge registada.",
        [KinnectStrings.Profile.AddEngagement] = "Adicionar noivado",
        [KinnectStrings.Profile.AddMarriage] = "Adicionar casamento",
        [KinnectStrings.Profile.AddDivorce] = "Adicionar divórcio",
        [KinnectStrings.Profile.SaveDates] = "Guardar datas",
        [KinnectStrings.Profile.Engaged] = "Noivo: {0}",
        [KinnectStrings.Profile.Married] = "Casado: {0}",
        [KinnectStrings.Profile.Divorced] = "Divorciado: {0}",
        [KinnectStrings.Profile.Annotate] = "Anotar",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "Mostrar também o apelido primeiro para antepassados e descendentes diretos com o apelido '{0}'?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "Mostrar também os nomes próprios primeiro para antepassados e descendentes diretos com o apelido '{0}'?",
        [KinnectStrings.Profile.Saved] = "Guardado.",
        [KinnectStrings.Profile.PhotoSaved] = "Fotografia guardada.",
        [KinnectStrings.Profile.VideoSaved] = "Vídeo guardado.",
        [KinnectStrings.Profile.DocumentSaved] = "Documento guardado.",
        [KinnectStrings.Profile.PictureSaved] = "Fotografia guardada.",
        [KinnectStrings.Profile.SpouseDatesSaved] = "Datas de cônjuge guardadas.",
        [KinnectStrings.Profile.EventSaved] = "Evento guardado.",
        [KinnectStrings.Profile.EventAdded] = "Evento adicionado.",
        [KinnectStrings.Profile.DeleteNamed] = "Eliminar {0}?",
        [KinnectStrings.Profile.PhotoDeleted] = "Fotografia eliminada.",
        [KinnectStrings.Profile.VideoDeleted] = "Vídeo eliminado.",
        [KinnectStrings.Profile.DocumentDeleted] = "Documento eliminado.",
        [KinnectStrings.Profile.ThisEvent] = "este evento",
        [KinnectStrings.Profile.EventDeleted] = "Evento eliminado.",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "Esses familiares já têm este evento.",
        [KinnectStrings.Profile.CopiedToOne] = "Copiado para 1 familiar.",
        [KinnectStrings.Profile.CopiedToMany] = "Copiado para {0} familiares.",
        [KinnectStrings.Profile.SelectUserToLink] = "Selecione um utilizador para associar.",
        [KinnectStrings.Profile.AccountLinked] = "Conta associada.",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "Conta desassociada. Escolha a pessoa certa.",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "Conta desassociada e bloqueada.",
        [KinnectStrings.Profile.Event] = "Evento",
        [KinnectStrings.AdminUsers.Title] = "Utilizadores",
        [KinnectStrings.AdminUsers.Role] = "Função",
        [KinnectStrings.AdminUsers.Person] = "Pessoa",
        [KinnectStrings.AdminUsers.Unlink] = "Desassociar",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "Nenhuma pessoa por associar",
        [KinnectStrings.AdminUsers.SelectPerson] = "Selecionar uma pessoa",
        [KinnectStrings.AdminUsers.Link] = "Associar",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "Associe uma pessoa antes de aprovar",
        [KinnectStrings.AdminUsers.Approve] = "Aprovar",
        [KinnectStrings.AdminUsers.Lock] = "Bloquear",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "Selecione uma pessoa para associar.",
        [KinnectStrings.AdminUsers.AccountLinked] = "Conta associada.",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "Conta desassociada. Escolha a pessoa certa.",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "Conta desassociada e bloqueada.",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "Associe esta conta a uma pessoa antes de a aprovar.",
        [KinnectStrings.AdminBackups.Title] = "Cópias de segurança de pessoas",
        [KinnectStrings.AdminBackups.BackUpNow] = "Criar cópia agora",
        [KinnectStrings.AdminBackups.EmptyTitle] = "Ainda não há cópias de segurança",
        [KinnectStrings.AdminBackups.EmptyDescription] = "A tarefa semanal grava uma aqui, ou pode criar uma agora.",
        [KinnectStrings.AdminBackups.Restore] = "Restaurar",
        [KinnectStrings.AdminBackups.Written] = "Cópia de segurança gravada.",
        [KinnectStrings.AdminBackups.Restored] = "Restaurado.",
        [KinnectStrings.AdminBackups.Deleted] = "Cópia de segurança eliminada.",
        [KinnectStrings.AdminSettings.Title] = "Definições",
        [KinnectStrings.AdminSettings.Intro] = "O Kinnect lê estes valores da base de dados. Se uma secção nunca foi guardada, os valores de appsettings.json ou do ambiente docker compose são importados na primeira vez em que são necessários, e depois a base de dados prevalece.",
        [KinnectStrings.AdminSettings.Images] = "Imagens",
        [KinnectStrings.AdminSettings.Documents] = "Documentos",
        [KinnectStrings.AdminSettings.Videos] = "Vídeos",
        [KinnectStrings.AdminSettings.Email] = "Correio eletrónico",
        [KinnectStrings.AdminSettings.FamilyTree] = "Árvore genealógica",
        [KinnectStrings.AdminSettings.Backups] = "Cópias de segurança",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "Reduzir fotografias quando forem carregadas",
        [KinnectStrings.AdminSettings.MaxWidth] = "Largura máxima (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "Altura máxima (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "Qualidade JPEG (1 a 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "Largura da miniatura (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "Altura da miniatura (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "Qualidade da miniatura (1 a 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "Guardar definições de imagem",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "Extensões de ficheiro permitidas",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "Separadas por vírgulas, com o ponto inicial, por exemplo .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "Maior carregamento (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "Reduzir imagens carregadas (os ficheiros PDF não são alterados)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "Guardar definições de documento",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "Pasta das ferramentas FFmpeg",
        [KinnectStrings.AdminSettings.FfmpegHint] = "Pasta que contém ffmpeg e ffprobe. Deixe vazio para procurar nos locais habituais e depois descarregar uma cópia.",
        [KinnectStrings.AdminSettings.CompressVideos] = "Comprimir vídeos depois de serem carregados",
        [KinnectStrings.AdminSettings.MaximumSize] = "Tamanho máximo",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "Os vídeos que já cabem neste tamanho permanecem como estão. Um deitado é colocado ao alto e mantido quando o novo ficheiro não é muito maior. Os vídeos maiores são reduzidos para caber, e esse resultado é descartado se não for mais pequeno do que o original.",
        [KinnectStrings.AdminSettings.Crf] = "Qualidade (CRF, 0 a 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "Quanto menor, melhor a qualidade e maior o ficheiro. De 18 a 28 é razoável.",
        [KinnectStrings.AdminSettings.AudioBitrate] = "Taxa de bits de áudio (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "Guardar definições de vídeo",
        [KinnectStrings.AdminSettings.SmtpHost] = "Servidor SMTP",
        [KinnectStrings.AdminSettings.Port] = "Porta",
        [KinnectStrings.AdminSettings.UseSsl] = "Utilizar SSL / TLS",
        [KinnectStrings.AdminSettings.Username] = "Nome de utilizador",
        [KinnectStrings.AdminSettings.Password] = "Palavra-passe",
        [KinnectStrings.AdminSettings.PasswordSaved] = "Guardada. Escreva para a substituir.",
        [KinnectStrings.AdminSettings.RemovePassword] = "Remover a palavra-passe guardada",
        [KinnectStrings.AdminSettings.FromAddress] = "Endereço do remetente",
        [KinnectStrings.AdminSettings.FromName] = "Nome do remetente",
        [KinnectStrings.AdminSettings.PasswordHint] = "A palavra-passe é mantida na base de dados tal como foi escrita e nunca é mostrada novamente aqui.",
        [KinnectStrings.AdminSettings.EmailOff] = "O correio eletrónico fica desligado até que um servidor e um endereço de remetente sejam guardados.",
        [KinnectStrings.AdminSettings.SaveEmail] = "Guardar definições de correio eletrónico",
        [KinnectStrings.AdminSettings.MaxGenerations] = "Máximo de gerações a mostrar (1 a {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "Aplica-se a antepassados e a descendentes. Cada pessoa continua a escolher o próprio número até este limite.",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "Mostrar apelidos em maiúsculas",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "Usado na árvore, nos perfis, nas mensagens e no resto do Kinnect. Os nomes permanecem como foram escritos na base de dados, e um perfil em edição mostra-os assim.",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "Ordem predefinida dos nomes",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "Nomes próprios primeiro",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "Apelido primeiro",
        [KinnectStrings.AdminSettings.NameOrderHint] = "Usado para pessoas adicionadas depois de isto ser guardado, incluindo uma importação GEDCOM. Cada perfil ainda pode escolher a própria ordem.",
        [KinnectStrings.AdminSettings.SaveTree] = "Guardar definições da árvore",
        [KinnectStrings.AdminSettings.KeepCount] = "Cópias de segurança de pessoas a manter (0 a 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "Os ficheiros mais recentes são mantidos. Zero mantém todas as cópias. A cópia semanal, e Criar cópia agora, removem ficheiros mais antigos antes de gravar uma nova.",
        [KinnectStrings.AdminSettings.SaveBackups] = "Guardar definições de cópia de segurança",
        [KinnectStrings.AdminSettings.ImagesSaved] = "Definições de imagem guardadas.",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "Definições de documento guardadas.",
        [KinnectStrings.AdminSettings.VideosSaved] = "Definições de vídeo guardadas.",
        [KinnectStrings.AdminSettings.EmailSaved] = "Definições de correio eletrónico guardadas.",
        [KinnectStrings.AdminSettings.TreeSaved] = "Definições da árvore guardadas.",
        [KinnectStrings.AdminSettings.BackupsSaved] = "Definições de cópia de segurança guardadas.",
        [KinnectStrings.Export.Title] = "Exportar GEDCOM",
        [KinnectStrings.Export.Hint] = "As partes assinaladas são atualizadas a partir do Kinnect. Todo o resto de um ficheiro importado permanece, incluindo etiquetas que o Kinnect não usa.",
        [KinnectStrings.Export.Format] = "Formato",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X é uma conversão da árvore. As etiquetas que o Kinnect não usa não são copiadas para ele.",
        [KinnectStrings.Export.NamesAndSex] = "Nomes e sexo",
        [KinnectStrings.Export.Families] = "Famílias",
        [KinnectStrings.Export.IncludePrivate] = "Incluir ligações parentais privadas",
        [KinnectStrings.Export.IncludePrivateHint] = "Pais que apenas os administradores, ou apenas a criança, podem ver. Ficam de fora a menos que assinale isto.",
        [KinnectStrings.Export.GedcomXMedia] = "Fotografias, vídeos e documentos são empacotados com o documento GEDCOM X num ficheiro zip.",
        [KinnectStrings.Export.GedzipMedia] = "Fotografias, vídeos e documentos são empacotados com o GEDCOM num ficheiro GEDZIP (.gdz). Esse é um arquivo zip normal. Para o abrir você mesmo, mude a extensão para .zip e extraia-o com qualquer ferramenta zip.",
        [KinnectStrings.Export.Start] = "Exportar",
        [KinnectStrings.Export.Ready] = "O ficheiro está pronto.",
        [KinnectStrings.Export.Download] = "Descarregar",
        [KinnectStrings.Export.Preparing] = "A preparar a exportação…",
        [KinnectStrings.Export.Writing] = "A escrever o ficheiro…",
        [KinnectStrings.Export.Failed] = "A exportação GEDCOM falhou.",
        [KinnectStrings.Upload.Failed] = "O carregamento falhou.",
        [KinnectStrings.Upload.SearchPlace] = "Pesquisar um local",
        [KinnectStrings.Upload.Place] = "Local",
        [KinnectStrings.Lightbox.ShowAnnotations] = "Mostrar anotações",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "Pessoas nesta fotografia",
        [KinnectStrings.Lightbox.NobodyTagged] = "Ninguém marcado ainda.",
        [KinnectStrings.Lightbox.RemoveTag] = "Remover marcação",
        [KinnectStrings.Lightbox.TagPlaceholder] = "#Escreva um nome para marcar...",
        [KinnectStrings.Lightbox.Annotations] = "Anotações",
        [KinnectStrings.Lightbox.Rectangle] = "Retângulo",
        [KinnectStrings.Lightbox.Polygon] = "Polígono",
        [KinnectStrings.Lightbox.EditText] = "Editar texto",
        [KinnectStrings.Lightbox.DeleteSelected] = "Eliminar seleção",
        [KinnectStrings.Lightbox.SaveAnnotations] = "Guardar anotações",
        [KinnectStrings.Lightbox.ReadOnly] = "Só de leitura",
        [KinnectStrings.Lightbox.SelectAnnotation] = "Selecione primeiro uma anotação.",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "Anotações guardadas.",
        [KinnectStrings.Lightbox.UnsavedClose] = "As anotações não foram guardadas. Tem a certeza de que pretende fechar o editor?",
        [KinnectStrings.Identity.SignIn] = "Iniciar sessão",
        [KinnectStrings.Identity.SignInHint] = "Utilize a sua conta Kinnect para continuar.",
        [KinnectStrings.Identity.RememberMe] = "Lembrar-me",
        [KinnectStrings.Identity.ForgotPassword] = "Esqueceu-se da palavra-passe?",
        [KinnectStrings.Identity.RegisterNew] = "Registar-se como novo utilizador",
        [KinnectStrings.Identity.ResendConfirmation] = "Reenviar confirmação de correio eletrónico",
        [KinnectStrings.Identity.Locked] = "Esta conta está bloqueada. Se acabou de se registar, um administrador ainda precisa de a aprovar.",
        [KinnectStrings.Identity.InvalidLogin] = "Tentativa de início de sessão inválida.",
        [KinnectStrings.Identity.Password] = "Palavra-passe",
        [KinnectStrings.Identity.Register] = "Registar",
        [KinnectStrings.Identity.RegisterHint] = "Depois de se registar, a sua conta será analisada por um administrador antes de poder iniciar sessão.",
        [KinnectStrings.Identity.ConfirmPassword] = "Confirmar palavra-passe",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "Já tem uma conta? Iniciar sessão",
        [KinnectStrings.Identity.PasswordLength] = "O {0} deve ter pelo menos {2} e no máximo {1} caracteres.",
        [KinnectStrings.Identity.PasswordMismatch] = "A palavra-passe e a confirmação não coincidem.",
        [KinnectStrings.Identity.EmailInvalid] = "O campo {0} não é um endereço de correio eletrónico válido.",
        [KinnectStrings.Identity.Required] = "O campo {0} é obrigatório.",
        [KinnectStrings.Identity.RegistrationSubmitted] = "Registo enviado",
        [KinnectStrings.Identity.RegistrationBody] = "A sua conta foi criada e está pendente de aprovação. Um administrador analisará o seu pedido e associará a sua conta a um registo de membro da família. Poderá iniciar sessão quando a conta for aprovada.",
        [KinnectStrings.Identity.GoToLogin] = "Ir para o início de sessão",
        [KinnectStrings.Identity.SignOut] = "Terminar sessão",
        [KinnectStrings.Identity.SignOutHint] = "Terminar sessão no Kinnect e voltar à página de início de sessão.",
        [KinnectStrings.Api.AlreadyLinked] = "Esta pessoa já tem uma conta associada.",
        [KinnectStrings.Api.EmailRequired] = "O endereço de correio eletrónico é obrigatório.",
        [KinnectStrings.Api.InviteFailed] = "Falha ao enviar o correio eletrónico de convite. Verifique as definições SMTP.",
        [KinnectStrings.Api.FileTypeNotAllowed] = "O tipo de ficheiro '{0}' não é permitido. Tipos permitidos: {1}",
        [KinnectStrings.Api.FileTooLarge] = "O tamanho do ficheiro excede o máximo permitido de {0} MB.",
        [KinnectStrings.Api.AdminOnlyImport] = "Apenas um administrador pode importar um GEDCOM.",
        [KinnectStrings.Api.ImportOnce] = "A importação GEDCOM só está disponível uma vez, na configuração inicial.",
        [KinnectStrings.Api.SelectGedcomFile] = "Selecione um ficheiro GEDCOM para importar.",
        [KinnectStrings.Error.Title] = "Erro",
        [KinnectStrings.NotFound.Title] = "Não encontrado",
        [KinnectStrings.AccessDenied.Title] = "Acesso negado",
        [KinnectStrings.Me.Title] = "O meu perfil",
        [KinnectStrings.Messages.Title] = "Mensagens",
    };
}
