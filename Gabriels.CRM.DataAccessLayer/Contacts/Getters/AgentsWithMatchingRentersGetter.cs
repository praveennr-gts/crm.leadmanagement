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

		public async Task<IDictionary<string, int>> GetAsync(string accountHierarchy, string idAgent,
			DateTime? startDate, LandlordESInfo landlordESInfo)
		{
			var accountHierarchyFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);
			var requiredOtherAgentFilter = _contactSearchFilterProvider.GetRequiredOtherAgentFilter(idAgent);

			var matchingRenterPreference =
				_contactSearchFilterProvider.GetMatchedRenterPreferenceFilter(landlordESInfo);

			var sellerESInfo = new SellerESInfo();
			sellerESInfo.ListingPreferences = landlordESInfo.ListingPreferences;
			var matchingResidentialBuyerPreference = _contactSearchFilterProvider.GetMatchedResidentialBuyerPreferenceFilter(sellerESInfo);
			var filterByTypes = _contactSearchFilterProvider.GetFilterByTypes(new[] { "strict", "all", "rentals" }, null);

			var queryContainer = accountHierarchyFilter && requiredOtherAgentFilter && (matchingRenterPreference || (matchingResidentialBuyerPreference && filterByTypes));

			if (startDate.HasValue)
			{
				queryContainer = queryContainer &&
				                 _contactSearchFilterProvider.GetDateCreatedFilter(startDate, DateTime.Now);
			}

			var searchDescriptor = new SearchDescriptor<ContactESInfo>()
				.Source(s => s.Includes(i => i.Fields(f => f.IdAgent)))
				.Query(query => queryContainer)
				.Size(10000);

			var elasticClient = _elasticSearchClientProvider.GetClient();

			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}",
					result.OriginalException);
			}

			ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

			var dictionary = result.Documents.GroupBy(item => item.IdAgent).ToDictionary(group => group.Key, group => group.Count());

			return dictionary;
		}
	}
}