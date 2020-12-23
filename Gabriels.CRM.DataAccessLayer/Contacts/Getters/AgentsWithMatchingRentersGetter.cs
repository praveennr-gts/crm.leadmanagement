using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Contacts.Search;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class AgentsWithMatchingRentersGetter : IAgentsWithMatchingRentersGetter
	{
		private readonly IElasticSearchClientProvider _elasticSearchClientProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;
		private readonly IContactsFieldSuffixProvider _contactsFieldSuffixProvider;

		public AgentsWithMatchingRentersGetter(IElasticSearchClientProvider elasticSearchClientProvider,
			IContactSearchFilterProvider contactSearchFilterProvider,
			IContactsFieldSuffixProvider contactsFieldSuffixProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
			_contactsFieldSuffixProvider = contactsFieldSuffixProvider;

		}

		public async Task<IDictionary<string, long?>> GetAsync(string accountHierarchy, string idAgent,
			DateTime? startDate, LandlordESInfo landlordESInfo)
		{
			var accountHierarchyFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);
			var requiredOtherAgentFilter = _contactSearchFilterProvider.GetRequiredOtherAgentFilter(idAgent);

			var matchingRenterPreference =
				_contactSearchFilterProvider.GetMatchedRenterPreferenceFilter(landlordESInfo);
			var queryContainer = accountHierarchyFilter && requiredOtherAgentFilter && matchingRenterPreference;

			if (startDate.HasValue)
			{
				queryContainer = queryContainer &&
				                 _contactSearchFilterProvider.GetDateCreatedFilter(startDate, DateTime.Now);
			}

			var searchDescriptor = new SearchDescriptor<ContactESInfo>()
				.Source(s => s.Includes(i => i.Fields(f => f.IdAgent)))
				.Query(query => queryContainer)
				.Aggregations(aggregation => aggregation.Terms(nameof(queryContainer),
					selector => selector.Field(field => field.Account.Suffix(_contactsFieldSuffixProvider.Keyword))
						.Size(int.MaxValue)));

			var elasticClient = _elasticSearchClientProvider.GetClient();
			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}",
					result.OriginalException);
			}

			ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

			var dictionary = result.Aggregations.Terms(nameof(queryContainer)).Buckets
				.ToDictionary(z => z.Key, ss => ss.DocCount);

			return dictionary;
		}
	}
}