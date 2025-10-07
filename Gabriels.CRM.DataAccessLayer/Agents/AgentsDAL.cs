using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Agents.Search;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements;
using Gabriels.CRM.DataAccessLayerContracts.Agents;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Agents
{
	class AgentsDAL : BaseDataAccessLayer, IAgentsDAL
	{
		private IAgentSearchFilterProvider _agentSearchFilterProvider;
		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private readonly IMlsDAL _mlsDAL;
		private readonly bool _isBWS;
		private readonly int[] _bwsClients;

		public AgentsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IAgentSearchFilterProvider agentSearchFilterProvider, 
			IClientIdWebsiteProvider clientIdWebsiteProvider,
			IMlsDAL mlsDAL)
			: base(sqlConfigurationProvider, 
				queryStatsMessageProvider, 
				elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
			_agentSearchFilterProvider = agentSearchFilterProvider;
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_mlsDAL = mlsDAL;

			var clientId = clientIdWebsiteProvider.GetClientIdWebsite();

			//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example
			var bwsWebStart = Convert.ToInt32(ConfigurationManager.AppSettings["BWSwebsiteIdStartsFrom"]);
			var gtsWebsiteId = Convert.ToInt32(ConfigurationManager.AppSettings["GtsWebsiteIdBWS"]);

			_isBWS = clientId >= bwsWebStart;
			_bwsClients = new[] { clientId, gtsWebsiteId };
		}

		public async Task<(IEnumerable<AgentESInfo>, int)> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields)
		{
			if (ids == null || ids.Length == 0)
			{
				return (new List<AgentESInfo>(), 0);
			}

			var queryContainer = _agentSearchFilterProvider.GetIdAgentsFilter(ids);

			if (!_isBWS && !string.IsNullOrEmpty(accountHierarchy))
			{
				queryContainer = queryContainer && _agentSearchFilterProvider
					.GetAccountsHierarchyFilter(new[] { accountHierarchy });
			}

			var searchDescriptor = new SearchDescriptor<AgentESInfo>().Query(query => queryContainer);
			if (fields == null)
			{
				searchDescriptor = searchDescriptor.Source(s => s.Includes(i => i.Fields(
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
				searchDescriptor = searchDescriptor.Source(s => s.Includes(i => i.Fields(
					fields.Select(f => (Field)f).ToArray())));
			}

			return await GetAgentsAsync(searchDescriptor);
		}

		public async Task<(IEnumerable<AgentESInfo> Agents, int Total)> GetRecordsByKeywordsAsync(string accountHierarchy, string sTerm, string[] fields)
		{
			if (string.IsNullOrWhiteSpace(sTerm))
			{
				return (Enumerable.Empty<AgentESInfo>(), 0);
			}

			var queryContainer = _agentSearchFilterProvider.GetKeywordFilter(sTerm, "idName");

			if (!_isBWS && !string.IsNullOrEmpty(accountHierarchy))
			{
				queryContainer = queryContainer && _agentSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });
			}

			if (_isBWS)
			{
				//var mlsOffices = null; // await _mlsDAL.GetMLSOfficesAsync(_bwsClients[0]);
				queryContainer = queryContainer && _agentSearchFilterProvider.GetMlsOfficeFilterQuery(null);
			}

			var searchDescriptor = new SearchDescriptor<AgentESInfo>().Query(query => queryContainer);
			if (fields == null || fields.Length==0)
			{
				searchDescriptor = searchDescriptor.Source(s => s.Includes(i => i.Fields(
								f => f._Id,
								f => f.Meta.Name
							)
						)
					);
			}
			else
			{
				searchDescriptor = searchDescriptor.Source(s => s.Includes(i => i.Fields(
					fields.Select(f => (Field)f).ToArray())));
			}

			var agents = await GetAgentsAsync(searchDescriptor);
			return agents;
		}

		private async Task<(IEnumerable<AgentESInfo> Agents, int Total)> GetAgentsAsync(SearchDescriptor<AgentESInfo> searchDescriptor, int recordsFrom = 0, int size = 1)
		{
			var alias = "agents-global-mls-v1"; // ElasticSearchConfigurationProvider.GetAlias(ElasticSearchType.Agents);
			searchDescriptor.From(recordsFrom).Size(size).TrackTotalHits();

			if (alias.Contains(","))
			{
				searchDescriptor = searchDescriptor
					.Index(alias.Split(',').Select(i => i.Trim()).ToArray())
					.AllowNoIndices()
					.IgnoreUnavailable();
			}
			else
			{
				searchDescriptor.Index(alias);
			}

			var elasticClient = _elasticSearchClientProvider.GetClient(ElasticSearchType.Agents);

			//TODO: do we need this? what's the purpose of this line?
			//var json = elasticClient.RequestResponseSerializer.SerializeToString(searchDescriptor);

			try
			{
				var result = await elasticClient.SearchAsync<AgentESInfo>(searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

				//var agentsWithIds = result.Hits.Select(l =>
				//{
				//	l.Source.Id = l.Id;
				//	return l.Source;
				//});

				var agentsWithIds = result.Hits.Select(hit =>
				{
					var hitSourceDictionary = hit.Source as IDictionary<string, object>;
					
					var agent = new AgentESInfo
					{
						Id = hit.Id
					};

					if (hitSourceDictionary != null && 
					    hitSourceDictionary.TryGetValue("meta", out var hitSourceMeta) &&
					    hitSourceMeta is IDictionary<string, object> hitSourceMetaDictionary &&
					    hitSourceMetaDictionary.TryGetValue("name", out var MetaName) && 
					    MetaName != null)
					{
						agent.Meta = new AgentMeta
						{
							Name = MetaName.ToString()
						};
					}

					return agent;
				}).ToList();

				var totalValue = (int)(result.HitsMetadata?.Total?.Value ?? 0);

				return (agentsWithIds, totalValue);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
