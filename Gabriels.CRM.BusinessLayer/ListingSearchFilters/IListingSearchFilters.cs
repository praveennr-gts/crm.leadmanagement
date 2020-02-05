using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.ListingSearchFilters
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IListingSearchFilters
	{
		KeyValuePair<string, string> ToXml(string jsonFilters);

		string ToJson(string xmlFilters);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetSearchFiltersAsync(
			string accountHierarchy, int idAccountGroup, int idAccount, int idWebsite,
			ListingsQueryType listingsQueryType, string listingType = null);
	}
}
