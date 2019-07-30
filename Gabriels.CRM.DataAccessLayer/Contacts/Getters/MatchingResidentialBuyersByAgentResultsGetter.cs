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
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class MatchingResidentialBuyersByAgentResultsGetter : IMatchingResidentialBuyersByAgentResultsGetter
	{
		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;

		public MatchingResidentialBuyersByAgentResultsGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;

		}
		public async Task<IEnumerable<ContactESInfo>> GetAsync(int IdAccountGroup, int IdAccount, string IdAgent, SellerESInfo sellerESInfo)
		{
			var idAccountGroupFilter = _contactSearchFilterProvider.GetIdAccountGroupFilter(IdAccountGroup);
			var idAccountFilter = _contactSearchFilterProvider.GetIdAccountFilter(IdAccount);
			var idAgentFilter = _contactSearchFilterProvider.GetAgentFilter(IdAgent);


			var matchingResidentialBuyerPreference = _contactSearchFilterProvider.GetMatchedResidentialBuyerPreferenceFilter(sellerESInfo);

			var accountFilter = idAccountGroupFilter && idAccountFilter && idAgentFilter;

			var queryContainer = accountFilter && matchingResidentialBuyerPreference;

			var searchDescriptor = new SearchDescriptor<ContactESInfo>()
									.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.Id,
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
				throw new CRMException(result.DebugInformation, result.OriginalException);
			}

			return result.Documents;
		}
	}
}

