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
	class MatchingResidentialBuyersResultsGetter : IMatchingResidentialBuyersResultsGetter
	{
		private readonly IElasticSearchClientProvider _elasticSearchClientProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public MatchingResidentialBuyersResultsGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;

		}
		public async Task<IEnumerable<ContactESInfo>> GetAsync(IEnumerable<int> idContacts, SellerESInfo sellerESInfo, string[] propertyTypes = null)
		{
			var idContactsFilter = _contactSearchFilterProvider.GetIdContactsFilter(idContacts);

			var matchingResidentialBuyerPreference = _contactSearchFilterProvider.GetMatchedResidentialBuyerPreferenceFilter(sellerESInfo);
			var filterByTypes = _contactSearchFilterProvider.GetFilterByTypes(new[] { "all", "sales" }, propertyTypes);

			var queryContainer = idContactsFilter && matchingResidentialBuyerPreference && filterByTypes;

			var searchDescriptor = new SearchDescriptor<ContactESInfo>()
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

