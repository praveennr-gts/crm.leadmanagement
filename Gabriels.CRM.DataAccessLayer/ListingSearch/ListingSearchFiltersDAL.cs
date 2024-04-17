using System;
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
using Gabriels.CRM.Common.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using Newtonsoft.Json.Linq;

namespace Gabriels.CRM.DataAccessLayer.ListingSearch
{
	using Gabriels.CRM.Common.Entities.Enums;

	internal class ListingSearchFiltersDAL : BaseDataAccessLayer, IListingSearchFiltersDAL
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

		public async Task<IEnumerable<string>> GetAmenitiesAsync(int idWebsite)
		{
			return await QueryAsync<string>("usp_CRM_GetListingAmenities", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<CustomFilterInfo>> GetCustomFiltersAsync(int idAccountGroup, int idAccount)
		{
			return await QueryAsync<CustomFilterInfo>("usp_Listing_GetCustomFilter", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount });
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetSearchFiltersAsync(string accountHierarchy, int idWebsite, ListingsQueryType listingsQueryType)
		{
			var filters = new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			var queryContainer = new QueryContainer();

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchy ||
				listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient)
				queryContainer = queryContainer &&
								 _listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient ||
				listingsQueryType == ListingsQueryType.UseIdClient)
				queryContainer = queryContainer && _listingSearchFilterProvider.GetIdClientsFilter(new[] { idWebsite });

			var elasticClient = _elasticSearchClientProvider.GetClient(ElasticSearchType.Listings);
			var searchDescriptor = new SearchDescriptor<ListingESInfo>().Query(query => queryContainer);

			var fields = GetESFiltersFields();

			foreach (var field in fields)
			{
				searchDescriptor = searchDescriptor
					.Source(s => s.Includes(i => i.Fields(field.Value)))
					.Aggregations(aggregation => aggregation.Terms(nameof(queryContainer),
										selector => selector.Field(field.Value).Size(int.MaxValue)));

				var result = await elasticClient.SearchAsync<ListingESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

				var dimensionValues = result.Aggregations.Terms(nameof(queryContainer)).Buckets.Select(d => d.Key).OrderBy(dim => dim);

				filters.Add(field.Key, dimensionValues.Select(d => new KeyValuePair<string, string>(
					$"{d}",
					$"{d}|{d}"
				)));
			}

			return filters;
		}

		public async Task<Dictionary<string, IEnumerable<KeyValuePair<string, string>>>> GetAreasFilterValuesAsync(string accountHierarchy, int idWebsite, ListingsQueryType listingsQueryType)
		{
			var queryContainer = new QueryContainer();

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchy ||
				listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient)
				queryContainer = queryContainer &&
								 _listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient ||
				listingsQueryType == ListingsQueryType.UseIdClient)
				queryContainer = queryContainer && _listingSearchFilterProvider.GetIdClientsFilter(new[] { idWebsite });

			var elasticClient = _elasticSearchClientProvider.GetClient(ElasticSearchType.Listings);
			var searchDescriptor = new SearchDescriptor<ListingESInfo>().Query(query => queryContainer);

			var aggregations = new AggregationContainerDescriptor<ListingESInfo>()
				.Terms(nameof(queryContainer), parentAgg => parentAgg
					.Field("addresses.regions.county.raw")
					.Aggregations(a => new AggregationContainerDescriptor<ListingESInfo>()
						.TopHits("county_hits", childAgg => childAgg
							.Source(s => s.Includes(i => i.Fields(f => f.Addresses[0].County, f => f.Addresses[0].Regions.County, f => f.Addresses[0].StateAbbreviation)))
							.Size(1)))
						.Size(int.MaxValue));

			searchDescriptor = searchDescriptor
				.Source(s => s.Includes(i => i.Field("_id")))
				.Aggregations(a => aggregations);

			var result = await elasticClient.SearchAsync<ListingESInfo>(search => searchDescriptor);

			if (!result.IsValid)
			{
				throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
			}

			ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

			var counties = new Dictionary<string, string>();
			var countiesAggregate = result.Aggregations.Terms(nameof(queryContainer));
			if (countiesAggregate?.Buckets == null || countiesAggregate.Buckets.Count <= 0)
				return new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>();

			foreach (var county in countiesAggregate.Buckets.Where(c => !string.IsNullOrEmpty(c.Key)))
			{
				var countyTopHits = county.TopHits("county_hits");
				if (countyTopHits != null)
				{
					var countyHits = county.TopHits("county_hits").Hits<JObject>();
					var addressesJson = countyHits?.FirstOrDefault()?.Source.Root;
					if (addressesJson != null)
					{
						var rawRecord = addressesJson.ToObject<Entities.RecordES.Base.Record.RawRecord>();
						var address = rawRecord?.Addresses?.FirstOrDefault(a => a.Regions?.County == county.Key);
						var stateAbr = rawRecord?.Addresses?.FirstOrDefault(
							a => !string.IsNullOrEmpty(a.StateAbbreviation));
						if (address != null)
						{
							var countyName = stateAbr != null && string.IsNullOrWhiteSpace(stateAbr.StateAbbreviation)
								? address.County.Value
								: address.County.Value + ", " + stateAbr?.StateAbbreviation;
							counties.Add(county.Key, countyName);
						}
					}

				}
			}

			return new Dictionary<string, IEnumerable<KeyValuePair<string, string>>>
			{
				{ "Areas", counties.OrderBy(c => c.Value).Select(county =>
					{
						var idRegion = county.Key.Split('/').Last();
						return new KeyValuePair<string, string>(county.Value,
							$"{county.Key}:{idRegion}|{county.Value}:{idRegion}");
					})
				}
			};

		}

		public string[] GetChannelDisplayValues(string listingType)
		{
			return !string.IsNullOrEmpty(listingType) && listingType.Equals(MetaTypeValue.Sold, StringComparison.InvariantCultureIgnoreCase)
				? new[] { MetaTypeValue.Sold, MetaTypeValue.Rented }
				: new[] { MetaTypeValue.Sales, MetaTypeValue.Rentals };
		}

		public string GetChannelESFilterValue(int idAccountGroup, string filter, string listingType)
		{
			return filter.Equals(MetaTypeValue.Rentals, StringComparison.InvariantCultureIgnoreCase) &&
				   !string.IsNullOrEmpty(listingType) &&
				   listingType.Equals("active", StringComparison.InvariantCultureIgnoreCase) &&
				   (idAccountGroup == 526 || idAccountGroup == 10 || idAccountGroup == 170)
				? MetaTypeValue.VacationRentals
				: filter;
		}

		public IEnumerable<string> GetLotAcreageDisplayValues()
		{
			return new[]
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
		}

		private static IEnumerable<KeyValuePair<string, string>> GetESFiltersFields()
		{
			return new List<KeyValuePair<string, string>>
			{
				new KeyValuePair<string, string>("PropertyType","features.propertyType"),
				new KeyValuePair<string, string>("LifeStyle","features.lifeStyleTypes"),
				new KeyValuePair<string, string>("DataSourceType","meta.dataSourceType"),
				new KeyValuePair<string, string>("PetPolicy","features.petPolicies"),
				new KeyValuePair<string, string>("Parking","features.parkingTypes")
			};
		}
	}
}
