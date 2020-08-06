using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.Entities.DX;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public interface IDXServiceProxyBL
	{
		Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameWithCountAsync(string term, List<int> regionLevels, int maxResults = 50);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsByLevelWithCountAsync(int idAccountGroup, int regionLevel, int maxResults = 50);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameAsync(String term, List<Int32> regionLevels, int maxResults = 50);

		Task<IEnumerable<RenoRegion>> GetRegionsByRegionIdsAsync(IEnumerable<decimal> regionIds);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsBySeoPathsAsync(IEnumerable<string> regionSeoPaths);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsByZipAsync(string zip);

		Task<IEnumerable<LocationSuggestResult>> GetLocationsSuggestResultFromRenoRegionAsync(
			IEnumerable<RenoRegion> regions);

		Task<IEnumerable<LocationSuggestResult>> GetLocationSuggestResultAsync(string keyword, bool suggestWithCount,
			string levels);
	}
}