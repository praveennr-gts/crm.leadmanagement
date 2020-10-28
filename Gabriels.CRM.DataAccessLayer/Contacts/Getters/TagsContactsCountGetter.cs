using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class TagsContactsCountGetter : ITagsContactsCountGetter
	{
		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;

		public TagsContactsCountGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<IDictionary<string, long?>> GetAsync(string accountHierarchy, string idAgent, IEnumerable<int> idAppUserConsultants, IEnumerable<string> teamMemberIdAgents)
		{
			var accountFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);

			var secondaryOwnerFilter = _contactSearchFilterProvider.GetSecondaryOwnerFilter(accountHierarchy);
			
			var agentFilter = _contactSearchFilterProvider.GetAgentFilter(idAgent) || _contactSearchFilterProvider.GetAgentFilter(teamMemberIdAgents); 

			var miscFilter = _contactSearchFilterProvider.GetConsultantsFilter(idAppUserConsultants, true);

			var queryContainer = (accountFilter || secondaryOwnerFilter) && agentFilter && miscFilter;

			var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(0).Size(0)
									.Query(query => queryContainer)
									.Aggregations(aggregation => aggregation.Terms(nameof(queryContainer), 
																	selector => selector.Field(field => field.Tags).Size(int.MaxValue)));

			var elasticClient = _elasticSearchClientProvider.GetClient();

			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
			}

			ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

			var dictionary = result.Aggregations.Terms(nameof(queryContainer)).Buckets.ToDictionary(z => z.Key, ss => ss.DocCount);

			return dictionary;
		}
	}
}

