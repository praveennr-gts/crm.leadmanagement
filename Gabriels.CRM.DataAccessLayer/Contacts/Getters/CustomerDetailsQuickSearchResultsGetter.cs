using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts.Constants;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Nest;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class CustomerDetailsQuickSearchResultsGetter : ICustomerDetailsQuickSearchResultsGetter
	{
		private IElasticSearchClientProvider _elasticSearchClientProvider;
		private IContactSearchFilterProvider _contactSearchFilterProvider;

		public CustomerDetailsQuickSearchResultsGetter(IElasticSearchClientProvider elasticSearchClientProvider, IContactSearchFilterProvider contactSearchFilterProvider)
		{
			_elasticSearchClientProvider = elasticSearchClientProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<IEnumerable<ContactESInfo>> GetAsync(int idAccountGroup, int idAccount, string idAgent, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			var accountFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(idAccountGroup, idAccount) && _contactSearchFilterProvider.GetAgentFilter(idAgent);

			var searchTermFilter = _contactSearchFilterProvider.GetSearchTermFilter(searchTerm);

			var customerFilter = _contactSearchFilterProvider.GetContactsTypesFilter(new List<string> { ContactTypeKeys.Customer });

			var queryContainer = accountFilter && searchTermFilter && customerFilter;

			var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(0).Size(resultCount)
									.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.Id,
													f => f.FirstName,
													f => f.LastName,
													f => f.Emails,
													f => f.IdLead,
													f => f.Types
												)
											)
										)
									.Query(query => queryContainer);

			var elasticClient = _elasticSearchClientProvider.GetClient();

			var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor, cancellationToken);

			if (!result.IsValid)
			{
				throw new CRMException(result.DebugInformation, result.OriginalException);
			}

			return result.Documents;
		}
	}
}
