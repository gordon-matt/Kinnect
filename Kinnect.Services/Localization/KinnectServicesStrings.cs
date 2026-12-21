namespace Kinnect.Services.Localization;

/// <summary>
/// Catalog keys for service messages, import warnings, and notification email. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// </summary>
public static class KinnectServicesStrings
{
    /// <summary>Key prefix. The value is <c>Kinnect.Services/</c>.</summary>
    public const string Prefix = "Kinnect.Services/";

    /// <summary>Person text.</summary>
    public static class Person
    {
        /// <summary>Catalog key <c>Kinnect.Services/Person.CannotAddSelfAsSpouse</c>.</summary>
        public const string CannotAddSelfAsSpouse = Prefix + "Person.CannotAddSelfAsSpouse";

        /// <summary>Catalog key <c>Kinnect.Services/Person.SpouseAlreadyExists</c>.</summary>
        public const string SpouseAlreadyExists = Prefix + "Person.SpouseAlreadyExists";

        /// <summary>Catalog key <c>Kinnect.Services/Person.NotFound</c>.</summary>
        public const string NotFound = Prefix + "Person.NotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Person.NoPersonLinked</c>.</summary>
        public const string NoPersonLinked = Prefix + "Person.NoPersonLinked";

        /// <summary>Catalog key <c>Kinnect.Services/Person.AlreadyLinked</c>.</summary>
        public const string AlreadyLinked = Prefix + "Person.AlreadyLinked";

        /// <summary>Catalog key <c>Kinnect.Services/Person.SpouseNotFound</c>.</summary>
        public const string SpouseNotFound = Prefix + "Person.SpouseNotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Person.VersionNotFound</c>.</summary>
        public const string VersionNotFound = Prefix + "Person.VersionNotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Person.VersionUnreadable</c>.</summary>
        public const string VersionUnreadable = Prefix + "Person.VersionUnreadable";

        /// <summary>Catalog key <c>Kinnect.Services/Person.ChooseContactType</c>.</summary>
        public const string ChooseContactType = Prefix + "Person.ChooseContactType";

        /// <summary>Catalog key <c>Kinnect.Services/Person.ContactTooLong</c>.</summary>
        public const string ContactTooLong = Prefix + "Person.ContactTooLong";

        /// <summary>Catalog key <c>Kinnect.Services/Person.TooManyContacts</c>.</summary>
        public const string TooManyContacts = Prefix + "Person.TooManyContacts";

        /// <summary>Catalog key <c>Kinnect.Services/Person.LinkNeedsName</c>.</summary>
        public const string LinkNeedsName = Prefix + "Person.LinkNeedsName";

        /// <summary>Catalog key <c>Kinnect.Services/Person.LinkNameTooLong</c>.</summary>
        public const string LinkNameTooLong = Prefix + "Person.LinkNameTooLong";

        /// <summary>Catalog key <c>Kinnect.Services/Person.LinkNeedsHttp</c>.</summary>
        public const string LinkNeedsHttp = Prefix + "Person.LinkNeedsHttp";

        /// <summary>Catalog key <c>Kinnect.Services/Person.TooManyLinks</c>.</summary>
        public const string TooManyLinks = Prefix + "Person.TooManyLinks";
    }

    /// <summary>Chat text.</summary>
    public static class Chat
    {
        /// <summary>Catalog key <c>Kinnect.Services/Chat.MessageRequired</c>.</summary>
        public const string MessageRequired = Prefix + "Chat.MessageRequired";

        /// <summary>Catalog key <c>Kinnect.Services/Chat.RecipientNotFound</c>.</summary>
        public const string RecipientNotFound = Prefix + "Chat.RecipientNotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Chat.RoomNameRequired</c>.</summary>
        public const string RoomNameRequired = Prefix + "Chat.RoomNameRequired";

        /// <summary>Catalog key <c>Kinnect.Services/Chat.RoomNameTaken</c>.</summary>
        public const string RoomNameTaken = Prefix + "Chat.RoomNameTaken";

        /// <summary>Catalog key <c>Kinnect.Services/Chat.RoomNotFound</c>.</summary>
        public const string RoomNotFound = Prefix + "Chat.RoomNotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Chat.MessageNotFound</c>.</summary>
        public const string MessageNotFound = Prefix + "Chat.MessageNotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Chat.UserNotFound</c>.</summary>
        public const string UserNotFound = Prefix + "Chat.UserNotFound";
    }

    /// <summary>Backup text.</summary>
    public static class Backup
    {
        /// <summary>Catalog key <c>Kinnect.Services/Backup.InvalidFile</c>.</summary>
        public const string InvalidFile = Prefix + "Backup.InvalidFile";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.Unreadable</c>.</summary>
        public const string Unreadable = Prefix + "Backup.Unreadable";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.Unsupported</c>.</summary>
        public const string Unsupported = Prefix + "Backup.Unsupported";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.NoPeople</c>.</summary>
        public const string NoPeople = Prefix + "Backup.NoPeople";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.RestoreFailed</c>.</summary>
        public const string RestoreFailed = Prefix + "Backup.RestoreFailed";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.FileNameRequired</c>.</summary>
        public const string FileNameRequired = Prefix + "Backup.FileNameRequired";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.InvalidFileName</c>.</summary>
        public const string InvalidFileName = Prefix + "Backup.InvalidFileName";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.NotRecognized</c>.</summary>
        public const string NotRecognized = Prefix + "Backup.NotRecognized";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.InvalidPath</c>.</summary>
        public const string InvalidPath = Prefix + "Backup.InvalidPath";

