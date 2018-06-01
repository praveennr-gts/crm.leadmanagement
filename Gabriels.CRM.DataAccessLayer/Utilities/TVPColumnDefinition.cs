using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Utilities
{
	static class TVPColumnDefinition
	{
		//TODO: use name of when defining columns
		private static readonly List<string> contactPhone = new List<string> { "IdContactPhone", "IdContact", "IdPhoneType", "Phone", "Verified", "Primary", "Action" };
		private static readonly List<string> contactEmail = new List<string> { "IdContactEmail", "IdContact", "Email", "Verified", "Primary", "Action" };
		private static readonly List<string> contactAddress = new List<string> { "IdContactAddress", "IdContact", "Address1", "Address2", "City", "State", "Zip", "Country", "Action" };
		private static readonly List<string> contactListing = new List<string> { "IdContact", "IdListing", "ListingAddress", "Action" };
		private static readonly List<string> contactFamilyMember = new List<string> { "IdContactFamilyMember", "IdContact", "Name", "IdContactRelationshipType", "Birtday", "Notes", "Action" };
		private static readonly List<string> contactType = new List<string> { "IdContact", "IdContactType", "Action" };

		public static List<string> ContactPhone { get { return contactPhone; } }
		public static List<string> ContactEmail { get { return contactEmail; } }
		public static List<string> ContactAddress { get { return contactAddress; } }
		public static List<string> ContactListing { get { return contactListing; } }
		public static List<string> ContactFamilyMember { get { return contactFamilyMember; } }
		public static List<string> ContactType { get { return contactType; } }
	}
}
