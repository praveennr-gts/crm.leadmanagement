using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	interface IListingSearchFilterProvider
	{
		QueryContainer GetAccountFilter(int idAccountGroup, int idClient, int? idAccount);

		QueryContainer GetIdAgentFilter(string idAgent);

		QueryContainer GetShowOnlyBrokersFilter(string idBrokerPartial);

		QueryContainer GetChannelFilter(string type);

		QueryContainer GetIdWebArrayFilter(string[] idWebArray);

		QueryContainer GetStatusFlagsFilter(string[] statusFlagKeys);

		QueryContainer GetDataSourceTypeFilter(string dataSourceType);

		QueryContainer GetParkingTypesFilter(string[] parkingTypes);

		QueryContainer GetLotAcreageFilter(double lotAcreage, string operation);

		QueryContainer GetPetPoliciesFilter(string[] petPolicies);

		QueryContainer GetPropertyTypesFilter(string[] propertyTypes);

		QueryContainer GetCountiesFilter(string[] counties);

		QueryContainer GetLocationsFilter(string[] locations);

		QueryContainer GetPriceFilter(double priceMin, double priceMax);

		QueryContainer GetSqFeetFilter(double sqFeetMin, double sqFeetMax);

		QueryContainer GetBedsFilter(int beds);

		QueryContainer GetBathsFilter(int baths);

		QueryContainer GetIdMLSFilter(string idMLS);

		QueryContainer GetStreetFilter(string street);

		QueryContainer GetKeywordFilter(string keyword, string searchInterface);

		QueryContainer GetCustomFiltersFilter(IEnumerable<CustomFilter> customFilters);

		QueryContainer GetLoadedDaysAgoFilter(int loadedDaysAgo);

		QueryContainer GetIdClientFilter(int idAccountGroup, int idClient);
	}
}
