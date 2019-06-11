using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Listings.Search;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using LeadCore.Utilities.EndecaSort;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	class ListingsDAL : BaseDataAccessLayer, IListingsDAL
	{
		private IListingSearchFilterProvider _listingSearchFilterProvider;

		public ListingsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IListingSearchFilterProvider listingSearchFilterProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchConfigurationProvider)
		{
			_listingSearchFilterProvider = listingSearchFilterProvider;
		}

		public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate)
		{
			await ExecuteAsync("usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate", new { IdListing = idListing, IdEmailTemplate = idEmailTemplate });
		}

		public async Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idContact, int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<AccountSummaryInfo>("usp_CRM_GetListingsSummary", new { Email = email, IdContact = idContact, IdWebsite = idWebsite });
		}

		public async Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetMatchedListingsAsync(int idWebsite, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo)
		{
			return await GetEndecaFilteredListingsAsync(idWebsite, minPrice, maxPrice, bedrooms, bathrooms, refinements, attributes, recordsFrom, recordsTo, new[] { new EndecaStratifySort("IdAgents") });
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

		public async Task<IEnumerable<Dictionary<string, string>>> GetListingsByIdsAsync(int idWebsite, IEnumerable<string> ids)
		{
			return await GetEndecaRecordsAsync(idWebsite, ids, null, PipelineType.ActiveListings);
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

		public async Task<ListingESInfo> GetListingByIdMLSAsync(int idAccountGroup, int idWebsite, string idMLS, int elasticSearchType)
		{
			if (!Enum.IsDefined(typeof(Entities.Enums.ElasticSearchType), elasticSearchType))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdClientFilter(idAccountGroup, idWebsite) && _listingSearchFilterProvider.GetIdMLSFilter(idMLS);


			var searchDescriptor = new SearchDescriptor<ListingESInfo>().From(0).Size(1)
										.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.Account,

													f => f.Addresses[0].City,
													f => f.Addresses[0].Country,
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
									)
			.Query(query => queryContainer);

			var elasticClient = GetElasticClient((Entities.Enums.ElasticSearchType)elasticSearchType);
			try
			{
				var result = await elasticClient.SearchAsync<ListingESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return result.Documents.Count() > 0 ? result.Documents.First() : null;
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetFilteredListingsAsync(
														int idAccountGroup,
														int idWebsite,
														Dictionary<string, object> filters,
														int recordsFrom,
														int size,
														string orderBy,
														bool orderAscending,
														int elasticSearchType)
		{


			//fields.Add("lotAcreageValue", 0.25);
			//fields.Add("lotAcreageOperation", NumericRangeOperations.GreaterThanOrEquals);
			//fields.Add("customFilters", new[] { 1, 2, 3, 4 });

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetLotAcreageFilter((double)fields["lotAcreageValue"], fields["lotAcreageOperation"].ToString());

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetPetPoliciesFilter(new[] { "No Pets" });

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetPropertyTypesFilter(new[] { "Single Family Home" });

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetCountiesFilter(new[] { "Fulton County", "Dekalb County" });

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetLocationsFilter(new[] { "United States", "Georgia, USA", "Atlanta, GA, USA", "Midtown, Atlanta, GA, USA", "Dekalb County, GA, USA", "30342, Atlanta, GA, USA" });

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetPriceFilter(100, 5000000);

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetSqFeetFilter(100, 5000000);

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetBedsFilter(2);

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetBathsFilter(2);

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetKeywordFilter("Monroe NE Drive", "keyword");

			//var customFiltersInt = Array.ConvertAll((int[])fields["customFilters"], Convert.ToInt32);
			//var customFilters = customFiltersInt.Where(val => Enum.IsDefined(typeof(CustomFilter), val)).Select(filter => (CustomFilter)filter);
			//queryContainer = queryContainer && _listingSearchFilterProvider.GetCustomFiltersFilter(customFilters);

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetLoadedDaysAgoFilter(12);

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetIdMLSFilter("40864022");

			//queryContainer = queryContainer && _listingSearchFilterProvider.GetStreetFilter("1876 Countrywood Court");



			if (!Enum.IsDefined(typeof(Entities.Enums.ElasticSearchType), elasticSearchType))
			{
				return null;
			}

			var queryContainer = _listingSearchFilterProvider.GetIdClientFilter(idAccountGroup, idWebsite);

			if (filters.ContainsKey("idbrokerpartial"))
			{
				queryContainer = queryContainer && _listingSearchFilterProvider.GetShowOnlyBrokersFilter(filters["idbrokerpartial"].ToString());
			}

			if (filters.ContainsKey("agent"))
			{
				var idAgent = filters["agent"].ToString();
				if (!string.IsNullOrEmpty(idAgent))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetIdAgentFilter(idAgent);
				}
			}

			if (filters.ContainsKey("type"))
			{
				var type = filters["type"].ToString();
				if (!string.IsNullOrEmpty(type))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetChannelFilter(type);
				}
			}

			if (filters.ContainsKey("idlistings"))
			{
				var idListings = filters["idlistings"].ToString();
				if (!string.IsNullOrEmpty(idListings))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetIdWebArrayFilter(idListings.Split(',').Select(l => l.Trim()).ToArray());
				}
			}

			if (filters.ContainsKey("openhouse"))
			{
				var oh = filters["openhouse"].ToString();
				if (!string.IsNullOrEmpty(oh))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetStatusFlagsFilter(new[] { StatusFlagKeys.OpenHouse });
				}
			}

			if (filters.ContainsKey("datasourcetype"))
			{
				var dst = filters["datasourcetype"].ToString();
				if (!string.IsNullOrEmpty(dst))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetDataSourceTypeFilter(dst);
				}
			}

			if (filters.ContainsKey("parking"))
			{
				var parking = filters["parking"].ToString();
				if (!string.IsNullOrEmpty(parking))
				{
					queryContainer = queryContainer && _listingSearchFilterProvider.GetParkingTypesFilter(parking.Split(',').Select(l => l.Trim()).ToArray());
				}
			}




			var searchDescriptor = new SearchDescriptor<ListingESInfo>().From(recordsFrom).Size(size)
										.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.Account,

													f => f.Addresses[0].City,
													f => f.Addresses[0].Country,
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
									)
			.Query(query => queryContainer);

			var elasticClient = GetElasticClient((Entities.Enums.ElasticSearchType)elasticSearchType);
			try
			{
				var result = await elasticClient.SearchAsync<ListingESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return new Tuple<IEnumerable<ListingESInfo>, int>(result.Documents, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
