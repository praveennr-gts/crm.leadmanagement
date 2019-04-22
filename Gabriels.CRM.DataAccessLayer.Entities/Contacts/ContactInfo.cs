using System;
using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactInfo
	{
		[AutoMapper.Id]
		public int IdContact { get; set; }
		public string Action { get; set; }
		public int IdLead { get; set; }
		public int? IdParentContact { get; set; }
		public string ParentContactName { get; set; }
		public int? IdContactGroup { get; set; }
		public bool? IsContactGroupRestricted { get; set; }
		public string ContactGroupName { get; set; }
		public string ContactGroupKey { get; set; }
		public int IdAccount { get; set; }
		public ContactCompanyInfo Company { get; set; }
		public int? IdCompany { get; set; }
		public string CompanyName { get; set; }
		public int? EmployeeCount { get; set; }
		public ContactPreferenceInfo Preference { get; set; }
		public SellerPreferenceInfo SellerPreference { get; set; }
		public RenterPreferenceInfo RenterPreference { get; set; }
		public LandlordPreferenceInfo LandlordPreference { get; set; }
		public int IdAccountGroup { get; set; }
		public string IdAgent { get; set; }
		public string AgentName { get; set; }
		public string Name { get; set; }
		public string Consultant { get; set; }
		public string Title { get; set; }
		public string Type { get; set; }
		public DateTime DateCreated { get; set; }
		public DateTime? DateAssigned { get; set; }
		public DateTime? Birthday { get; set; }
		public DateTime? Anniversary { get; set; }
		public DateTime? PurchaseDate { get; set; }
		public string PurchaseName { get; set; }
		public int? IdPurchaseType { get; set; }
		public bool? Active { get; set; }
		public bool? SubscribedToEmails { get; set; }
		public string UnsubscribedFrom { get; set; }
		public string ExtraInfo { get; set; }
		public string Phone { get; set; }
		public string Email { get; set; }
		public string AdditionalInfo { get; set; }
		public string OfficeLocation { get; set; }
		public string Website { get; set; }
		public List<ContactPhoneInfo> Phones { get; set; }
		public List<ContactEmailInfo> Emails { get; set; }
		public List<ContactAddressInfo> Addresses { get; set; }
		public List<ContactListingInfo> Listings { get; set; }
		public List<ContactFamilyMemberInfo> FamilyMembers { get; set; }
		public List<ContactTypeInfo> ContactTypes { get; set; }
		public List<ContactLocationInfo> Locations { get; set; }
		public List<ContactAreaInfo> Areas { get; set; }
		public List<PropertyTypeInfo> PropertyTypes { get; set; }
		public List<LifeStyleInfo> LifeStyles { get; set; }
		public List<ChannelInfo> Channels { get; set; }
		public List<ClientCustomerTypeInfo> ClientCustomerTypes { get; set; }
		public List<PropertyDescriptionTypeInfo> PropertyDescriptionTypes { get; set; }
		public List<ContactNoteInfo> Notes { get; set; }
		public List<LaunchStatusInfo> LaunchStatuses { get; set; }
		public List<UploadedProtectedFileInfo> UploadedProtectedFiles { get; set; }
		public int IdUser { get; set; }
		public int IdWebsite { get; set; }
		public DateTime? LastActive { get; set; }
		public string LeadStatusName { get; set; }
		public bool IsRegistered { get; set; }
		public int ContactListingsCount { get; set; }
		public int SavedListingsCount { get; set; }
		public int SavedSearchesCount { get; set; }
		public int ListingSearchesCount { get; set; }
		public string LeadTypeName { get; set; }
		public string LeadRoutingVerificationCode { get; set; }
		public string RecommendedLeadToken { get; set; }
		public string Flag { get; set; }
		public string Comments { get; set; }
		public int? IdLeadStatus { get; set; }
		public int? IdLeadType { get; set; }
		public decimal? Referral { get; set; }
		public int TotalResults { get; set; }
		public List<ContactInquiryInfo> ContactInquiries { get; set; }
		public ContactInfo[] ChildContacts { get; set; }
		public List<ListingInfo> SavedListings { get; set; }
		public List<SavedSearchInfo> SavedSearches { get; set; }
		public List<ContactActivityInfo> Activities { get; set; }
		public List<CalendarEventInfo> CalendarEvents { get; set; }
		public List<DripMarketingCampaignInfo> DripMarketingCampaigns { get; set; }
		public List<ListingSearchCampaignInfo> ListingSearchCampaigns { get; set; }
		public List<ContactTagInfo> ContactTags { get; set; }
		public string ContactTypeIds { get; set; }
		public int? IdAppUserConsultant { get; set; }
		public IEnumerable<SecondaryOwnerInfo> SecondaryOwners { get; set; }
		public IEnumerable<ExternalSyncInfo> ExternalSyncInfos { get; set; }
	}
}
