using Localize;

namespace Kinnect.Localization;

/// <summary>Hindi text for Kinnect pages, navigation, and sign-in.</summary>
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
        [KinnectStrings.Shell.SearchPeople] = "लोग खोजें",
        [KinnectStrings.Shell.MyProfile] = "मेरी प्रोफ़ाइल",
        [KinnectStrings.Shell.Home] = "होम",
        [KinnectStrings.Shell.FamilyTree] = "वंश वृक्ष",
        [KinnectStrings.Shell.Map] = "मानचित्र",
        [KinnectStrings.Shell.Messages] = "संदेश",
        [KinnectStrings.Shell.PersonBackups] = "व्यक्ति बैकअप",
        [KinnectStrings.Shell.Settings] = "सेटिंग्स",
        [KinnectStrings.Shell.Logs] = "लॉग",
        [KinnectStrings.Shell.Jobs] = "कार्य",
        [KinnectStrings.Shell.Users] = "उपयोगकर्ता",
        [KinnectStrings.Shell.Admin] = "व्यवस्थापन",
        [KinnectStrings.Common.Loading] = "लोड हो रहा है…",
        [KinnectStrings.Common.Save] = "सहेजें",
        [KinnectStrings.Common.Cancel] = "रद्द करें",
        [KinnectStrings.Common.Edit] = "संपादित करें",
        [KinnectStrings.Common.Delete] = "हटाएँ",
        [KinnectStrings.Common.Close] = "बंद करें",
        [KinnectStrings.Common.Copy] = "कॉपी करें",
        [KinnectStrings.Common.Post] = "पोस्ट करें",
        [KinnectStrings.Common.Name] = "नाम",
        [KinnectStrings.Common.Email] = "ईमेल",
        [KinnectStrings.Common.Year] = "वर्ष",
        [KinnectStrings.Common.Month] = "माह",
        [KinnectStrings.Common.Day] = "दिन",
        [KinnectStrings.Common.Title] = "शीर्षक",
        [KinnectStrings.Common.Description] = "विवरण",
        [KinnectStrings.Common.Place] = "स्थान",
        [KinnectStrings.Common.Tags] = "टैग",
        [KinnectStrings.Common.Male] = "पुरुष",
        [KinnectStrings.Common.Female] = "महिला",
        [KinnectStrings.Common.Unknown] = "अज्ञात",
        [KinnectStrings.Common.Sex] = "लिंग",
        [KinnectStrings.Common.GivenNames] = "दिए गए नाम",
        [KinnectStrings.Common.FamilyName] = "कुलनाम",
        [KinnectStrings.Common.DateUnknown] = "तिथि अज्ञात",
        [KinnectStrings.Common.NoMatches] = "कोई मेल नहीं।",
        [KinnectStrings.Common.Actions] = "क्रियाएँ",
        [KinnectStrings.Common.Upload] = "अपलोड",
        [KinnectStrings.Common.Photo] = "फ़ोटो",
        [KinnectStrings.Common.Video] = "वीडियो",
        [KinnectStrings.Common.Document] = "दस्तावेज़",
        [KinnectStrings.Common.People] = "लोग",
        [KinnectStrings.Common.Events] = "घटनाएँ",
        [KinnectStrings.Common.Photos] = "फ़ोटो",
        [KinnectStrings.Common.Videos] = "वीडियो",
        [KinnectStrings.Common.Documents] = "दस्तावेज़",
        [KinnectStrings.Common.Notes] = "टिप्पणियाँ",
        [KinnectStrings.Common.Contacts] = "संपर्क",
        [KinnectStrings.Home.Title] = "होम",
        [KinnectStrings.Home.NotLinked] = "आपका खाता अभी किसी व्यक्ति से जुड़ा नहीं है।",
        [KinnectStrings.Home.GetStarted] = "शुरू करें",
        [KinnectStrings.Home.LoadingFeed] = "फ़ीड लोड हो रही है…",
        [KinnectStrings.Home.SharePlaceholder] = "परिवार के साथ कुछ साझा करें",
        [KinnectStrings.Home.EmptyTitle] = "यहाँ अभी कुछ नहीं है",
        [KinnectStrings.Home.EmptyDescription] = "परिवार की पोस्ट, फ़ोटो और वीडियो यहाँ दिखेंगी।",
        [KinnectStrings.People.Title] = "लोग",
        [KinnectStrings.People.Searching] = "खोज जारी है…",
        [KinnectStrings.People.NoOneMatches] = "कोई मेल नहीं खाता",
        [KinnectStrings.People.TryDifferentName] = "कोई दूसरा नाम आज़माएँ।",
        [KinnectStrings.People.Deceased] = "दिवंगत",
        [KinnectStrings.Tree.Title] = "वंश वृक्ष",
        [KinnectStrings.Tree.People] = "लोग",
        [KinnectStrings.Tree.ExportGedcom] = "GEDCOM निर्यात करें",
        [KinnectStrings.Tree.FindMe] = "मुझे खोजें",
        [KinnectStrings.Tree.Loading] = "परिवार लोड हो रहा है…",
        [KinnectStrings.Tree.ViewProfile] = "प्रोफ़ाइल देखें",
        [KinnectStrings.Tree.NotLinked] = "किसी से जुड़ा नहीं",
        [KinnectStrings.Map.Title] = "मानचित्र",
        [KinnectStrings.Map.EmptyTitle] = "अभी कोई स्थान नहीं",
        [KinnectStrings.Map.EmptyDescription] = "प्रोफ़ाइल पर स्थान जोड़ें और वह यहाँ दिखेगा।",
        [KinnectStrings.Map.EventTitle] = "घटना मानचित्र",
        [KinnectStrings.Map.EventDescription] = "दिनांकित घटनाएँ सबसे पुरानी से नवीनतम तक जुड़ी हैं।",
        [KinnectStrings.Map.NoEventPlaces] = "कोई घटना स्थान नहीं",
        [KinnectStrings.Map.EventsNeedLocation] = "स्थान वाली घटनाएँ इस मानचित्र पर दिखेंगी।",
        [KinnectStrings.Map.WithoutLocation] = "{0} बिना स्थान के",
        [KinnectStrings.Map.EventsSuffix] = "{0} — घटनाएँ",
        [KinnectStrings.Map.PhotoTitle] = "फ़ोटो मानचित्र",
        [KinnectStrings.Map.NoPhotoPlaces] = "कोई फ़ोटो स्थान नहीं",
        [KinnectStrings.Map.PhotosNeedCoordinates] = "निर्देशांक वाली फ़ोटो इस मानचित्र पर दिखेंगी।",
        [KinnectStrings.Map.PhotosSuffix] = "{0} — फ़ोटो",
        [KinnectStrings.Map.OnePhotoNoLocation] = "1 फ़ोटो का स्थान नहीं है।",
        [KinnectStrings.Map.ManyPhotosNoLocation] = "{0} फ़ोटो का स्थान नहीं है।",
        [KinnectStrings.Onboarding.Title] = "स्वागत है",
        [KinnectStrings.Onboarding.Welcome] = "Kinnect में आपका स्वागत है",
        [KinnectStrings.Onboarding.ThisIsMe] = "यह मैं हूँ",
        [KinnectStrings.Onboarding.CreateProfile] = "मेरी प्रोफ़ाइल बनाएँ",
        [KinnectStrings.Onboarding.WhichPerson] = "आप कौन से व्यक्ति हैं?",
        [KinnectStrings.Onboarding.AlreadyInTree] = "मैं पहले से वृक्ष में हूँ",
        [KinnectStrings.Onboarding.ImportedMustChoose] = "यह वृक्ष आयात किया गया है, इसलिए आपका खाता इनमें से कोई व्यक्ति होना चाहिए।",
        [KinnectStrings.Onboarding.SearchByName] = "नाम से खोजें",
        [KinnectStrings.Onboarding.NoOneMatches] = "उस खोज से कोई मेल नहीं खाता।",
        [KinnectStrings.Onboarding.ImportGedcom] = "GEDCOM आयात करें",
        [KinnectStrings.Onboarding.ImportHint] = "अपना मौजूदा वृक्ष आयात करें, फिर अपना नाम चुनें। यह केवल एक बार किया जा सकता है।",
        [KinnectStrings.Onboarding.ImportFormats] = "GEDCOM 5.5, 5.5.1, 5.5.5 और 7.0 .ged या .gedcom फ़ाइल हो सकते हैं। .zip या .gdz (GEDZIP) में साथ की फ़ोटो शामिल हो सकती हैं। GEDCOM X को JSON, XML, या दस्तावेज़ और उसके मीडिया की zip के रूप में स्वीकार किया जाता है। अकेली JSON या XML फ़ाइल में चित्र शामिल नहीं होते। .gdz फ़ाइल एक zip संग्रह है; स्वयं निकालने के लिए उसका नाम .zip कर दें।",
        [KinnectStrings.Onboarding.ImportButton] = "GEDCOM आयात करें",
        [KinnectStrings.Onboarding.ImportSummary] = "आयात सारांश",
        [KinnectStrings.Onboarding.PhotosNotFound] = "फ़ोटो नहीं मिलीं",
        [KinnectStrings.Onboarding.MediaSkipped] = "मीडिया छोड़ दिया गया",
        [KinnectStrings.Onboarding.ChooseFromImported] = "आयातित वृक्ष से अपना नाम चुनें।",
        [KinnectStrings.Onboarding.EnterGivenNames] = "अपने दिए गए नाम दर्ज करें।",
        [KinnectStrings.Onboarding.CannotLink] = "उस व्यक्ति को जोड़ा नहीं जा सकता।",
        [KinnectStrings.Onboarding.ImportComplete] = "आयात पूरा हुआ।",
        [KinnectStrings.Onboarding.ImportCompleteChoose] = "आयात पूरा हुआ। अपना नाम चुनें।",
        [KinnectStrings.Profile.Title] = "प्रोफ़ाइल",
        [KinnectStrings.Profile.NotFound] = "व्यक्ति नहीं मिला",
        [KinnectStrings.Profile.ViewOnTree] = "वृक्ष पर देखें",
        [KinnectStrings.Profile.EventMap] = "घटना मानचित्र",
        [KinnectStrings.Profile.PhotoMap] = "फ़ोटो मानचित्र",
        [KinnectStrings.Profile.About] = "परिचय",
        [KinnectStrings.Profile.Posts] = "पोस्ट",
        [KinnectStrings.Profile.Timeline] = "समयरेखा",
        [KinnectStrings.Profile.NamePrefix] = "उपसर्ग",
        [KinnectStrings.Profile.Suffix] = "प्रत्यय",
        [KinnectStrings.Profile.FamilyNameFirst] = "कुलनाम पहले आता है",
        [KinnectStrings.Profile.FamilyNameFirstHint] = "उन नामों के लिए जिनमें कुलनाम पहले लिखा जाता है, जैसे Nguyen Thanh Ha।",
        [KinnectStrings.Profile.Nickname] = "उपनाम",
        [KinnectStrings.Profile.Occupation] = "व्यवसाय",
        [KinnectStrings.Profile.Education] = "शिक्षा",
        [KinnectStrings.Profile.Religion] = "धर्म",
        [KinnectStrings.Profile.Deceased] = "दिवंगत",
        [KinnectStrings.Profile.Links] = "लिंक",
        [KinnectStrings.Profile.UserAccount] = "उपयोगकर्ता खाता",
        [KinnectStrings.Profile.NoUnlinkedAccounts] = "कोई अनजुड़ा खाता नहीं।",
        [KinnectStrings.Profile.SelectUser] = "उपयोगकर्ता चुनें",
        [KinnectStrings.Profile.LinkUser] = "उपयोगकर्ता जोड़ें",
        [KinnectStrings.Profile.ThisIsNotMe] = "यह मैं नहीं हूँ",
        [KinnectStrings.Profile.UnlinkUser] = "उपयोगकर्ता हटाएँ",
        [KinnectStrings.Profile.ProfilePicture] = "प्रोफ़ाइल चित्र",
        [KinnectStrings.Profile.UploadPicture] = "चित्र अपलोड करें",
        [KinnectStrings.Profile.ContactInfo] = "संपर्क जानकारी",
        [KinnectStrings.Profile.Location] = "स्थान",
        [KinnectStrings.Profile.AddLink] = "लिंक जोड़ें",
        [KinnectStrings.Profile.RemoveLink] = "लिंक हटाएँ",
        [KinnectStrings.Profile.AddContact] = "संपर्क जोड़ें",
        [KinnectStrings.Profile.ContactPlaceholder] = "पता, संख्या या URL",
        [KinnectStrings.Profile.MoveUp] = "ऊपर ले जाएँ",
        [KinnectStrings.Profile.MoveDown] = "नीचे ले जाएँ",
        [KinnectStrings.Profile.RemoveContact] = "संपर्क हटाएँ",
        [KinnectStrings.Profile.WritePost] = "पोस्ट लिखें",
        [KinnectStrings.Profile.EditEvent] = "घटना संपादित करें",
        [KinnectStrings.Profile.CopyToRelatives] = "रिश्तेदारों को कॉपी करें",
        [KinnectStrings.Profile.DeleteEvent] = "घटना हटाएँ",
        [KinnectStrings.Profile.AddEvent] = "घटना जोड़ें",
        [KinnectStrings.Profile.PlaceSearch] = "स्थान खोज",
        [KinnectStrings.Profile.SearchMedia] = "शीर्षक, विवरण या टैग खोजें",
        [KinnectStrings.Profile.Anyone] = "कोई भी",
        [KinnectStrings.Profile.LocationFromPhoto] = "स्थान फ़ोटो से आता है और {0}, {1} ही रहता है।",
        [KinnectStrings.Profile.LocationValue] = "स्थान: {0}, {1}",
        [KinnectStrings.Profile.ApplyToRelatives] = "रिश्तेदारों पर लागू करें?",
        [KinnectStrings.Profile.ApplyToRelativesConfirm] = "रिश्तेदारों पर लागू करें?",
        [KinnectStrings.Profile.AddPhoto] = "फ़ोटो जोड़ें",
        [KinnectStrings.Profile.UploadPhoto] = "फ़ोटो अपलोड करें",
        [KinnectStrings.Profile.EditPhoto] = "फ़ोटो संपादित करें",
        [KinnectStrings.Profile.CommaSeparated] = "अल्पविराम से अलग",
        [KinnectStrings.Profile.PhotoPlace] = "फ़ोटो स्थान",
        [KinnectStrings.Profile.LinkedEvents] = "जुड़ी घटनाएँ",
        [KinnectStrings.Profile.AddVideo] = "वीडियो जोड़ें",
        [KinnectStrings.Profile.UploadVideo] = "वीडियो अपलोड करें",
        [KinnectStrings.Profile.EditVideo] = "वीडियो संपादित करें",
        [KinnectStrings.Profile.Processing] = "प्रसंस्करण…",
        [KinnectStrings.Profile.AddDocument] = "दस्तावेज़ जोड़ें",
        [KinnectStrings.Profile.TagsCommaSeparated] = "टैग, अल्पविराम से अलग",
        [KinnectStrings.Profile.UploadDocument] = "दस्तावेज़ अपलोड करें",
        [KinnectStrings.Profile.EditDocument] = "दस्तावेज़ संपादित करें",
        [KinnectStrings.Profile.KnownAs] = "{0} के नाम से जाने जाते हैं",
        [KinnectStrings.Profile.ToPerson] = "{0} को",
        [KinnectStrings.Profile.FromPerson] = "{0} से",
        [KinnectStrings.Profile.Parents] = "माता-पिता",
        [KinnectStrings.Profile.NoParents] = "कोई माता-पिता दर्ज नहीं।",
        [KinnectStrings.Profile.Primary] = "मुख्य",
        [KinnectStrings.Profile.WhoCanSeeThis] = "इसे कौन देख सकता है",
        [KinnectStrings.Profile.OpenInTree] = "वंश वृक्ष में खोलें",
        [KinnectStrings.Profile.FamilyMember] = "परिवार सदस्य",
        [KinnectStrings.Profile.VisibilitySaved] = "सहेजा गया कि इन माता-पिता को कौन देख सकता है।",
        [KinnectStrings.Profile.SpouseRelationships] = "जीवनसाथी संबंध",
        [KinnectStrings.Profile.SpouseEditHint] = "प्रत्येक जोड़े के लिए सगाई, विवाह या तलाक का विवरण दर्ज करने हेतु नीचे के बॉक्स चुनें।",
        [KinnectStrings.Profile.NoSpouseLinks] = "कोई जीवनसाथी लिंक दर्ज नहीं।",
        [KinnectStrings.Profile.AddEngagement] = "सगाई जोड़ें",
        [KinnectStrings.Profile.AddMarriage] = "विवाह जोड़ें",
        [KinnectStrings.Profile.AddDivorce] = "तलाक जोड़ें",
        [KinnectStrings.Profile.SaveDates] = "तिथियाँ सहेजें",
        [KinnectStrings.Profile.Engaged] = "सगाई: {0}",
        [KinnectStrings.Profile.Married] = "विवाहित: {0}",
        [KinnectStrings.Profile.Divorced] = "तलाकशुदा: {0}",
        [KinnectStrings.Profile.Annotate] = "एनोटेट करें",
        [KinnectStrings.Profile.ApplyFamilyNameFirst] = "क्या कुलनाम '{0}' वाले प्रत्यक्ष पूर्वजों और वंशजों के लिए भी कुलनाम पहले दिखाएँ?",
        [KinnectStrings.Profile.ApplyGivenNamesFirst] = "क्या कुलनाम '{0}' वाले प्रत्यक्ष पूर्वजों और वंशजों के लिए भी दिए गए नाम पहले दिखाएँ?",
        [KinnectStrings.Profile.Saved] = "सहेजा गया।",
        [KinnectStrings.Profile.PhotoSaved] = "फ़ोटो सहेजी गई।",
        [KinnectStrings.Profile.VideoSaved] = "वीडियो सहेजा गया।",
        [KinnectStrings.Profile.DocumentSaved] = "दस्तावेज़ सहेजा गया।",
        [KinnectStrings.Profile.PictureSaved] = "चित्र सहेजा गया।",
        [KinnectStrings.Profile.SpouseDatesSaved] = "जीवनसाथी तिथियाँ सहेजी गईं।",
        [KinnectStrings.Profile.EventSaved] = "घटना सहेजी गई।",
        [KinnectStrings.Profile.EventAdded] = "घटना जोड़ी गई।",
        [KinnectStrings.Profile.DeleteNamed] = "{0} हटाएँ?",
        [KinnectStrings.Profile.PhotoDeleted] = "फ़ोटो हटाई गई।",
        [KinnectStrings.Profile.VideoDeleted] = "वीडियो हटाया गया।",
        [KinnectStrings.Profile.DocumentDeleted] = "दस्तावेज़ हटाया गया।",
        [KinnectStrings.Profile.ThisEvent] = "यह घटना",
        [KinnectStrings.Profile.EventDeleted] = "घटना हटाई गई।",
        [KinnectStrings.Profile.RelativesAlreadyHaveEvent] = "उन रिश्तेदारों के पास यह घटना पहले से है।",
        [KinnectStrings.Profile.CopiedToOne] = "1 रिश्तेदार को कॉपी किया गया।",
        [KinnectStrings.Profile.CopiedToMany] = "{0} रिश्तेदारों को कॉपी किया गया।",
        [KinnectStrings.Profile.SelectUserToLink] = "जोड़ने के लिए उपयोगकर्ता चुनें।",
        [KinnectStrings.Profile.AccountLinked] = "खाता जोड़ा गया।",
        [KinnectStrings.Profile.UnlinkedChoosePerson] = "खाता हटाया गया। सही व्यक्ति चुनें।",
        [KinnectStrings.Profile.UnlinkedAndLocked] = "खाता हटाया और लॉक किया गया।",
        [KinnectStrings.Profile.Event] = "घटना",
        [KinnectStrings.AdminUsers.Title] = "उपयोगकर्ता",
        [KinnectStrings.AdminUsers.Role] = "भूमिका",
        [KinnectStrings.AdminUsers.Person] = "व्यक्ति",
        [KinnectStrings.AdminUsers.Unlink] = "हटाएँ",
        [KinnectStrings.AdminUsers.NoUnlinkedPeople] = "कोई अनजुड़ा व्यक्ति नहीं",
        [KinnectStrings.AdminUsers.SelectPerson] = "व्यक्ति चुनें",
        [KinnectStrings.AdminUsers.Link] = "जोड़ें",
        [KinnectStrings.AdminUsers.LinkBeforeApproving] = "स्वीकृत करने से पहले व्यक्ति जोड़ें",
        [KinnectStrings.AdminUsers.Approve] = "स्वीकृत करें",
        [KinnectStrings.AdminUsers.Lock] = "लॉक करें",
        [KinnectStrings.AdminUsers.SelectPersonToLink] = "जोड़ने के लिए व्यक्ति चुनें।",
        [KinnectStrings.AdminUsers.AccountLinked] = "खाता जोड़ा गया।",
        [KinnectStrings.AdminUsers.UnlinkedChoosePerson] = "खाता हटाया गया। सही व्यक्ति चुनें।",
        [KinnectStrings.AdminUsers.UnlinkedAndLocked] = "खाता हटाया और लॉक किया गया।",
        [KinnectStrings.AdminUsers.LinkBeforeApproveToast] = "स्वीकृत करने से पहले इस खाते को किसी व्यक्ति से जोड़ें।",
        [KinnectStrings.AdminBackups.Title] = "व्यक्ति बैकअप",
        [KinnectStrings.AdminBackups.BackUpNow] = "अभी बैकअप लें",
        [KinnectStrings.AdminBackups.EmptyTitle] = "अभी कोई बैकअप नहीं",
        [KinnectStrings.AdminBackups.EmptyDescription] = "साप्ताहिक कार्य यहाँ एक लिखता है, या आप अभी एक ले सकते हैं।",
        [KinnectStrings.AdminBackups.Restore] = "पुनर्स्थापित करें",
        [KinnectStrings.AdminBackups.Written] = "बैकअप लिखा गया।",
        [KinnectStrings.AdminBackups.Restored] = "पुनर्स्थापित किया गया।",
        [KinnectStrings.AdminBackups.Deleted] = "बैकअप हटाया गया।",
        [KinnectStrings.AdminSettings.Title] = "सेटिंग्स",
        [KinnectStrings.AdminSettings.Intro] = "Kinnect इन्हें डेटाबेस से पढ़ता है। यदि कोई खंड कभी सहेजा नहीं गया, तो पहली बार आवश्यकता पड़ने पर appsettings.json या docker compose परिवेश के मान आयात होते हैं, और उसके बाद डेटाबेस मान्य रहता है।",
        [KinnectStrings.AdminSettings.Images] = "छवियाँ",
        [KinnectStrings.AdminSettings.Documents] = "दस्तावेज़",
        [KinnectStrings.AdminSettings.Videos] = "वीडियो",
        [KinnectStrings.AdminSettings.Email] = "ईमेल",
        [KinnectStrings.AdminSettings.FamilyTree] = "वंश वृक्ष",
        [KinnectStrings.AdminSettings.Backups] = "बैकअप",
        [KinnectStrings.AdminSettings.ShrinkPhotos] = "अपलोड होने पर फ़ोटो छोटी करें",
        [KinnectStrings.AdminSettings.MaxWidth] = "अधिकतम चौड़ाई (px)",
        [KinnectStrings.AdminSettings.MaxHeight] = "अधिकतम ऊँचाई (px)",
        [KinnectStrings.AdminSettings.JpegQuality] = "JPEG गुणवत्ता (1 से 100)",
        [KinnectStrings.AdminSettings.ThumbnailWidth] = "थंबनेल चौड़ाई (px)",
        [KinnectStrings.AdminSettings.ThumbnailHeight] = "थंबनेल ऊँचाई (px)",
        [KinnectStrings.AdminSettings.ThumbnailQuality] = "थंबनेल गुणवत्ता (1 से 100)",
        [KinnectStrings.AdminSettings.SaveImages] = "छवि सेटिंग्स सहेजें",
        [KinnectStrings.AdminSettings.AllowedExtensions] = "अनुमत फ़ाइल एक्सटेंशन",
        [KinnectStrings.AdminSettings.ExtensionsHint] = "अल्पविराम से अलग, अग्रणी बिंदु के साथ, उदाहरण .pdf,.jpg,.png",
        [KinnectStrings.AdminSettings.LargestUpload] = "सबसे बड़ा अपलोड (MB)",
        [KinnectStrings.AdminSettings.ShrinkDocuments] = "अपलोड की गई छवियाँ छोटी करें (PDF फ़ाइलें वैसी ही रहती हैं)",
        [KinnectStrings.AdminSettings.SaveDocuments] = "दस्तावेज़ सेटिंग्स सहेजें",
        [KinnectStrings.AdminSettings.FfmpegFolder] = "FFmpeg उपकरण फ़ोल्डर",
        [KinnectStrings.AdminSettings.FfmpegHint] = "ffmpeg और ffprobe वाला फ़ोल्डर। सामान्य स्थानों में खोजने और फिर एक प्रति डाउनलोड करने के लिए खाली छोड़ें।",
        [KinnectStrings.AdminSettings.CompressVideos] = "अपलोड के बाद वीडियो संपीड़ित करें",
        [KinnectStrings.AdminSettings.MaximumSize] = "अधिकतम आकार",
        [KinnectStrings.AdminSettings.VideoSizeHint] = "इस आकार के अंदर के वीडियो वैसे ही रहते हैं। तिरछा वीडियो सीधा किया जाता है और नई फ़ाइल बहुत बड़ी न हो तो रखा जाता है। बड़े वीडियो फिट करने के लिए छोटे किए जाते हैं, और यदि परिणाम मूल से छोटा न हो तो उसे छोड़ दिया जाता है।",
        [KinnectStrings.AdminSettings.Crf] = "गुणवत्ता (CRF, 0 से 51)",
        [KinnectStrings.AdminSettings.CrfHint] = "कम मान बेहतर गुणवत्ता और बड़ी फ़ाइल है। 18 से 28 उचित है।",
        [KinnectStrings.AdminSettings.AudioBitrate] = "ऑडियो बिटरेट (kbps)",
        [KinnectStrings.AdminSettings.SaveVideos] = "वीडियो सेटिंग्स सहेजें",
        [KinnectStrings.AdminSettings.SmtpHost] = "SMTP होस्ट",
        [KinnectStrings.AdminSettings.Port] = "पोर्ट",
        [KinnectStrings.AdminSettings.UseSsl] = "SSL / TLS उपयोग करें",
        [KinnectStrings.AdminSettings.Username] = "उपयोगकर्ता नाम",
        [KinnectStrings.AdminSettings.Password] = "पासवर्ड",
        [KinnectStrings.AdminSettings.PasswordSaved] = "सहेजा गया। बदलने के लिए टाइप करें।",
        [KinnectStrings.AdminSettings.RemovePassword] = "सहेजा गया पासवर्ड हटाएँ",
        [KinnectStrings.AdminSettings.FromAddress] = "प्रेषक पता",
        [KinnectStrings.AdminSettings.FromName] = "प्रेषक नाम",
        [KinnectStrings.AdminSettings.PasswordHint] = "पासवर्ड डेटाबेस में टाइप किए अनुसार रखा जाता है और यहाँ फिर नहीं दिखाया जाता।",
        [KinnectStrings.AdminSettings.EmailOff] = "होस्ट और प्रेषक पता सहेजे जाने तक ईमेल बंद रहता है।",
        [KinnectStrings.AdminSettings.SaveEmail] = "ईमेल सेटिंग्स सहेजें",
        [KinnectStrings.AdminSettings.MaxGenerations] = "दिखाने वाली अधिकतम पीढ़ियाँ (1 से {0})",
        [KinnectStrings.AdminSettings.GenerationsHint] = "पूर्वजों और वंशजों दोनों पर लागू। प्रत्येक व्यक्ति इस सीमा तक अपनी संख्या चुन सकता है।",
        [KinnectStrings.AdminSettings.CapitalizeFamilyNames] = "कुलनाम बड़े अक्षरों में दिखाएँ",
        [KinnectStrings.AdminSettings.CapitalizeHint] = "वृक्ष, प्रोफ़ाइल, संदेश और Kinnect के बाकी हिस्सों में उपयोग होता है। नाम डेटाबेस में टाइप किए अनुसार रहते हैं, और संपादित होती प्रोफ़ाइल उन्हें उसी तरह दिखाती है।",
        [KinnectStrings.AdminSettings.DefaultNameOrder] = "डिफ़ॉल्ट नाम क्रम",
        [KinnectStrings.AdminSettings.GivenNamesFirst] = "दिए गए नाम पहले",
        [KinnectStrings.AdminSettings.FamilyNameFirst] = "कुलनाम पहले",
        [KinnectStrings.AdminSettings.NameOrderHint] = "इसे सहेजने के बाद जोड़े गए लोगों के लिए उपयोग होता है, जिसमें GEDCOM आयात शामिल है। प्रत्येक प्रोफ़ाइल अपना क्रम चुन सकती है।",
        [KinnectStrings.AdminSettings.SaveTree] = "वृक्ष सेटिंग्स सहेजें",
        [KinnectStrings.AdminSettings.KeepCount] = "रखने वाले व्यक्ति बैकअप (0 से 100)",
        [KinnectStrings.AdminSettings.KeepHint] = "नवीनतम फ़ाइलें रखी जाती हैं। शून्य हर बैकअप रखता है। साप्ताहिक बैकअप और अभी बैकअप लें, नई फ़ाइल लिखने से पहले पुरानी फ़ाइलें हटाते हैं।",
        [KinnectStrings.AdminSettings.SaveBackups] = "बैकअप सेटिंग्स सहेजें",
        [KinnectStrings.AdminSettings.ImagesSaved] = "छवि सेटिंग्स सहेजी गईं।",
        [KinnectStrings.AdminSettings.DocumentsSaved] = "दस्तावेज़ सेटिंग्स सहेजी गईं।",
        [KinnectStrings.AdminSettings.VideosSaved] = "वीडियो सेटिंग्स सहेजी गईं।",
        [KinnectStrings.AdminSettings.EmailSaved] = "ईमेल सेटिंग्स सहेजी गईं।",
        [KinnectStrings.AdminSettings.TreeSaved] = "वृक्ष सेटिंग्स सहेजी गईं।",
        [KinnectStrings.AdminSettings.BackupsSaved] = "बैकअप सेटिंग्स सहेजी गईं।",
        [KinnectStrings.Export.Title] = "GEDCOM निर्यात करें",
        [KinnectStrings.Export.Hint] = "चयनित भाग Kinnect से अद्यतन होते हैं। आयातित फ़ाइल का बाकी सब रहता है, जिनमें वे टैग भी हैं जिन्हें Kinnect उपयोग नहीं करता।",
        [KinnectStrings.Export.Format] = "प्रारूप",
        [KinnectStrings.Export.GedcomXHint] = "GEDCOM X वृक्ष का रूपांतरण है। Kinnect जिन टैग का उपयोग नहीं करता वे इसमें कॉपी नहीं होते।",
        [KinnectStrings.Export.NamesAndSex] = "नाम और लिंग",
        [KinnectStrings.Export.Families] = "परिवार",
        [KinnectStrings.Export.IncludePrivate] = "निजी माता-पिता लिंक शामिल करें",
        [KinnectStrings.Export.IncludePrivateHint] = "वे माता-पिता जिन्हें केवल व्यवस्थापक या केवल बच्चा देख सकता है। यह चुनने तक छोड़ दिए जाते हैं।",
        [KinnectStrings.Export.GedcomXMedia] = "फ़ोटो, वीडियो और दस्तावेज़ GEDCOM X दस्तावेज़ के साथ zip फ़ाइल में पैक होते हैं।",
        [KinnectStrings.Export.GedzipMedia] = "फ़ोटो, वीडियो और दस्तावेज़ GEDCOM के साथ GEDZIP फ़ाइल (.gdz) में पैक होते हैं। यह सामान्य zip संग्रह है। स्वयं खोलने के लिए एक्सटेंशन .zip करें और किसी भी zip उपकरण से निकालें।",
        [KinnectStrings.Export.Start] = "निर्यात",
        [KinnectStrings.Export.Ready] = "फ़ाइल तैयार है।",
        [KinnectStrings.Export.Download] = "डाउनलोड",
        [KinnectStrings.Export.Preparing] = "निर्यात तैयार हो रहा है…",
        [KinnectStrings.Export.Writing] = "फ़ाइल लिखी जा रही है…",
        [KinnectStrings.Export.Failed] = "GEDCOM निर्यात विफल रहा।",
        [KinnectStrings.Upload.Failed] = "अपलोड विफल रहा।",
        [KinnectStrings.Upload.SearchPlace] = "स्थान खोजें",
        [KinnectStrings.Upload.Place] = "स्थान",
        [KinnectStrings.Lightbox.ShowAnnotations] = "एनोटेशन दिखाएँ",
        [KinnectStrings.Lightbox.PeopleInPhoto] = "इस फ़ोटो में लोग",
        [KinnectStrings.Lightbox.NobodyTagged] = "अभी किसी को टैग नहीं किया गया।",
        [KinnectStrings.Lightbox.RemoveTag] = "टैग हटाएँ",
        [KinnectStrings.Lightbox.TagPlaceholder] = "टैग करने के लिए नाम लिखें...",
        [KinnectStrings.Lightbox.Annotations] = "एनोटेशन",
        [KinnectStrings.Lightbox.Rectangle] = "आयत",
        [KinnectStrings.Lightbox.Polygon] = "बहुभुज",
        [KinnectStrings.Lightbox.EditText] = "पाठ संपादित करें",
        [KinnectStrings.Lightbox.DeleteSelected] = "चयनित हटाएँ",
        [KinnectStrings.Lightbox.SaveAnnotations] = "एनोटेशन सहेजें",
        [KinnectStrings.Lightbox.ReadOnly] = "केवल पढ़ने योग्य",
        [KinnectStrings.Lightbox.SelectAnnotation] = "पहले एक एनोटेशन चुनें।",
        [KinnectStrings.Lightbox.AnnotationsSaved] = "एनोटेशन सहेजे गए।",
        [KinnectStrings.Lightbox.UnsavedClose] = "एनोटेशन सहेजे नहीं गए। क्या आप संपादक बंद करना चाहते हैं?",
        [KinnectStrings.Identity.SignIn] = "साइन इन",
        [KinnectStrings.Identity.SignInHint] = "जारी रखने के लिए अपना Kinnect खाता उपयोग करें।",
        [KinnectStrings.Identity.RememberMe] = "मुझे याद रखें",
        [KinnectStrings.Identity.ForgotPassword] = "पासवर्ड भूल गए?",
        [KinnectStrings.Identity.RegisterNew] = "नए उपयोगकर्ता के रूप में पंजीकरण करें",
        [KinnectStrings.Identity.ResendConfirmation] = "ईमेल पुष्टि फिर भेजें",
        [KinnectStrings.Identity.Locked] = "यह खाता लॉक है। यदि आपने अभी पंजीकरण किया है, तो व्यवस्थापक को अभी भी इसे स्वीकृत करना है।",
        [KinnectStrings.Identity.InvalidLogin] = "अमान्य लॉगिन प्रयास।",
        [KinnectStrings.Identity.Password] = "पासवर्ड",
        [KinnectStrings.Identity.Register] = "पंजीकरण",
        [KinnectStrings.Identity.RegisterHint] = "पंजीकरण के बाद, लॉग इन करने से पहले व्यवस्थापक आपके खाते की समीक्षा करेगा।",
        [KinnectStrings.Identity.ConfirmPassword] = "पासवर्ड की पुष्टि करें",
        [KinnectStrings.Identity.AlreadyHaveAccount] = "पहले से खाता है? लॉग इन करें",
        [KinnectStrings.Identity.PasswordLength] = "{0} कम से कम {2} और अधिकतम {1} अक्षर लंबा होना चाहिए।",
        [KinnectStrings.Identity.PasswordMismatch] = "पासवर्ड और पुष्टि पासवर्ड मेल नहीं खाते।",
        [KinnectStrings.Identity.EmailInvalid] = "{0} फ़ील्ड मान्य ईमेल पता नहीं है।",
        [KinnectStrings.Identity.Required] = "{0} फ़ील्ड आवश्यक है।",
        [KinnectStrings.Identity.RegistrationSubmitted] = "पंजीकरण जमा हो गया",
        [KinnectStrings.Identity.RegistrationBody] = "आपका खाता बन गया है और व्यवस्थापक स्वीकृति की प्रतीक्षा में है। व्यवस्थापक आपके अनुरोध की समीक्षा करेगा और आपके खाते को परिवार सदस्य रिकॉर्ड से जोड़ेगा। खाता स्वीकृत होने पर आप लॉग इन कर सकेंगे।",
        [KinnectStrings.Identity.GoToLogin] = "लॉगिन पर जाएँ",
        [KinnectStrings.Identity.SignOut] = "साइन आउट",
        [KinnectStrings.Identity.SignOutHint] = "Kinnect से साइन आउट करें और लॉगिन पृष्ठ पर लौटें।",
        [KinnectStrings.Api.AlreadyLinked] = "इस व्यक्ति से पहले से एक खाता जुड़ा है।",
        [KinnectStrings.Api.EmailRequired] = "ईमेल पता आवश्यक है।",
        [KinnectStrings.Api.InviteFailed] = "आमंत्रण ईमेल भेजने में विफल। कृपया SMTP सेटिंग्स जाँचें।",
        [KinnectStrings.Api.FileTypeNotAllowed] = "फ़ाइल प्रकार '{0}' अनुमत नहीं है। अनुमत प्रकार: {1}",
        [KinnectStrings.Api.FileTooLarge] = "फ़ाइल आकार अनुमत अधिकतम आकार {0} MB से अधिक है।",
        [KinnectStrings.Api.AdminOnlyImport] = "केवल व्यवस्थापक GEDCOM आयात कर सकता है।",
        [KinnectStrings.Api.ImportOnce] = "GEDCOM आयात पहली बार सेटअप के दौरान केवल एक बार उपलब्ध है।",
        [KinnectStrings.Api.SelectGedcomFile] = "कृपया आयात के लिए GEDCOM फ़ाइल चुनें।",
        [KinnectStrings.Error.Title] = "त्रुटि",
        [KinnectStrings.NotFound.Title] = "नहीं मिला",
        [KinnectStrings.AccessDenied.Title] = "पहुँच अस्वीकृत",
        [KinnectStrings.Me.Title] = "मेरी प्रोफ़ाइल",
        [KinnectStrings.Messages.Title] = "संदेश",
    };
}
