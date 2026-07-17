using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	public class AgentWebsiteSettingsDAL : BaseDataAccessLayer, IAgentWebsiteSettingsDAL
    {
        public AgentWebsiteSettingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
            IQueryStatsMessageProvider queryStatsMessageProvider)
            : base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<AgentWebsiteSeoInfo> GetSeoAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<AgentWebsiteSeoInfo>("usp_CRM_AgentWebsiteSettings_GetSEO", new
            {
                IdAppUser = idAppUser
            });

        public async Task<AgentWebsiteSeoInfo> GetDefaultSeoAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<AgentWebsiteSeoInfo>("usp_CRM_AgentWebsiteSettings_GetDefaultSEO", new
            {
                IdAppUser = idAppUser
            });

		public async Task<int> SetSeoAsync(int idAppUser, AgentWebsiteSeoInfo seo)
			=> await ExecuteAsync("usp_CRM_AgentWebsiteSettings_SaveSEO", new
			{
				IdAppUser = idAppUser,
				seo.HomePagePMT,
				seo.HomePagePMD,
				seo.SearchResultsPagePMT,
				seo.SearchResultsPagePMD,
				seo.ListingDetailsPagePMT,
				seo.ListingDetailsPagePMD,
				seo.AgentProfilePagePMT,
				seo.AgentProfilePagePMD
			});

        public async Task<string> GetGoogleAnalyticsAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteSettings_GetGoogleAnalytics", new
            {
                IdAppUser = idAppUser
            });

        public async Task<int> SetGoogleAnalyticsAsync(int idAppUser, string tagId)
            => await ExecuteAsync("usp_CRM_AgentWebsiteSettings_SaveGoogleAnalytics", new
            {
                IdAppUser = idAppUser,
                GoogleAnalyticsTagId = tagId
            });

        public async Task<string> GetGoogleTagManagerAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteSettings_GetGoogleTagManager", new
            {
                IdAppUser = idAppUser
            });

        public async Task<int> SetGoogleTagManagerAsync(int idAppUser, string tagId)
            => await ExecuteAsync("usp_CRM_AgentWebsiteSettings_SaveGoogleTagManager", new
            {
                IdAppUser = idAppUser,
                GoogleTagManagerId = tagId
            });

        public async Task<string> GetGoogleMapsAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteSettings_GetGoogleMaps", new
            {
                IdAppUser = idAppUser
            });

        public async Task<int> SetGoogleMapsAsync(int idAppUser, string apiKey)
            => await ExecuteAsync("usp_CRM_AgentWebsiteSettings_SaveGoogleMaps", new
            {
                IdAppUser = idAppUser,
                GoogleMapsAPIKey = apiKey
            });

        #region Agent's Website Design Studio - Settings - Domain Name tab

        public async Task<bool> GetDomainStatusCheckAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_GetDomainStatusCheck", new
			{
				IdAppUser = idAppUser
			});

		public async Task<AgentDomainInfo> GetDomainNameAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<AgentDomainInfo>("usp_CRM_AgentWebsite_GetDomain", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetDomainNameAsync(int idAppUser, string domainName)
			=> await ExecuteAsync("usp_CRM_AgentWebsite_SaveDomain", new
			{
				IdAppUser = idAppUser,
				DomainName = domainName
			});


		public async Task<int> GetSslTicketStatusAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<int>("usp_CRM_AgentWebsite_GetSSLCertificateTicketStatus", new
			{
				IdAppUser = idAppUser
			});

		public async Task<bool> GetSslIsAddedStatusAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_GetSSLCertificateIsAdded", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetSslCertificateAsync(int idAppUser, bool isSslAdded)
			=> await ExecuteAsync("usp_CRM_AgentWebsite_SaveSSLCertificate", new
			{
				IdAppUser = idAppUser,
				IsSslAdded = isSslAdded
			});

		#endregion Agent's Website Design Studio - Settings - Domain Name tab
	}
}
