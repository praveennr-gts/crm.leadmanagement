using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class MatchingResidentialBuyerIdsGetter: BaseDataAccessLayer, IMatchingResidentialBuyerIdsGetter
	{

		public MatchingResidentialBuyerIdsGetter(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
				: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			
		}
		public async Task<IEnumerable<int>> GetMatchingResidentialBuyerIdsByAgentAsync(int idAppUser, int idContact, string country, string state, string city, string zip)
		{
			return await QueryAsync<int>("usp_CRM_GetMatchingResidentialBuyerIdsByAgent", new
			{
				IdAppUser = idAppUser,
				IdContact = idContact,
				Country = country, 
				State = state, 
				City = city, 
				Zip = zip
			});
		}

		public async Task<IEnumerable<ContactPreferenceInfo>> GetOwnMatchingResidentialBuyerIdsWithRankAsync(int idContact, string country, string state, string city, string zip)
		{
			return await QueryAsync<ContactPreferenceInfo>("usp_CRM_GetOwnMatchingResidentialBuyerIdsWithRank", new
			{
				IdContact = idContact,
				Country = country,
				State = state,
				City = city,
				Zip = zip
			});
		}

		public async Task<IEnumerable<int>> GetMatchingResidentialBuyersIdsFromOtherAgentsAsync(int idContact, string country, string state, string city, string zip)
		{
			return await QueryAsync<int>("usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents", new
			{
				IdContact = idContact,
				Country = country,
				State = state,
				City = city,
				Zip = zip
			});
		}

		public async Task<IEnumerable<ContactRankInfo>> GetListingOwnMatchingResidentialBuyersIdsAndMatchTypeAsync(int idAppUserContext, string country, string state, string city, string zip, string address = null)
		{
			return await QueryAsync<ContactRankInfo>("usp_CRM_GetListingOwnMatchingResidentialBuyersIdsAndMatchType", new
			{
				IdAppUserContext = idAppUserContext,
				Country = country,
				State = state,
				City = city,
				Zip = zip,
				Address = address
			});
		}
		
		public async Task<IEnumerable<int>> GetListingMatchingResidentialBuyersIdsFromOtherAgents(int idAppUserContext, IEnumerable<StringValueInfo> listingIdAgents, string country, string state, string city, string zip)
		{
			return await QueryAsync<int>("usp_CRM_GetListingMatchingResidentialBuyersIdsFromOtherAgents", new
			{
				IdAppUserContext = idAppUserContext,
				ListingIdAgents = (listingIdAgents ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
				Country = country,
				State = state,
				City = city,
				Zip = zip
			});

		}

	}
}
