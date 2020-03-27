using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Calendar;
using Gabriels.CRM.BusinessLayer.Entities.Campaigns;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class Contact
	{
		public string Action { get; set; }
		public int IdContact { get; set; }
		public int IdLead { get; set; }
		public int? IdParentContact { get; set; }
		public string ParentContactName { get; set; }
		public string IdAgent { get; set; }
		public int IdAccount { get; set; }
		public int IdAccountGroup { get; set; }
		public string AccountHierarchy { get; set; }
		public ContactCompany Company;
		public ContactPreference Preference { get; set; }
		public SellerPreference SellerPreference { get; set; }
		public RenterPreference RenterPreference { get; set; }
		public LandlordPreference LandlordPreference { get; set; }
		public string AgentName { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Consultant { get; set; }
		public string Title { get; set; }
		public string Type { get; set; }
		public string DateCreated { get; set; }
		public string DateAssigned { get; set; }
		public string Birthday { get; set; }
		public string Anniversary { get; set; }
		public string PurchaseDate { get; set; }
		public string PurchaseName { get; set; }
		public int? IdPurchaseType { get; set; }
		public bool? Active { get; set; }
		public bool? SubscribedToEmails { get; set; }
		public string ExtraInfo { get; set; }
		public string Phone { get; set; }
		public string Email { get; set; }
		public string AdditionalInfo { get; set; }
		public string OfficeLocation { get; set; }
		public string Website { get; set; }
		public List<ContactPhone> Phones { get; set; }
		public List<ContactEmail> Emails { get; set; }
		public List<ContactAddress> Addresses { get; set; }
		public List<ContactListing> Listings { get; set; }
		public List<ContactFamilyMember> FamilyMembers { get; set; }
		public List<ContactType> ContactTypes { get; set; }
		public List<ContactLocation> Locations { get; set; }
		public List<PropertyType> PropertyTypes { get; set; }
		public List<LifeStyle> LifeStyles { get; set; }
		public List<Channel> Channels { get; set; }
		public List<ClientCustomerType> ClientCustomerTypes { get; set; }
		public List<PropertyDescriptionType> PropertyDescriptionTypes { get; set; }
		public List<ContactNote> Notes { get; set; }
		public List<LaunchStatus> LaunchStatuses { get; set; }
		public List<UploadedProtectedFile> UploadedProtectedFiles { get; set; }
		public List<ContactTag> ContactTags { get; set; }
		public int IdUser { get; set; }
		public int IdWebsite { get; set; }
		public string LastActive { get; set; }
		public bool IsRegistered { get; set; }
		public int ContactListingsCount { get; set; }
		public int SavedListingsCount { get; set; }
		public int SavedSearchesCount { get; set; }
		public int ListingSearchesCount { get; set; }
		public string LeadTypeName { get; set; }
		public string LeadRoutingVerificationCode { get; set; }
		public string Flag { get; set; }
		public string Comments { get; set; }
		public int? IdContactStatus { get; set; }
		public int? IdLeadType { get; set; }
		public decimal? Referral { get; set; }
		public int TotalResults { get; set; }
		public List<ContactInquiry> ContactInquiries { get; set; }
		public Contact[] ChildContacts { get; set; }
		public List<Listing> SavedListings { get; set; }
		public List<SavedSearch> SavedSearches { get; set; }
		public List<ContactActivity> Activities { get; set; }
		public List<CalendarEvent> CalendarEvents { get; set; }
		public List<DripMarketingCampaign> DripMarketingCampaigns { get; set; }
		public List<ListingSearchCampaign> ListingSearchCampaigns { get; set; }
		public int? IdAppUserConsultant { get; set; }
		public IEnumerable<SecondaryOwner> SecondaryOwners { get; set; }
		public ExternalSync ExternalSyncInfo { get; set; }
		public bool IsCompanyLead { get; set; }

		private bool _syncWithResource;
		public bool SyncWithResource
		{
			get
			{
				_syncWithResource = _syncWithResource ||
									ExternalSyncInfo != null && 
									!string.IsNullOrWhiteSpace(ExternalSyncInfo.ReSource);
				return _syncWithResource;
			}
			set
			{
				if (value && !_syncWithResource && ExternalSyncInfo == null)
				{
					ExternalSyncInfo = new ExternalSync();
				}
				_syncWithResource = value; 
			}
		}
	}
}
