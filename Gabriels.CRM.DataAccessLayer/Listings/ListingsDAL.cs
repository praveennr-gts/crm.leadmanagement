using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements;
using Gabriels.CRM.Common.Enums;
using System.Text.RegularExpressions;
using System.Collections;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingsDAL : BaseDataAccessLayer, IListingsDAL
	{
		private IListingSearchFilterProvider _listingSearchFilterProvider;
		private IListingSortDescriptorProvider _listingSortDescriptorProvider;
		private IElasticSearchClientProvider _elasticSearchClientProvider;

		public ListingsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IListingSearchFilterProvider listingSearchFilterProvider, IListingSortDescriptorProvider listingSortDescriptorProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_listingSearchFilterProvider = listingSearchFilterProvider;
			_listingSortDescriptorProvider = listingSortDescriptorProvider;
			_elasticSearchClientProvider = elasticSearchClientProvider;
		}

		public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate)
		{
			await ExecuteAsync("usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate", new { IdListing = idListing, IdEmailTemplate = idEmailTemplate });
		}

		public async Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idContact, int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<AccountSummaryInfo>("usp_CRM_GetListingsSummary", new { Email = email, IdContact = idContact, IdWebsite = idWebsite });
		}

		public async Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string zipcode, int idWebsite, int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<MarketPulseDataInfo>("usp_GetMarketPulseByZipcode", new { Zipcode = zipcode, IdWebsite = idWebsite, IdAppUser = idAppUser });
		}

		public async Task<int> CreatePocketListingAsync(int idAccountGroup, int idAccount, string idAgent, string listingInfo, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_Listing_CreatePocketListing", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount, IdAgent = idAgent, ListingInfo = listingInfo, ZipCode = zipCode, Address = address, AddrDisplay = addrDisplay, City = city, State = state, Country = country, Channel = channel });
		}

		public async Task<int> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel, string authenticationToken)
		{
			return await ExecuteAsync("usp_Listing_UpdatePocketListing", new { IdListing = idListing, ListingInfo = listingInfo, Active = active, ZipCode = zipCode, Address = address, AddrDisplay = addrDisplay, City = city, State = state, Country = country, Channel = channel, AuthenticationToken = authenticationToken });
		}

		public async Task<IEnumerable<ListingExpenseCategoryInfo>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite)
		{
			return await QueryAsync<ListingExpenseCategoryInfo>("usp_CRM_GetListingExpenseCategories", new { idWebsite = idWebsite });
		}

		public async Task<int> AddRemoveListingForCrossMarketingAsync(int idAppUserContext, string idListing, bool isSharedGlobally, IEnumerable<IntValueInfo> idAppUsers, string notificationData)
		{
			return await ExecuteAsync("usp_CRM_AddRemoveListingForCrossMarketing", new { IdAppUserContext = idAppUserContext, IdListing = idListing, IsSharedGlobally = isSharedGlobally, IdAppUsers = idAppUsers.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType), NotificationData = notificationData });
		}

		public async Task<IEnumerable<CrossMarketingListingShareOptionInfo>> GetListingForCrossMarketingAsync(int idAppUserContext, string idListing)
		{
			var listing = await QueryAsync<dynamic>("usp_CRM_GetListingForCrossMarketing", new { IdAppUserContext = idAppUserContext, IdListing = idListing });

			return Slapper.AutoMapper.MapDynamic<CrossMarketingListingShareOptionInfo>(listing);
		}

		public async Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(int idAppUserContext, string idListing)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckIfCrossMarketingIsAvailableForListing", new { IdAppUserContext = idAppUserContext, IdListing = idListing });
		}

		public async Task<bool> CheckIfCrossMarketingListingIsSharedAsync(int idAppUserContext, string idListing)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckIfCrossMarketingListingIsShared", new { IdAppUserContext = idAppUserContext, IdListing = idListing });
		}

		public async Task<IEnumerable<CrossMarketingListingInfo>> GetCrossMarketingListingsAsync(int idAppUserContext)
		{
			return await QueryAsync<CrossMarketingListingInfo>("usp_CRM_GetCrossMarketingListings", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<IEnumerable<PocketListingInfo>> GetPocketListingsAsync(int idAccount, int idAccountGroup, string idAgent)
		{
			return await QueryAsync<PocketListingInfo>("usp_Listing_GetPocketListings", new { IdAccount = idAccount, IdAccountGroup = idAccountGroup, IdAgent = idAgent });
		}

		public async Task<PocketListingInfo> GetPocketListingByIdAsync(int idAppUserContext, int idListing)
		{
			return await QueryFirstOrDefaultAsync<PocketListingInfo>("usp_Listing_GetPocketListingById", new { IdAppUserContext = idAppUserContext, IdListing = idListing });
		}

		public async Task<int> UpdateCrossMarketingEBlastDateAsync(int idAppUserContext, string idListing, DateTime? date)
		{
			return await ExecuteAsync("usp_CRM_UpdateCrossMarketingEBlastDate", new { IdAppUserContext = idAppUserContext, IdListing = idListing, Date = date });
		}

		public async Task<int> AddRemoveListingForDailyQuickLookAsync(int idAppUserContext, string idListing)
		{
			return await ExecuteAsync("usp_CRM_AddRemoveListingForDailyQuickLook", new { IdAppUserContext = idAppUserContext, IdListing = idListing });
		}

		public async Task<IEnumerable<ListingDailyQuickLookConfigInfo>> GetListingsDailyQuickLookConfigAsync(int idAppUserContext, IEnumerable<StringValueInfo> idListings)
		{
			var listings = await QueryAsync<ListingDailyQuickLookConfigInfo>("usp_CRM_GetListingsDailyQuickLookConfig", new
			{
				IdAppUserContext = idAppUserContext,
				IdListings = (idListings ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
			});

			return listings;
		}

		public async Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(int idAppUser, string region)
		{
			var listings = await QueryAsync<string>("usp_CRM_GetDailyQuickLookListingsByRegion", new { IdAppUser = idAppUser, Region = region });

			return listings;
		}

		public async Task<Tuple<IEnumerable<ListingImpressionsInfo>, IEnumerable<ListingLeadInfo>>> GetlistingImpressionsReportDataAsync(int idAccountGroup, int idAccount, string idListing, int mode, DateTime? startDate, DateTime? endDate)
		{
			return await QueryMultipleAsync<ListingImpressionsInfo, ListingLeadInfo>("usp_Report_GetListingInquiryImpressions", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount, IdListing = idListing, ReportMode = mode, StartDate = startDate, EndDate = endDate });
		}
		
		public async Task<string> GetRegionalCorporateAddressAsync(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetRegionalCorporateAddress", new { IdAppUserContext = idAppUserContext });
		}

		public async Task<ListingESInfo> GetListingByIdMLSAsync(string accountHierarchy, string idMLS, ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || string.IsNullOrEmpty(idMLS) || string.IsNullOrEmpty(accountHierarchy))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetAccountsHierarchyFilter(new [] { accountHierarchy }) && _listingSearchFilterProvider.GetIdMLSFilter(idMLS);

			var listings = await GetListingsAsync(queryContainer, null, elasticSearchType);

			return listings.Item2 > 0 ? listings.Item1.First() : null;
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetFilteredListingsAsync(
														string accountHierarchy,
														int idClient,
														ListingsQueryType listingsQueryType,
														Dictionary<string, object> filters,
														string[] fields,
														ElasticSearchType elasticSearchType,
														int recordsFrom = 0,
														int size = 500,
														string orderBy = null,
														bool orderAscending = false)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || string.IsNullOrEmpty(accountHierarchy))
			{
				return null;
			}

			var queryContainer = new QueryContainer();

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchy || listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient)
				_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient || listingsQueryType == ListingsQueryType.UseIdClient)
				_listingSearchFilterProvider.GetIdClientFilter(idClient);

			if (filters.ContainsKey("idbrokerpartial"))
			{
				var idBrokerPartial = filters["idbrokerpartial"] != null ? filters["idbrokerpartial"].ToString() : null;
				if (!string.IsNullOrEmpty(idBrokerPartial))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetShowOnlyBrokersFilter(idBrokerPartial);
				}
			}

			if (filters.ContainsKey("channels"))
			{
				var channels = filters["channels"] != null ? filters["channels"].ToString() : null;
				if (!string.IsNullOrEmpty(channels))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetChannelsFilter(channels.Split(','));

					if (channels == MetaTypeValue.Expired)
						orderBy = "DateLastLoaded";
				}
			}
			else
			{
				queryContainer = queryContainer && _listingSearchFilterProvider.GetChannelsFilter(new[] { MetaTypeValue.Sales, MetaTypeValue.Rentals });
			}

			if (filters.ContainsKey("idlistings"))
			{
				var idListings = filters["idlistings"] != null ? filters["idlistings"].ToString() : null;
				if (!string.IsNullOrEmpty(idListings))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetIdListingArrayFilter(idListings.Split(','));
				}
			}

			if (filters.ContainsKey("idmls"))
			{
				var idMLS = filters["idmls"] != null ? filters["idmls"].ToString() : null;
				if (!string.IsNullOrEmpty(idMLS))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetIdMLSFilter(idMLS);
				}
			}

			if (filters.ContainsKey("zip"))
			{
				var zip = filters["zip"] != null ? filters["zip"].ToString() : null;
				if (!string.IsNullOrEmpty(zip))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetZipFilter(zip);
				}
			}

			if (filters.ContainsKey("openhouse"))
			{
				var oh = filters["openhouse"] != null ? filters["openhouse"].ToString() : null;
				if (!string.IsNullOrEmpty(oh))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetStatusFlagsFilter(new[] { StatusFlagKeys.OpenHouse });
				}
			}

			if (filters.ContainsKey("datasourcetype"))
			{
				var dst = filters["datasourcetype"] != null ? filters["datasourcetype"].ToString() : null;
				if (!string.IsNullOrEmpty(dst))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetDataSourceTypeFilter(dst);
				}
			}

			if (filters.ContainsKey("parking"))
			{
				var parking = filters["parking"] != null ? filters["parking"].ToString() : null;
				if (!string.IsNullOrEmpty(parking))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetParkingTypesFilter(parking.Split(';').Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("lotacreage"))
			{
				var lotAcreage = filters["lotacreage"] != null ? filters["lotacreage"].ToString() : null;
				if (!string.IsNullOrEmpty(lotAcreage))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetLotAcreageFilter(lotAcreage);
				}
			}

			if (filters.ContainsKey("petpolicy"))
			{
				var petPolicy = filters["petpolicy"] != null ? filters["petpolicy"].ToString() : null;
				if (!string.IsNullOrEmpty(petPolicy))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetPetPoliciesFilter(petPolicy.Split(';').Select(l => l.Trim()).ToArray());
				}
			}

			var customNeighborhoods = new List<string>();
			if (filters.ContainsKey("neighborhood"))
			{
				var neighborhoods = filters["neighborhood"] != null ? filters["neighborhood"].ToString() : null;
				if (!string.IsNullOrEmpty(neighborhoods))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetNeighborhoodsFilter(neighborhoods.Split(';').Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("location"))
			{
				var locations = filters["location"] != null ? filters["location"].ToString() : null;
				if (!string.IsNullOrEmpty(locations))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetLocationsFilter(locations.Split(';').Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("propertytype"))
			{
				var propertyType = filters["propertytype"] != null ? filters["propertytype"].ToString() : null;
				if (!string.IsNullOrEmpty(propertyType))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetPropertyTypesFilter(propertyType.Split(';').Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("areas"))
			{
				var counties = filters["areas"] != null ? filters["areas"].ToString() : null;
				if (!string.IsNullOrEmpty(counties))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetCountiesFilter(counties.Split(';').Select(l => l.Trim()).ToArray());
				}
			}

			double priceMin = 0;
			if (filters.ContainsKey("pricemin"))
			{
				double.TryParse(filters["pricemin"] != null ? filters["pricemin"].ToString() : "", out priceMin);
			}

			double priceMax = 0;
			if (filters.ContainsKey("pricemax"))
			{
				double.TryParse(filters["pricemax"] != null ? filters["pricemax"].ToString() : "", out priceMax);
			}

			if ((priceMin > 0 || priceMax > 0))
			{
				queryContainer = queryContainer && _listingSearchFilterProvider.GetPriceFilter(priceMin, priceMax);
			}

			double sqFeetMin = 0;
			if (filters.ContainsKey("sizemin"))
			{
				double.TryParse(filters["sizemin"] != null ? filters["sizemin"].ToString() : "", out sqFeetMin);
			}

			double sqFeetMax = 0;
			if (filters.ContainsKey("sizemax"))
			{
				double.TryParse(filters["sizemax"] != null ? filters["sizemax"].ToString() : "", out sqFeetMax);
			}

			if ((sqFeetMin > 0 || sqFeetMax > 0))
			{
				queryContainer = queryContainer && _listingSearchFilterProvider.GetSqFeetFilter(sqFeetMin, sqFeetMax);
			}

			if (filters.ContainsKey("customfilters") && filters["customfilters"] != null)
			{
				var customFiltersString = filters["customfilters"].ToString();
				if (!string.IsNullOrEmpty(customFiltersString))
				{
					var customFilters = customFiltersString.Split(';')
										.Where(val =>
										{
											int value;
											return int.TryParse(val, out value) && Enum.IsDefined(typeof(CustomFilter), value);
										})
										.Select(filter => (CustomFilter)Convert.ToInt32(filter));
					queryContainer = queryContainer && _listingSearchFilterProvider.GetCustomFiltersFilter(customFilters);
				}
			}

			if (filters.ContainsKey("beds"))
			{
				var beds = filters["beds"] != null ? filters["beds"].ToString().Trim('+') : null;
				int bedroomNo = 0;
				if (!string.IsNullOrEmpty(beds) && int.TryParse(beds, out bedroomNo) && bedroomNo > 0)
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetBedsFilter(bedroomNo);
				}
			}

			if (filters.ContainsKey("baths"))
			{
				var baths = filters["baths"] != null ? filters["baths"].ToString().Trim('+') : null;
				int bathroomNo = 0;
				if (!string.IsNullOrEmpty(baths) && int.TryParse(baths, out bathroomNo) && bathroomNo > 0)
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetBathsFilter(bathroomNo);
				}
			}

			if (filters.ContainsKey("agent"))
			{
				var idAgent = filters["agent"] != null ? filters["agent"].ToString() : null;
				if (!string.IsNullOrEmpty(idAgent))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetIdAgentFilter(idAgent);
				}
			}

			if (filters.ContainsKey("office"))
			{
				var accounts = filters["office"] != null ? filters["office"].ToString() : null;
				if (!string.IsNullOrEmpty(accounts))
				{
					var accountsHierarchy = accounts.Split(';');
					if (accountsHierarchy.Length > 0)
					{
						queryContainer = queryContainer && _listingSearchFilterProvider.GetAccountsHierarchyFilter(accountsHierarchy);
					}
				}
			}

			if (filters.ContainsKey("keyword"))
			{
				var keyword = filters["keyword"] != null ? filters["keyword"].ToString() : null;
				if (!string.IsNullOrEmpty(keyword))
				{
					var searchInterface = "all";
					if (filters.ContainsKey("si"))
					{
						searchInterface = filters["si"] != null ? filters["si"].ToString() : null;
					}
					queryContainer = queryContainer && _listingSearchFilterProvider.GetKeywordFilter(keyword, searchInterface);
				}
			}

			if (filters.ContainsKey("address"))
			{
				var address = filters["address"] != null ? filters["address"].ToString() : null;
				if (!string.IsNullOrEmpty(address))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetStreetFilter(address);
				}
			}

			if (filters.ContainsKey("loadeddaysago"))
			{
				var loadedDaysAgo = filters["loadeddaysago"] != null ? filters["loadeddaysago"].ToString() : null;
				int daysAgoLoaded = 0;
				if (!string.IsNullOrEmpty(loadedDaysAgo) && int.TryParse(loadedDaysAgo, out daysAgoLoaded) && daysAgoLoaded > 0)
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetLoadedDaysAgoFilter(daysAgoLoaded);
				}
			}

			if (filters.ContainsKey("marketstatus"))
			{
				var marketStatuses = filters["marketstatus"] != null ? filters["marketstatus"].ToString() : null;
				if (!string.IsNullOrEmpty(marketStatuses))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetMarketStatusesFilter(marketStatuses.Split(';').Select(l => l.Trim()).ToArray());
				}
			}

			return await GetListingsAsync(queryContainer, fields, elasticSearchType, recordsFrom, size, orderBy);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields, ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || ids == null || ids.Length == 0)
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdListingArrayFilter(ids);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer && _listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			return await GetListingsAsync(queryContainer, fields, elasticSearchType);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy, string[] channels, string idMLS, string zip, string[] fields)
		{
			if (string.IsNullOrEmpty(idMLS) || string.IsNullOrEmpty(zip))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdMLSFilter(idMLS) && _listingSearchFilterProvider.GetZipFilter(zip);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer && _listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			queryContainer = queryContainer && _listingSearchFilterProvider.GetChannelsFilter(channels);

			return await GetListingsAsync(queryContainer, fields, ElasticSearchType.Listings);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetRecordByIdAgentAsync(string accountHierarchy, string idAgent, string[] fields, ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || string.IsNullOrEmpty(idAgent))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdAgentFilter(idAgent);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer && _listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] { accountHierarchy });

			return await GetListingsAsync(queryContainer, fields, elasticSearchType);
		}

		public async Task<IEnumerable<ListingAgentInfo>> GetAgentContactInfoAsync(string accountHierarchy, string idAgents)
		{
			return await QueryAsync<ListingAgentInfo>("usp_Utility_GetAgentContactInfo", new { AccountHierarchy = accountHierarchy, IdAgent = idAgents });
		}

		public async Task<ListingExtraDataInfo> GetListingExtraInfoAsync(string accountHierarchy, string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingExtraDataInfo>("usp_Listing_GetExtraInfo", new { AccountHierarchy = accountHierarchy, IdListing = idListing });
		}

		public async Task<ListingDataInfo> GetListingInfoAsync(string accountHierarchy, string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingDataInfo>("usp_EnhanceListing_GetListingInfo", new { AccountHierarchy = accountHierarchy, IdListing = idListing });
		}

		public async Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(string accountHierarchy, string idListing)
		{
			return await QueryAsync<ListingDataMultimediaInfo>("usp_EnhanceListing_GetMultimedia", new { AccountHierarchy = accountHierarchy, IdListing = idListing });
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
				new KeyValuePair<string, string>("Channel","meta.type"),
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

		private async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetListingsAsync(
			QueryContainer queryContainer, 
			string[] fields, 
			ElasticSearchType elasticSearchType, 
			int recordsFrom = 0, 
			int size = 500, 
			string orderBy = null,
			bool orderAscending = false)
		{
			var searchDescriptor = new SearchDescriptor<ListingESInfo>().From(recordsFrom).Size(size);

			searchDescriptor = searchDescriptor.Query(query => queryContainer);

			if (fields == null)
			{
				searchDescriptor = searchDescriptor
										.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.Account,

													f => f.Addresses[0].City,
													f => f.Addresses[0].Country,
													f => f.Addresses[0].County,
													f => f.Addresses[0].CountryISO3,
													f => f.Addresses[0].Neighborhood,
													f => f.Addresses[0].State,
													f => f.Addresses[0].StateAbbreviation,
													f => f.Addresses[0].Street,
													f => f.Addresses[0].StreetDisplay,
													f => f.Addresses[0].Subdivision,
													f => f.Addresses[0].Zip,

													f => f.Advertiser.Name,

													f => f.Agents.Select(a => a.Id),
													f => f.Agents.Select(a => a.Name),
													f => f.Agents.Select(a => a.Contact.Email),

													f => f.Broker.Id,

													f => f.BuildingOrCommunity.UnitId,

													f => f.Description.Details.Full,
													f => f.Description.Details.Excerpt,
													f => f.Description.Details.Alternative,

													f => f.Features.Baths.Full,
													f => f.Features.Baths.Partial,
													f => f.Features.Bedrooms,
													f => f.Features.BuiltYear,
													f => f.Features.ParkingTypes,
													f => f.Features.PropertyType,
													f => f.Features.PopularFeatures,
													f => f.Features.DescriptionTypes,

													f => f._Id,
													f => f.Location,

													f => f.Media.Thumbnail,
													f => f.Media.Photos,
													f => f.Media.Floorplans,
													f => f.Media.VideoTour,
													f => f.Media.VirtualTour,

													f => f.Meta.MarketStatus,
													f => f.Meta.Type,
													f => f.Meta.IdWeb,
													f => f.Meta.IdMLS,
													f => f.Meta.Website,
													f => f.Meta.Date.Added,
													f => f.Meta.Date.LastUpdated,

													f => f.OpenHouses,

													f => f.Price,

													f => f.Size.Interior.Imperial,
													f => f.Size.Lot.Imperial
												)
											)
										);
			}
			else
			{
				searchDescriptor = searchDescriptor.Source(s => s.Includes(i => i.Fields(fields)));
			}

			if (!string.IsNullOrEmpty(orderBy))
			{
				var sortDescriptor = _listingSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				searchDescriptor = searchDescriptor.Sort(sort => sortDescriptor);
			}

			var elasticClient = _elasticSearchClientProvider.GetClient(elasticSearchType);
			try
			{
				var result = await elasticClient.SearchAsync<ListingESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				var listingsWithIds = result.Hits.Select(l =>
				{
					l.Source.Id = l.Id;
					return l.Source;
				});

				return new Tuple<IEnumerable<ListingESInfo>, int>(listingsWithIds, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
