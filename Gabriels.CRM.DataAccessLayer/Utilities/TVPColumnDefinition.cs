using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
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

		private static readonly List<string> sharingRules = new List<string>
		{
			nameof(SharingRuleInfo.IdRegion),
			nameof(SharingRuleInfo.IdAccount),
			nameof(SharingRuleInfo.IdRole)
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

		public static List<string> SharingRules
		{
			get { return sharingRules; }
		}

		public static List<string> ContactListingPreference { get; } = new List<string>
		{
			nameof(ListingPreferenceInfo.IdListingPreference),
			nameof(ListingPreferenceInfo.IdListing),
			
			nameof(ListingPreferenceInfo.Address1),
			nameof(ListingPreferenceInfo.Address2),
			
			nameof(ListingPreferenceInfo.Country),
			nameof(ListingPreferenceInfo.State),
			nameof(ListingPreferenceInfo.City),
			nameof(ListingPreferenceInfo.Zip),

			nameof(ListingPreferenceInfo.Bedrooms),
			nameof(ListingPreferenceInfo.Bathrooms),
			nameof(ListingPreferenceInfo.MinPrice),
			nameof(ListingPreferenceInfo.MaxPrice)
		};

		public static List<string> ContactPreference { get; } = new List<string>
		{
			nameof(BaseContactPreferenceInfo.IdLevelOfInterest),
			nameof(RenterPreferenceInfo.Budget)
		};

		public static List<string> ProfileVideoType { get; } = new List<string>
		{
			nameof(ProfileVideoInfo.IdAppUserProfileVideo),
			nameof(ProfileVideoInfo.IdLanguage),
			nameof(ProfileVideoInfo.Title),
			nameof(ProfileVideoInfo.PreviewImage),
			nameof(ProfileVideoInfo.VideoUrl)
		};

		public static List<string> ServiceAreaType { get; } = new List<string>
		{
			nameof(ServiceAreaInfo.Priority),
			nameof(ServiceAreaInfo.IdRegion),
			nameof(ServiceAreaInfo.IdRegionsFull),
			nameof(ServiceAreaInfo.Location)
		};

		public static List<string> TestimonialType { get; } = new List<string>
		{
			nameof(TestimonialInfo.Name),
			nameof(TestimonialInfo.DateCreated),
			nameof(TestimonialInfo.Comment),
			nameof(TestimonialInfo.Id)
		};

		public static List<string> PressType { get; } = new List<string>
		{
			nameof(PressInfo.Title),
			nameof(PressInfo.Image),
			nameof(PressInfo.Description),
			nameof(PressInfo.Source),
			nameof(PressInfo.Url),
			nameof(PressInfo.DateCreated),
			nameof(PressInfo.Id)
		};

		public static List<string> TypeMultimedia { get; } = new List<string>
		{
			nameof(TypeMultimediaInfo.Path),
			nameof(TypeMultimediaInfo.OrderNo),
			nameof(TypeMultimediaInfo.Caption),
			nameof(TypeMultimediaInfo.Type),
			nameof(TypeMultimediaInfo.UploaderAppUserId),
			nameof(TypeMultimediaInfo.Title),
			nameof(TypeMultimediaInfo.UploadedDate)
		};

		public static List<string> Slide { get; } = new List<string>
		{
			nameof(SlideInfo.IdSlide),
			nameof(SlideInfo.IdListing),
			nameof(SlideInfo.Title),
			nameof(SlideInfo.ClickThroughLink),
			nameof(SlideInfo.ImageUrl),
			nameof(SlideInfo.VideoUrl),
			nameof(SlideInfo.Active),
			nameof(SlideInfo.Type),
			nameof(SlideInfo.OrderNo)
		};

		public static List<string> Tile { get; } = new List<string>
		{
			nameof(TileInfo.Id),
			nameof(TileInfo.Title),
			nameof(TileInfo.Url),
			nameof(TileInfo.Image),
			nameof(TileInfo.OrderNo)
		};

		public static List<string> Widget { get; } = new List<string>
		{
			nameof(WidgetInfo.Id),
			nameof(WidgetInfo.WidgetTitle),
			nameof(WidgetInfo.Title),
			nameof(WidgetInfo.Rows)
		};

		public static List<string> CustomPageType { get; } = new List<string>
		{
			nameof(CustomPageInfo.Title),
			nameof(CustomPageInfo.Text),
			nameof(CustomPageInfo.Enabled),
			nameof(CustomPageInfo.Id)
		};

		public static List<string> EnterListingsAgents { get; } = new List<string>
		{
			nameof(EnterListingsAgentInfo.IdNo),
			nameof(EnterListingsAgentInfo.IdAgent),
			nameof(EnterListingsAgentInfo.AgentName),
			nameof(EnterListingsAgentInfo.Phone1),
			nameof(EnterListingsAgentInfo.Phone2),
			nameof(EnterListingsAgentInfo.IdPhone1Type),
			nameof(EnterListingsAgentInfo.IdPhone2Type),
			nameof(EnterListingsAgentInfo.Email)			
		};

		public static List<string> EnterListingsOpenHouses { get; } = new List<string>
		{
			nameof(EnterListingsOpenHouseInfo.IdNo),
			nameof(EnterListingsOpenHouseInfo.OpenHouseDate),
			nameof(EnterListingsOpenHouseInfo.IdOpenHouseTime),
			nameof(EnterListingsOpenHouseInfo.IdOpenHouseType)

		};		

		public static List<string> CustomContentType { get; } = new List<string>
		{
			nameof(CustomContentInfo.Title),
			nameof(CustomContentInfo.Text),
			nameof(CustomContentInfo.Active),
			nameof(CustomContentInfo.Id)
		};
	}
}
