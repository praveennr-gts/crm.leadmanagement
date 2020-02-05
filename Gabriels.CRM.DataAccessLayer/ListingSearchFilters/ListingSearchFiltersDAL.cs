using System;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearchFilters;

namespace Gabriels.CRM.DataAccessLayer.ListingSearchFilters
{
	class ListingSearchFiltersDAL : BaseDataAccessLayer, IListingSearchFiltersDAL
	{
		private readonly IListingSearchFilterProvider _listingSearchFilterProvider;
		private readonly IElasticSearchClientProvider _elasticSearchClientProvider;

		public ListingSearchFiltersDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IListingSearchFilterProvider listingSearchFilterProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_listingSearchFilterProvider = listingSearchFilterProvider;
			_elasticSearchClientProvider = elasticSearchClientProvider;
		}

		public async Task<IEnumerable<OfficeInfo>> GetClientOfficeAsync(int idWebsite)
		{
			return await QueryAsync<OfficeInfo>("usp_CRM_GetClientOffice", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<RegionInfo>> GetCustomNeighborhoodsAsync(int idWebsite)
		{
			return await QueryAsync<RegionInfo>("usp_CRM_GetCustomNeighborhoods", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<CustomFilterInfo>> GetCustomFiltersAsync(int idAccountGroup, int idAccount)
		{
			return await QueryAsync<CustomFilterInfo>("usp_Listing_GetCustomFilter", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount });
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetSearchFiltersAsync(string accountHierarchy, int idWebsite, ListingsQueryType listingsQueryType)
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			var queryContainer = new QueryContainer();

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchy || listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient)
				queryContainer = queryContainer && _listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient || listingsQueryType == ListingsQueryType.UseIdClient)
				queryContainer = queryContainer && _listingSearchFilterProvider.GetIdClientFilter(idWebsite);

			var elasticClient = _elasticSearchClientProvider.GetClient(ElasticSearchType.Listings);
			var searchDescriptor = new SearchDescriptor<ListingESInfo>().Query(query => queryContainer);

			var dimensions = new List<KeyValuePair<string, string>>
			{
				new KeyValuePair<string, string>("PropertyType","features.propertyType"),
				new KeyValuePair<string, string>("LifeStyle","features.lifeStyleTypes"),
				new KeyValuePair<string, string>("Open_House","flags.status"),
				new KeyValuePair<string, string>("DataSourceType","meta.dataSourceType"),
				new KeyValuePair<string, string>("PetPolicy","features.petPolicies"),
				new KeyValuePair<string, string>("Areas","addresses.county.eng"),
				new KeyValuePair<string, string>("Parking","features.parkingTypes")
			};

			foreach (var dimension in dimensions)
			{
				searchDescriptor = searchDescriptor.Source(s => s.Includes(i => i.Fields(dimension.Value)));

				if (dimension.Key == "Open_House")
					searchDescriptor = searchDescriptor.Query(query => queryContainer && new QueryContainerDescriptor<ListingESInfo>().Terms(term => term.Field(field => field.Flags.Status).Terms(StatusFlagKeys.OpenHouse)));
				else
					searchDescriptor = searchDescriptor.Aggregations(aggregation => aggregation.Terms(nameof(queryContainer),
										selector => selector.Field(dimension.Value).Size(int.MaxValue)));

				var result = await elasticClient.SearchAsync<ListingESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				var dimensionValues = dimension.Key == "Open_House"
										? result.Total > 0 ? new[]{ "YES" } : null
										: result.Aggregations.Terms(nameof(queryContainer)).Buckets.Select(d => d.Key);

				if (dimensionValues != null)
					filters.Add(dimension.Key, dimensionValues.Select(d => new KeyValuePair<string, string>(
						$"{d}",
						$"{d}"
					)));
			}

			var lotAcreage = new[]
			{
				"Less Than 1/4 Acre",
				"1/4 Acre +",
				"1/2 Acre +",
				"3/4 Acre +",
				"1 Acre +",
				"2 Acre +",
				"3 Acre +",
				"5 Acre +",
				"10 Acre +",
				"100 Acre +"
			};

			filters.Add("Lot_Acreage", lotAcreage.Select(d => new KeyValuePair<string, string>(
				$"{d}",
				$"{d}"
			)));

			return filters;
		}

		public string[] GetChannelDisplayValues(string listingType)
		{
			return !string.IsNullOrEmpty(listingType) && listingType.Equals("sold", StringComparison.InvariantCultureIgnoreCase)
				? new[] { MetaTypeValue.Sold, MetaTypeValue.Rented }
				: new[] { MetaTypeValue.Sales, MetaTypeValue.Rentals };
		}
		public string GetESFilterValue(int idWebsite, string filter)
		{
			return idWebsite == 526 && filter.Equals("rentals", StringComparison.InvariantCultureIgnoreCase)
				? "VacationRentals"
				: filter;
		}
	}
}
