using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;

namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	public class ApplicationUserInfo : IEntity
	{
		public int IdAppUser { get; set; }

		public string IdRecord { get; set; }

		public int IdAccount { get; set; }

		public int IdAccountGroup { get; set; }

		public string AccountHierarchy { get; set; }

		public string WebsiteAccountHierarchy { get; set; }

		public string FacebookUrl { get; set; }

		public string TwitterUrl { get; set; }

		public string LinkedInUrl { get; set; }

		public string InstagramUrl { get; set; }

		public string RealtorProfileUrl { get; set; }

		public string PrimaryEmail { get; set; }

		public string MobilePhone { get; set; }

		public string WebsiteName { get; set; }

		public string FeatureConfiguration { get; set; }

		public string UserFeatures { get; set; }

		public string AuthenticationToken { get; set; }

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

		public int RecordType { get; set; }

		public int LowResolutionLimit { get; set; }

		public string ProfileImageUrl { get; set; }
		public string ProfileRoundelImageUrl { get; set; }

		public IEnumerable<ContextInfo> Contexts { get; set; }

		public int ListingsQueryAccountFilterType { get; set; }

		public int PrivateListingsQueryAccountFilterType { get; set; }

		public IEnumerable<IntValueInfo> RegionalIdClientsForListings { get; set; }
		
		public int Year { get; set; }

		public int PAWIdAgent { get; set; }

		public string AgentTitle { get; set; }

		public string AgentLogo { get; set; }

		public string Bio { get; set; }

		public string SecondaryEmail { get; set; }

		public string VideosWithLanguage { get; set; }

		public string Title { get; set; }

		public string PreviewImage { get; set; }

		public string VideoUrl { get; set; }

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

		public string OfficePhone { get; set; }

		public string HomePhone { get; set; }

		public string Fax { get; set; }
	}
}