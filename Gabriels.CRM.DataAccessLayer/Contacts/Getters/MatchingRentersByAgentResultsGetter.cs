using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class MatchingRentersByAgentResultsGetter : IMatchingRentersByAgentResultsGetter
	{
		private readonly IElasticSearchClientProvider _elasticSearchClientProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public MatchingRentersByAgentResultsGetter(IElasticSearchClientProvider elasticSearchClientProvider,
			IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<IEnumerable<ContactESInfo>> GetAsync(string accountHierarchy, string idAgent,
			LandlordESInfo landlordESInfo)
		{
			var accountHierarchyFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);
			var agentFilter = _contactSearchFilterProvider.GetAgentFilter(idAgent);
			var accountFilter = accountHierarchyFilter && agentFilter;

			var matchingRenterPreference = _contactSearchFilterProvider
				.GetMatchedRenterPreferenceFilter(landlordESInfo);

			var sellerESInfo = new SellerESInfo();
			sellerESInfo.ListingPreferences = landlordESInfo.ListingPreferences;
			var matchingResidentialBuyerPreference = _contactSearchFilterProvider.GetMatchedResidentialBuyerPreferenceFilter(sellerESInfo);
			var filterByTypes = _contactSearchFilterProvider.GetFilterByTypes(new[] { "strict", "all", "rentals" }, null);

			var queryContainer = accountFilter && (matchingRenterPreference || (matchingResidentialBuyerPreference && filterByTypes));

			var searchDescriptor = new SearchDescriptor<ContactESInfo>().Query(query => queryContainer);

			var elasticClient = _elasticSearchClientProvider.GetClient();
			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}",
					result.OriginalException);
			}

			ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

			return result.Documents;
		}
	}
}