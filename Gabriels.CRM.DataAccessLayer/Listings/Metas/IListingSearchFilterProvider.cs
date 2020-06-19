using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	interface IListingSearchFilterProvider
	{
		QueryContainer GetAccountsHierarchyFilter(string[] accountsHierarchy);

		QueryContainer GetIdAgentFilter(string idAgent);

		QueryContainer GetIdAgentsSharedFilter(string[] idAgentArray);

		QueryContainer GetExistBrokerIdFilter(bool existBrokerId);

		QueryContainer GetExistAgentIdFilter(bool existAgentId);

		QueryContainer GetChannelsFilter(string[] type);

		QueryContainer GetIdWebArrayFilter(string[] idWebArray);

		QueryContainer GetIdListingArrayFilter(string[] idListingArray);

		QueryContainer GetStatusFlagsFilter(string[] statusFlagKeys);

		QueryContainer GetDataSourceTypeFilter(string dataSourceType);

		QueryContainer GetParkingTypesFilter(string[] parkingTypes);

		QueryContainer GetLotAcreageFilter(string lotAcreage);

		QueryContainer GetPetPoliciesFilter(string[] petPolicies);

		QueryContainer GetPropertyTypesFilter(string[] propertyTypes);

		QueryContainer GetLifeStyleTypesFilter(string[] lifeStyleTypes);

		QueryContainer GetCountiesFilter(string[] counties);

		QueryContainer GetNeighborhoodsFilter(string[] neighborhoods);

		QueryContainer GetLocationsFilter(string[] locations);

		QueryContainer GetZipFilter(string zip);

		QueryContainer GetPriceFilter(double priceMin, double priceMax);

		QueryContainer GetSqFeetFilter(double sqFeetMin, double sqFeetMax);

		QueryContainer GetBedsFilter(int beds);

		QueryContainer GetBathsFilter(int baths);

		QueryContainer GetIdMLSFilter(string idMLS);

		QueryContainer GetIdMLSArrayFilter(string[] idMLSArray);

		QueryContainer GetStreetFilter(string street);

		QueryContainer GetKeywordFilter(string keyword, string searchInterface);

		QueryContainer GetCustomFiltersFilter(IEnumerable<CustomFilter> customFilters);

		QueryContainer GetLoadedDaysAgoFilter(int loadedDaysAgo);

		QueryContainer GetIdClientFilter(int idClient);

		QueryContainer GetMarketStatusesFilter(string[] marketStatuses);

		QueryContainer GetRandomRecordFilter(string accountsHierarchy);

		QueryContainer GetBackfillWLevel30Filter(string[] values, bool isEqual = true);

		QueryContainer GetAccountStartsWithFilter(string accountStartsWith);
	}
}
