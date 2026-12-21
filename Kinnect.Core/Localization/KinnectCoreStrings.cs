namespace Kinnect.Localization;

/// <summary>
/// Catalog keys for contact, parentage, and relationship labels. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// </summary>
public static class KinnectCoreStrings
{
    /// <summary>Key prefix. The value is <c>Kinnect.Core/</c>.</summary>
    public const string Prefix = "Kinnect.Core/";

    /// <summary>Contact text.</summary>
    public static class Contact
    {
        /// <summary>Catalog key <c>Kinnect.Core/Contact.Email</c>.</summary>
        public const string Email = Prefix + "Contact.Email";

        /// <summary>Catalog key <c>Kinnect.Core/Contact.Phone</c>.</summary>
        public const string Phone = Prefix + "Contact.Phone";

        /// <summary>Catalog key <c>Kinnect.Core/Contact.Mobile</c>.</summary>
        public const string Mobile = Prefix + "Contact.Mobile";

        /// <summary>Catalog key <c>Kinnect.Core/Contact.Fax</c>.</summary>
        public const string Fax = Prefix + "Contact.Fax";

        /// <summary>Catalog key <c>Kinnect.Core/Contact.Website</c>.</summary>
        public const string Website = Prefix + "Contact.Website";

        /// <summary>Catalog key <c>Kinnect.Core/Contact.Address</c>.</summary>
        public const string Address = Prefix + "Contact.Address";
    }

    /// <summary>Parentage text.</summary>
    public static class Parentage
    {
        /// <summary>Catalog key <c>Kinnect.Core/Parentage.Birth</c>.</summary>
        public const string Birth = Prefix + "Parentage.Birth";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.Adopted</c>.</summary>
        public const string Adopted = Prefix + "Parentage.Adopted";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.Foster</c>.</summary>
        public const string Foster = Prefix + "Parentage.Foster";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.Father</c>.</summary>
        public const string Father = Prefix + "Parentage.Father";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.Mother</c>.</summary>
        public const string Mother = Prefix + "Parentage.Mother";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.AdoptiveFather</c>.</summary>
        public const string AdoptiveFather = Prefix + "Parentage.AdoptiveFather";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.AdoptiveMother</c>.</summary>
        public const string AdoptiveMother = Prefix + "Parentage.AdoptiveMother";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.FosterFather</c>.</summary>
        public const string FosterFather = Prefix + "Parentage.FosterFather";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.FosterMother</c>.</summary>
        public const string FosterMother = Prefix + "Parentage.FosterMother";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.BirthParents</c>.</summary>
        public const string BirthParents = Prefix + "Parentage.BirthParents";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.AdoptiveParents</c>.</summary>
        public const string AdoptiveParents = Prefix + "Parentage.AdoptiveParents";

        /// <summary>Catalog key <c>Kinnect.Core/Parentage.FosterParents</c>.</summary>
        public const string FosterParents = Prefix + "Parentage.FosterParents";
    }

    /// <summary>Visibility text.</summary>
    public static class Visibility
    {
        /// <summary>Catalog key <c>Kinnect.Core/Visibility.Everyone</c>.</summary>
        public const string Everyone = Prefix + "Visibility.Everyone";

        /// <summary>Catalog key <c>Kinnect.Core/Visibility.FamilyAdmins</c>.</summary>
        public const string FamilyAdmins = Prefix + "Visibility.FamilyAdmins";

        /// <summary>Catalog key <c>Kinnect.Core/Visibility.ChildOnly</c>.</summary>
        public const string ChildOnly = Prefix + "Visibility.ChildOnly";
    }

    /// <summary>Relationship text.</summary>
    public static class Relationship
    {
        /// <summary>Catalog key <c>Kinnect.Core/Relationship.Spouse</c>.</summary>
        public const string Spouse = Prefix + "Relationship.Spouse";

        /// <summary>Catalog key <c>Kinnect.Core/Relationship.Parent</c>.</summary>
        public const string Parent = Prefix + "Relationship.Parent";

        /// <summary>Catalog key <c>Kinnect.Core/Relationship.Child</c>.</summary>
        public const string Child = Prefix + "Relationship.Child";

        /// <summary>Catalog key <c>Kinnect.Core/Relationship.AdoptedChild</c>.</summary>
        public const string AdoptedChild = Prefix + "Relationship.AdoptedChild";

        /// <summary>Catalog key <c>Kinnect.Core/Relationship.FosterChild</c>.</summary>
        public const string FosterChild = Prefix + "Relationship.FosterChild";

        /// <summary>Catalog key <c>Kinnect.Core/Relationship.Sibling</c>.</summary>
        public const string Sibling = Prefix + "Relationship.Sibling";
    }
}
