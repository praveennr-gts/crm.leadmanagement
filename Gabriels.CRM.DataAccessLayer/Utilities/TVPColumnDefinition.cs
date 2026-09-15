using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Utilities
{
	public static class TVPColumnDefinition
	{
		public static List<string> ContactPhone { get; } = new List<string>
		{
			nameof(ContactPhoneInfo.IdContactPhone),
			nameof(ContactPhoneInfo.IdPhoneType),
			nameof(ContactPhoneInfo.Phone),
			nameof(ContactPhoneInfo.Verified),
			nameof(ContactPhoneInfo.Primary),
			nameof(ContactPhoneInfo.Action)
		};

		public static List<string> ContactEmail { get; } = new List<string>
		{
			nameof(ContactEmailInfo.IdContactEmail),
			nameof(ContactEmailInfo.Email),
			nameof(ContactEmailInfo.Verified),
			nameof(ContactEmailInfo.Primary),
			nameof(ContactEmailInfo.Action)
		};

		public static List<string> ContactAddress { get; } = new List<string>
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

		public static List<string> ContactListing { get; } = new List<string>
		{
			nameof(ContactListingInfo.IdListing),
			nameof(ContactListingInfo.Action)
		};

		public static List<string> ContactFamilyMember { get; } = new List<string>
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

		public static List<string> ContactType { get; } = new List<string>
		{
			nameof(ContactTypeInfo.IdContactType),
			nameof(ContactTypeInfo.Name),
			nameof(ContactTypeInfo.Action)
		};

		public static List<string> ContactLocation { get; } = new List<string>
		{
			nameof(ContactLocationInfo.IdContactLocation),
			nameof(ContactLocationInfo.Name),
			nameof(ContactLocationInfo.IdRegion),
			nameof(ContactLocationInfo.Action)
		};

		public static List<string> ContactPropertyType { get; } = new List<string>
		{
			nameof(PropertyTypeInfo.IdPropertyType),
			nameof(PropertyTypeInfo.Action)
		};

		public static List<string> ContactLifeStyle { get; } = new List<string>
		{
			nameof(LifeStyleInfo.IdLifeStyle),
			nameof(LifeStyleInfo.Action)
		};

		public static List<string> ContactChannel { get; } = new List<string>
		{
			nameof(ChannelInfo.IdChannel),
			nameof(ChannelInfo.Action)
		};

		public static List<string> ContactClientCustomerType { get; } = new List<string>
		{
			nameof(ClientCustomerTypeInfo.IdClientCustomerType),
			nameof(ClientCustomerTypeInfo.Action)
		};

		public static List<string> ContactPropertyDescriptionType { get; } = new List<string>
		{
			nameof(PropertyDescriptionTypeInfo.IdPropertyDescriptionType),
			nameof(PropertyDescriptionTypeInfo.Action)
		};

		public static List<string> ContactNoteType { get; } = new List<string> 
		{
			nameof(ContactNoteInfo.IdContactNote),
			nameof(ContactNoteInfo.Note),
			nameof(ContactNoteInfo.Action),
		};

		public static List<string> ContactTagType { get; } = new List<string> 
		{
			nameof(ContactTagInfo.IdTag),
			nameof(ContactTagInfo.Name),
			nameof(ContactTagInfo.IsPredefined),
			nameof(ContactTagInfo.Action),
		};

		public static List<string> SecondaryOwner { get; } = new List<string>
		{
			nameof(SecondaryOwnerInfo.IdAppUser),
			nameof(SecondaryOwnerInfo.IdAgent),
			nameof(SecondaryOwnerInfo.IdAccount),
			nameof(SecondaryOwnerInfo.IdAccountGroup),
			nameof(SecondaryOwnerInfo.AccountHierarchy),
			nameof(SecondaryOwnerInfo.AssignmentType),
			nameof(SecondaryOwnerInfo.DateAssigned)
		};

		public static List<string> ContactBulkSync { get; } = new List<string>
		{
			nameof(ContactBulkSyncInfo.IdContact),
			nameof(ContactBulkSyncInfo.ExternalSyncId),
			nameof(ContactBulkSyncInfo.SyncProviderType)
		};

		public static List<string> IntType { get; } = new List<string> 
		{ 
			nameof(TypeValueInfo<string>.Value)
		};

		public static List<string> StringType => IntType;

		public static List<string> ActivityTypeQuestionAnswerType { get; } = new List<string>
		{
			nameof(ActivityTypeQuestionAnswersInfo.IdActivityTypeQuestion),
			nameof(ActivityTypeQuestionAnswersInfo.Answer)
		};

		public static List<string> IdValueType { get; } = new List<string>
		{
			nameof(TypeIdValueInfo<string>.Id),
			nameof(TypeIdValueInfo<string>.Value)
		};

		public static List<string> SharingRules { get; } = new List<string>
		{
			nameof(SharingRuleInfo.IdRegion),
			nameof(SharingRuleInfo.IdAccount),
			nameof(SharingRuleInfo.IdRole)
		};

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
			nameof(SlideInfo.OrderNo),
			nameof(SlideInfo.Location),
			nameof(SlideInfo.SlideOrigin)          // NEW - keep last, matches SlideTVP column order
		};

		public static List<string> SlideId { get; } = new List<string>
		{
			nameof(SlideIdInfo.IdSlide)
		};

		public static List<string> FeedSnapshot { get; } = new List<string>
		{
			nameof(FeedSnapshotInfo.IdListing)
		};

		public static List<string> MediaCarouselSyncAudit { get; } = new List<string>
		{
			nameof(MediaCarouselSyncAuditInfo.IdRun),
			nameof(MediaCarouselSyncAuditInfo.IdAppUser),
			nameof(MediaCarouselSyncAuditInfo.IdWebsite),
			nameof(MediaCarouselSyncAuditInfo.IsAgent),
			nameof(MediaCarouselSyncAuditInfo.ActionType),
			nameof(MediaCarouselSyncAuditInfo.IdListing),
			nameof(MediaCarouselSyncAuditInfo.IdSlide),
			nameof(MediaCarouselSyncAuditInfo.Details),
			nameof(MediaCarouselSyncAuditInfo.CreatedAtUtc)
		};

		public static List<string> Section { get; } = new List<string>
		{
			nameof(SectionInfo.Id),
			nameof(SectionInfo.Order),
			nameof(SectionInfo.Title),
			nameof(SectionInfo.Key),
			nameof(SectionInfo.PreviewImage),
			nameof(SectionInfo.IsPlaceholder),
			nameof(SectionInfo.FixedSection),
			nameof(SectionInfo.OriginalOrder),
			nameof(SectionInfo.Enabled)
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
			nameof(WidgetInfo.Title),
			nameof(WidgetInfo.WidgetTitle),
			nameof(WidgetInfo.Rows),
            nameof(WidgetInfo.SortOrder),
            nameof(WidgetInfo.DisplayListings)
        };

		public static List<string> CustomPageType { get; } = new List<string>
		{
			nameof(CustomPageInfo.Title),
			nameof(CustomPageInfo.Text),
			nameof(CustomPageInfo.Enabled),
			nameof(CustomPageInfo.Id),
			nameof(CustomPageInfo.LastUpdated),
			nameof(CustomPageInfo.PreviewUrl)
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
			nameof(EnterListingsAgentInfo.Email),
            nameof(EnterListingsAgentInfo.IdRepresentation),
            nameof(EnterListingsAgentInfo.Primary)
        };

		public static List<string> EnterListingsOpenHouses { get; } = new List<string>
		{
			nameof(EnterListingsOpenHouseInfo.IdNo),
			nameof(EnterListingsOpenHouseInfo.OpenHouseDate),
			nameof(EnterListingsOpenHouseInfo.IdOpenHouseTime),
			nameof(EnterListingsOpenHouseInfo.IdOpenHouseType),
            nameof(EnterListingsOpenHouseInfo.OpenHouseTime),
            nameof(EnterListingsOpenHouseInfo.OpenHouseURL)
        };

        public static List<string> Amenities { get; } = new List<string>
        {
            nameof(AmenitiesInfo.IdType),
            nameof(AmenitiesInfo.IdAmenities),
            nameof(AmenitiesInfo.Title)
        };

        public static List<string> CustomContentType { get; } = new List<string>
		{
			nameof(CustomContentInfo.Title),
			nameof(CustomContentInfo.Text),
			nameof(CustomContentInfo.Enabled),
			nameof(CustomContentInfo.Id),
			nameof(CustomContentInfo.PreviewText),
			nameof(CustomContentInfo.Index),
			nameof(CustomContentInfo._Index)
		};

		public static List<string> RoundRobin { get; } = new List<string>
		{
			nameof(RoundRobinUserInfo.IdAppUser),
			nameof(RoundRobinUserInfo.Username),
			nameof(RoundRobinUserInfo.IsAvailable),
			nameof(RoundRobinUserInfo.AwayFrom),
			nameof(RoundRobinUserInfo.AwayTo)
		};
	}
}
