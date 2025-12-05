using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.BrokerWebsite
{
	public class BrokerWebsiteSettingsDAL : BaseDataAccessLayer, IBrokerWebsiteSettingsDAL
	{
		public BrokerWebsiteSettingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		
		public async Task<BrokerWebsiteSeoInfo> GetSeoAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<BrokerWebsiteSeoInfo>("usp_CRM_BrokerWebsiteSettings_GetSEO", new
			{
				IdAppUser = idAppUser
			});

		public async Task<BrokerWebsiteSeoInfo> GetDefaultSeoAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<BrokerWebsiteSeoInfo>("usp_CRM_BrokerWebsiteSettings_GetDefaultSEO", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetSeoAsync(int idAppUser, BrokerWebsiteSeoInfo seo)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteSettings_SaveSEO", new
			{
				IdAppUser = idAppUser,
				seo.HomePagePMT,
				seo.HomePagePMD,
				seo.SearchResultsPagePMT,
				seo.SearchResultsPagePMD,
				seo.ListingDetailsPagePMT,
				seo.ListingDetailsPagePMD,
				seo.AgentResultsPagePMT,
				seo.AgentResultsPagePMD,
				seo.AgentProfilePagePMT,
				seo.AgentProfilePagePMD,
				seo.OfficeResultsPagePMT,
				seo.OfficeResultsPagePMD,
				seo.OfficeProfilePagePMT,
				seo.OfficeProfilePagePMD
			});
		
		public async Task<string> GetGoogleAnalyticsAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsiteSettings_GetGoogleAnalytics", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetGoogleAnalyticsAsync(int idAppUser, string tagId)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteSettings_SaveGoogleAnalytics", new
			{
				IdAppUser = idAppUser,
				GoogleAnalyticsTagId = tagId
			});

        public async Task<string> GetGoogleTagManagerAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsiteSettings_GetGoogleTagManager", new
            {
                IdAppUser = idAppUser
            });

        public async Task<int> SetGoogleTagManagerAsync(int idAppUser, string tagId)
            => await ExecuteAsync("usp_CRM_BrokerWebsiteSettings_SaveGoogleTagManager", new
            {
                IdAppUser = idAppUser,
                GoogleTagManagerId = tagId
            });

        public async Task<string> GetGoogleMapsAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsiteSettings_GetGoogleMaps", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetGoogleMapsAsync(int idAppUser, string apiKey)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteSettings_SaveGoogleMaps", new
			{
				IdAppUser = idAppUser,
				GoogleMapsAPIKey = apiKey
			});
	}
}
