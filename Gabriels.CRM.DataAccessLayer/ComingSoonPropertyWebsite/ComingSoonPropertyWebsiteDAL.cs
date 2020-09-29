using System;
using System.Collections.Generic;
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
		public async Task<ComingSoonPropertyWebsiteDataInfo> GetComingSoonPropertyWebsiteAsync(int idPocketListing)
		{
			return await QueryFirstOrDefaultAsync<ComingSoonPropertyWebsiteDataInfo>("usp_Listing_ComingSoon_GetPropertyWebsite", new { IdPocketListing = idPocketListing });
		}

		public async Task<ComingSoonPropertyWebsiteDataInfo> CreateComingSoonPropertyWebsiteRequestAsync(int idAppUserContext, int idPocketListing, string listingAddress, string backgroundImageUrl, string propertyNameHeadline, string propertySubHeadline, string propertyDescriptionMinimal, string agentEmail, string autoResponderMessage, bool includeInquiryEmailField, DateTime dateTimeToCountdown, int timezone, string domainName)
		{
			return await QueryFirstOrDefaultAsync<ComingSoonPropertyWebsiteDataInfo>("usp_Listing_CreatePropertyWebsite_ComingSoon_Request", new {
				IdAppUserContext = idAppUserContext, 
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
				Timezone = timezone, 
				DomainName = domainName
			});
		}

		public async Task<IEnumerable<ListingInfo>> GetMatchedActiveListingsAsync(int idPocketListing)
		{
			return await QueryAsync<ListingInfo>("usp_Listing_ComingSoon_GetMatchedActiveListings", new { IdPocketListing = idPocketListing });
		}

		public async Task MatchActiveListingAsync(int idAppUser, int idPocketListing, string idListing)
		{
			await ExecuteAsync("usp_Listing_ComingSoon_MatchActiveListing", new { IdAppUser = idAppUser, IdPocketListing = idPocketListing, IdListing = idListing });
		}

		public async Task DeactivateAsync(int idAppUser, int idPocketListing)
		{
			await ExecuteAsync("usp_Listing_ComingSoon_DeactivatePocketListing", new { IdAppUser = idAppUser, IdPocketListing = idPocketListing });
		}

	}
}