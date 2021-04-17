using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Calendar;
using Gabriels.CRM.BusinessLayer.Entities.Campaigns;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers
{
	public class ContactsMapperProfile : Profile
	{
		public ContactsMapperProfile()
		{
			CreateMap<ContactInfo, Contact>()
				.ForMember(dst => dst.DateCreated,
					map => map.MapFrom((src, dest, result) => src.DateCreated.ToString(CultureInfo.InvariantCulture)))
				.ForMember(dst => dst.DateAssigned,
					map => map.MapFrom((src, dest, result) => src.DateAssigned.HasValue ? src.DateAssigned.ToString() : null))
				.ForMember(dst => dst.Birthday,
					map => map.MapFrom((src, dest, result) => src.Birthday.HasValue ? src.Birthday.ToString() : null))
				.ForMember(dst => dst.Anniversary,
					map => map.MapFrom((src, dest, result) => src.Anniversary.HasValue ? src.Anniversary.ToString() : null))
				.ForMember(dst => dst.PurchaseDate,
					map => map.MapFrom((src, dest, result) => src.PurchaseDate.HasValue ? src.PurchaseDate.ToString() : null))
				.ForMember(dst => dst.IsCompanyLead, map => map.MapFrom((src, dest, result) =>
					!string.IsNullOrEmpty(src.Flag) && src.Flag.Equals("Company Lead",
						StringComparison.InvariantCultureIgnoreCase)))
				.ForMember(dst => dst.SyncWithResource, map => map.MapFrom((src, dest, result) =>
					src.ExternalSyncInfo != null && !string.IsNullOrWhiteSpace(src.ExternalSyncInfo.ReSource)))
				.ForMember(dst => dst.SharedIdAppUsers, map => map.MapFrom((src, dest, result) =>
					HelperMethods.ConvertFromIntValueInfoListToIntList(src.SharedIdAppUsers)));

			CreateMap<DeletedContactInfo, Contact>()
				.ForMember(dst => dst.SyncWithResource, map => map.MapFrom((src, dest, result) =>
					src.ReSource != null && !string.IsNullOrWhiteSpace(src.ReSource)))
				.ForMember(dst => dst.SharedIdAppUsers, map => map.MapFrom((src, dest, result) =>
					src.SharedIdAppUsers != null
						? HelperMethods.ConvertFromStringListToIntList(src.SharedIdAppUsers
							.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
						: new List<int>()))
				.ForPath(dst => dst.ExternalSyncInfo.ReSource, opt => opt.MapFrom(src => src.ReSource != null && !string.IsNullOrWhiteSpace(src.ReSource) ? src.ReSource : null));

			CreateMap<ContactCompanyInfo, ContactCompany>().ReverseMap();
			CreateMap<ContactPreferenceInfo, ContactPreference>().ReverseMap();
			CreateMap<ListingPreferenceInfo, ListingPreference>().ReverseMap();
			CreateMap<SellerPreferenceInfo, SellerPreference>().ReverseMap();
			CreateMap<RenterPreferenceInfo, RenterPreference>().ReverseMap();
			CreateMap<LandlordPreferenceInfo, LandlordPreference>().ReverseMap();
			CreateMap<ContactPhoneInfo, ContactPhone>().ReverseMap();
			CreateMap<ContactEmailInfo, ContactEmail>().ReverseMap();
			CreateMap<ContactAddressInfo, ContactAddress>().ReverseMap();
			CreateMap<ContactListingInfo, ContactListing>().ReverseMap();
			CreateMap<ContactFamilyMemberInfo, ContactFamilyMember>()
				.ForMember(dst => dst.Birthday, map => map.MapFrom((src, dest, result) => src.Birthday.HasValue ? src.Birthday.ToString() : null))
				.ForMember(dst => dst.ContactTypeIds, map => map.MapFrom((src, dest, result) =>
				{
					var output = new List<int>();
					if (!string.IsNullOrEmpty(src.ContactsTypes))
					{
						output = src.ContactsTypes.Split('^').ToList().ConvertAll(int.Parse);
					}
					return output;
				}));
			CreateMap<ContactNoteInfo, ContactNote>()
				.ForMember(dst => dst.DateCreated,
					map => map.MapFrom((src, dest, result) => src.DateCreated.ToString(CultureInfo.InvariantCulture)));
			CreateMap<ContactResultInfo, ContactResult>();

			CreateMap<ContactLocationInfo, ContactLocation>()
				.ForMember(dst => dst.IdRegion,
					map => map.MapFrom((src, dest, result) => src.IdRegion > 0 ? src.IdRegion.ToString("F0", CultureInfo.InvariantCulture) : null));
			CreateMap<PropertyTypeInfo, PropertyType>().ReverseMap();
			CreateMap<LifeStyleInfo, LifeStyle>().ReverseMap();
			CreateMap<ChannelInfo, Channel>().ReverseMap();
			CreateMap<ClientCustomerTypeInfo, ClientCustomerType>().ReverseMap();
			CreateMap<PropertyDescriptionTypeInfo, PropertyDescriptionType>().ReverseMap();
			CreateMap<ContactPhoneTypeInfo, ContactPhoneType>();
			CreateMap<ContactRelationshipTypeInfo, ContactRelationshipType>();
			CreateMap<LaunchStatusInfo, LaunchStatus>()
				.ForMember(dst => dst.DateCreated,
					map => map.MapFrom((src, dest, result) => src.DateCreated.ToString(CultureInfo.InvariantCulture)));

			CreateMap<ContactConsultantInfo, ContactConsultant>().ReverseMap();
			CreateMap<ContactPurchaseTypeInfo, ContactPurchaseType>().ReverseMap();
			CreateMap<ContactStatusInfo, ContactStatus>().ReverseMap();
			CreateMap<ContactAssignmentInfo, ContactAssignment>().ReverseMap();
			CreateMap<LeadTypeInfo, LeadType>();
			CreateMap<ContactChangeLogInfo, ContactChangeLog>();
			CreateMap<SecondaryOwnerInfo, SecondaryOwner>()
				.ForMember(dst => dst.IdAgent, map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent.ToLowerInvariant() : null));
			CreateMap<ExternalSyncInfo, ExternalSync>().ReverseMap();
			CreateMap<ContactBulkSyncInfo, ContactBulkSync>().ReverseMap();
			var temp = 0;
			CreateMap<Contact, SyncContact>()
				.ForMember(dst => dst.AgentEmail, map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent.ToLowerInvariant() : null))
				.ForMember(dst => dst.Id, map => map.MapFrom((src, dest, result) => src.IdContact))
				.ForMember(dst => dst.SyncedContactId, map => map.MapFrom(
					src => src.ExternalSyncInfo != null &&
							!string.IsNullOrWhiteSpace(src.ExternalSyncInfo.ReSource) &&
							int.TryParse(src.ExternalSyncInfo.ReSource, out temp)
						? int.Parse(src.ExternalSyncInfo.ReSource)
						: (int?)null))
				.ForMember(dst => dst.Email, map => map.MapFrom(
					src => src.Emails != null && src.Emails.FirstOrDefault() != null &&
							!string.IsNullOrWhiteSpace(src.Emails.FirstOrDefault().Email)
						? src.Emails.FirstOrDefault().Email
						: !string.IsNullOrWhiteSpace(src.Email)
							? src.Email
							: string.Empty))
				.ForMember(dst => dst.MobilePhone, map => map.MapFrom((src, dest, result) => src.Phone))
				.ForMember(dst => dst.PrimaryPhone, map => map.MapFrom(
					src => src.Phones != null && src.Phones.FirstOrDefault(p => p.Primary) != null
						? src.Phones.FirstOrDefault(p => p.Primary).Phone
						: string.Empty))
				.ForMember(dst => dst.WorkPhone, map => map.MapFrom(
					src => src.Phones != null && src.Phones.FirstOrDefault() != null
						? src.Phones.FirstOrDefault().Phone
						: string.Empty))
				.ForMember(dst => dst.Address1, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Address1
						: string.Empty))
				.ForMember(dst => dst.Address2, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Address2
						: string.Empty))
				.ForMember(dst => dst.City, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().City
						: string.Empty))
				.ForMember(dst => dst.State, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().State
						: string.Empty))
				.ForMember(dst => dst.Zip, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Zip
						: string.Empty))
				.ForMember(dst => dst.Notes, map => map.MapFrom(
					src => src.Notes != null && src.Notes.Count > 0
						? string.Join("<br />\r\n", src.Notes.Select(i => i.Note).ToList())
						: string.Empty));

			CreateMap<ContactFollowUpInfo, ContactFollowUp>().ReverseMap();

			CreateMap<Contact, ContactInfo>()
				.ForMember(dst => dst.Birthday,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.Birthday) ? Convert.ToDateTime(src.Birthday) : (DateTime?)null))
				.ForMember(dst => dst.Anniversary,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.Anniversary) ? Convert.ToDateTime(src.Anniversary) : (DateTime?)null))
				.ForMember(dst => dst.PurchaseDate,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.PurchaseDate) ? Convert.ToDateTime(src.PurchaseDate) : (DateTime?)null));

			CreateMap<ContactCompany, ContactCompanyInfo>();
			CreateMap<ContactPreference, ContactPreferenceInfo>();
			CreateMap<ListingPreference, ListingPreferenceInfo>();
			CreateMap<SellerPreference, SellerPreferenceInfo>();
			CreateMap<RenterPreference, RenterPreferenceInfo>();
			CreateMap<LandlordPreference, LandlordPreferenceInfo>();
			CreateMap<ContactPhone, ContactPhoneInfo>();
			CreateMap<ContactEmail, ContactEmailInfo>();
			CreateMap<ContactAddress, ContactAddressInfo>();
			CreateMap<ContactFamilyMember, ContactFamilyMemberInfo>()
				.ForMember(dst => dst.Birthday,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.Birthday) ? Convert.ToDateTime(src.Birthday) : (DateTime?)null));
			CreateMap<ContactType, ContactTypeInfo>().ReverseMap();
			CreateMap<ContactNote, ContactNoteInfo>();

			CreateMap<ContactLocation, ContactLocationInfo>()
				.ForMember(dst => dst.IdRegion,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.IdRegion) ? decimal.Parse(src.IdRegion) : 0));



			CreateMap<ContactInquiryInfo, ContactInquiry>()
			.ForMember(dst => dst.RecordType, map => map.MapFrom((src, dest, result) => (RecordType)src.RecordType))
			.ForMember(dst => dst.Channel, map => map.MapFrom((src, dest, result) =>
			 {
				 switch ((RecordType)src.RecordType)
				 {
					 case RecordType.Agent:
						 return "Associates";
					 case RecordType.Broker:
						 return "Broker or Office";
					 case RecordType.Listing:
						 return src.Channel;
				 }
				 return string.Empty;
			 }))
			 // .ForMember(dst => dst.IdLeadRecordAssociation, map => map.NullSubstitute(0))
			 .ForMember(dst => dst.SEOUrl, map => map.MapFrom((src, dest, result) =>
			 {
				 switch ((RecordType)src.RecordType)
				 {
					 case RecordType.Agent:
					 case RecordType.Broker:
						 return string.IsNullOrEmpty(src.ReferrerUrl) ? string.Empty : src.ReferrerUrl;
					 case RecordType.Listing:
						 return src.SeoURL;
				 }
				 return string.Empty;
			 }));

			CreateMap<SavedSearchInfo, SavedSearch>()
				.ForMember(dst => dst.DisplayTitle, map => map.MapFrom((src, dest, result) => src.Title))
				.ForMember(dst => dst.SearchLocation, map => map.NullSubstitute(string.Empty));

			CreateMap<ListingInfo, Listing>()
				.ForMember(dst => dst.DisplayTitle, map => map.MapFrom((src, dest, result) => src.Title))
				.ForMember(dst => dst.IdListing, map => map.MapFrom((src, dest, result) => src.CallString))
				.ForMember(dst => dst.SearchLocation, map => map.NullSubstitute(string.Empty));

			CreateMap<ContactActivityInfo, ContactActivity>()
				.ForMember(dst => dst.AllowsReply,
					map => map.MapFrom((src, dest, result) => src.AllowsReply ?? false))
				.ForMember(dst => dst.HasEmailPreviewData,
					map => map.MapFrom((src, dest, result) => src.HasEmailPreviewData ?? false))
				.ForMember(dst => dst.Description, map => map.MapFrom((src, dest, result) => src.ActivityDescription))
				.ForMember(dst => dst.Type, map => map.MapFrom((src, dest, result) => src.ActivityType))
				.ForMember(dst => dst.DisplayType, map => map.MapFrom((src, dest, result) =>
				{
					switch (src.ActivityType)
					{
						case 1:
							return $"{src.ActivityDescription} to {src.AgentName}";
						default:
							return string.Format("[{0}] {1} {2}",
								src.AgentName ?? src.ActivityDoneBy, src.ActivityDescription,
								!string.IsNullOrEmpty(src.ContactName) ? $" - {src.ContactName}" : string.Empty);
					}

				}));


			CreateMap<CampaignInfo, Entities.Campaigns.Campaign>()
				.ForMember(dest => dest.Type, opt => opt.MapFrom(src => (CampaignType)src.Type))
				.ForMember(dst => dst.Id, map => map.MapFrom((src, dest, result) => src.IdCampaign))
				.ForMember(dst => dst.Name, map => map.MapFrom((src, dest, result) => src.CampaignName));

			CreateMap<DripMarketingCampaignInfo, DripMarketingCampaign>()
				.IncludeBase<CampaignInfo, Entities.Campaigns.Campaign>();

			CreateMap<ContactTagInfo, ContactTag>();
			CreateMap<ContactTag, ContactTagInfo>()
				.ForMember(dst => dst.Name, map => map.MapFrom((src, dest, result) => src.Name.Trim()));

			CreateMap<AgentMatchingResidentialBuyersInfo, AgentMatchingResidentialBuyers>();
			CreateMap<AgentMatchingRentersInfo, AgentMatchingRenters>();
			CreateMap<SecondaryOwner, SecondaryOwnerInfo>();
			CreateMap<WidgetsStats, WidgetsStatsInfo>();
			CreateMap<ContactESInfo, LeadSuggestResult>()
				.ForMember(dst => dst.IdContact, map => map.MapFrom((src, dest, result) => src.Id))
				.ForMember(dst => dst.IdLead, map => map.MapFrom((src, dest, result) => src.IdLead))
				.ForMember(dst => dst.Name, map => map.MapFrom((src, dest, result) => !(String.IsNullOrEmpty(src.FirstName) && String.IsNullOrEmpty(src.LastName)) ? StringFormatters.JoinStrings(new[] { src.FirstName, src.LastName }) : String.Empty))
				.ForMember(dst => dst.IdAgent, map => map.MapFrom((src, dest, result) => !String.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.AgentName, map => map.MapFrom((src, dest, result) => !String.IsNullOrEmpty(src.AgentName) ? src.AgentName : string.Empty))
				.ForMember(dst => dst.Email, map => map.MapFrom((src, dest, result) => src.Emails?.FirstOrDefault(item => item.IsPrimary) != null ? src.Emails.FirstOrDefault(item => item.IsPrimary)?.Email : null));

			CreateMap<ActivityTypeInfo, ActivityType>();
			CreateMap<LevelOfInterestInfo, LevelOfInterest>().ReverseMap();
		}
	}
}
