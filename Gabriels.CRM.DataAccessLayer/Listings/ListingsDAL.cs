using Gabriels.CRM.Common.Entities.Configuration;
<<<<<<< HEAD
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingsDAL : BaseDataAccessLayer, IListingsDAL
	{
		private const double RangeFilterMaxValue = 999000000;

		private readonly IListingSearchFilterProvider _listingSearchFilterProvider;
		private readonly IListingSortDescriptorProvider _listingSortDescriptorProvider;
		private readonly IElasticSearchClientProvider _elasticSearchClientProvider;

		public ListingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IListingSearchFilterProvider listingSearchFilterProvider,
			IListingSortDescriptorProvider listingSortDescriptorProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
			_listingSearchFilterProvider = listingSearchFilterProvider;
			_listingSortDescriptorProvider = listingSortDescriptorProvider;
			_elasticSearchClientProvider = elasticSearchClientProvider;
		}

		public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing,
			int idEmailTemplate)
		{
			await ExecuteAsync("usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate",
				new {IdListing = idListing, IdEmailTemplate = idEmailTemplate});
		}

		public async Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idContact, int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<AccountSummaryInfo>("usp_CRM_GetListingsSummary",
				new {Email = email, IdContact = idContact, IdWebsite = idWebsite});
		}

		public async Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string zipcode, int idWebsite, int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<MarketPulseDataInfo>("usp_GetMarketPulseByZipcode",
				new {Zipcode = zipcode, IdWebsite = idWebsite, IdAppUserContext = idAppUserContext});
		}

		public async Task<int> CreatePocketListingAsync(int idAppUserContext, PocketListingInfo pocketListingInfo)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_Listing_CreatePocketListing",
				new
				{
					IdAppUserContext = idAppUserContext,
					AddrCity = pocketListingInfo.AddrCity,
					AddrCountry = pocketListingInfo.AddrCountry,
					AddrCounty = pocketListingInfo.AddrCounty,
					AddrDisplay = pocketListingInfo.AddrDisplay,
					Title = pocketListingInfo.Title,
					AddrState = pocketListingInfo.AddrState,
					AddrStateAbbr = pocketListingInfo.AddrStateAbbr,
					AddrZip = pocketListingInfo.AddrZip,
					Address = pocketListingInfo.Address,
					AddrNeighborhood = pocketListingInfo.AddrNeighborhood,
					AddrNeighborhoodPrimary = pocketListingInfo.AddrNeighborhoodPrimary,
					BathsFull = pocketListingInfo.BathsFull,
					BathsPartial = pocketListingInfo.BathsPartial,
					Bedroom = pocketListingInfo.Bedroom,
					Category = pocketListingInfo.Category,
					Channel = pocketListingInfo.Channel,
					CommentsLong = pocketListingInfo.CommentsLong,
					ContactEmail = pocketListingInfo.ContactEmail,
					ContactName = pocketListingInfo.ContactName,
					ContactPhone = pocketListingInfo.ContactPhone,
					LifeStyle = pocketListingInfo.LifeStyle,
					DataSourceType = pocketListingInfo.DataSourceType,
					PropertyType = pocketListingInfo.PropertyType,
					ExpirationDate = pocketListingInfo.ExpirationDate,
					IdWeb = pocketListingInfo.IdWeb,
					Price = pocketListingInfo.Price,
					PricePer = pocketListingInfo.PricePer,
					PropertyThumbnail = pocketListingInfo.PropertyThumbnail,
					SqFeetInterior = pocketListingInfo.SqFeetInterior,
					CommentsAlternative = pocketListingInfo.CommentsAlternative,
					AdvertiserName = pocketListingInfo.AdvertiserName,
					LotSize = pocketListingInfo.LotSize,
					OpenHouseDate = pocketListingInfo.OpenHouseDate,
					OpenHouseDate2 = pocketListingInfo.OpenHouseDate2,
					UnitAptId = pocketListingInfo.UnitAptId,
					BuiltYear = pocketListingInfo.BuiltYear
				});
		}

		public async Task<int> UpdatePocketListingAsync(int idAppUserContext, PocketListingInfo pocketListingInfo)
		{
			return await ExecuteAsync("usp_Listing_UpdatePocketListing",
				new
				{
					IdAppUserContext = idAppUserContext,
					IdListing = pocketListingInfo.IdPocketListing,
					AddrCity = pocketListingInfo.AddrCity,
					AddrCountry = pocketListingInfo.AddrCountry,
					AddrCounty = pocketListingInfo.AddrCounty,
					AddrDisplay = pocketListingInfo.AddrDisplay,
					Title = pocketListingInfo.Title,
					AddrState = pocketListingInfo.AddrState,
					AddrStateAbbr = pocketListingInfo.AddrStateAbbr,
					AddrZip = pocketListingInfo.AddrZip,
					Address = pocketListingInfo.Address,
					AddrNeighborhood = pocketListingInfo.AddrNeighborhood,
					AddrNeighborhoodPrimary = pocketListingInfo.AddrNeighborhoodPrimary,
					BathsFull = pocketListingInfo.BathsFull,
					BathsPartial = pocketListingInfo.BathsPartial,
					Bedroom = pocketListingInfo.Bedroom,
					Category = pocketListingInfo.Category,
					Channel = pocketListingInfo.Channel,
					CommentsLong = pocketListingInfo.CommentsLong,
					ContactEmail = pocketListingInfo.ContactEmail,
					ContactName = pocketListingInfo.ContactName,
					ContactPhone = pocketListingInfo.ContactPhone,
					LifeStyle = pocketListingInfo.LifeStyle,
					DataSourceType = pocketListingInfo.DataSourceType,
					PropertyType = pocketListingInfo.PropertyType,
					ExpirationDate = pocketListingInfo.ExpirationDate,
					IdWeb = pocketListingInfo.IdWeb,
					Price = pocketListingInfo.Price,
					PricePer = pocketListingInfo.PricePer,
					PropertyThumbnail = pocketListingInfo.PropertyThumbnail,
					SqFeetInterior = pocketListingInfo.SqFeetInterior,
					CommentsAlternative = pocketListingInfo.CommentsAlternative,
					AdvertiserName = pocketListingInfo.AdvertiserName,
					LotSize = pocketListingInfo.LotSize,
					OpenHouseDate = pocketListingInfo.OpenHouseDate,
					OpenHouseDate2 = pocketListingInfo.OpenHouseDate2,
					UnitAptId = pocketListingInfo.UnitAptId,
					BuiltYear = pocketListingInfo.BuiltYear
				});
		}

		public async Task<int> DeletePocketListingAsync(int idAppUserContext, int idPocketListing)
		{
			return await ExecuteAsync("usp_Listing_DeletePocketListing",
				new
				{
					IdAppUserContext = idAppUserContext,
					IdListing = idPocketListing
				});
		}		

		public async Task<int> AddRemoveListingForCrossMarketingAsync(int idAppUserContext, string idListing,
			bool isSharedGlobally, IEnumerable<IntValueInfo> idAppUsers, string notificationData)
		{
			return await ExecuteAsync("usp_CRM_AddRemoveListingForCrossMarketing",
				new
				{
					IdAppUserContext = idAppUserContext, IdListing = idListing, IsSharedGlobally = isSharedGlobally,
					IdAppUsers = idAppUsers.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
					NotificationData = notificationData
				});
		}

		public async Task<IEnumerable<CrossMarketingListingShareOptionInfo>> GetListingForCrossMarketingAsync(
			int idAppUserContext, string idListing)
		{
			var listing = await QueryAsync<dynamic>("usp_CRM_GetListingForCrossMarketing",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});

			return Slapper.AutoMapper.MapDynamic<CrossMarketingListingShareOptionInfo>(listing);
		}

		public async Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(int idAppUserContext, string idListing)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckIfCrossMarketingIsAvailableForListing",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});
		}

		public async Task<bool> CheckIfCrossMarketingListingIsSharedAsync(int idAppUserContext, string idListing)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckIfCrossMarketingListingIsShared",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});
		}

		public async Task<IEnumerable<CrossMarketingListingInfo>> GetCrossMarketingListingsAsync(int idAppUserContext)
		{
			return await QueryAsync<CrossMarketingListingInfo>("usp_CRM_GetCrossMarketingListings",
				new {IdAppUserContext = idAppUserContext});
		}

		public async Task<Tuple<IEnumerable<PocketListingInfo>, int>> GetPocketListingsAsync(
			int idAppUserContext, int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending)
		{
			var result = await QueryMultipleAsync<PocketListingInfo, int>("usp_Listing_GetPocketListings", new
			{
				IdAppUserContext = idAppUserContext,
				   RecordsFrom = recordsFrom,
				   RecordsTo = recordsTo,
				   ShowActive = showActive,
				   SearchTerm = searchTerm,
				   OrderBy = orderBy,
				   OrderAscending = orderAscending
			});

			// var listings = Slapper.AutoMapper.Map<PocketListingInfo>(result.Item1);

			return new Tuple<IEnumerable<PocketListingInfo>, int>(result.Item1, result.Item2.FirstOrDefault());		

		}

		public async Task<PocketListingInfo> GetPocketListingByIdAsync(int idAppUserContext, int idListing)
		{
			return await QueryFirstOrDefaultAsync<PocketListingInfo>("usp_Listing_GetPocketListingById",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});
		}

		public async Task<int> UpdateCrossMarketingEBlastDateAsync(int idAppUserContext, string idListing,
			DateTime? date)
		{
			return await ExecuteAsync("usp_CRM_UpdateCrossMarketingEBlastDate",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing, Date = date});
		}

		public async Task<int> AddRemoveListingForDailyQuickLookAsync(int idAppUserContext, string idListing)
		{
			return await ExecuteAsync("usp_CRM_AddRemoveListingForDailyQuickLook",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});
		}

		public async Task<IEnumerable<ListingDailyQuickLookConfigInfo>> GetListingsDailyQuickLookConfigAsync(
			int idAppUserContext, IEnumerable<StringValueInfo> idListings)
		{
			var listings = await QueryAsync<ListingDailyQuickLookConfigInfo>("usp_CRM_GetListingsDailyQuickLookConfig",
				new
				{
					IdAppUserContext = idAppUserContext,
					IdListings =
						(idListings ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String,
							TVPColumnDefinition.StringType),
				});

			return listings;
		}

		public async Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(int idAppUserContext, string region)
		{
			var listings = await QueryAsync<string>("usp_CRM_GetDailyQuickLookListingsByRegion",
				new { IdAppUserContext = idAppUserContext, Region = region});

			return listings;
		}

		public async Task<Tuple<IEnumerable<ListingImpressionsInfo>, IEnumerable<ListingLeadInfo>>>
			GetlistingImpressionsReportDataAsync(int idAppUserContext, int idAccountGroup, int idAccount,
				string idListing, int mode,
				DateTime? startDate, DateTime? endDate)
		{
			return await QueryMultipleAsync<ListingImpressionsInfo, ListingLeadInfo>(
				"usp_Report_GetListingInquiryImpressions",
				new
				{
					IdAppUserContext = idAppUserContext,
					IdAccountGroup = idAccountGroup,
					IdAccount = idAccount,
					IdListing = idListing,
					ReportMode = mode,
					StartDate = startDate,
					EndDate = endDate
				});

		}

		public async Task<string> GetRegionalCorporateAddressAsync(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetRegionalCorporateAddress",
				new {IdAppUserContext = idAppUserContext});
		}

		public async Task<ListingESInfo> GetListingByIdMLSAsync(
			string accountHierarchy,
			IEnumerable<int> idClients,
			ListingsQueryType listingsQueryType,
			string idMLS,
			ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || string.IsNullOrEmpty(idMLS))
			{
				return null;
			}

			var queryContainer = SetAccountHierarchyIdClientFilter(new [] { accountHierarchy }, idClients, listingsQueryType) &&
								_listingSearchFilterProvider.GetIdMLSFilter(idMLS);

			var listings = await GetListingsAsync(queryContainer, null, elasticSearchType);

			return listings.Item2 > 0 ? listings.Item1.First() : null;
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetFilteredListingsAsync(
			IEnumerable<string> accountHierarchyList,
			IEnumerable<int> idClients,
			ListingsQueryType listingsQueryType,
			Dictionary<string, object> filters,
			string[] fields,
			ElasticSearchType elasticSearchType,
			int recordsFrom = 0,
			int size = 500,
			string orderBy = null,
			bool orderAscending = false,
			bool excludeFields = false)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || !accountHierarchyList.Any())
			{
				return new Tuple<IEnumerable<ListingESInfo>, int>(Enumerable.Empty<ListingESInfo>(), 0);
			}

			QueryContainer queryContainer;
			if (filters.ContainsKey("sirnetworklistings") && filters["sirnetworklistings"] is bool &&
			    (bool) filters["sirnetworklistings"])
			{
				var idAccountGroup = filters.ContainsKey("idaccountgroupforglslistings")
					? Convert.ToString(filters["idaccountgroupforglslistings"])
					: string.Empty;

				queryContainer =
					_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[]
					{
						!string.IsNullOrEmpty(idAccountGroup)
							? idAccountGroup
							: accountHierarchyList.First().Split('/')[0]
					}) &&
					_listingSearchFilterProvider.GetBackfillWLevel30Filter(idClients.Select(c => c.ToString()).ToArray(), false);

			}
			else
			{
				queryContainer = SetAccountHierarchyIdClientFilter(accountHierarchyList, idClients, listingsQueryType);

				bool onlyCompanyListings = filters.ContainsKey("onlycompanylistings") && bool.TryParse(filters["onlycompanylistings"].ToString(), out onlyCompanyListings);
				bool onlyBrokerListings = filters.ContainsKey("onlybrokerlistings") && bool.TryParse(filters["onlybrokerlistings"].ToString(), out onlyBrokerListings);
				if (onlyCompanyListings || onlyBrokerListings)
				{
					var companyListingsQuery = _listingSearchFilterProvider.GetDataSourceTypeFilter("Broker Listings");

					if (!onlyBrokerListings)
					{
						companyListingsQuery = companyListingsQuery ||
						                       _listingSearchFilterProvider.GetExistBrokerIdFilter(true) ||
						                       _listingSearchFilterProvider.GetExistAgentIdFilter(true);
					}

					queryContainer = queryContainer && companyListingsQuery;
				}


				bool onlyMlsListings;
				if (filters.ContainsKey("onlymlslistings") &&
				    bool.TryParse(filters["onlymlslistings"].ToString(), out onlyMlsListings) && onlyMlsListings)
					queryContainer = queryContainer &&
					                 _listingSearchFilterProvider.GetDataSourceTypeFilter("Local MLS Listings") &&
					                 _listingSearchFilterProvider.GetExistBrokerIdFilter(false) &&
					                 _listingSearchFilterProvider.GetExistAgentIdFilter(false);
			}

			if (filters.ContainsKey("channel"))
			{
				var channels = filters["channel"] != null ? filters["channel"].ToString() : null;
				if (!string.IsNullOrEmpty(channels))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetChannelsFilter(channels.Split(','));

					if (channels == MetaTypeValue.Expired)
						orderBy = "DateLastLoaded";
				}
			}
			else
			{
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetChannelsFilter(new[]
									{MetaTypeValue.Sales, MetaTypeValue.Rentals});
			}

			if (filters.ContainsKey("idlistings"))
			{
				var idListings = filters["idlistings"] != null ? filters["idlistings"].ToString() : null;
				if (!string.IsNullOrEmpty(idListings))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetIdListingArrayFilter(idListings.Split(','));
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

			if (filters.ContainsKey("idmlstypes"))
			{
				var idMLSTypes = filters["idmlstypes"] != null ? filters["idmlstypes"].ToString() : null;
				if (!string.IsNullOrEmpty(idMLSTypes))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetIdMLSArrayFilter(idMLSTypes.Split(','));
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
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetStatusFlagsFilter(new[] {StatusFlagKeys.OpenHouse, StatusFlagKeys.VirtualOpenHouse});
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
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetParkingTypesFilter(parking.Split(';')
										.Select(l => l.Trim()).ToArray());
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
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetPetPoliciesFilter(petPolicy.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			var customNeighborhoods = new List<string>();
			if (filters.ContainsKey("neighborhood"))
			{
				var neighborhoods = filters["neighborhood"] != null ? filters["neighborhood"].ToString() : null;
				if (!string.IsNullOrEmpty(neighborhoods))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetNeighborhoodsFilter(neighborhoods.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("location"))
			{
				var locations = filters["location"] != null ? filters["location"].ToString() : null;
				if (!string.IsNullOrEmpty(locations))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetLocationsFilter(locations.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("propertytype"))
			{
				var propertyType = filters["propertytype"] != null ? filters["propertytype"].ToString() : null;
				if (!string.IsNullOrEmpty(propertyType))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetPropertyTypesFilter(propertyType.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("lifestyle"))
			{
				var lifestyle = filters["lifestyle"] != null ? filters["lifestyle"].ToString() : null;
				if (!string.IsNullOrEmpty(lifestyle))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetLifeStyleTypesFilter(lifestyle.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("areas"))
			{
				var counties = filters["areas"] != null ? filters["areas"].ToString() : null;
				if (!string.IsNullOrEmpty(counties))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetCountiesFilter(counties.Split(';')
										.Select(l => l.Trim()).ToArray());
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

			if (priceMin > 0 || priceMax > 0 && !priceMax.Equals(RangeFilterMaxValue))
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

			if (sqFeetMin > 0 || sqFeetMax > 0 && !sqFeetMax.Equals(RangeFilterMaxValue))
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
						.Select(filter => (CustomFilter) Convert.ToInt32(filter));
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetCustomFiltersFilter(customFilters);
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
				var idAgents = filters["agent"] != null ? filters["agent"].ToString() : null;
				if (!string.IsNullOrEmpty(idAgents))
				{
					queryContainer = queryContainer && (filters.ContainsKey("sharedListings") && filters["sharedListings"] is bool && (bool)filters["sharedListings"]
						                 ? _listingSearchFilterProvider.GetIdAgentsSharedFilter(idAgents.Split(','))
						                 : _listingSearchFilterProvider.GetIdAgentsFilter(idAgents.Split(',')));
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
						queryContainer = queryContainer &&
										_listingSearchFilterProvider.GetAccountsHierarchyFilter(accountsHierarchy);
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

					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetKeywordFilter(keyword, searchInterface);
				}
			}

			if (filters.ContainsKey("searchbyaddressterm"))
			{
				var searchByAddressTerm = filters["searchbyaddressterm"] != null ? filters["searchbyaddressterm"].ToString() : null;
				if (!string.IsNullOrEmpty(searchByAddressTerm))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetKeywordFilter(searchByAddressTerm, "address");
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
				if (!string.IsNullOrEmpty(loadedDaysAgo) && int.TryParse(loadedDaysAgo, out daysAgoLoaded) &&
					daysAgoLoaded > 0)
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetLoadedDaysAgoFilter(daysAgoLoaded);
				}
			}

			if (filters.ContainsKey("marketstatus"))
			{
				var marketStatuses = filters["marketstatus"] != null ? filters["marketstatus"].ToString() : null;
				if (!string.IsNullOrEmpty(marketStatuses))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetMarketStatusesFilter(marketStatuses.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			return await GetListingsAsync(queryContainer, fields, elasticSearchType, recordsFrom, size, orderBy, orderAscending, excludeFields);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetESRecordsByIdsAsync(string accountHierarchy,
			string[] ids, string[] fields, ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || ids == null || ids.Length == 0)
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdListingArrayFilter(ids);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] {accountHierarchy});

			return await GetListingsAsync(queryContainer, fields, elasticSearchType);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy,
			string[] channels, string idMLS, string zip, string[] fields)
		{
			if (string.IsNullOrEmpty(idMLS) || string.IsNullOrEmpty(zip))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdMLSFilter(idMLS) &&
								_listingSearchFilterProvider.GetZipFilter(zip);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] {accountHierarchy});

			queryContainer = queryContainer && _listingSearchFilterProvider.GetChannelsFilter(channels);

			return await GetListingsAsync(queryContainer, fields, ElasticSearchType.Listings);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetRecordByIdAgentAsync(string accountHierarchy,
			string idAgent, string[] fields, ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || string.IsNullOrEmpty(idAgent))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdAgentsFilter(new [] {idAgent});

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] {accountHierarchy});

			return await GetListingsAsync(queryContainer, fields, elasticSearchType);
		}

		public async Task<IEnumerable<ListingAgentInfo>> GetAgentContactInfoAsync(string idAgents)
		{
			return await QueryAsync<ListingAgentInfo>("usp_Utility_GetAgentContactInfo", new {IdAgent = idAgents});
		}

		public async Task<ListingExtraDataInfo> GetListingExtraInfoAsync(string accountHierarchy, string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingExtraDataInfo>("usp_Listing_GetExtraInfo", new
			{
				AccountHierarchy = accountHierarchy, 
				IdListing = idListing
			});
		}

		public async Task<ListingDataInfo> GetListingInfoAsync(string accountHierarchy, string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingDataInfo>("usp_EnhanceListing_GetListingInfo", new
			{
				AccountHierarchy = accountHierarchy, 
				IdListing = idListing
			});
		}

		public async Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(string accountHierarchy,
			string idListing)
		{
			return await QueryAsync<ListingDataMultimediaInfo>("usp_EnhanceListing_GetMultimedia", new
			{
				AccountHierarchy = accountHierarchy, 
				IdListing = idListing
			});
		}

		public async Task<ListingESInfo> GetRandomListingAsync(string accountHierarchy)
		{
			if (string.IsNullOrEmpty(accountHierarchy))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetRandomRecordFilter(accountHierarchy);
			var results = await GetListingsAsync(queryContainer, new[] {"account"}, ElasticSearchType.Listings, 0, 1);
			return results.Item2 > 0 ? results.Item1.FirstOrDefault() : new ListingESInfo();
		}

		public async Task<RecordDataInfo> GetRecordsByIdsAsync(string idRecord)
		{
			return await QueryFirstOrDefaultAsync<RecordDataInfo>("usp_CRM_GetRecordDataById",
				new { IdRecord = idRecord });
		}

		private async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetListingsAsync(
			QueryContainer queryContainer,
			string[] fields,
			ElasticSearchType elasticSearchType,
			int recordsFrom = 0,
			int size = 500,
			string orderBy = null,
			bool orderAscending = false,
			bool excludeFields = false)
		{
			var searchDescriptor = new SearchDescriptor<ListingESInfo>().From(recordsFrom).Size(size).TrackTotalHits();

			searchDescriptor = searchDescriptor.Query(query => queryContainer);

			if (fields != null && fields.Length > 0)
			{
				searchDescriptor = excludeFields
					? searchDescriptor.Source(s => s.Excludes(i => i.Fields(fields)))
					: searchDescriptor.Source(s => s.Includes(i => i.Fields(fields)));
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
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

				var listingsWithIds = result.Hits.Select(l =>
				{
					l.Source.Id = l.Id;
					return l.Source;
				});

				return new Tuple<IEnumerable<ListingESInfo>, int>(listingsWithIds, (int) result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);				
			}
		}

		private QueryContainer SetAccountHierarchyIdClientFilter(IEnumerable<string> accountHierarchyList, IEnumerable<int> idClients,
			ListingsQueryType listingsQueryType)
		{
			var queryContainer = new QueryContainer();

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchy ||
				listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient)
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetAccountsHierarchyFilter(accountHierarchyList.ToArray());

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient ||
				listingsQueryType == ListingsQueryType.UseIdClient)
				queryContainer = queryContainer && _listingSearchFilterProvider.GetIdClientsFilter(idClients.ToArray());

			return queryContainer;
		}

		public async Task<int> AppendRecordLookupAsync(string idListing, string thumbnail, string channel, string title)
		{
			return await ExecuteAsync("usp_Utility_AppendRecordLookup", new
			{
				IdRecord = idListing,
				Channel = channel,
				PropertyThumbnail = thumbnail,
				Title = title
			});
		}		

		public async Task<ListingRawDataInfo> GetListingRawDataByIdAsync(string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingRawDataInfo>("usp_Listings_GetRawXMLDataById", new
			{
				IdListing = idListing
			});
		}		
	}
