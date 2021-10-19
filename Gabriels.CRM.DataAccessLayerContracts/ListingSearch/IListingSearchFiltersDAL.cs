using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingSearch
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IListingSearchFiltersDAL
	{
		Task<IEnumerable<OfficeInfo>> GetClientOfficeAsync(int idWebsite);

		Task<IEnumerable<RegionInfo>> GetCustomNeighborhoodsAsync(int idWebsite);

		Task<IEnumerable<string>> GetAmenitiesAsync(int idWebsite);

		Task<IEnumerable<CustomFilterInfo>> GetCustomFiltersAsync(int idAccountGroup, int idAccount);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetSearchFiltersAsync(string accountHierarchy, int idClient, ListingsQueryType listingsQueryType);

		Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetAreasFilterValuesAsync(string accountHierarchy, int idWebsite, ListingsQueryType listingsQueryType);

		string[] GetChannelDisplayValues(string listingType);

		string GetChannelESFilterValue(int idAccountGroup, string filter, string listingType);

		IEnumerable<string> GetLotAcreageDisplayValues();
	}
}
