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
	class MatchingResidentialBuyersResultsGetter : IMatchingResidentialBuyersResultsGetter
	{
		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;

		public MatchingResidentialBuyersResultsGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;

		}
		public async Task<IEnumerable<ContactESInfo>> GetAsync(IEnumerable<int> idContacts, SellerESInfo sellerESInfo)
		{
			var idContactsFilter = _contactSearchFilterProvider.GetIdContactsFilter(idContacts);

			var matchingResidentialBuyerPreference = _contactSearchFilterProvider.GetMatchedResidentialBuyerPreferenceFilter(sellerESInfo);			

			var queryContainer = idContactsFilter && matchingResidentialBuyerPreference;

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

