using System;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.ComingSoonPropertyWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.ComingSoonPropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;


namespace Gabriels.CRM.DataAccessLayer.ComingSoonPropertyWebsite
{
	class ComingSoonPropertyWebsiteDAL : BaseDataAccessLayer, IComingSoonPropertyWebsiteDAL
	{
		public ComingSoonPropertyWebsiteDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public async Task<ComingSoonPropertyWebsiteDataInfo> GetComingSoonPropertyWebsiteAsync(int idAppUser, int idPocketListing)
		{
			return await QueryFirstOrDefaultAsync<ComingSoonPropertyWebsiteDataInfo>("usp_Listing_ComingSoon_GetPropertyWebsite", new { IdAppUser = idAppUser, IdPocketListing = idPocketListing });
		}

		public async Task<ComingSoonPropertyWebsiteDataInfo> CreateComingSoonPropertyWebsiteRequestAsync(int idAppUser, int idPocketListing, string listingAddress, string backgroundImageUrl, string propertyNameHeadline, string propertySubHeadline, string propertyDescriptionMinimal, string agentEmail, string autoResponderMessage, bool includeInquiryEmailField, DateTime dateTimeToCountdown, string domainName)
		{
			return await QueryFirstOrDefaultAsync<ComingSoonPropertyWebsiteDataInfo>("usp_Listing_CreatePropertyWebsiteRequest", new { 
				IdAppUser = idAppUser, 
				IdPocketListing = idPocketListing, 
				ListingAddress = listingAddress,
				BackgroundImageUrl = backgroundImageUrl,
				PropertyNameHeadline= propertyNameHeadline,
				PropertySubHeadline = propertySubHeadline,
				PropertyDescriptionMinimal = propertyDescriptionMinimal,
				AgentEmail = agentEmail,
				AutoResponderMessage = autoResponderMessage,
				IncludeInquiryEmailField = includeInquiryEmailField,
				DateTimeToCountdown = dateTimeToCountdown,
				DomainName = domainName
			});
		}

	}
}