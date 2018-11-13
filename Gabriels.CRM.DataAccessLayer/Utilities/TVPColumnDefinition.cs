using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Utilities
{
	static class TVPColumnDefinition
	{
		//TODO: use nameof when defining columns
		private static readonly List<string> contactPhone = new List<string>
		{
			"IdContactPhone",
			"IdPhoneType",
			"Phone",
			"Verified",
			"Primary",
			"Action"
		};

		private static readonly List<string> contactEmail = new List<string>
		{
			"IdContactEmail",
			"Email",
			"Verified",
			"Primary",
			"Action"
		};

		private static readonly List<string> contactAddress = new List<string>
		{
			"IdContactAddress",
			"Address1",
			"Address2",
			"City",
			"State",
			"Zip",
			"Country",
			"Action"
		};

		private static readonly List<string> contactListing = new List<string> { "IdListing", "ListingAddress", "Action" };

		private static readonly List<string> contactFamilyMember = new List<string>
		{
			"IdContactFamilyMember",
			"Name",
			"IdContactRelationshipType",
			"Birthday",
			"Notes",
			"Action"
		};

		private static readonly List<string> contactType = new List<string> { "IdContactType", "Name", "Action" };

		private static readonly List<string> contactLocation = new List<string>
		{
			"IdContactLocation",
			"Name",
			"Region",
			"Action"
		};

		private static readonly List<string> contactArea = new List<string>
		{
			"IdContactArea",
			"Name",
			"Region",
			"Action" 
		
		};
		private static readonly List<string> contactPropertyType = new List<string> { "IdPropertyType", "Action" };
		private static readonly List<string> contactLifeStyle = new List<string> { "IdLifeStyle", "Action" };
		private static readonly List<string> contactChannel = new List<string> { "IdChannel", "Action" };
		private static readonly List<string> contactClientCustomerType = new List<string> { "IdClientCustomerType", "Action" };

		private static readonly List<string> contactPropertyDescriptionType = new List<string>
		{
			"IdPropertyDescriptionType",
			"Action"
		};

		private static readonly List<string> contactNoteType = new List<string> { "IdContactNote", "Note", "Action" };
		private static readonly List<string> contactTagType = new List<string> { "IdTag", "Name", "IsPredefined", "Action" };
		private static readonly List<string> valueType = new List<string> { "Value" };

		public static List<string> ContactPhone
		{
			get { return contactPhone; }
		}

		public static List<string> ContactEmail
		{
			get { return contactEmail; }
		}

		public static List<string> ContactAddress
		{
			get { return contactAddress; }
		}

		public static List<string> ContactListing
		{
			get { return contactListing; }
		}

		public static List<string> ContactFamilyMember
		{
			get { return contactFamilyMember; }
		}

		public static List<string> ContactType
		{
			get { return contactType; }
		}

		public static List<string> ContactLocation
		{
			get { return contactLocation; }
		}

		public static List<string> ContactArea
		{
			get { return contactArea; }
		}

		public static List<string> ContactPropertyType
		{
			get { return contactPropertyType; }
		}

		public static List<string> ContactLifeStyle
		{
			get { return contactLifeStyle; }
		}

		public static List<string> ContactChannel
		{
			get { return contactChannel; }
		}

		public static List<string> ContactClientCustomerType
		{
			get { return contactClientCustomerType; }
		}

		public static List<string> ContactPropertyDescriptionType
		{
			get { return contactPropertyDescriptionType; }
		}

		public static List<string> ContactNoteType
		{
			get { return contactNoteType; }
		}

		public static List<string> ContactTagType
		{
			get { return contactTagType; }
		}

		public static List<string> IntType
		{
			get { return valueType; }
		}

		public static List<string> StringType
		{
			get { return valueType; }
		}
	}
}
