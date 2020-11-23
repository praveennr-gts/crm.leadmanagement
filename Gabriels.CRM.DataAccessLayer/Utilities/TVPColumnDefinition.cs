using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Utilities
{
	static class TVPColumnDefinition
	{
		private static readonly List<string> contactPhone = new List<string>
		{
			nameof(ContactPhoneInfo.IdContactPhone),
			nameof(ContactPhoneInfo.IdPhoneType),
			nameof(ContactPhoneInfo.Phone),
			nameof(ContactPhoneInfo.Verified),
			nameof(ContactPhoneInfo.Primary),
			nameof(ContactPhoneInfo.Action)
		};

		private static readonly List<string> contactEmail = new List<string>
		{
			nameof(ContactEmailInfo.IdContactEmail),
			nameof(ContactEmailInfo.Email),
			nameof(ContactEmailInfo.Verified),
			nameof(ContactEmailInfo.Primary),
			nameof(ContactEmailInfo.Action)
		};

		private static readonly List<string> contactAddress = new List<string>
		{
			nameof(ContactAddressInfo.IdContactAddress),
			nameof(ContactAddressInfo.Address1),
			nameof(ContactAddressInfo.Address2),
			nameof(ContactAddressInfo.City),
			nameof(ContactAddressInfo.State),
			nameof(ContactAddressInfo.Zip),
			nameof(ContactAddressInfo.Country),
			nameof(ContactAddressInfo.Action)
		};

		private static readonly List<string> contactListing = new List<string>
		{
			nameof(ContactListingInfo.IdListing),
			nameof(ContactListingInfo.Action)
		};

		private static readonly List<string> contactFamilyMember = new List<string>
		{
			nameof(ContactFamilyMemberInfo.IdContactFamilyMember),
			nameof(ContactFamilyMemberInfo.FirstName),
			nameof(ContactFamilyMemberInfo.LastName),
			nameof(ContactFamilyMemberInfo.IdContactRelationshipType),
			nameof(ContactFamilyMemberInfo.Birthday),
			nameof(ContactFamilyMemberInfo.Notes),
			nameof(ContactFamilyMemberInfo.Action),
			nameof(ContactFamilyMemberInfo.Email)
		};

		private static readonly List<string> contactType = new List<string>
		{
			nameof(ContactTypeInfo.IdContactType),
			nameof(ContactTypeInfo.Name),
			nameof(ContactTypeInfo.Action)
		};

		private static readonly List<string> contactLocation = new List<string>
		{
			nameof(ContactLocationInfo.IdContactLocation),
			nameof(ContactLocationInfo.Name),
			nameof(ContactLocationInfo.IdRegion),
			nameof(ContactLocationInfo.Action)
		};

		private static readonly List<string> contactPropertyType = new List<string>
		{
			nameof(PropertyTypeInfo.IdPropertyType),
			nameof(PropertyTypeInfo.Action)
		};

		private static readonly List<string> contactLifeStyle = new List<string>
		{
			nameof(LifeStyleInfo.IdLifeStyle),
			nameof(LifeStyleInfo.Action)
		};

		private static readonly List<string> contactChannel = new List<string>
		{
			nameof(ChannelInfo.IdChannel),
			nameof(ChannelInfo.Action)
		};

		private static readonly List<string> contactClientCustomerType = new List<string>
		{
			nameof(ClientCustomerTypeInfo.IdClientCustomerType),
			nameof(ClientCustomerTypeInfo.Action)
		};

		private static readonly List<string> contactPropertyDescriptionType = new List<string>
		{
			nameof(PropertyDescriptionTypeInfo.IdPropertyDescriptionType),
			nameof(PropertyDescriptionTypeInfo.Action)
		};

		private static readonly List<string> contactNoteType = new List<string> 
		{
			nameof(ContactNoteInfo.IdContactNote),
			nameof(ContactNoteInfo.Note),
			nameof(ContactNoteInfo.Action),
		};

		private static readonly List<string> contactTagType = new List<string> 
		{
			nameof(ContactTagInfo.IdTag),
			nameof(ContactTagInfo.Name),
			nameof(ContactTagInfo.IsPredefined),
			nameof(ContactTagInfo.Action),
		};

		private static readonly List<string> secondaryOwner = new List<string>
		{
			nameof(SecondaryOwnerInfo.IdAppUser),
			nameof(SecondaryOwnerInfo.IdAgent),
			nameof(SecondaryOwnerInfo.IdAccount),
			nameof(SecondaryOwnerInfo.IdAccountGroup),
			nameof(SecondaryOwnerInfo.AccountHierarchy),
			nameof(SecondaryOwnerInfo.AssignmentType),
			nameof(SecondaryOwnerInfo.DateAssigned)
		};

		private static readonly List<string> contactBulkSync = new List<string>
		{
			nameof(ContactBulkSyncInfo.IdContact),
			nameof(ContactBulkSyncInfo.ExternalSyncId),
			nameof(ContactBulkSyncInfo.SyncProviderType)
		};

		private static readonly List<string> valueType = new List<string> 
		{ 
			nameof(TypeValueInfo<string>.Value)
		};

		private static readonly List<string> activityTypeQuestionAnswerType = new List<string>
		{
			nameof(ActivityTypeQuestionAnswersInfo.IdActivityTypeQuestion),
			nameof(ActivityTypeQuestionAnswersInfo.Answer)
		};

		private static readonly List<string> idValueType = new List<string>
		{
			nameof(TypeIdValueInfo<string>.Id),
			nameof(TypeIdValueInfo<string>.Value)
		};

		private static readonly List<string> templateSharingRules = new List<string>
		{
			nameof(TemplateSharingRuleInfo.IdRegion),
			nameof(TemplateSharingRuleInfo.IdAccount),
			nameof(TemplateSharingRuleInfo.IdRole)
		};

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

		public static List<string> SecondaryOwner
		{
			get { return secondaryOwner; }
		}

		public static List<string> ContactBulkSync => contactBulkSync;

		public static List<string> IntType
		{
			get { return valueType; }
		}

		public static List<string> StringType
		{
			get { return valueType; }
		}

		public static List<string> ActivityTypeQuestionAnswerType
		{
			get { return activityTypeQuestionAnswerType; }
		}

		public static List<string> IdValueType
		{
			get { return idValueType; }
		}

		public static List<string> TemplateSharingRules
		{
			get { return templateSharingRules; }
		}
		
		public static List<string> ContactRenterPreference { get; } = new List<string>
		{
			nameof(BasePreferenceInfo.IdListing),
			nameof(BasePreferenceInfo.Address1),
			nameof(BasePreferenceInfo.Address2),
			nameof(BasePreferenceInfo.Country),
			nameof(BasePreferenceInfo.State),
			nameof(BasePreferenceInfo.City),
			nameof(BasePreferenceInfo.Zip),
			nameof(BasePreferenceInfo.Bedrooms),
			nameof(BasePreferenceInfo.Bathrooms),
			nameof(BasePreferenceInfo.MinPrice),
			nameof(BasePreferenceInfo.MaxPrice),

			nameof(BasePreferenceInfo.IdPreference),
			nameof(BasePreferenceInfo.Active),
			nameof(BasePreferenceInfo.Action),

			nameof(RenterPreferenceInfo.Budget)
		};

		public static List<string> ContactSellerPreference { get; } = new List<string>
		{
			nameof(BasePreferenceInfo.IdListing),
			nameof(BasePreferenceInfo.Address1),
			nameof(BasePreferenceInfo.Address2),
			nameof(BasePreferenceInfo.Country),
			nameof(BasePreferenceInfo.State),
			nameof(BasePreferenceInfo.City),
			nameof(BasePreferenceInfo.Zip),
			nameof(BasePreferenceInfo.Bedrooms),
			nameof(BasePreferenceInfo.Bathrooms),
			nameof(BasePreferenceInfo.MinPrice),
			nameof(BasePreferenceInfo.MaxPrice),

			nameof(BasePreferenceInfo.IdPreference),
			nameof(BasePreferenceInfo.Active),
			nameof(BasePreferenceInfo.Action)
		};

		public static List<string> ContactLandlordPreference { get; } = new List<string>
		{
			nameof(BasePreferenceInfo.IdListing),
			nameof(BasePreferenceInfo.Address1),
			nameof(BasePreferenceInfo.Address2),
			nameof(BasePreferenceInfo.Country),
			nameof(BasePreferenceInfo.State),
			nameof(BasePreferenceInfo.City),
			nameof(BasePreferenceInfo.Zip),
			nameof(BasePreferenceInfo.Bedrooms),
			nameof(BasePreferenceInfo.Bathrooms),
			nameof(BasePreferenceInfo.MinPrice),
			nameof(BasePreferenceInfo.MaxPrice),

			nameof(BasePreferenceInfo.IdPreference),
			nameof(BasePreferenceInfo.Active),
			nameof(BasePreferenceInfo.Action)
		};
	}
}
