using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Entities.Enums;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class ApplicationUser
	{
		public int IdAppUser { get; set; }

		public string WebsiteAccountHierarchy { get; set; }

		public RecordType RecordType { get; set; }

		public string FacebookUrl { get; set; }

		public string TwitterUrl { get; set; }

		public string LinkedInUrl { get; set; }

		public string InstagramUrl { get; set; }

		public string RealtorProfileUrl { get; set; }

		public string PrimaryEmail { get; set; }

		public string PrimaryPhone { get; set; }

		public string SecondaryPhone { get; set; }

		public int PrimaryPhoneType { get; set; }

		public int SecondaryPhoneType { get; set; }

		public string MobilePhone { get; set; }

		public string WebsiteName { get; set; }

		public string UnparsedConfiguration { get; set; }

		public Configuration.Configuration Configuration { get; set; }

		public string Token { get; set; }

		public string Email { get; set; }

		public string TemplateHeaderLogo { get; set; }

		public string TemplateHeaderLogoDark { get; set; }

		public bool GoogleSyncEnabled { get; set; }

		public bool ExchangeSyncEnabled { get; set; }

		public bool ExchangeServerSyncEnabled { get; set; }

		public bool ExchangeAutoSyncEnabled { get; set; }

		public string ExchangeServerEmail { get; set; }

		public string ExchangeServerLogin { get; set; }

		public string ExchangeServerPassword { get; set; }

		public string ExchangeServer { get; set; }

		public int IdNotificationPreference { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string AppUserName { get; set; }

		public string LeadRoutingEnabled { get; set; }

		public Website Website { get; set; }

		public string IdUser { get; set; }

		public string Name { get; set; }

		public string Phone { get; set; }

		public string OfficePhone { get; set; }

		public string PhotoUrl { get; set; }

		public string AgentDecodeSpokenLanguages { get; set; }

		public string ProfileImageUrl { get; set; }
		public string ProfileRoundelImageUrl { get; set; }

		public int UTCOffsetMinutes { get; set; }

		public string DateFormat { get; set; }

		public string TimeFormat { get; set; }

		public decimal? SalesGoal { get; set; }

		public decimal? RentalsGoal { get; set; }

		public double? SalesCommissionGoal { get; set; }

		public double? RentalsCommissionGoal { get; set; }

		public bool FollowUpSMS { get; set; }

		public bool FollowUpEmail { get; set; }

		public bool FollowUpCalendar { get; set; }

		public bool IncludeMyListingInDailyQuickLook { get; set; }

		public bool AuthorizeLogInAs { get; set; }

		public string ReferenceAgentId { get; set; }

		public bool ConfluenceHelpEnabled { get; set; }

		public int LowResolutionLimit { get; set; }

		public virtual Context CurrentContext { get; set; }

		public virtual IEnumerable<Context> Contexts { get; set; }

		public virtual HashSet<string> Permissions { get; set; }

		public bool IsAgent => RecordType == RecordType.Agent;

		public ListingsQueryType ListingsQueryAccountFilterType { get; set; }

		public ListingsQueryType PrivateListingsQueryAccountFilterType { get; set; }

		public IEnumerable<int> RegionalIdClientsForListings { get; set; }

		public int Year { get; set; }

		public int PAWIdAgent { get; set; }

		public string AgentTitle { get; set; }

		public string AgentLogo { get; set; }

		public string AgentAddress { get; set; }

		public bool IsBroker { get; set; }

		public string BrokerName { get; set; }

		public string Bio { get; set; }

		public string SecondaryEmail { get; set; }

		public List<ProfileVideo> ProfileVideos { get; set; }

		public List<ServiceArea> ServiceAreas { get; set; }

		public List<Testimonial> Testimonials { get; set; }

		public List<Press> Press { get; set; }

		public string YoutubeUrl { get; set; }

		public string VimeoUrl { get; set; }

		public string PinterestUrl { get; set; }

		public string Address1 { get; set; }

		public string Address2 { get; set; }

		public string Country { get; set; }

		public string State { get; set; }

		public string City { get; set; }

		public string Neighborhood { get; set; }

		public string Zip { get; set; }

		public bool IsEmailSESVerified { get; set; }
		
		public bool IsAffinityAgent { get; set; }

		public bool IsDataLinkCompleted { get; set; }

		public bool DoNotResendVerificationEmail { get; set; }

		public bool DoNotShowPrimaryServiceAreaModel { get; set; }

        public int PortNumber { get; set; }

        public string StripeCustomerId { get; set; }

        public string StripeDefaultPaymentMethodId { get; set; }

        public bool IsPasswordUpdated { get; set; }

		public bool? IsFirstTimeLogin { get; set; }

		public bool? IsBrokerWebsiteVisited { get; set; }

		public ApplicationUser()
		{
			IsBroker = RecordType == RecordType.Broker;
		}
	}
}