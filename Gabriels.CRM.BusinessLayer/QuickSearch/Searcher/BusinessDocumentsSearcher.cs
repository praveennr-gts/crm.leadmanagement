using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;

namespace Gabriels.CRM.BusinessLayer.QuickSearch.Searcher
{
	public class BusinessDocumentsSearcher : BaseBL, ISearcher
	{
		private readonly IQuickSearcherDAL _quickSearcherDAL;

		public BusinessDocumentsSearcher(IQuickSearcherDAL quickSearcherDAL)
		{
			_quickSearcherDAL = quickSearcherDAL;
		}

		public async Task<IEnumerable<QuickSearchResultItem>> GetQuickSearchResultsAsync(int idAppUserContext, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			return Mapper.Map<IEnumerable<QuickSearchResultItem>>(await _quickSearcherDAL.GetBusinessDocumentsQuickSearchResultsAsync(idAppUserContext, searchTerm, resultCount, cancellationToken));
		}
	}
}
