using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
    [Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IListingSearchFilters
    {
        KeyValuePair<string, string> ToXml(string jsonFilters);

        string ToJson(string xmlFilters);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetESSearchFiltersAsync(
			string accountHierarchy, int idWebsite, ListingsQueryType listingsQueryType);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetCountiesFiltersAsync(
			string accountHierarchy, int idAccountGroup, int idWebsite, ListingsQueryType listingsQueryType);

		Dictionary<string, IEnumerable<KeyValuePair<string, string>>> GetFixedSearchFilters();

		Dictionary<string, IEnumerable<KeyValuePair<string, string>>> GetChannelSearchFilters(int idWebsite, string listingType = null);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetCustomFiltersAsync(int idAccountGroup, int idAccount);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetDbSearchFiltersAsync(int idWebsite, int idAppUserContext);

	}
}