        /// <summary>Catalog key <c>Kinnect.Services/Backup.NotFound</c>.</summary>
        public const string NotFound = Prefix + "Backup.NotFound";
    }

    /// <summary>Graph text.</summary>
    public static class Graph
    {
        /// <summary>Catalog key <c>Kinnect.Services/Graph.PeopleNotInKinnect</c>.</summary>
        public const string PeopleNotInKinnect = Prefix + "Graph.PeopleNotInKinnect";
    }

    /// <summary>Gedcom text.</summary>
    public static class Gedcom
    {
        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.ArchiveMissingTree</c>.</summary>
        public const string ArchiveMissingTree = Prefix + "Gedcom.ArchiveMissingTree";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.Unreadable</c>.</summary>
        public const string Unreadable = Prefix + "Gedcom.Unreadable";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.ImportFailed</c>.</summary>
        public const string ImportFailed = Prefix + "Gedcom.ImportFailed";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.SkippedBirthLink</c>.</summary>
        public const string SkippedBirthLink = Prefix + "Gedcom.SkippedBirthLink";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.UnsupportedPedigree</c>.</summary>
        public const string UnsupportedPedigree = Prefix + "Gedcom.UnsupportedPedigree";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.FamilyMissing</c>.</summary>
        public const string FamilyMissing = Prefix + "Gedcom.FamilyMissing";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.FamilyHasNoParents</c>.</summary>
        public const string FamilyHasNoParents = Prefix + "Gedcom.FamilyHasNoParents";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.SkippedParentLink</c>.</summary>
        public const string SkippedParentLink = Prefix + "Gedcom.SkippedParentLink";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.SkippedWebLink</c>.</summary>
        public const string SkippedWebLink = Prefix + "Gedcom.SkippedWebLink";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.SkippedFolder</c>.</summary>
        public const string SkippedFolder = Prefix + "Gedcom.SkippedFolder";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.MediaNotInZip</c>.</summary>
        public const string MediaNotInZip = Prefix + "Gedcom.MediaNotInZip";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.MediaTooLarge</c>.</summary>
        public const string MediaTooLarge = Prefix + "Gedcom.MediaTooLarge";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.MediaUnreadable</c>.</summary>
        public const string MediaUnreadable = Prefix + "Gedcom.MediaUnreadable";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.MediaNeedsZip</c>.</summary>
        public const string MediaNeedsZip = Prefix + "Gedcom.MediaNeedsZip";

        /// <summary>Catalog key <c>Kinnect.Services/Gedcom.MoreMediaWarnings</c>.</summary>
        public const string MoreMediaWarnings = Prefix + "Gedcom.MoreMediaWarnings";
    }

    /// <summary>Parents text.</summary>
    public static class Parents
    {
        /// <summary>Catalog key <c>Kinnect.Services/Parents.NeedsOneOrTwo</c>.</summary>
        public const string NeedsOneOrTwo = Prefix + "Parents.NeedsOneOrTwo";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.SameParentTwice</c>.</summary>
        public const string SameParentTwice = Prefix + "Parents.SameParentTwice";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.OwnParent</c>.</summary>
        public const string OwnParent = Prefix + "Parents.OwnParent";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.OwnAncestor</c>.</summary>
        public const string OwnAncestor = Prefix + "Parents.OwnAncestor";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.BornBeforeParent</c>.</summary>
        public const string BornBeforeParent = Prefix + "Parents.BornBeforeParent";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.DatedBeforeBirth</c>.</summary>
        public const string DatedBeforeBirth = Prefix + "Parents.DatedBeforeBirth";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.ThatPerson</c>.</summary>
        public const string ThatPerson = Prefix + "Parents.ThatPerson";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.Hidden</c>.</summary>
        public const string Hidden = Prefix + "Parents.Hidden";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.ChooseType</c>.</summary>
        public const string ChooseType = Prefix + "Parents.ChooseType";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.NeedsFatherOrMother</c>.</summary>
        public const string NeedsFatherOrMother = Prefix + "Parents.NeedsFatherOrMother";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.PersonGone</c>.</summary>
        public const string PersonGone = Prefix + "Parents.PersonGone";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.NeedRealDate</c>.</summary>
        public const string NeedRealDate = Prefix + "Parents.NeedRealDate";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.AlreadyHasBirthParents</c>.</summary>
        public const string AlreadyHasBirthParents = Prefix + "Parents.AlreadyHasBirthParents";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.AlreadyHasSet</c>.</summary>
        public const string AlreadyHasSet = Prefix + "Parents.AlreadyHasSet";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.VisibilityForbidden</c>.</summary>
        public const string VisibilityForbidden = Prefix + "Parents.VisibilityForbidden";

