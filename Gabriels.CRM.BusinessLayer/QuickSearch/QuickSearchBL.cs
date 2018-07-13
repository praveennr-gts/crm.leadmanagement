using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	public class QuickSearchBL : BaseBL, IQuickSearchBL
	{
		private readonly IQuickSearchConfigurationBL _quickSearchConfigurationBL;

		private readonly IQuickSearchersProvider _quickSearchersProvider;

		public QuickSearchBL(IQuickSearchConfigurationBL quickSearchConfigurationBL, IQuickSearchersProvider quickSearchersProvider)
		{
			_quickSearchConfigurationBL = quickSearchConfigurationBL;
			_quickSearchersProvider = quickSearchersProvider;
		}

		public async Task<QuickSearchResult> GetQuickSearchResultAsync(string searchTerm)
		{
			var result = new QuickSearchResult();
			var resultSections = new List<QuickSearchResultSection>();
			var quickSearchConfiguration = await _quickSearchConfigurationBL.GetQuickSearchConfigurationAsync();

			if (quickSearchConfiguration == null)
			{
				ExceptionLogger.LogInfo(new CRMException("QuickSearch configuration is missing."));

				return result;
			}

			var searchersDictionary = await _quickSearchersProvider.GetQuickSearchersDictionaryByCurrentWebsiteConfigurationAsync(searchTerm);

			await Task.WhenAll(searchersDictionary.Values);
			
			foreach (var sectionConfig in quickSearchConfiguration.Sections)
			{
				var resultSection = new QuickSearchResultSection { Name = sectionConfig.Name };

				var results = new List<QuickSearchResultItem>();

				foreach (var searcherConfig in sectionConfig.Searchers)
				{
					if (searchersDictionary.ContainsKey(searcherConfig.TypeName))
					{
						var resultItems = await searchersDictionary[searcherConfig.TypeName];

						resultItems.ToList().ForEach(item => item.Url = !string.IsNullOrEmpty(searcherConfig.UrlFormat) ? string.Format(searcherConfig.UrlFormat, item.Id) : item.Url);
						
						results.AddRange(resultItems);
					}
				}

				resultSection.Results = results;
				resultSections.Add(resultSection);
			}

			result.Sections = resultSections;

			return result;
		}
	}
}
