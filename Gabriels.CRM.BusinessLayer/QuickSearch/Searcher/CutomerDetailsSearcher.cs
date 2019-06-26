using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;

namespace Gabriels.CRM.BusinessLayer.QuickSearch.Searcher
{
	public class CustomerDetailsSearcher : BaseBL, ISearcher
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ICustomerDetailsQuickSearchResultsGetter _customerDetailsQuickSearchResultsGetter;

		public CustomerDetailsSearcher(IApplicationUserProvider applicationUserProvider, ICustomerDetailsQuickSearchResultsGetter customerDetailsQuickSearchResultsGetter)
		{
			_applicationUserProvider = applicationUserProvider;
			_customerDetailsQuickSearchResultsGetter = customerDetailsQuickSearchResultsGetter;
		}

		public async Task<IEnumerable<QuickSearchResultItem>> GetQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var results = await _customerDetailsQuickSearchResultsGetter.GetAsync(user.IdAccountGroup, user.IdAccount, user.IdAgent, searchTerm, resultCount, cancellationToken);

			return Mapper.Map<IEnumerable<QuickSearchResultItem>>(results);
		}
	}
}