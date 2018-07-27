using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;

namespace Gabriels.CRM.BusinessLayer.QuickSearch.Searcher
{
	public interface ISearcher
	{
		Task<IEnumerable<QuickSearchResultItem>> GetQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken);
	}
}
