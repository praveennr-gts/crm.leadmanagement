using Gabriels.CRM.BusinessLayer.DXService;
using Gabriels.CRM.BusinessLayer.Entities.DX;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public interface IDXServiceProxyBL
	{
		Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameWithCountAsync(string term, List<int> regionLevels,
			bool useClientIdWebsite, int maxResults = 50);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsByLevelWithCountAsync(int idAccountGroup, int regionLevel,
			bool useClientIdWebsite, int maxResults = 50);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsByNameAsync(string term, List<int> regionLevels,
			bool useClientIdWebsite, int maxResults = 50, bool suggestFullName = true);

		Task<IEnumerable<RenoRegion>> GetRegionsByRegionIdsAsync(IEnumerable<decimal> regionIds);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsByRegionIdAsync(decimal idRegion);

		Task<LocationSuggestResult> GetFirstRegionByRegionIdAsync(decimal idRegion);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsBySeoPathsAsync(IEnumerable<string> regionSeoPaths);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsBySeoPathsAsync(string seoPath);

		Task<LocationSuggestResult> GetFirstRegionBySeoPathsAsync(string seoPath);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsByZipAsync(string zip, bool useClientIdWebsite);

		IEnumerable<LocationSuggestResult> GetLocationsSuggestResultFromRenoRegionAsync(IEnumerable<RenoRegion> regions,
			bool useClientIdWebsite = false);

		Task<IEnumerable<LocationSuggestResult>> GetLocationSuggestResultAsync(string keyword, bool suggestWithCount,
			string levels, bool useClientIdWebsite = false, string parentId = null, bool isGrouping = false);

		Task<IEnumerable<LocationSuggestResult>> GetRegionsByParentIdAndSrLevel(decimal parentId,
			int childrenRegionLevel, bool useClientIdWebsite, int maxResults = 1000, bool suggestFullName = true);

		LocationSuggestResultGrouping GetLocationSuggestResultGroupedOnRegionLevels(
			IEnumerable<LocationSuggestResult> results, List<ListingQuickSearch> listings, string keyword);

		IEnumerable<ListingQuickSearch> GetListingQuickSearchResultFromListings(IEnumerable<ListingES> listings);
	}
}
