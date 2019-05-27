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

		public async Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetFilteredListingsAsync(int idWebsite, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo)
		{
			return await GetEndecaFilteredListingsAsync(idWebsite, minPrice, maxPrice, bedrooms, bathrooms, refinements, attributes, recordsFrom, recordsTo);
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

		public async Task<Tuple<IEnumerable<ListingESInfo>, int>> GetFilteredListingsAsync(
														int idAccountGroup,
														int idWebsite,
														int idAccount,
														string idAgent,
														Dictionary<string, object> fields,
														int recordsFrom,
														int? size,
														string orderBy,
														bool orderAscending)
		{
			try
			{
				var queryContainer = _listingSearchFilterProvider.GetAccountFilter(idAccountGroup, idWebsite, idAccount);
				//queryContainer = queryContainer && _listingSearchFilterProvider.GetIdAgentFilter(idAgent);
				//queryContainer = queryContainer && _listingSearchFilterProvider.GetShowOnlyBrokersFilter(fields["idBrokerPartial"].ToString());
				queryContainer = queryContainer && _listingSearchFilterProvider.GetRecordTypeFilter(fields["type"].ToString());
				queryContainer = queryContainer && _listingSearchFilterProvider.GetIdWebArrayFilter(Array.ConvertAll((object[])fields["ids"], Convert.ToString));


				var searchDescriptor = new SearchDescriptor<ListingESInfo>().From(recordsFrom).Size(size.HasValue ? size : 15).Query(query => queryContainer);

				var elasticClient = GetElasticClient(Entities.Enums.ElasticSearchType.Listings);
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
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
