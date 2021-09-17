<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BusinessLayer.Listings.Getters;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Configuration;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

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

		public async Task<Entities.Listings.AccountSummary> GetAccountSummaryAsync(string email, int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingsInfo = await _listingsDAL.GetListingsSummaryAsync(email, idContact, user.Website.IdWebsite);
			var listings = Mapper.Map<Entities.Listings.AccountSummary>(listingsInfo);
			if (listings != null)
			{
				listings.MostRecentLogin = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listings.MostRecentLogin, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
			}

			return listings;
		}

		public async Task<Entities.Listings.MarketPulseData> GetMarketPulseDataAsync(string addrZip)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var marketPulseDataInfo = await _listingsDAL.GetMarketPulseDataAsync(addrZip, user.Website.IdWebsite, user.CurrentContext.IdAppUserContext);

			var marketPulseData = Mapper.Map<Entities.Listings.MarketPulseData>(marketPulseDataInfo);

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

			return new Tuple<List<PocketListing>, int>(pocketListings, result.Item2);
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

			var listingInfos = await _listingsDAL.GetListingForCrossMarketingAsync(user.CurrentContext.IdAppUserContext, idListing);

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
					           ((user.CurrentContext.IdAccountGroup == 526 || user.CurrentContext.IdAccountGroup == 10)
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

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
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

			List<StringValueInfo> ids = idListings.ToList().ConvertAll(idListing => new StringValueInfo { Value = idListing });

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

			var shortIdListing = idListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
			var idAccountListing = Convert.ToInt32(
				shortIdListing.Split(new string[] { "-" }, StringSplitOptions.None)[0]);

			var listingImpressionsReportDataItems = await _listingsDAL.GetlistingImpressionsReportDataAsync(
				user.CurrentContext.IdAppUserContext,
				user.CurrentContext.IdAccountGroup, idAccountListing, shortIdListing, mode, startDate, endDate);

			var listingImpressions = listingImpressionsReportDataItems.Item1.OrderBy(
				rec => Convert.ToDateTime(rec.ReportDate));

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
			for (var i = 0; i < listingImpressionsByWebsites.Length; i++)
			{
				var impressionsData = listingImpressionsByWebsites[i];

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

		public async Task<ListingES> GetListingByIdMLSAsync(string IdMLS, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingESInfo = await _listingsDAL.GetListingByIdMLSAsync(user.WebsiteAccountHierarchy, _configurationBL.GetIdClientsForListings(), user.ListingsQueryAccountFilterType, IdMLS, elasticSearchType);

			return listingESInfo == null ? null : await _listingESByListingESInfoGetter.GetListingES(listingESInfo);
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetFilteredListingsAsync(Dictionary<string, object> filters, ListingFilterType filterType = ListingFilterType.All, ElasticSearchType elasticSearchType = ElasticSearchType.Listings, string[] fields = null, bool excludeFields = false)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();

			var accountHierarchyList = new List<string> { currentUser.WebsiteAccountHierarchy };

			var listingsQueryAccountFilterType = currentUser.ListingsQueryAccountFilterType;

			var showCompanyListingsOnly = filterType == ListingFilterType.CompanyListings;

			var idAgents = filters.ContainsKey("agent") && filters["agent"] != null
				? filters["agent"].ToString()
				: null;

			if (filterType == ListingFilterType.AgentListings || filterType == ListingFilterType.AgentSoldListings)
			{
				accountHierarchyList = currentUser.CurrentContext.ContextAccounts.Select(c => c.AccountHierarchy).ToList();
				showCompanyListingsOnly = !currentUser.IsAgent;
				if (_configurationBL.IsConfigurationFeatureEnabled("enableOnlyBrokerListings"))
				{
					filters.Remove("onlybrokerlistings");
					filters.Add("onlybrokerlistings", true);
				}
				listingsQueryAccountFilterType = currentUser.PrivateListingsQueryAccountFilterType;
				if (currentUser.IsAgent && string.IsNullOrEmpty(idAgents))
				{
					idAgents = filters.ContainsKey("idagentsfromteam") && !string.IsNullOrEmpty(filters["idagentsfromteam"].ToString())
						? filters["idagentsfromteam"].ToString()
						: $"{currentUser.Website.ClientIdWebsite}-a-{currentUser.CurrentContext.IdAgent}";
				}
			}

			if (!filters.ContainsKey("channel") || filters["channel"] != null && string.IsNullOrEmpty(filters["channel"].ToString()))
			{
				if (filters.ContainsKey("channel"))
				{
					filters.Remove("channel");
				}

				if (filterType == ListingFilterType.AgentSoldListings)
				{
					filters.Add("channel", MetaTypeValue.Sold + "," + MetaTypeValue.Rented);
				}
				else
				{
					filters.Add("channel",
						MetaTypeValue.Sales + "," + ((currentUser.CurrentContext.IdAccountGroup == 526 || currentUser.CurrentContext.IdAccountGroup == 10) && elasticSearchType == ElasticSearchType.Listings
							? MetaTypeValue.VacationRentals
							: MetaTypeValue.Rentals));
				}
			}

			if (filterType == ListingFilterType.MlsListings)
			{
				filters.Remove("onlymlslistings");
				filters.Add("onlymlslistings", true);
			}

			if (filterType == ListingFilterType.CompanyListings &&
			    _configurationBL.IsConfigurationFeatureEnabled("enableRegionalClientsForCompanyListings"))
			{
				accountHierarchyList = new List<string> { currentUser.Website.CorpWebsiteAccountHierarchy };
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
			if (filters.ContainsKey("maxrecords"))
			{
				maxRecords = Convert.ToInt32(filters["maxrecords"]);
			}


			if (filters.ContainsKey("to"))
			{
				var count = Convert.ToInt32(filters["to"]);
				if (count > 0)
					maxRecords = count;
			}

			var from = 0;
			if (filters.ContainsKey("from"))
			{
				from = Convert.ToInt32(filters["from"]);
			}

			var orderBy = "DateNewSource";
			if (filters.ContainsKey("orderby"))
			{
				orderBy = Convert.ToString(filters["orderby"]);
			}

			var orderAscending = false;
			if (filters.ContainsKey("orderascending"))
			{
				orderAscending = Convert.ToBoolean(filters["orderascending"]);
			}

			var listingESInfoList = await _listingsDAL.GetFilteredListingsAsync(accountHierarchyList, _configurationBL.GetIdClientsForListings(), listingsQueryAccountFilterType, filters, fields, elasticSearchType, from, maxRecords - from, orderBy, orderAscending, excludeFields);

			var listingESArr = new ListingES[] { };
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				var usePriceLocal = _configurationBL.IsConfigurationFeatureEnabled("enableLocalCurrency");
				listingESArr = await Task.WhenAll(listingESInfoList.Item1.ToList().ConvertAll(async item =>
					await _listingESByListingESInfoGetter.GetListingES(item, usePriceLocal)));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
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

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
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

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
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
			var fields = new[] { "meta.idAgentsShared" };

			var idAgentsShared = new List<String>();

			var listingESList = await GetESRecordsByIdsAsync(null, new string[] { idListing }, fields, ElasticSearchType.Listings);

			if (listingESList != null && listingESList.Item1.ToList().Any())
			{
				var listing = listingESList.Item1.ToList().First();

				if (listing.IdAgentsShared.Length > 0)
				{
					idAgentsShared = listing.IdAgentsShared
						.Split('^')
						.ToList();
				}
			}
			return idAgentsShared;
		}

		public async Task<bool> EnhanceListingAsync(string idListing, string ipAddress, IEnumerable<TypeMultimedia> multimedia, string commentsLong)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var idListingPart = idListing.Split(new[] { "-l-" }, StringSplitOptions.None);
			idListing = idListingPart.Length > 1
				? idListingPart[1]
				: idListing;

			var idAccountPart = idListing.Split(new[] {"-"}, StringSplitOptions.None);
			var idAccount = idAccountPart.Length > 1 && int.TryParse(idAccountPart[0], out int idAcc)
				? idAcc
				: user.CurrentContext.IdAccount;

			var multimediaInfo = Mapper.Map<IEnumerable<TypeMultimediaInfo>>(multimedia);

			var rowsAffected = await _listingEnhancementDAL.EnhanceListingAsync(idListing, ipAddress, multimediaInfo, commentsLong, idAccount, user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAppUser);

			return (rowsAffected > -1);
		}

		public async Task<bool> AppendRecordLookupAsync(string idListing, string thumbnail, string channel, string title)
		{
			var rowsAffected = await _listingsDAL.AppendRecordLookupAsync(idListing, thumbnail, channel, title);

			return (rowsAffected > 0);
		}

		public async Task<string> GetListingRawDataByIdAsync(string idListing)
		{
			if (string.IsNullOrEmpty(idListing))
			{
				return "{\"Status\":false,\"Data\":null,\"Message\":\"Error\"}";
			}
			var user = _applicationUserProvider.GetApplicationUser();
			idListing = idListing.Split(new[] { "-l-" }, StringSplitOptions.None)[1].ToUpper();

			var listingRawData = await _listingsDAL.GetListingRawDataByIdAsync(idListing);

			if (listingRawData != null)
			{
				var date = _timeZoneBL.ConvertDateTimeToString(
							   _timeZoneBL.ConvertToLocalDateTime(listingRawData.DateAvailable, user.UTCOffsetMinutes),
							   "dddd, MMMM dd, yyyy")
						   ?? string.Empty;
				var xml = "<Data>" +
						  Convert.ToString(listingRawData.RawData) +
						  Convert.ToString(listingRawData.Sellers) +
						  "<DateAvailable>" + date + "</DateAvailable>" +
						  "</Data>";
				return Common.Utilities.HelperMethods.SerializeXmlNode(xml);
			}

			return "{\"Status\":false,\"Data\":null,\"Message\":\"Error\"}";
		}
		
		public async Task<RecordData> GetRecordsByIdsAsync(string idRecord)
		{
			var result = await _listingsDAL.GetRecordsByIdsAsync(idRecord);
			return Mapper.Map<RecordData>(result);
		}
	}
}
=======
﻿using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BusinessLayer.Listings.Getters;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	using Gabriels.CRM.Common.Entities.Enums;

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

		public async Task<Entities.Listings.AccountSummary> GetAccountSummaryAsync(string email, int idContact)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingsInfo = await _listingsDAL.GetListingsSummaryAsync(email, idContact, user.Website.IdWebsite);
			var listings = Mapper.Map<Entities.Listings.AccountSummary>(listingsInfo);
			if (listings != null)
			{
				listings.MostRecentLogin = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listings.MostRecentLogin, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
			}

			return listings;
		}

		public async Task<Entities.Listings.MarketPulseData> GetMarketPulseDataAsync(string addrZip)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var marketPulseDataInfo = await _listingsDAL.GetMarketPulseDataAsync(addrZip, user.Website.IdWebsite, user.CurrentContext.IdAppUserContext);

			var marketPulseData = Mapper.Map<Entities.Listings.MarketPulseData>(marketPulseDataInfo);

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

			return new Tuple<List<PocketListing>, int>(pocketListings, result.Item2);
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

		public async Task<IEnumerable<ListingExpenseCategory>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite)
		{
			var result = await _listingsDAL.GetListingExpenseCategoriesByIdWebsiteAsync(idWebsite);

			return Mapper.Map<IEnumerable<ListingExpenseCategory>>(result);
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

			var listingInfos = await _listingsDAL.GetListingForCrossMarketingAsync(user.CurrentContext.IdAppUserContext, idListing);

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
					           ((user.CurrentContext.IdAccountGroup == 526 || user.CurrentContext.IdAccountGroup == 10)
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

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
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

			List<StringValueInfo> ids = idListings.ToList().ConvertAll(idListing => new StringValueInfo { Value = idListing });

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

			var shortIdListing = idListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
			var idAccountListing = Convert.ToInt32(
				shortIdListing.Split(new string[] { "-" }, StringSplitOptions.None)[0]);

			var listingImpressionsReportDataItems = await _listingsDAL.GetlistingImpressionsReportDataAsync(
				user.CurrentContext.IdAppUserContext,
				user.CurrentContext.IdAccountGroup, idAccountListing, shortIdListing, mode, startDate, endDate);

			var listingImpressions = listingImpressionsReportDataItems.Item1.OrderBy(
				rec => Convert.ToDateTime(rec.ReportDate));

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
			for (var i = 0; i < listingImpressionsByWebsites.Length; i++)
			{
				var impressionsData = listingImpressionsByWebsites[i];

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

		public async Task<ListingES> GetListingByIdMLSAsync(string IdMLS, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingESInfo = await _listingsDAL.GetListingByIdMLSAsync(user.WebsiteAccountHierarchy, _configurationBL.GetIdClientsForListings(), user.ListingsQueryAccountFilterType, IdMLS, elasticSearchType);

			return listingESInfo == null ? null : await _listingESByListingESInfoGetter.GetListingES(listingESInfo);
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetFilteredListingsAsync(Dictionary<string, object> filters, ListingFilterType filterType = ListingFilterType.All, ElasticSearchType elasticSearchType = ElasticSearchType.Listings, string[] fields = null, bool excludeFields = false)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();

			var accountHierarchyList = new List<string> { currentUser.WebsiteAccountHierarchy };

			var listingsQueryAccountFilterType = currentUser.ListingsQueryAccountFilterType;

			var showCompanyListingsOnly = filterType == ListingFilterType.CompanyListings;

			var idAgents = filters.ContainsKey("agent") && filters["agent"] != null
				? filters["agent"].ToString()
				: null;

			if (filterType == ListingFilterType.AgentListings || filterType == ListingFilterType.AgentSoldListings)
			{
				accountHierarchyList = currentUser.CurrentContext.ContextAccounts.Select(c => c.AccountHierarchy).ToList();
				showCompanyListingsOnly = !currentUser.IsAgent;
				if (_configurationBL.IsConfigurationFeatureEnabled("enableOnlyBrokerListings"))
				{
					filters.Remove("onlybrokerlistings");
					filters.Add("onlybrokerlistings", true);
				}
				listingsQueryAccountFilterType = currentUser.PrivateListingsQueryAccountFilterType;
				if (currentUser.IsAgent && string.IsNullOrEmpty(idAgents))
				{
					idAgents = filters.ContainsKey("idagentsfromteam") && !string.IsNullOrEmpty(filters["idagentsfromteam"].ToString())
						? filters["idagentsfromteam"].ToString()
						: $"{currentUser.Website.ClientIdWebsite}-a-{currentUser.CurrentContext.IdAgent}";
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
				}
				else
				{
					filters.Add("channel",
						MetaTypeValue.Sales + "," + ((currentUser.CurrentContext.IdAccountGroup == 526 || currentUser.CurrentContext.IdAccountGroup == 10) && elasticSearchType == ElasticSearchType.Listings
							? MetaTypeValue.VacationRentals
							: MetaTypeValue.Rentals));
				}
			}

			if (filterType == ListingFilterType.MlsListings)
			{
				filters.Remove("onlymlslistings");
				filters.Add("onlymlslistings", true);
			}

			if (filterType == ListingFilterType.CompanyListings &&
			    _configurationBL.IsConfigurationFeatureEnabled("enableRegionalClientsForCompanyListings"))
			{
				accountHierarchyList = new List<string> { currentUser.Website.CorpWebsiteAccountHierarchy };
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
			if (filters.ContainsKey("maxrecords"))
			{
				maxRecords = Convert.ToInt32(filters["maxrecords"]);
			}


			if (filters.ContainsKey("to"))
			{
				var count = Convert.ToInt32(filters["to"]);
				if (count > 0)
					maxRecords = count;
			}

			var from = 0;
			if (filters.ContainsKey("from"))
			{
				from = Convert.ToInt32(filters["from"]);
			}

			var orderBy = "DateNewSource";
			if (filters.ContainsKey("orderby"))
			{
				orderBy = Convert.ToString(filters["orderby"]);
			}

			var orderAscending = false;
			if (filters.ContainsKey("orderascending"))
			{
				orderAscending = Convert.ToBoolean(filters["orderascending"]);
			}

			var listingESInfoList = await _listingsDAL.GetFilteredListingsAsync(accountHierarchyList, _configurationBL.GetIdClientsForListings(), listingsQueryAccountFilterType, filters, fields, elasticSearchType, from, maxRecords - from, orderBy, orderAscending, excludeFields);

			var listingESArr = new ListingES[] { };
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				var usePriceLocal = _configurationBL.IsConfigurationFeatureEnabled("enableLocalCurrency");
				listingESArr = await Task.WhenAll(listingESInfoList.Item1.ToList().ConvertAll(async item =>
					await _listingESByListingESInfoGetter.GetListingES(item, usePriceLocal)));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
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

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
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

			return new Tuple<IEnumerable<ListingES>, int>(listingESArr, listingESInfoList.Item2);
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
			var fields = new[] { "meta.idAgentsShared" };

			var idAgentsShared = new List<String>();

			var listingESList = await GetESRecordsByIdsAsync(null, new string[] { idListing }, fields, ElasticSearchType.Listings);

			if (listingESList != null && listingESList.Item1.ToList().Any())
			{
				var listing = listingESList.Item1.ToList().First();

				if (listing.IdAgentsShared.Length > 0)
				{
					idAgentsShared = listing.IdAgentsShared
						.Split('^')
						.ToList();
				}
			}
			return idAgentsShared;
		}

		public async Task<bool> EnhanceListingAsync(string idListing, string ipAddress, IEnumerable<TypeMultimedia> multimedia, string commentsLong)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var idListingPart = idListing.Split(new[] { "-l-" }, StringSplitOptions.None);
			idListing = idListingPart.Length > 1
				? idListingPart[1]
				: idListing;

			var idAccountPart = idListing.Split(new[] {"-"}, StringSplitOptions.None);
			var idAccount = idAccountPart.Length > 1 && int.TryParse(idAccountPart[0], out int idAcc)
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
	}
}
>>>>>>> b638da967e7ca5588abe28199f673514e10c8d44
