using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Dutch text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "U kunt uzelf niet als partner toevoegen.",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "Deze partnerrelatie bestaat al.",
        [KinnectServicesStrings.Person.NotFound] = "Persoon niet gevonden.",
        [KinnectServicesStrings.Person.NoPersonLinked] = "Er is geen persoonsrecord aan deze gebruiker gekoppeld.",
        [KinnectServicesStrings.Person.AlreadyLinked] = "Dit gebruikersaccount is al aan een andere persoon gekoppeld.",
        [KinnectServicesStrings.Person.SpouseNotFound] = "Partnerrelatie niet gevonden.",
        [KinnectServicesStrings.Person.VersionNotFound] = "Versie niet gevonden.",
        [KinnectServicesStrings.Person.VersionUnreadable] = "De versiegegevens konden niet worden gelezen.",
        [KinnectServicesStrings.Person.ChooseContactType] = "Kies een contacttype.",
        [KinnectServicesStrings.Person.ContactTooLong] = "Contactwaarden mogen maximaal {0} tekens lang zijn.",
        [KinnectServicesStrings.Person.TooManyContacts] = "Een profiel mag maximaal {0} contacten hebben.",
        [KinnectServicesStrings.Person.LinkNeedsName] = "Geef de link een naam.",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "Linknamen mogen maximaal {0} tekens lang zijn.",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "Links hebben een http- of https-adres nodig.",
        [KinnectServicesStrings.Person.TooManyLinks] = "Een profiel mag maximaal {0} links hebben.",
        [KinnectServicesStrings.Chat.MessageRequired] = "Berichtinhoud is verplicht.",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "Ontvangende gebruiker niet gevonden.",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "Ruimtenaam is verplicht.",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "Er bestaat al een ruimte met die naam.",
        [KinnectServicesStrings.Chat.RoomNotFound] = "Ruimte niet gevonden.",
        [KinnectServicesStrings.Chat.MessageNotFound] = "Bericht niet gevonden.",
        [KinnectServicesStrings.Chat.UserNotFound] = "Gebruiker niet gevonden.",
        [KinnectServicesStrings.Backup.InvalidFile] = "Ongeldig back-upbestand.",
        [KinnectServicesStrings.Backup.Unreadable] = "Het back-upbestand kon niet worden gelezen of verwerkt.",
        [KinnectServicesStrings.Backup.Unsupported] = "Niet-ondersteund of leeg back-upbestand.",
        [KinnectServicesStrings.Backup.NoPeople] = "De back-up bevat geen personen.",
        [KinnectServicesStrings.Backup.RestoreFailed] = "Herstellen is mislukt. Er zijn geen wijzigingen toegepast.",
        [KinnectServicesStrings.Backup.FileNameRequired] = "Bestandsnaam is verplicht.",
        [KinnectServicesStrings.Backup.InvalidFileName] = "Ongeldige bestandsnaam.",
        [KinnectServicesStrings.Backup.NotRecognized] = "Geen herkend back-upbestand.",
        [KinnectServicesStrings.Backup.InvalidPath] = "Ongeldig pad.",
        [KinnectServicesStrings.Backup.NotFound] = "Back-upbestand niet gevonden.",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "Die personen staan nog niet in Kinnect.",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "Het archief bevat geen GEDCOM (.ged of .gedcom) en geen GEDCOM X-document.",
        [KinnectServicesStrings.Gedcom.Unreadable] = "Het bestand kon niet als GEDCOM worden gelezen.",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "GEDCOM-import mislukt: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: de geboortekoppeling naar familie {1} is overgeslagen. Een persoon kan maar één paar biologische ouders hebben.",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: de koppeling naar familie {1} is overgeslagen omdat de afstamming '{2}' niet wordt ondersteund. Alleen geboorte, adoptie en pleegzorg worden ondersteund.",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: de koppeling naar familie {1} is overgeslagen omdat die familie niet in het bestand staat.",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: de koppeling naar familie {1} is overgeslagen omdat die in het bestand geen ouders heeft.",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: de {1}-koppeling naar familie {2} is overgeslagen. {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "\"{0}\" overgeslagen: links naar webpagina's en e-mailadressen worden niet geïmporteerd.",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "\"{0}\" overgeslagen: het verwijst naar een map, niet naar een bestand.",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "\"{0}\" is niet gevonden in het zip-bestand.",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "\"{0}\" overgeslagen: het bestand is groter dan {1} MB.",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "\"{0}\" overgeslagen: het bestand kon niet worden gelezen.",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "De GEDCOM verwijst naar {0} mediabestand(en), maar alleen het .ged-bestand is geüpload. Laad een .zip of .gdz omhoog met het GEDCOM-bestand en de mediamappen om ze te importeren.",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} extra mediawaarschuwing(en) niet getoond.",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "Een ouderpaar heeft één of twee personen nodig.",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} vermeldt dezelfde ouder twee keer.",
        [KinnectServicesStrings.Parents.OwnParent] = "Een persoon kan niet de eigen ouder zijn.",
        [KinnectServicesStrings.Parents.OwnAncestor] = "Daardoor zou {0} de eigen voorouder worden.",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} kan niet vóór {1} geboren zijn.",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "De ouders van {0} kunnen niet worden gedateerd vóór de geboorte.",
        [KinnectServicesStrings.Parents.ThatPerson] = "Die persoon",
        [KinnectServicesStrings.Parents.Hidden] = "Die ouders kunnen niet worden toegevoegd.",
        [KinnectServicesStrings.Parents.ChooseType] = "Kies geboorte, adoptie of pleegzorg.",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "Een ouderpaar heeft een vader, een moeder of beide nodig.",
        [KinnectServicesStrings.Parents.PersonGone] = "Die persoon hoort niet meer bij de familie.",
        [KinnectServicesStrings.Parents.NeedRealDate] = "Gebruik een echte datum, zoals 1987, 1987-06 of 1987-06-14.",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} heeft al biologische ouders.",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} heeft dat ouderpaar al.",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "Alleen een beheerder of de persoon zelf kan beperken wie deze ouders ziet.",
        [KinnectServicesStrings.Parents.Gone] = "Die ouders zijn er niet meer.",
        [KinnectServicesStrings.Event.NotFound] = "Gebeurtenis niet gevonden.",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} kan maar één keer worden toegevoegd.",
        [KinnectServicesStrings.Event.ChooseRelative] = "Kies minstens één familielid.",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} hoort bij één persoon en kan niet worden gekopieerd.",
        [KinnectServicesStrings.Event.ChooseRelation] = "Kies een partner, ouder, broer of zus, of kind.",
        [KinnectServicesStrings.Event.NotOnTimeline] = "Dit gebeurtenistype wordt niet op de tijdlijn bewaard.",
        [KinnectServicesStrings.Post.AuthorNotFound] = "Auteurspersoon niet gevonden.",
        [KinnectServicesStrings.Post.NotFound] = "Bijdrage niet gevonden.",
        [KinnectServicesStrings.Settings.InvalidValue] = "Ongeldige waarde.",
        [KinnectServicesStrings.Settings.NeedExtension] = "Sta minstens één bestandsextensie toe.",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' is geen videogrootte die FFmpeg kent. Probeer Hd720 of Hd1080.",
        [KinnectServicesStrings.Settings.InvalidEmail] = "Dat is geen geldig e-mailadres.",
        [KinnectServicesStrings.Video.NotFound] = "Video niet gevonden.",
        [KinnectServicesStrings.Video.FileOpen] = "Het videobestand is nog geopend in een ander programma en kon daarom niet worden verwijderd.",
        [KinnectServicesStrings.Photo.NotFound] = "Foto niet gevonden.",
        [KinnectServicesStrings.Photo.LoadFailed] = "De gemaakte foto kon niet worden geladen.",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "Deze foto heeft GPS-coördinaten uit EXIF, daarom zijn locatiewijzigingen niet toegestaan.",
        [KinnectServicesStrings.Document.NotFound] = "Document niet gevonden.",
        [KinnectServicesStrings.Email.MentionedSubject] = "U bent genoemd op Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "U hebt een ongelezen bericht op Kinnect",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "U hebt {0} ongelezen berichten op Kinnect",
        [KinnectServicesStrings.Email.MentionedWaiting] = "U bent genoemd op Kinnect ({0} ongelezen bericht{1}).",
        [KinnectServicesStrings.Email.UnreadWaiting] = "U hebt {0} ongelezen bericht{1} op Kinnect.",
        [KinnectServicesStrings.Email.PluralS] = "en",
        [KinnectServicesStrings.Email.Body] = "Hallo {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nMeld u aan om te lezen en te antwoorden.\r\n\r\n— Het Kinnect-team",
    };
}
