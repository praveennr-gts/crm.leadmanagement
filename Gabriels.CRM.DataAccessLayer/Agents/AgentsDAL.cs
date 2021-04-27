using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Gabriels.CRM.DataAccessLayerContracts.Agents;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Agents
{
	using Gabriels.CRM.Common.Entities.Enums;

	class AgentsDAL : BaseDataAccessLayer, IAgentsDAL
	{
		private IListingSearchFilterProvider _listingSearchFilterProvider;
		private IListingSortDescriptorProvider _listingSortDescriptorProvider;
		private IElasticSearchClientProvider _elasticSearchClientProvider;

		public AgentsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IListingSearchFilterProvider listingSearchFilterProvider, IListingSortDescriptorProvider listingSortDescriptorProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_listingSearchFilterProvider = listingSearchFilterProvider;
			_listingSortDescriptorProvider = listingSortDescriptorProvider;
			_elasticSearchClientProvider = elasticSearchClientProvider;
		}

		public async Task<Tuple<IEnumerable<AgentESInfo>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields)
		{
			if (ids == null || ids.Length == 0)
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdListingArrayFilter(ids);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer && _listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			var searchDescriptor = new SearchDescriptor<AgentESInfo>().Query(query => queryContainer);

			if (fields == null)
			{
				searchDescriptor = searchDescriptor
										.Source(s => s
											.Includes(i => i
												.Fields(
													f => f._Id,

													f => f.Addresses[0].City,
													f => f.Addresses[0].Country,
													f => f.Addresses[0].CountryISO3,
													f => f.Addresses[0].State,
													f => f.Addresses[0].StateAbbreviation,
													f => f.Addresses[0].Street,
													f => f.Addresses[0].StreetDisplay,
													f => f.Addresses[0].Zip,

													f => f.Description.Details.Full,
													f => f.Description.Title,

													f => f.Features.Designations,

													f => f.Media.Photo,

													f => f.Meta.Contact,
													f => f.Meta.LastName,
													f => f.Meta.Name,
													f => f.Meta.SocialMedia
												)
											)
										);
			}
			else
			{
				searchDescriptor = searchDescriptor.Source(s => s.Includes(i => i.Fields(fields)));
			}

			var elasticClient = _elasticSearchClientProvider.GetClient(ElasticSearchType.Agents);
			try
			{
				var result = await elasticClient.SearchAsync<AgentESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

				var agentsWithIds = result.Hits.Select(l =>
				{
					l.Source.Id = l.Id;
					return l.Source;
				});

				return new Tuple<IEnumerable<AgentESInfo>, int>(agentsWithIds, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