=======
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	using Gabriels.CRM.Common.Entities.Enums;

	class ListingsDAL : BaseDataAccessLayer, IListingsDAL
	{
		private const double RangeFilterMaxValue = 999000000;

		private readonly IListingSearchFilterProvider _listingSearchFilterProvider;
		private readonly IListingSortDescriptorProvider _listingSortDescriptorProvider;
		private readonly IElasticSearchClientProvider _elasticSearchClientProvider;

		public ListingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider,
			IListingSearchFilterProvider listingSearchFilterProvider,
			IListingSortDescriptorProvider listingSortDescriptorProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
			_listingSearchFilterProvider = listingSearchFilterProvider;
			_listingSortDescriptorProvider = listingSortDescriptorProvider;
			_elasticSearchClientProvider = elasticSearchClientProvider;
		}

		public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing,
			int idEmailTemplate)
		{
			await ExecuteAsync("usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate",
				new {IdListing = idListing, IdEmailTemplate = idEmailTemplate});
		}

		public async Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idContact, int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<AccountSummaryInfo>("usp_CRM_GetListingsSummary",
				new {Email = email, IdContact = idContact, IdWebsite = idWebsite});
		}

		public async Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string zipcode, int idWebsite, int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<MarketPulseDataInfo>("usp_GetMarketPulseByZipcode",
				new {Zipcode = zipcode, IdWebsite = idWebsite, IdAppUserContext = idAppUserContext});
		}

		public async Task<int> CreatePocketListingAsync(int idAppUserContext, PocketListingInfo pocketListingInfo)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_Listing_CreatePocketListing",
				new
				{
					IdAppUserContext = idAppUserContext,
					AddrCity = pocketListingInfo.AddrCity,
					AddrCountry = pocketListingInfo.AddrCountry,
					AddrCounty = pocketListingInfo.AddrCounty,
					AddrDisplay = pocketListingInfo.AddrDisplay,
					Title = pocketListingInfo.Title,
					AddrState = pocketListingInfo.AddrState,
					AddrStateAbbr = pocketListingInfo.AddrStateAbbr,
					AddrZip = pocketListingInfo.AddrZip,
					Address = pocketListingInfo.Address,
					AddrNeighborhood = pocketListingInfo.AddrNeighborhood,
					AddrNeighborhoodPrimary = pocketListingInfo.AddrNeighborhoodPrimary,
					BathsFull = pocketListingInfo.BathsFull,
					BathsPartial = pocketListingInfo.BathsPartial,
					Bedroom = pocketListingInfo.Bedroom,
					Category = pocketListingInfo.Category,
					Channel = pocketListingInfo.Channel,
					CommentsLong = pocketListingInfo.CommentsLong,
					ContactEmail = pocketListingInfo.ContactEmail,
					ContactName = pocketListingInfo.ContactName,
					ContactPhone = pocketListingInfo.ContactPhone,
					LifeStyle = pocketListingInfo.LifeStyle,
					DataSourceType = pocketListingInfo.DataSourceType,
					PropertyType = pocketListingInfo.PropertyType,
					ExpirationDate = pocketListingInfo.ExpirationDate,
					IdWeb = pocketListingInfo.IdWeb,
					Price = pocketListingInfo.Price,
					PricePer = pocketListingInfo.PricePer,
					PropertyThumbnail = pocketListingInfo.PropertyThumbnail,
					SqFeetInterior = pocketListingInfo.SqFeetInterior,
					CommentsAlternative = pocketListingInfo.CommentsAlternative,
					AdvertiserName = pocketListingInfo.AdvertiserName,
					LotSize = pocketListingInfo.LotSize,
					OpenHouseDate = pocketListingInfo.OpenHouseDate,
					OpenHouseDate2 = pocketListingInfo.OpenHouseDate2,
					UnitAptId = pocketListingInfo.UnitAptId,
					BuiltYear = pocketListingInfo.BuiltYear
				});
		}

		public async Task<int> UpdatePocketListingAsync(int idAppUserContext, PocketListingInfo pocketListingInfo)
		{
			return await ExecuteAsync("usp_Listing_UpdatePocketListing",
				new
				{
					IdAppUserContext = idAppUserContext,
					IdListing = pocketListingInfo.IdPocketListing,
					AddrCity = pocketListingInfo.AddrCity,
					AddrCountry = pocketListingInfo.AddrCountry,
					AddrCounty = pocketListingInfo.AddrCounty,
					AddrDisplay = pocketListingInfo.AddrDisplay,
					Title = pocketListingInfo.Title,
					AddrState = pocketListingInfo.AddrState,
					AddrStateAbbr = pocketListingInfo.AddrStateAbbr,
					AddrZip = pocketListingInfo.AddrZip,
					Address = pocketListingInfo.Address,
					AddrNeighborhood = pocketListingInfo.AddrNeighborhood,
					AddrNeighborhoodPrimary = pocketListingInfo.AddrNeighborhoodPrimary,
					BathsFull = pocketListingInfo.BathsFull,
					BathsPartial = pocketListingInfo.BathsPartial,
					Bedroom = pocketListingInfo.Bedroom,
					Category = pocketListingInfo.Category,
					Channel = pocketListingInfo.Channel,
					CommentsLong = pocketListingInfo.CommentsLong,
					ContactEmail = pocketListingInfo.ContactEmail,
					ContactName = pocketListingInfo.ContactName,
					ContactPhone = pocketListingInfo.ContactPhone,
					LifeStyle = pocketListingInfo.LifeStyle,
					DataSourceType = pocketListingInfo.DataSourceType,
					PropertyType = pocketListingInfo.PropertyType,
					ExpirationDate = pocketListingInfo.ExpirationDate,
					IdWeb = pocketListingInfo.IdWeb,
					Price = pocketListingInfo.Price,
					PricePer = pocketListingInfo.PricePer,
					PropertyThumbnail = pocketListingInfo.PropertyThumbnail,
					SqFeetInterior = pocketListingInfo.SqFeetInterior,
					CommentsAlternative = pocketListingInfo.CommentsAlternative,
					AdvertiserName = pocketListingInfo.AdvertiserName,
					LotSize = pocketListingInfo.LotSize,
					OpenHouseDate = pocketListingInfo.OpenHouseDate,
					OpenHouseDate2 = pocketListingInfo.OpenHouseDate2,
					UnitAptId = pocketListingInfo.UnitAptId,
					BuiltYear = pocketListingInfo.BuiltYear
				});
		}

		public async Task<int> DeletePocketListingAsync(int idAppUserContext, int idPocketListing)
		{
			return await ExecuteAsync("usp_Listing_DeletePocketListing",
				new
				{
					IdAppUserContext = idAppUserContext,
					IdListing = idPocketListing
				});
		}
		public async Task<IEnumerable<ListingExpenseCategoryInfo>> GetListingExpenseCategoriesByIdWebsiteAsync(
			int idWebsite)
		{
			return await QueryAsync<ListingExpenseCategoryInfo>("usp_CRM_GetListingExpenseCategories",
				new {idWebsite = idWebsite});
		}

		public async Task<int> AddRemoveListingForCrossMarketingAsync(int idAppUserContext, string idListing,
			bool isSharedGlobally, IEnumerable<IntValueInfo> idAppUsers, string notificationData)
		{
			return await ExecuteAsync("usp_CRM_AddRemoveListingForCrossMarketing",
				new
				{
					IdAppUserContext = idAppUserContext, IdListing = idListing, IsSharedGlobally = isSharedGlobally,
					IdAppUsers = idAppUsers.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
					NotificationData = notificationData
				});
		}

		public async Task<IEnumerable<CrossMarketingListingShareOptionInfo>> GetListingForCrossMarketingAsync(
			int idAppUserContext, string idListing)
		{
			var listing = await QueryAsync<dynamic>("usp_CRM_GetListingForCrossMarketing",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});

			return Slapper.AutoMapper.MapDynamic<CrossMarketingListingShareOptionInfo>(listing);
		}

		public async Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(int idAppUserContext, string idListing)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckIfCrossMarketingIsAvailableForListing",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});
		}

		public async Task<bool> CheckIfCrossMarketingListingIsSharedAsync(int idAppUserContext, string idListing)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckIfCrossMarketingListingIsShared",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});
		}

		public async Task<IEnumerable<CrossMarketingListingInfo>> GetCrossMarketingListingsAsync(int idAppUserContext)
		{
			return await QueryAsync<CrossMarketingListingInfo>("usp_CRM_GetCrossMarketingListings",
				new {IdAppUserContext = idAppUserContext});
		}

		public async Task<Tuple<IEnumerable<PocketListingInfo>, int>> GetPocketListingsAsync(
			int idAppUserContext, int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending)
		{
			var result = await QueryMultipleAsync<PocketListingInfo, int>("usp_Listing_GetPocketListings", new
			{
				IdAppUserContext = idAppUserContext,
				   RecordsFrom = recordsFrom,
				   RecordsTo = recordsTo,
				   ShowActive = showActive,
				   SearchTerm = searchTerm,
				   OrderBy = orderBy,
				   OrderAscending = orderAscending
			});

			// var listings = Slapper.AutoMapper.Map<PocketListingInfo>(result.Item1);

			return new Tuple<IEnumerable<PocketListingInfo>, int>(result.Item1, result.Item2.FirstOrDefault());		

		}

		public async Task<PocketListingInfo> GetPocketListingByIdAsync(int idAppUserContext, int idListing)
		{
			return await QueryFirstOrDefaultAsync<PocketListingInfo>("usp_Listing_GetPocketListingById",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});
		}

		public async Task<int> UpdateCrossMarketingEBlastDateAsync(int idAppUserContext, string idListing,
			DateTime? date)
		{
			return await ExecuteAsync("usp_CRM_UpdateCrossMarketingEBlastDate",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing, Date = date});
		}

		public async Task<int> AddRemoveListingForDailyQuickLookAsync(int idAppUserContext, string idListing)
		{
			return await ExecuteAsync("usp_CRM_AddRemoveListingForDailyQuickLook",
				new {IdAppUserContext = idAppUserContext, IdListing = idListing});
		}

		public async Task<IEnumerable<ListingDailyQuickLookConfigInfo>> GetListingsDailyQuickLookConfigAsync(
			int idAppUserContext, IEnumerable<StringValueInfo> idListings)
		{
			var listings = await QueryAsync<ListingDailyQuickLookConfigInfo>("usp_CRM_GetListingsDailyQuickLookConfig",
				new
				{
					IdAppUserContext = idAppUserContext,
					IdListings =
						(idListings ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String,
							TVPColumnDefinition.StringType),
				});

			return listings;
		}

		public async Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(int idAppUserContext, string region)
		{
			var listings = await QueryAsync<string>("usp_CRM_GetDailyQuickLookListingsByRegion",
				new { IdAppUserContext = idAppUserContext, Region = region});

			return listings;
		}

		public async Task<Tuple<IEnumerable<ListingImpressionsInfo>, IEnumerable<ListingLeadInfo>>>
			GetlistingImpressionsReportDataAsync(int idAppUserContext, int idAccountGroup, int idAccount,
				string idListing, int mode,
				DateTime? startDate, DateTime? endDate)
		{
			return await QueryMultipleAsync<ListingImpressionsInfo, ListingLeadInfo>(
				"usp_Report_GetListingInquiryImpressions",
				new
				{
					IdAppUserContext = idAppUserContext,
					IdAccountGroup = idAccountGroup,
					IdAccount = idAccount,
					IdListing = idListing,
					ReportMode = mode,
					StartDate = startDate,
					EndDate = endDate
				});

		}

		public async Task<string> GetRegionalCorporateAddressAsync(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetRegionalCorporateAddress",
				new {IdAppUserContext = idAppUserContext});
		}

		public async Task<ListingESInfo> GetListingByIdMLSAsync(
			string accountHierarchy,
			IEnumerable<int> idClients,
			ListingsQueryType listingsQueryType,
			string idMLS,
			ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || string.IsNullOrEmpty(idMLS))
			{
				return null;
			}

			var queryContainer = SetAccountHierarchyIdClientFilter(new [] { accountHierarchy }, idClients, listingsQueryType) &&
								_listingSearchFilterProvider.GetIdMLSFilter(idMLS);

			var listings = await GetListingsAsync(queryContainer, null, elasticSearchType);

			return listings.Item2 > 0 ? listings.Item1.First() : null;
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetFilteredListingsAsync(
			IEnumerable<string> accountHierarchyList,
			IEnumerable<int> idClients,
			ListingsQueryType listingsQueryType,
			Dictionary<string, object> filters,
			string[] fields,
			ElasticSearchType elasticSearchType,
			int recordsFrom = 0,
			int size = 500,
			string orderBy = null,
			bool orderAscending = false,
			bool excludeFields = false)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || !accountHierarchyList.Any())
			{
				return new Tuple<IEnumerable<ListingESInfo>, int>(Enumerable.Empty<ListingESInfo>(), 0);
			}

			QueryContainer queryContainer;
			if (filters.ContainsKey("sirnetworklistings") && filters["sirnetworklistings"] is bool &&
			    (bool) filters["sirnetworklistings"])
			{
				var idAccountGroup = filters.ContainsKey("idaccountgroupforglslistings")
					? Convert.ToString(filters["idaccountgroupforglslistings"])
					: string.Empty;

				queryContainer =
					_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[]
					{
						!string.IsNullOrEmpty(idAccountGroup)
							? idAccountGroup
							: accountHierarchyList.First().Split('/')[0]
					}) &&
					_listingSearchFilterProvider.GetBackfillWLevel30Filter(idClients.Select(c => c.ToString()).ToArray(), false);

			}
			else
			{
				queryContainer = SetAccountHierarchyIdClientFilter(accountHierarchyList, idClients, listingsQueryType);

				bool onlyCompanyListings = filters.ContainsKey("onlycompanylistings") && bool.TryParse(filters["onlycompanylistings"].ToString(), out onlyCompanyListings);
				bool onlyBrokerListings = filters.ContainsKey("onlybrokerlistings") && bool.TryParse(filters["onlybrokerlistings"].ToString(), out onlyBrokerListings);
				if (onlyCompanyListings || onlyBrokerListings)
				{
					var companyListingsQuery = _listingSearchFilterProvider.GetDataSourceTypeFilter("Broker Listings");

					if (!onlyBrokerListings)
					{
						companyListingsQuery = companyListingsQuery ||
						                       _listingSearchFilterProvider.GetExistBrokerIdFilter(true) ||
						                       _listingSearchFilterProvider.GetExistAgentIdFilter(true);
					}

					queryContainer = queryContainer && companyListingsQuery;
				}


				bool onlyMlsListings;
				if (filters.ContainsKey("onlymlslistings") &&
				    bool.TryParse(filters["onlymlslistings"].ToString(), out onlyMlsListings) && onlyMlsListings)
					queryContainer = queryContainer &&
					                 _listingSearchFilterProvider.GetDataSourceTypeFilter("Local MLS Listings") &&
					                 _listingSearchFilterProvider.GetExistBrokerIdFilter(false) &&
					                 _listingSearchFilterProvider.GetExistAgentIdFilter(false);
			}

			if (filters.ContainsKey("channel"))
			{
				var channels = filters["channel"] != null ? filters["channel"].ToString() : null;
				if (!string.IsNullOrEmpty(channels))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetChannelsFilter(channels.Split(','));

					if (channels == MetaTypeValue.Expired)
						orderBy = "DateLastLoaded";
				}
			}

			if (filters.ContainsKey("idlistings"))
			{
				var idListings = filters["idlistings"] != null ? filters["idlistings"].ToString() : null;
				if (!string.IsNullOrEmpty(idListings))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetIdListingArrayFilter(idListings.Split(','));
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

			if (filters.ContainsKey("idmlstypes"))
			{
				var idMLSTypes = filters["idmlstypes"] != null ? filters["idmlstypes"].ToString() : null;
				if (!string.IsNullOrEmpty(idMLSTypes))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetIdMLSArrayFilter(idMLSTypes.Split(','));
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
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetStatusFlagsFilter(new[] {StatusFlagKeys.OpenHouse, StatusFlagKeys.VirtualOpenHouse});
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
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetParkingTypesFilter(parking.Split(';')
										.Select(l => l.Trim()).ToArray());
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
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetPetPoliciesFilter(petPolicy.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			var customNeighborhoods = new List<string>();
			if (filters.ContainsKey("neighborhood"))
			{
				var neighborhoods = filters["neighborhood"] != null ? filters["neighborhood"].ToString() : null;
				if (!string.IsNullOrEmpty(neighborhoods))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetNeighborhoodsFilter(neighborhoods.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("location"))
			{
				var locations = filters["location"] != null ? filters["location"].ToString() : null;
				if (!string.IsNullOrEmpty(locations))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetLocationsFilter(locations.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("propertytype"))
			{
				var propertyType = filters["propertytype"] != null ? filters["propertytype"].ToString() : null;
				if (!string.IsNullOrEmpty(propertyType))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetPropertyTypesFilter(propertyType.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("lifestyle"))
			{
				var lifestyle = filters["lifestyle"] != null ? filters["lifestyle"].ToString() : null;
				if (!string.IsNullOrEmpty(lifestyle))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetLifeStyleTypesFilter(lifestyle.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("areas"))
			{
				var counties = filters["areas"] != null ? filters["areas"].ToString() : null;
				if (!string.IsNullOrEmpty(counties))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetCountiesFilter(counties.Split(';')
										.Select(l => l.Trim()).ToArray());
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

			if (priceMin > 0 || priceMax > 0 && !priceMax.Equals(RangeFilterMaxValue))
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

			if (sqFeetMin > 0 || sqFeetMax > 0 && !sqFeetMax.Equals(RangeFilterMaxValue))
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
						.Select(filter => (CustomFilter) Convert.ToInt32(filter));
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetCustomFiltersFilter(customFilters);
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
				var idAgents = filters["agent"] != null ? filters["agent"].ToString() : null;
				if (!string.IsNullOrEmpty(idAgents))
				{
					queryContainer = queryContainer && (filters.ContainsKey("sharedListings") && filters["sharedListings"] is bool && (bool)filters["sharedListings"]
						                 ? _listingSearchFilterProvider.GetIdAgentsSharedFilter(idAgents.Split(','))
						                 : _listingSearchFilterProvider.GetIdAgentsFilter(idAgents.Split(',')));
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
						queryContainer = queryContainer &&
										_listingSearchFilterProvider.GetAccountsHierarchyFilter(accountsHierarchy);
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

					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetKeywordFilter(keyword, searchInterface);
				}
			}

			if (filters.ContainsKey("searchbyaddressterm"))
			{
				var searchByAddressTerm = filters["searchbyaddressterm"] != null ? filters["searchbyaddressterm"].ToString() : null;
				if (!string.IsNullOrEmpty(searchByAddressTerm))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetKeywordFilter(searchByAddressTerm, "address");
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
				if (!string.IsNullOrEmpty(loadedDaysAgo) && int.TryParse(loadedDaysAgo, out daysAgoLoaded) &&
					daysAgoLoaded > 0)
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetLoadedDaysAgoFilter(daysAgoLoaded);
				}
			}

			if (filters.ContainsKey("marketstatus"))
			{
				var marketStatuses = filters["marketstatus"] != null ? filters["marketstatus"].ToString() : null;
				if (!string.IsNullOrEmpty(marketStatuses))
				{
					queryContainer = queryContainer &&
									_listingSearchFilterProvider.GetMarketStatusesFilter(marketStatuses.Split(';')
										.Select(l => l.Trim()).ToArray());
				}
			}

			return await GetListingsAsync(queryContainer, fields, elasticSearchType, recordsFrom, size, orderBy, orderAscending, excludeFields);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetESRecordsByIdsAsync(string accountHierarchy,
			string[] ids, string[] fields, ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || ids == null || ids.Length == 0)
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdListingArrayFilter(ids);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] {accountHierarchy});

			return await GetListingsAsync(queryContainer, fields, elasticSearchType);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy,
			string[] channels, string idMLS, string zip, string[] fields)
		{
			if (string.IsNullOrEmpty(idMLS) || string.IsNullOrEmpty(zip))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdMLSFilter(idMLS) &&
								_listingSearchFilterProvider.GetZipFilter(zip);

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] {accountHierarchy});

			queryContainer = queryContainer && _listingSearchFilterProvider.GetChannelsFilter(channels);

			return await GetListingsAsync(queryContainer, fields, ElasticSearchType.Listings);
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetRecordByIdAgentAsync(string accountHierarchy,
			string idAgent, string[] fields, ElasticSearchType elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(ElasticSearchType), elasticSearchType) || string.IsNullOrEmpty(idAgent))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdAgentsFilter(new [] {idAgent});

			if (!string.IsNullOrEmpty(accountHierarchy))
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetAccountsHierarchyFilter(new[] {accountHierarchy});

			return await GetListingsAsync(queryContainer, fields, elasticSearchType);
		}

		public async Task<IEnumerable<ListingAgentInfo>> GetAgentContactInfoAsync(string idAgents)
		{
			return await QueryAsync<ListingAgentInfo>("usp_Utility_GetAgentContactInfo", new {IdAgent = idAgents});
		}

		public async Task<ListingExtraDataInfo> GetListingExtraInfoAsync(string accountHierarchy, string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingExtraDataInfo>("usp_Listing_GetExtraInfo", new
			{
				AccountHierarchy = accountHierarchy, 
				IdListing = idListing
			});
		}

		public async Task<ListingDataInfo> GetListingInfoAsync(string accountHierarchy, string idListing)
		{
			return await QueryFirstOrDefaultAsync<ListingDataInfo>("usp_EnhanceListing_GetListingInfo", new
			{
				AccountHierarchy = accountHierarchy, 
				IdListing = idListing
			});
		}

		public async Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(string accountHierarchy,
			string idListing)
		{
			return await QueryAsync<ListingDataMultimediaInfo>("usp_EnhanceListing_GetMultimedia", new
			{
				AccountHierarchy = accountHierarchy, 
				IdListing = idListing
			});
		}

		public async Task<ListingESInfo> GetRandomListingAsync(string accountHierarchy)
		{
			if (string.IsNullOrEmpty(accountHierarchy))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetRandomRecordFilter(accountHierarchy);
			var results = await GetListingsAsync(queryContainer, new[] {"account"}, ElasticSearchType.Listings, 0, 1);
			return results.Item2 > 0 ? results.Item1.FirstOrDefault() : new ListingESInfo();
		}

		public async Task<RecordDataInfo> GetRecordsByIdsAsync(string idRecord)
		{
			return await QueryFirstOrDefaultAsync<RecordDataInfo>("usp_CRM_GetRecordDataById",
				new { IdRecord = idRecord });
		}

		private async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetListingsAsync(
			QueryContainer queryContainer,
			string[] fields,
			ElasticSearchType elasticSearchType,
			int recordsFrom = 0,
			int size = 500,
			string orderBy = null,
			bool orderAscending = false,
			bool excludeFields = false)
		{
			var searchDescriptor = new SearchDescriptor<ListingESInfo>().From(recordsFrom).Size(size).TrackTotalHits();

			searchDescriptor = searchDescriptor.Query(query => queryContainer);

			if (fields != null && fields.Length > 0)
			{
				searchDescriptor = excludeFields
					? searchDescriptor.Source(s => s.Excludes(i => i.Fields(fields)))
					: searchDescriptor.Source(s => s.Includes(i => i.Fields(fields)));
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
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

				var listingsWithIds = result.Hits.Select(l =>
				{
					l.Source.Id = l.Id;
					return l.Source;
				});

				return new Tuple<IEnumerable<ListingESInfo>, int>(listingsWithIds, (int) result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);				
			}
		}

		private QueryContainer SetAccountHierarchyIdClientFilter(IEnumerable<string> accountHierarchyList, IEnumerable<int> idClients,
			ListingsQueryType listingsQueryType)
		{
			var queryContainer = new QueryContainer();

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchy ||
				listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient)
				queryContainer = queryContainer &&
								_listingSearchFilterProvider.GetAccountsHierarchyFilter(accountHierarchyList.ToArray());

			if (listingsQueryType == ListingsQueryType.UseAccountHierarchyAndIdClient ||
				listingsQueryType == ListingsQueryType.UseIdClient)
				queryContainer = queryContainer && _listingSearchFilterProvider.GetIdClientsFilter(idClients.ToArray());

			return queryContainer;
		}
	}
>>>>>>> b638da967e7ca5588abe28199f673514e10c8d44
}