using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.Common.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.ListingSearchFilters
{
	public class ListingSearchFiltersBuilder : BaseBL, IListingSearchFiltersBuilder
	{
		private readonly IListingSearchFilters _listingSearchFilters;

		public ListingSearchFiltersBuilder(IListingSearchFilters listingSearchFilters)
		{
			_listingSearchFilters = listingSearchFilters;
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetSearchFiltersAsync(
			string accountHierarchy, int idAccountGroup, int idAccount, int idWebsite,
			ListingsQueryType listingsQueryType, string listingType = null)
		{
			return (await _listingSearchFilters.GetESSearchFiltersAsync(accountHierarchy, idWebsite, listingsQueryType))
				.Union(await _listingSearchFilters.GetCountiesFiltersAsync(accountHierarchy, idAccountGroup, idWebsite,
					listingsQueryType))
				.Union(_listingSearchFilters.GetFixedSearchFilters())
				.Union(_listingSearchFilters.GetChannelSearchFilters(idAccountGroup, listingType))
				.Union(await _listingSearchFilters.GetCustomFiltersAsync(idAccountGroup, idAccount))
				.Union(await _listingSearchFilters.GetDbSearchFiltersAsync(idWebsite))
				.ToDictionary(k => k.Key, v => v.Value);
		}
	}
}
