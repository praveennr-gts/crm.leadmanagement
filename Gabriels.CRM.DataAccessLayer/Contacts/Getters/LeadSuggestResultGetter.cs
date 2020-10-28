using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class LeadSuggestResultGetter : ILeadSuggestResultGetter
	{
		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;

		public LeadSuggestResultGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<IEnumerable<ContactESInfo>> GetAsync(string accountHierarchy, string idAgent, string searchTerm, int resultCount)
		{
			var accountFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) && _contactSearchFilterProvider.GetAgentFilter(idAgent);

			var searchTermFilter = _contactSearchFilterProvider.GetSearchTermFilter(searchTerm);

			var isLeadFilter = _contactSearchFilterProvider.GetIsLeadFilter();

			var queryContainer = accountFilter && searchTermFilter && isLeadFilter;

			var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(0).Size(resultCount)
									.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.Id,
													f => f.IdLead,
													f => f.IdAgent,
													f => f.AgentName,
													f => f.FirstName,
													f => f.LastName,
													f => f.Emails
												)
											)
										)
									.Query(query => queryContainer);

			var elasticClient = _elasticSearchClientProvider.GetClient();

			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
			}

			ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

			return result.Documents;
		}
	}
}