        /// <summary>Catalog key <c>Kinnect.Services/Parents.Gone</c>.</summary>
        public const string Gone = Prefix + "Parents.Gone";
    }

    /// <summary>Event text.</summary>
    public static class Event
    {
        /// <summary>Catalog key <c>Kinnect.Services/Event.NotFound</c>.</summary>
        public const string NotFound = Prefix + "Event.NotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Event.CanOnlyBeAddedOnce</c>.</summary>
        public const string CanOnlyBeAddedOnce = Prefix + "Event.CanOnlyBeAddedOnce";

        /// <summary>Catalog key <c>Kinnect.Services/Event.ChooseRelative</c>.</summary>
        public const string ChooseRelative = Prefix + "Event.ChooseRelative";

        /// <summary>Catalog key <c>Kinnect.Services/Event.CannotCopy</c>.</summary>
        public const string CannotCopy = Prefix + "Event.CannotCopy";

        /// <summary>Catalog key <c>Kinnect.Services/Event.ChooseRelation</c>.</summary>
        public const string ChooseRelation = Prefix + "Event.ChooseRelation";

        /// <summary>Catalog key <c>Kinnect.Services/Event.NotOnTimeline</c>.</summary>
        public const string NotOnTimeline = Prefix + "Event.NotOnTimeline";
    }

    /// <summary>Post text.</summary>
    public static class Post
    {
        /// <summary>Catalog key <c>Kinnect.Services/Post.AuthorNotFound</c>.</summary>
        public const string AuthorNotFound = Prefix + "Post.AuthorNotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Post.NotFound</c>.</summary>
        public const string NotFound = Prefix + "Post.NotFound";
    }

    /// <summary>Settings text.</summary>
    public static class Settings
    {
        /// <summary>Catalog key <c>Kinnect.Services/Settings.InvalidValue</c>.</summary>
        public const string InvalidValue = Prefix + "Settings.InvalidValue";

        /// <summary>Catalog key <c>Kinnect.Services/Settings.NeedExtension</c>.</summary>
        public const string NeedExtension = Prefix + "Settings.NeedExtension";

        /// <summary>Catalog key <c>Kinnect.Services/Settings.UnknownVideoSize</c>.</summary>
        public const string UnknownVideoSize = Prefix + "Settings.UnknownVideoSize";

        /// <summary>Catalog key <c>Kinnect.Services/Settings.InvalidEmail</c>.</summary>
        public const string InvalidEmail = Prefix + "Settings.InvalidEmail";
    }

    /// <summary>Video text.</summary>
    public static class Video
    {
        /// <summary>Catalog key <c>Kinnect.Services/Video.NotFound</c>.</summary>
        public const string NotFound = Prefix + "Video.NotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Video.FileOpen</c>.</summary>
        public const string FileOpen = Prefix + "Video.FileOpen";
    }

    /// <summary>Photo text.</summary>
    public static class Photo
    {
        /// <summary>Catalog key <c>Kinnect.Services/Photo.NotFound</c>.</summary>
        public const string NotFound = Prefix + "Photo.NotFound";

        /// <summary>Catalog key <c>Kinnect.Services/Photo.LoadFailed</c>.</summary>
        public const string LoadFailed = Prefix + "Photo.LoadFailed";

        /// <summary>Catalog key <c>Kinnect.Services/Photo.ExifLocationLocked</c>.</summary>
        public const string ExifLocationLocked = Prefix + "Photo.ExifLocationLocked";
    }

    /// <summary>Document text.</summary>
    public static class Document
    {
        /// <summary>Catalog key <c>Kinnect.Services/Document.NotFound</c>.</summary>
        public const string NotFound = Prefix + "Document.NotFound";
    }

    /// <summary>Email text.</summary>
    public static class Email
    {
        /// <summary>Catalog key <c>Kinnect.Services/Email.MentionedSubject</c>.</summary>
        public const string MentionedSubject = Prefix + "Email.MentionedSubject";

        /// <summary>Catalog key <c>Kinnect.Services/Email.UnreadSubjectOne</c>.</summary>
        public const string UnreadSubjectOne = Prefix + "Email.UnreadSubjectOne";

        /// <summary>Catalog key <c>Kinnect.Services/Email.UnreadSubjectMany</c>.</summary>
        public const string UnreadSubjectMany = Prefix + "Email.UnreadSubjectMany";

        /// <summary>Catalog key <c>Kinnect.Services/Email.MentionedWaiting</c>.</summary>
        public const string MentionedWaiting = Prefix + "Email.MentionedWaiting";

        /// <summary>Catalog key <c>Kinnect.Services/Email.UnreadWaiting</c>.</summary>
        public const string UnreadWaiting = Prefix + "Email.UnreadWaiting";

        /// <summary>Catalog key <c>Kinnect.Services/Email.PluralS</c>.</summary>
        public const string PluralS = Prefix + "Email.PluralS";

        /// <summary>Catalog key <c>Kinnect.Services/Email.Body</c>.</summary>
        public const string Body = Prefix + "Email.Body";
    }
}
