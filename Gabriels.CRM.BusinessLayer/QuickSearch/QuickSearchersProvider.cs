using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	public class QuickSearchersProvider : BaseBL, IQuickSearchersProvider
	{
		private readonly IQuickSearchConfigurationBL _quickSearchConfigurationBL;

		private readonly IApplicationUserProvider _applicationUserProvider;

		private readonly IQuickSearcherFactory _quickSearcherFactory;

		public QuickSearchersProvider(IQuickSearchConfigurationBL quickSearchConfigurationBL, IApplicationUserProvider applicationUserProvider, IQuickSearcherFactory quickSearcherFactory)
		{
			_quickSearchConfigurationBL = quickSearchConfigurationBL;
			_applicationUserProvider = applicationUserProvider;
			_quickSearcherFactory = quickSearcherFactory;
		}

		public async Task<Dictionary<string, Task<IEnumerable<QuickSearchResultItem>>>> GetQuickSearchersDictionaryByCurrentWebsiteConfigurationAsync(string searchTerm, CancellationToken cancellationToken)
		{
			var quickSearchConfiguration = await _quickSearchConfigurationBL.GetQuickSearchConfigurationAsync();

			if (quickSearchConfiguration == null) return new Dictionary<string, Task<IEnumerable<QuickSearchResultItem>>>();

			var searchersDictionary = new Dictionary<string, Task<IEnumerable<QuickSearchResultItem>>>();

			foreach (var sectionConfig in quickSearchConfiguration.Sections)
			{
				foreach (var searcherConfig in sectionConfig.Searchers)
				{
					if (searchersDictionary.ContainsKey(searcherConfig.TypeName)) continue;

					var searcher = _quickSearcherFactory.GetSearcher(searcherConfig.TypeName);
					if (searcher != null)
					{
						searchersDictionary.Add(searcherConfig.TypeName, searcher.GetQuickSearchResultsAsync(_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, searchTerm, searcherConfig.ResultCount, cancellationToken));
					}
				}
			}
			return searchersDictionary;
		}
	}
}
