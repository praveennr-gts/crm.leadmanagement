using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;

namespace Gabriels.CRM.BusinessLayer.QuickSearch.Searcher
{
	public class MyListingsAdditionalDocsSearcher : ISearcher
	{
		private readonly IQuickSearcherDAL _quickSearcherDAL;

		public MyListingsAdditionalDocsSearcher(IQuickSearcherDAL quickSearcherDAL)
		{
			_quickSearcherDAL = quickSearcherDAL;
		}

		public async Task<IEnumerable<QuickSearchResultItem>> GetQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount)
		{
			return Mapper.Map<IEnumerable<QuickSearchResultItem>>(await _quickSearcherDAL.GetMyListingsAdditionalDocsQuickSearchResultsAsync(idAppUser, searchTerm, resultCount));
		}
	}
}
