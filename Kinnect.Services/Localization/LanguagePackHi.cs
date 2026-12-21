using Localize;

namespace Kinnect.Services.Localization;

/// <summary>Hindi text for service messages, GEDCOM warnings, and emails.</summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <summary>The strings for this culture.</summary>
    internal static IReadOnlyDictionary<string, string> Text { get; } = Build();

    /// <inheritdoc />
    public string? CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>(Text, StringComparer.Ordinal);

    private static Dictionary<string, string> Build() => new(StringComparer.Ordinal)
    {
        [KinnectServicesStrings.Person.CannotAddSelfAsSpouse] = "स्वयं को जीवनसाथी के रूप में नहीं जोड़ा जा सकता।",
        [KinnectServicesStrings.Person.SpouseAlreadyExists] = "जीवनसाथी संबंध पहले से मौजूद है।",
        [KinnectServicesStrings.Person.NotFound] = "व्यक्ति नहीं मिला।",
        [KinnectServicesStrings.Person.NoPersonLinked] = "इस उपयोगकर्ता से कोई व्यक्ति रिकॉर्ड जुड़ा नहीं है।",
        [KinnectServicesStrings.Person.AlreadyLinked] = "यह उपयोगकर्ता खाता पहले से किसी अन्य व्यक्ति से जुड़ा है।",
        [KinnectServicesStrings.Person.SpouseNotFound] = "जीवनसाथी संबंध नहीं मिला।",
        [KinnectServicesStrings.Person.VersionNotFound] = "संस्करण नहीं मिला।",
        [KinnectServicesStrings.Person.VersionUnreadable] = "संस्करण डेटा पढ़ा नहीं जा सका।",
        [KinnectServicesStrings.Person.ChooseContactType] = "संपर्क प्रकार चुनें।",
        [KinnectServicesStrings.Person.ContactTooLong] = "संपर्क मान अधिकतम {0} अक्षर के हो सकते हैं।",
        [KinnectServicesStrings.Person.TooManyContacts] = "एक प्रोफ़ाइल में अधिकतम {0} संपर्क हो सकते हैं।",
        [KinnectServicesStrings.Person.LinkNeedsName] = "लिंक को एक नाम दें।",
        [KinnectServicesStrings.Person.LinkNameTooLong] = "लिंक नाम अधिकतम {0} अक्षर के हो सकते हैं।",
        [KinnectServicesStrings.Person.LinkNeedsHttp] = "लिंक के लिए http या https पता चाहिए।",
        [KinnectServicesStrings.Person.TooManyLinks] = "एक प्रोफ़ाइल में अधिकतम {0} लिंक हो सकते हैं।",
        [KinnectServicesStrings.Chat.MessageRequired] = "संदेश सामग्री आवश्यक है।",
        [KinnectServicesStrings.Chat.RecipientNotFound] = "प्राप्तकर्ता उपयोगकर्ता नहीं मिला।",
        [KinnectServicesStrings.Chat.RoomNameRequired] = "कक्ष का नाम आवश्यक है।",
        [KinnectServicesStrings.Chat.RoomNameTaken] = "उस नाम का कक्ष पहले से मौजूद है।",
        [KinnectServicesStrings.Chat.RoomNotFound] = "कक्ष नहीं मिला।",
        [KinnectServicesStrings.Chat.MessageNotFound] = "संदेश नहीं मिला।",
        [KinnectServicesStrings.Chat.UserNotFound] = "उपयोगकर्ता नहीं मिला।",
        [KinnectServicesStrings.Backup.InvalidFile] = "बैकअप फ़ाइल अमान्य है।",
        [KinnectServicesStrings.Backup.Unreadable] = "बैकअप फ़ाइल पढ़ी या समझी नहीं जा सकी।",
        [KinnectServicesStrings.Backup.Unsupported] = "असमर्थित या खाली बैकअप फ़ाइल।",
        [KinnectServicesStrings.Backup.NoPeople] = "बैकअप में कोई व्यक्ति नहीं है।",
        [KinnectServicesStrings.Backup.RestoreFailed] = "पुनर्स्थापना विफल रही। कोई परिवर्तन लागू नहीं हुआ।",
        [KinnectServicesStrings.Backup.FileNameRequired] = "फ़ाइल नाम आवश्यक है।",
        [KinnectServicesStrings.Backup.InvalidFileName] = "फ़ाइल नाम अमान्य है।",
        [KinnectServicesStrings.Backup.NotRecognized] = "यह पहचानी गई बैकअप फ़ाइल नहीं है।",
        [KinnectServicesStrings.Backup.InvalidPath] = "पथ अमान्य है।",
        [KinnectServicesStrings.Backup.NotFound] = "बैकअप फ़ाइल नहीं मिली।",
        [KinnectServicesStrings.Graph.PeopleNotInKinnect] = "वे लोग अभी Kinnect में नहीं हैं।",
        [KinnectServicesStrings.Gedcom.ArchiveMissingTree] = "संग्रह में GEDCOM (.ged या .gedcom) या GEDCOM X दस्तावेज़ नहीं है।",
        [KinnectServicesStrings.Gedcom.Unreadable] = "फ़ाइल को GEDCOM के रूप में नहीं पढ़ा जा सका।",
        [KinnectServicesStrings.Gedcom.ImportFailed] = "GEDCOM आयात विफल: {0}",
        [KinnectServicesStrings.Gedcom.SkippedBirthLink] = "{0}: परिवार {1} से जन्म लिंक छोड़ दिया गया। किसी व्यक्ति के जन्म माता-पिता का केवल एक सेट हो सकता है।",
        [KinnectServicesStrings.Gedcom.UnsupportedPedigree] = "{0}: वंशावली '{2}' समर्थित नहीं है, इसलिए परिवार {1} का लिंक छोड़ दिया गया। केवल जन्म, गोद लेना और पालन-पोषण समर्थित हैं।",
        [KinnectServicesStrings.Gedcom.FamilyMissing] = "{0}: वह परिवार फ़ाइल में नहीं है, इसलिए परिवार {1} का लिंक छोड़ दिया गया।",
        [KinnectServicesStrings.Gedcom.FamilyHasNoParents] = "{0}: फ़ाइल में उसके माता-पिता नहीं हैं, इसलिए परिवार {1} का लिंक छोड़ दिया गया।",
        [KinnectServicesStrings.Gedcom.SkippedParentLink] = "{0}: परिवार {2} से {1} लिंक छोड़ दिया गया। {3}",
        [KinnectServicesStrings.Gedcom.SkippedWebLink] = "\"{0}\" छोड़ दिया गया: वेब पेज और ईमेल पते के लिंक आयात नहीं होते।",
        [KinnectServicesStrings.Gedcom.SkippedFolder] = "\"{0}\" छोड़ दिया गया: यह फ़ाइल नहीं, फ़ोल्डर बताता है।",
        [KinnectServicesStrings.Gedcom.MediaNotInZip] = "zip फ़ाइल में \"{0}\" नहीं मिला।",
        [KinnectServicesStrings.Gedcom.MediaTooLarge] = "\"{0}\" छोड़ दिया गया: फ़ाइल {1} MB से बड़ी है।",
        [KinnectServicesStrings.Gedcom.MediaUnreadable] = "\"{0}\" छोड़ दिया गया: फ़ाइल पढ़ी नहीं जा सकी।",
        [KinnectServicesStrings.Gedcom.MediaNeedsZip] = "GEDCOM {0} मीडिया फ़ाइल का उल्लेख करता है, लेकिन केवल .ged अपलोड हुई। उन्हें आयात करने के लिए GEDCOM फ़ाइल और उसके मीडिया फ़ोल्डर वाली .zip या .gdz अपलोड करें।",
        [KinnectServicesStrings.Gedcom.MoreMediaWarnings] = "{0} और मीडिया चेतावनियाँ नहीं दिखाई गईं।",
        [KinnectServicesStrings.Parents.NeedsOneOrTwo] = "माता-पिता के सेट में एक या दो व्यक्ति चाहिए।",
        [KinnectServicesStrings.Parents.SameParentTwice] = "{0} एक ही माता या पिता को दो बार सूचीबद्ध करता है।",
        [KinnectServicesStrings.Parents.OwnParent] = "कोई व्यक्ति अपना माता या पिता नहीं हो सकता।",
        [KinnectServicesStrings.Parents.OwnAncestor] = "इससे {0} अपना ही पूर्वज बन जाएगा।",
        [KinnectServicesStrings.Parents.BornBeforeParent] = "{0} का जन्म {1} से पहले नहीं हो सकता।",
        [KinnectServicesStrings.Parents.DatedBeforeBirth] = "{0} के माता-पिता की तिथि उनके जन्म से पहले नहीं हो सकती।",
        [KinnectServicesStrings.Parents.ThatPerson] = "वह व्यक्ति",
        [KinnectServicesStrings.Parents.Hidden] = "वे माता-पिता नहीं जोड़े जा सकते।",
        [KinnectServicesStrings.Parents.ChooseType] = "जन्म, गोद लेना या पालन-पोषण चुनें।",
        [KinnectServicesStrings.Parents.NeedsFatherOrMother] = "माता-पिता के सेट में पिता, माता या दोनों चाहिए।",
        [KinnectServicesStrings.Parents.PersonGone] = "वह व्यक्ति अब परिवार में नहीं है।",
        [KinnectServicesStrings.Parents.NeedRealDate] = "वास्तविक तिथि उपयोग करें, जैसे 1987, 1987-06 या 1987-06-14।",
        [KinnectServicesStrings.Parents.AlreadyHasBirthParents] = "{0} के जन्म माता-पिता पहले से हैं।",
        [KinnectServicesStrings.Parents.AlreadyHasSet] = "{0} के पास माता-पिता का वह सेट पहले से है।",
        [KinnectServicesStrings.Parents.VisibilityForbidden] = "केवल व्यवस्थापक या स्वयं व्यक्ति यह सीमित कर सकते हैं कि इन माता-पिता को कौन देखे।",
        [KinnectServicesStrings.Parents.Gone] = "वे माता-पिता अब वहाँ नहीं हैं।",
        [KinnectServicesStrings.Event.NotFound] = "घटना नहीं मिली।",
        [KinnectServicesStrings.Event.CanOnlyBeAddedOnce] = "{0} केवल एक बार जोड़ा जा सकता है।",
        [KinnectServicesStrings.Event.ChooseRelative] = "कम से कम एक रिश्तेदार चुनें।",
        [KinnectServicesStrings.Event.CannotCopy] = "{0} एक व्यक्ति का है और कॉपी नहीं किया जा सकता।",
        [KinnectServicesStrings.Event.ChooseRelation] = "जीवनसाथी, माता या पिता, भाई-बहन या संतान चुनें।",
        [KinnectServicesStrings.Event.NotOnTimeline] = "यह घटना प्रकार समयरेखा पर संग्रहीत नहीं होता।",
        [KinnectServicesStrings.Post.AuthorNotFound] = "लेखक व्यक्ति नहीं मिला।",
        [KinnectServicesStrings.Post.NotFound] = "पोस्ट नहीं मिली।",
        [KinnectServicesStrings.Settings.InvalidValue] = "मान अमान्य है।",
        [KinnectServicesStrings.Settings.NeedExtension] = "कम से कम एक फ़ाइल एक्सटेंशन अनुमति दें।",
        [KinnectServicesStrings.Settings.UnknownVideoSize] = "'{0}' FFmpeg को ज्ञात वीडियो आकार नहीं है। Hd720 या Hd1080 आज़माएँ।",
        [KinnectServicesStrings.Settings.InvalidEmail] = "यह मान्य ईमेल पता नहीं है।",
        [KinnectServicesStrings.Video.NotFound] = "वीडियो नहीं मिला।",
        [KinnectServicesStrings.Video.FileOpen] = "वीडियो फ़ाइल अभी किसी अन्य प्रोग्राम में खुली है, इसलिए हटाई नहीं जा सकी।",
        [KinnectServicesStrings.Photo.NotFound] = "फ़ोटो नहीं मिली।",
        [KinnectServicesStrings.Photo.LoadFailed] = "बनाई गई फ़ोटो लोड नहीं हो सकी।",
        [KinnectServicesStrings.Photo.ExifLocationLocked] = "इस फ़ोटो में EXIF से GPS निर्देशांक हैं और स्थान संपादन की अनुमति नहीं है।",
        [KinnectServicesStrings.Document.NotFound] = "दस्तावेज़ नहीं मिला।",
        [KinnectServicesStrings.Email.MentionedSubject] = "Kinnect पर आपका उल्लेख किया गया",
        [KinnectServicesStrings.Email.UnreadSubjectOne] = "Kinnect पर आपका एक अपठित संदेश है",
        [KinnectServicesStrings.Email.UnreadSubjectMany] = "Kinnect पर आपके {0} अपठित संदेश हैं",
        [KinnectServicesStrings.Email.MentionedWaiting] = "Kinnect पर आपका उल्लेख किया गया ({0} अपठित संदेश{1})।",
        [KinnectServicesStrings.Email.UnreadWaiting] = "Kinnect पर आपके लिए {0} अपठित संदेश{1} प्रतीक्षा में हैं।",
        [KinnectServicesStrings.Email.PluralS] = "ें",
        [KinnectServicesStrings.Email.Body] = "नमस्ते {0},\r\n\r\n{1}\r\n\r\n{2}\r\n\r\nपढ़ने और उत्तर देने के लिए लॉग इन करें।\r\n\r\n— Kinnect टीम",
    };
}
