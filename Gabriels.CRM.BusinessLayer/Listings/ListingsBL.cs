using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.Listings.Getters;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Configuration;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	public class ListingsBL : BaseBL, IListingsBL
	{
		private readonly IListingsDAL _listingsDAL;
		private readonly IListingEnhancementDAL _listingEnhancementDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationBL _configurationBL;
		private readonly IListingESByListingESInfoGetter _listingESByListingESInfoGetter;

		public ListingsBL(IListingsDAL listingsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL, IListingESByListingESInfoGetter listingESByListingESInfoGetter, IListingEnhancementDAL listingEnhancementDAL)
		{
			_listingsDAL = listingsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;			
			_configurationBL = configurationBL;
			_listingESByListingESInfoGetter = listingESByListingESInfoGetter;
			_listingEnhancementDAL = listingEnhancementDAL;
		}

		public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate)
		{
			await _listingsDAL.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(idListing, idEmailTemplate);
		}

		public async Task<AccountSummary> GetAccountSummaryAsync(string email, int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingsInfo = await _listingsDAL.GetListingsSummaryAsync(email, idContact, user.Website.IdWebsite);
			var listings = Mapper.Map<AccountSummary>(listingsInfo);
			if (listings != null)
			{
				listings.MostRecentLogin = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listings.MostRecentLogin, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
			}

			return listings;
		}

		public async Task<MarketPulseData> GetMarketPulseDataAsync(string addrZip)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var marketPulseDataInfo = await _listingsDAL.GetMarketPulseDataAsync(addrZip, user.Website.IdWebsite, user.CurrentContext.IdAppUserContext);

			var marketPulseData = Mapper.Map<MarketPulseData>(marketPulseDataInfo);

			return marketPulseData;
		}

		public async Task<int> CreatePocketListingAsync(PocketListing pocketListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var pocketListingInfo = Mapper.Map<PocketListingInfo>(pocketListing);
			
			var result = await _listingsDAL.CreatePocketListingAsync(user.CurrentContext.IdAppUserContext, pocketListingInfo);
			return result;
		}

		public async Task<bool> UpdatePocketListingAsync(PocketListing pocketListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var pocketListingInfo = Mapper.Map<PocketListingInfo>(pocketListing);
			var result = await _listingsDAL.UpdatePocketListingAsync(user.CurrentContext.IdAppUserContext, pocketListingInfo) > 0;

			return result;
		}

		public async Task<bool> DeletePocketListingAsync(int idPocketListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.DeletePocketListingAsync(user.CurrentContext.IdAppUserContext, idPocketListing) > 0;
		}

		public async Task<Tuple<List<PocketListing>, int>> GetPocketListingsAsync(int recordsFrom, int recordsTo,
			string showActive, string searchTerm, string orderBy, bool orderAscending)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _listingsDAL.GetPocketListingsAsync(user.CurrentContext.IdAppUserContext,
				recordsFrom, recordsTo, showActive, searchTerm, orderBy, orderAscending);

			// we should map it and we should not call multimedia to set photos
			var pocketListings = new List<PocketListing>();
			if (result != null && result.Item1.Any())
			{
				pocketListings = (List<PocketListing>)Mapper.Map<IEnumerable<PocketListing>>(result.Item1);
			}

			return new Tuple<List<PocketListing>, int>(pocketListings, result?.Item2 ?? 0);
		}

		public async Task<PocketListing> GetPocketListingByIdAsync(int idListing, int idAppUserContext = -1)
		{
			if (idAppUserContext < 0)
				idAppUserContext = _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext;

			var result = await _listingsDAL.GetPocketListingByIdAsync(idAppUserContext, idListing);

			var listing = new PocketListing();
			if (result != null)
			{
				listing = Mapper.Map<PocketListing>(result);
			}
			return listing;
		}

		public async Task<int> AddRemoveListingForCrossMarketingAsync(string idListing, bool isSharedGlobally, IEnumerable<IntValue> idAppUsers, string notificationData)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var idAppUsersInfo = Mapper.Map<IEnumerable<IntValueInfo>>(idAppUsers);

			var result = await _listingsDAL.AddRemoveListingForCrossMarketingAsync(user.CurrentContext.IdAppUserContext, idListing, isSharedGlobally, idAppUsersInfo, notificationData);

			return result;
		}

		public async Task<CrossMarketingListingShareOption> GetListingForCrossMarketingAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var listingInfos = (await _listingsDAL.GetListingForCrossMarketingAsync(user.CurrentContext.IdAppUserContext, idListing)).ToList();

			var crossMarketingListingShareOption = new CrossMarketingListingShareOption
			{
				IsSharedGlobally = listingInfos.Select(l => l.IsSharedGlobally).FirstOrDefault(),
				Users = Mapper.Map<List<CrossMarketingListingShareUser>>(listingInfos.Select(l => l.Users.FirstOrDefault()))
			};

			return crossMarketingListingShareOption;
		}

		public async Task<bool> CheckIfCrossMarketingIsAvailableForListingAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.CheckIfCrossMarketingIsAvailableForListingAsync(user.CurrentContext.IdAppUserContext, idListing);
		}

		public async Task<bool> CheckIfCrossMarketingListingIsSharedAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.CheckIfCrossMarketingListingIsSharedAsync(user.CurrentContext.IdAppUserContext, idListing);
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetCrossMarketingListingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingIds = Mapper.Map<IEnumerable<CrossMarketingListing>>(await _listingsDAL.GetCrossMarketingListingsAsync(user.CurrentContext.IdAppUserContext)).Select(l => l.IdListing);

			var filters = new Dictionary<string, object>
			{
				{"idlistings", string.Join(",", listingIds)},
				{
					"channel", MetaTypeValue.Sales + "," +
					           ((user.CurrentContext.IdAccountGroup == 526 ||
								user.CurrentContext.IdAccountGroup == 10 ||
                                user.CurrentContext.IdAccountGroup == 170)
						           ? MetaTypeValue.VacationRentals
						           : MetaTypeValue.Rentals)
				}
			};


			var listingESInfoList = await _listingsDAL.GetFilteredListingsAsync(
				user.CurrentContext.ContextAccounts.Select(c => c.AccountHierarchy),
				_configurationBL.GetIdClientsForListings(),
				user.ListingsQueryAccountFilterType, filters
				, null,
				ElasticSearchType.Listings, 0, 100);

			var listingESArr = new ListingES[] { };
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				var usePriceLocal = _configurationBL.IsConfigurationFeatureEnabled("enableLocalCurrency");

				listingESArr = await Task.WhenAll(listingESInfoList.Item1.ToList().ConvertAll(async item =>
					await _listingESByListingESInfoGetter.GetListingES(item, usePriceLocal)));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList?.Item2 ?? 0);
		}

		public async Task<int> UpdateCrossMarketingEBlastDateAsync(string idListing, DateTime? date)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.UpdateCrossMarketingEBlastDateAsync(user.CurrentContext.IdAppUserContext, idListing, date);
		}

		public async Task<int> AddRemoveListingForDailyQuickLookAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _listingsDAL.AddRemoveListingForDailyQuickLookAsync(user.CurrentContext.IdAppUserContext, idListing);

			return result;
		}
		public async Task<IEnumerable<ListingDailyQuickLookConfig>> GetListingsDailyQuickLookConfigAsync(IEnumerable<string> idListings)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			idListings = idListings ?? new List<string>();

			var ids = idListings.ToList().ConvertAll(idListing => new StringValueInfo { Value = idListing });

			var result = await _listingsDAL.GetListingsDailyQuickLookConfigAsync(user.CurrentContext.IdAppUserContext, ids);

			return Mapper.Map<IEnumerable<ListingDailyQuickLookConfig>>(result);
		}

		public async Task<IEnumerable<string>> GetDailyQuickLookListingsByRegionAsync(string region)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _listingsDAL.GetDailyQuickLookListingsByRegionAsync(user.CurrentContext.IdAppUserContext, region);

			return result;
		}

		public async Task<ListingImpressionsReportData> GetListingImpressionsReportDataAsync(string idListing, int mode,
			DateTime? startDate, DateTime? endDate)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var shortIdListing = idListing.Split(new[] { "-l-" }, StringSplitOptions.None)[1];
			var idAccountListing = Convert.ToInt32(
				shortIdListing.Split(new[] { "-" }, StringSplitOptions.None)[0]);

			var listingImpressionsReportDataItems = await _listingsDAL.GetListingImpressionsReportDataAsync(
				user.CurrentContext.IdAppUserContext,
				user.CurrentContext.IdAccountGroup, idAccountListing, shortIdListing, mode, startDate, endDate);

			var listingImpressions = listingImpressionsReportDataItems.Item1.OrderBy(
				rec => Convert.ToDateTime(rec.ReportDate)).ToList();

			var resultPageViewsTotalSum = listingImpressions.Sum(record => record.ResultPageViews);
			var detailsPageViewsTotalSum = listingImpressions.Sum(record => record.DetailsPageViews);
			var allClickThroughs = listingImpressions.Sum(record => record.ClickThroughs);
			var allClickThroughsTotal = Math.Round(resultPageViewsTotalSum != 0
					? (allClickThroughs * 100.0) / resultPageViewsTotalSum
					: 0, 2);

			var overAllCounts = new Impressions {
				ResultPageImpressionsTotal = $"{resultPageViewsTotalSum:n0}",
				DetailPageImpressionsTotal = $"{detailsPageViewsTotalSum:n0}",
				ClickThroughsTotal = allClickThroughsTotal,
				ClickThroughsImpressionsTotal = $"{allClickThroughsTotal:0.00}"
			};

			var listingImpressionsByWebsites = listingImpressions
				.GroupBy(l => l.WebsiteName)
				.Select(lg => new
				{
					ResultPageTotal = lg.Sum(r => r.ResultPageViews),
					DetailPageTotal = lg.Sum(r => r.DetailsPageViews),
					ClickThroughsTotal = lg.Sum(r => r.ClickThroughs),
					WebsiteName = lg.Select(r => r.WebsiteName).FirstOrDefault()
				})
				.ToArray();

			var websiteLevelCounts = new List<KeyValuePair<string, Impressions>>();
			foreach (var impressionsData in listingImpressionsByWebsites)
			{
				var clickThroughsTotal = Math.Round(impressionsData.ResultPageTotal != 0
					? (impressionsData.ClickThroughsTotal * 100.0) / impressionsData.ResultPageTotal
					: 0, 2);

				var impressions = new Impressions
				{
					ResultPageImpressionsTotal = $"{impressionsData.ResultPageTotal:n0}",
					DetailPageImpressionsTotal = $"{impressionsData.DetailPageTotal:n0}",
					ClickThroughsImpressionsTotal = $"{clickThroughsTotal:0.00}",
					ClickThroughsTotal = clickThroughsTotal
				};

				websiteLevelCounts.Add(new KeyValuePair<string, Impressions>(impressionsData.WebsiteName, impressions));
			}

			var listingImpressionsByDate = listingImpressions
				.GroupBy(li => li.ReportDate)
				.Select(lg => new
				{
					ResultPageTotal = lg.Sum(r => r.ResultPageViews),
					DetailPageTotal = lg.Sum(r => r.DetailsPageViews),
					ClickThroughsTotal = lg.Sum(r => r.ClickThroughs),
					SitesResultPageImpressions = lg.Select(info => new KeyValuePair<Website, int>(
						new Website(info.IdWebsite, info.WebsiteUrl, info.WebsiteName),
						info.ResultPageViews)).ToArray(),
					SitesDetailPageImpressions = lg.Select(info => new KeyValuePair<Website, int>(
						new Website(info.IdWebsite, info.WebsiteUrl, info.WebsiteName),
						info.DetailsPageViews)).ToArray(),
					SitesClickTroughs = lg.Select(info => new KeyValuePair<Website, double>(
						new Website(info.IdWebsite, info.WebsiteUrl, info.WebsiteName),
						Math.Round(info.ResultPageViews != 0
							? (info.ClickThroughs * 100.0) / info.ResultPageViews
							: 0, 2))).ToArray(),
					Date = lg.Select(r => r.ReportDate).FirstOrDefault()
				}).ToArray();

			var impressionsList = new List<Impressions>();
			for (var i = 0; i < listingImpressionsByDate.Length; i++)
			{
				var impressionsData = listingImpressionsByDate[i];
				var prevImpressionsData = listingImpressionsByDate[(i == 0) ? i : (i - 1)];

				var clickThroughsTotal = Math.Round(impressionsData.ResultPageTotal != 0
					? (impressionsData.ClickThroughsTotal * 100.0) / impressionsData.ResultPageTotal
					: 0, 2);

				var impressions = new Impressions
				{
					ResultPageImpressionsTotal = $"{impressionsData.ResultPageTotal:n0}",
					DetailPageImpressionsTotal = $"{impressionsData.DetailPageTotal:n0}",
					ClickThroughsImpressionsTotal = $"{clickThroughsTotal:0.00}",
					ClickThroughsTotal = clickThroughsTotal,
					ResultPageImpTotalRate = prevImpressionsData.ResultPageTotal != 0
						? Math.Round((impressionsData.ResultPageTotal - prevImpressionsData.ResultPageTotal) * 100.0 /
									prevImpressionsData.ResultPageTotal, 2)
						: 100.0,
					DetailPageImpTotalRate = prevImpressionsData.DetailPageTotal != 0
						? Math.Round((impressionsData.DetailPageTotal - prevImpressionsData.DetailPageTotal) * 100.0 /
									prevImpressionsData.DetailPageTotal, 2)
						: 100.0,
					ClickThroughsTotalRate = Math.Round(
						(double)(impressionsData.ClickThroughsTotal - prevImpressionsData.ClickThroughsTotal), 2),
					SitesResultPageImpressions = impressionsData.SitesResultPageImpressions,
					SitesDetailPageImpressions = impressionsData.SitesDetailPageImpressions,
					SitesClickTroughs = impressionsData.SitesClickTroughs,
					Date = impressionsData.Date
				};
				impressionsList.Add(impressions);
			}

			var listingImpressionsReportData = new ListingImpressionsReportData
			{
				ReportDates = listingImpressions.Select(r => r.ReportDate).Distinct(),
				Sites = listingImpressions.Select(li => Convert.ToString(li.WebsiteName)).Distinct(),
				LeadData = Mapper.Map<IEnumerable<ListingLead>>(listingImpressionsReportDataItems.Item2),
				Impressions = impressionsList,
				OverAllCounts = overAllCounts,
				WebsiteLevelCounts = websiteLevelCounts
			};

			return listingImpressionsReportData;
		}

		public async Task<string> GetRegionalCorporateAddressAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.GetRegionalCorporateAddressAsync(user.CurrentContext.IdAppUserContext);
		}

		public async Task<ListingES> GetListingByIdMLSAsync(string idMLS, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingESInfoList = await _listingsDAL.GetListingByIdMLSAsync(
				user.WebsiteAccountHierarchy, _configurationBL.GetIdClientsForListings(),
				user.ListingsQueryAccountFilterType, idMLS, elasticSearchType);

			return listingESInfoList.Item2 > 0 && listingESInfoList.Item1 != null
				? await _listingESByListingESInfoGetter.GetListingES(listingESInfoList.Item1)
				: null;
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetFilteredListingsAsync(
			Dictionary<string, object> filters,
			ListingFilterType filterType = ListingFilterType.All,
			ElasticSearchType elasticSearchType = ElasticSearchType.Listings,
			string[] fields = null,
			bool excludeFields = false,
			ListingsQueryContext queryContext = null)
		{

			// If caller didn't supply context, build it from the ambient logged-in user.
			// This preserves the existing behavior for every current caller.
			queryContext = queryContext ?? ListingsQueryContextBuilder.FromApplicationUser(_applicationUserProvider.GetApplicationUser());

			var accountHierarchyList = new List<string> { queryContext.WebsiteAccountHierarchy };
			var listingsQueryAccountFilterType = queryContext.ListingsQueryAccountFilterType;
			var channel = filters.TryGetValue("channel", out var filterChannel) ? filterChannel.ToString() : MetaTypeValue.Sales;

			if (filters.ContainsKey("datasourcetype") && filters["datasourcetype"] != null && filters["datasourcetype"].ToString().ToLower() == "my listings")
			{
				filterType = ListingFilterType.AgentListings;
				filters["datasourcetype"] = null;
			}

			var showCompanyListingsOnly = filterType == ListingFilterType.CompanyListings;

			var idAgents = filters.ContainsKey("agent") && filters["agent"] != null ? filters["agent"].ToString() : null;

			if (filterType == ListingFilterType.AgentListings || filterType == ListingFilterType.AgentSoldListings)
			{
				accountHierarchyList = queryContext.ContextAccountHierarchies.ToList();
				showCompanyListingsOnly = !queryContext.IsAgent;
				if (_configurationBL.IsConfigurationFeatureEnabled("enableOnlyBrokerListings"))
				{
					filters.Remove("onlybrokerlistings");
					filters.Add("onlybrokerlistings", true);
				}

				listingsQueryAccountFilterType = queryContext.PrivateListingsQueryAccountFilterType;
				if (queryContext.IsAgent && string.IsNullOrEmpty(idAgents))
				{
					idAgents = filters.ContainsKey("idagentsfromteam") && !string.IsNullOrEmpty(filters["idagentsfromteam"].ToString())
						? filters["idagentsfromteam"].ToString()
						: $"{queryContext.ClientIdWebsite}-a-{queryContext.IdAgent}";
				}
			}

			if (filters.ContainsKey("channel") && filters["channel"] != null && !string.IsNullOrEmpty(filters["channel"].ToString()))
			{
				if (filters["channel"].ToString().Equals("all", StringComparison.OrdinalIgnoreCase))
				{
					filters.Remove("channel");
				}
			}
			else
			{
				if (filters.ContainsKey("channel"))
				{
					filters.Remove("channel");
				}

				if (filterType == ListingFilterType.AgentSoldListings)
				{
					filters.Add("channel", MetaTypeValue.Sold + "," + MetaTypeValue.Rented);
					channel = MetaTypeValue.Sold + "," + MetaTypeValue.Rented;
				}
				else
				{
					filters.Add("channel", $"{MetaTypeValue.Sales}," +
					                       (new[] { 10, 170 }.Contains(queryContext.IdAccountGroup) && elasticSearchType == ElasticSearchType.Listings
						                       ? MetaTypeValue.VacationRentals
						                       : $"{MetaTypeValue.Rentals},{MetaTypeValue.VacationRentals}"));
				}
			}

			if (filterType == ListingFilterType.MlsListings)
			{
				filters.Remove("onlymlslistings");
				filters.Add("onlymlslistings", true);
			}

			if (filterType == ListingFilterType.CompanyListings && _configurationBL.IsConfigurationFeatureEnabled("enableRegionalClientsForCompanyListings"))
			{
				accountHierarchyList = new List<string> { queryContext.CorpWebsiteAccountHierarchy };
				listingsQueryAccountFilterType = ListingsQueryType.UseAccountHierarchyAndIdClient;
			}

			if (showCompanyListingsOnly)
			{
				filters.Remove("onlycompanylistings");
				filters.Add("onlycompanylistings", true);
			}

			if (!string.IsNullOrEmpty(idAgents))
			{
				filters.Remove("agent");
				filters.Add("agent", idAgents);
			}

			var maxRecords = 500;
			if (filters.TryGetValue("maxrecords", out var filterMaxRecords))
			{
				maxRecords = Convert.ToInt32(filterMaxRecords);
			}
			if (filters.TryGetValue("to", out var filterTo))
			{
				var count = Convert.ToInt32(filterTo);
				if (count > 0)
				{
					maxRecords = count;
				}
			}

			var from = 0;
			if (filters.TryGetValue("from", out var filterFrom))
			{
				from = Convert.ToInt32(filterFrom);
			}

			var orderBy = "DateNewSource";
			if (filters.TryGetValue("orderby", out var filterOrderBy))
			{
				orderBy = Convert.ToString(filterOrderBy);
			}

			var orderAscending = false;
			if (filters.TryGetValue("orderascending", out var filterOrderAscending))
			{
				orderAscending = Convert.ToBoolean(filterOrderAscending);
			}

			var includeAdditionalData = false;
			if (filters.ContainsKey("includeadditionaldata") && Convert.ToBoolean(filters["includeadditionaldata"]))
			{
				includeAdditionalData = true;
				filters.Remove("includeadditionaldata");
			}

			var listingESInfoList = await _listingsDAL.GetFilteredListingsAsync(accountHierarchyList,
				_configurationBL.GetIdClientsForListings(), listingsQueryAccountFilterType, filters, fields,
				elasticSearchType, from, maxRecords - from, orderBy, orderAscending, excludeFields);

			var listingESArr = new ListingES[] { };
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				var usePriceLocal = _configurationBL.IsConfigurationFeatureEnabled("enableLocalCurrency");
				listingESArr = await Task.WhenAll(listingESInfoList.Item1.ToList().ConvertAll(async item =>
					await _listingESByListingESInfoGetter.GetListingES(item, usePriceLocal)));
			}

			if (includeAdditionalData)
			{
				var idListings = listingESArr.Select(i => new StringValue { Value = i.IdListing });
				var idListingsInfo = Mapper.Map<IEnumerable<StringValueInfo>>(idListings);
				var ad = (await _listingsDAL.GetGetListingAdditionalDataAsync(queryContext.IdAppUserContext, channel, idListingsInfo)).ToList();

				if (ad?.Count > 0)
				{
					foreach (var i in listingESArr)
					{
						i.SeoURL = queryContext.WebsiteUrl + "/id/" + i.IdListing;
						var l = ad.FirstOrDefault(a => a.IdListing == i.IdListing);
						if (l == null)
						{
							continue;
						}

						i.SellerIdContact = l.SellerIdContact;
						i.SellerName = l.SellerName;
						i.IsPropertyWebsiteAvailable = l.IsPropertyWebsiteAvailable;
					}
				}
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList?.Item2 ?? 0);
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetESRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields = null, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var listingESInfoList = await _listingsDAL.GetESRecordsByIdsAsync(accountHierarchy, ids, fields, elasticSearchType);

			if (listingESInfoList == null || !listingESInfoList.Item1.Any())
				return new Tuple<IEnumerable<ListingES>, int>(new List<ListingES>(), 0);

			var listingESArr = await Task.WhenAll(listingESInfoList.Item1.ToList().ConvertAll(async item =>
					await _listingESByListingESInfoGetter.GetListingES(item, false, int.MaxValue)));

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy, string[] channels, string idMLS, string zip, string[] fields = null)
		{
			var listingESInfoList = await _listingsDAL.GetListingsByIdMLSAndZipAsync(accountHierarchy, channels, idMLS, zip, fields);

			var listingESArr = new ListingES[] { };
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				listingESArr = await Task.WhenAll(listingESInfoList.Item1.ToList().ConvertAll(async item =>
					await _listingESByListingESInfoGetter.GetListingES(item, false, int.MaxValue)));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList?.Item2 ?? 0);
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetRecordByIdAgentAsync(string accountHierarchy, string idAgent, string[] fields = null, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var listingESInfoList = await _listingsDAL.GetRecordByIdAgentAsync(accountHierarchy, idAgent, fields, elasticSearchType);

			var listingESArr = new ListingES[] { };
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				listingESArr = await Task.WhenAll(listingESInfoList.Item1.ToList().ConvertAll(async item =>
					await _listingESByListingESInfoGetter.GetListingES(item, false, int.MaxValue)));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList?.Item2 ?? 0);
		}

		public async Task<IEnumerable<ListingAgent>> GetAgentContactInfoAsync(IEnumerable<string> idAgents)
		{
			var idAgentsList = idAgents.ToList();
			var result = await _listingsDAL.GetAgentContactInfoAsync(string.Join(",", idAgentsList));

			return Mapper.Map<IEnumerable<ListingAgent>>(result).ToList().OrderBy(a => idAgentsList.IndexOf(a.AgentId));
		}

		public async Task<ListingExtraData> GetListingExtraInfoAsync(string accountHierarchy, string idListing)
		{
			var result = await _listingsDAL.GetListingExtraInfoAsync(accountHierarchy, idListing);

			return Mapper.Map<ListingExtraData>(result);
		}

		public async Task<ListingData> GetListingInfoAsync(string accountHierarchy, string idListing)
		{
			var result = await _listingsDAL.GetListingInfoAsync(accountHierarchy, idListing);

			return Mapper.Map<ListingData>(result);
		}

		public async Task<IEnumerable<ListingEnhancedMedia>> GetListingMultimediaAsync(string accountHierarchy, string idListing)
		{
			var result = await _listingsDAL.GetListingMultimediaAsync(accountHierarchy, idListing);

			return Mapper.Map<IEnumerable<ListingEnhancedMedia>>(result);
		}

		public async Task<ListingES> GetRandomListingAsync(string accountHierarchy)
		{
			var result = await _listingsDAL.GetRandomListingAsync(accountHierarchy);

			return Mapper.Map<ListingES>(result);
		}

		public async Task<IEnumerable<string>> GetListingIdAgentsSharedAsync(string idListing)
		{
			var listingESList = await GetESRecordsByIdsAsync(
				null, new[] { idListing }, new[] { "meta.idAgentsShared" });

			if (listingESList == null || !listingESList.Item1.ToList().Any())
			{
				return new List<string>();
			}

			var listing = listingESList.Item1.ToList().First();

			return listing.IdAgentsShared.Length > 0
				? listing.IdAgentsShared.Split('^').ToList()
				: new List<string>();
		}

		public async Task<bool> EnhanceListingAsync(string idListing, string ipAddress, IEnumerable<TypeMultimedia> multimedia, string commentsLong)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var idListingPart = idListing.Split(new[] { "-l-" }, StringSplitOptions.None);
			idListing = idListingPart.Length > 1
				? idListingPart[1]
				: idListing;

			var idAccountPart = idListing.Split(new[] {"-"}, StringSplitOptions.None);
			var idAccount = idAccountPart.Length > 1 && int.TryParse(idAccountPart[0], out var idAcc)
				? idAcc
				: user.CurrentContext.IdAccount;

			var multimediaInfo = Mapper.Map<IEnumerable<TypeMultimediaInfo>>(multimedia);

			var rowsAffected = await _listingEnhancementDAL.EnhanceListingAsync(idListing, ipAddress, multimediaInfo,
				commentsLong, idAccount, user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAppUser);

			return rowsAffected > -1;
		}

		public async Task<RecordData> GetRecordsByIdsAsync(string idRecord)
		{
			var result = await _listingsDAL.GetRecordsByIdsAsync(idRecord);
			return Mapper.Map<RecordData>(result);
		}

		public async Task<bool> CheckMLSIdExistsInESAsync(string idMLS, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return (await _listingsDAL.GetListingByIdMLSAsync(
				user.WebsiteAccountHierarchy, _configurationBL.GetIdClientsForListings(),
				ListingsQueryType.UseIdClient, idMLS, elasticSearchType, 0, 0))?.Item2 > 0;
		}

		public async Task<IEnumerable<ListingES>> GetExclusiveListingsFeedAsync()
		{
			var (exclusiveListings, _) = await GetFilteredListingsAsync(
				new Dictionary<string, object>
				{
					{ "maxrecords", 1000 }
				},
				ListingFilterType.AgentListings);

			var result = exclusiveListings.ToList();

			return result.Any() ? result : (IEnumerable<ListingES>)new List<ListingES>();
		}

		/// <summary>
		/// Returns the exclusive listings feed for the supplied query context.
		/// Use this overload when calling outside of an authenticated request
		/// (e.g., Windows services, batch jobs, integration tests).
		/// </summary>
		/// <param name="queryContext">The query context describing whose feed to fetch.</param>
		/// <returns>The exclusive listings.</returns>
		public async Task<IEnumerable<ListingES>> GetExclusiveListingsFeedAsync(ListingsQueryContext queryContext)
		{
			var (exclusiveListings, _) = await GetFilteredListingsAsync(
				new Dictionary<string, object>
				{
					{ "maxrecords", 1000 }
				},
			ListingFilterType.AgentListings,
				queryContext: queryContext);

			var result = exclusiveListings.ToList();
			return result.Any() ? result : (IEnumerable<ListingES>)new List<ListingES>();
		}

		/// <summary>
		/// The brokerage's top listings for the Media Carousel fallback.
		/// </summary>
		/// <remarks>
		/// Contract the sync relies on: returns AT MOST <paramref name="count"/> listings, all of
		/// them runnable — sales channel, image present — ordered by price descending. The caller
		/// activates everything returned without further filtering.
		/// Scoped to the brokerage (IdWebsite) carried by the context, not to the agent.
		/// </remarks>
		public Task<IEnumerable<ListingES>> GetFallbackBrokerListingsFeedAsync(ListingsQueryContext context, int count)
		{
			//TODO: implement - sales channel only, image present, ordered by price descending, at most `count` results. The caller activates everything returned as-is.
			return Task.FromResult<IEnumerable<ListingES>>(new List<ListingES>());
		}

		/// <summary>
		/// Until the real query exists, return an empty list rather than null - a null makes
		/// the caller's await throw, and the picker would fail rather than show nothing:
		/// </summary>
		public Task<IEnumerable<ListingES>> GetBrokerListingsFeedAsync()
		{
			//TODO: brokerage-scoped listings for the picker. See the contract above.
			return Task.FromResult<IEnumerable<ListingES>>(new List<ListingES>());
		}

		/// <summary>
		/// Until the real query exists, return an empty list rather than null - a null makes
		/// the caller's await throw, and the picker would fail rather than show nothing:
		/// </summary>
		public Task<IEnumerable<ListingES>> GetBrokerListingsFeedAsync(ListingsQueryContext context)
		{
			//TODO: brokerage-scoped listings for the picker. See the contract above.
			return Task.FromResult<IEnumerable<ListingES>>(new List<ListingES>());
		}
	}
}
