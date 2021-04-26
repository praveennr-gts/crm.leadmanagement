using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.ListingSearchFilters
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IListingSearchFiltersBuilder
	{
		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetSearchFiltersAsync(
			string accountHierarchy, int idAccountGroup, int idAccount, int idWebsite,
			ListingsQueryType listingsQueryType, string listingType = null);
	}
}
