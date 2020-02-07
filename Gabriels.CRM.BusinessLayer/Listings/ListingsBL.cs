using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.BusinessLayer.Listings.Getters;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	public class ListingsBL : BaseBL, IListingsBL
	{
		private readonly IListingsDAL _listingsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IPocketListingByPocketListingInfoGetter _pocketListingByPocketListingInfoGetter;
		private readonly IConfigurationBL _configurationBL;
		private readonly IListingESByListingESInfoGetter _listingESByListingESInfoGetter;

		public ListingsBL(IListingsDAL listingsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider, IPocketListingByPocketListingInfoGetter pocketListingByPocketListingInfoGetter, IConfigurationBL configurationBL, IListingESByListingESInfoGetter listingESByListingESInfoGetter)
		{
			_listingsDAL = listingsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
			_pocketListingByPocketListingInfoGetter = pocketListingByPocketListingInfoGetter;
			_configurationBL = configurationBL;
			_listingESByListingESInfoGetter = listingESByListingESInfoGetter;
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

			var marketPulseDataInfo = await _listingsDAL.GetMarketPulseDataAsync(addrZip, user.Website.IdWebsite, user.IdAppUser);

			var marketPulseData = Mapper.Map<Entities.Listings.MarketPulseData>(marketPulseDataInfo);

			return marketPulseData;
		}

		public async Task<int> CreatePocketListingAsync(string listingInfo, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.CreatePocketListingAsync(user.IdAccountGroup, user.IdAccount, user.IdAgent, listingInfo, zipCode, address, addrDisplay, city, state, country, channel);
		}

		public async Task<bool> UpdatePocketListingAsync(int idListing, string listingInfo, string active, string zipCode, string address, string addrDisplay, string city, string state, string country, string channel)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.UpdatePocketListingAsync(idListing, listingInfo, active, zipCode, address, addrDisplay, city, state, country, channel, user.Token) > 0;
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

			var listingESInfoList = await _listingsDAL.GetFilteredListingsAsync(user.AccountHierarchy, user.Website.ClientIdWebsite, user.ListingsQueryAccountFilterType, new Dictionary<string, object> { { "idlistings", string.Join(",", listingIds) } }, null, ElasticSearchType.Listings, 0, 100);

			return new Tuple<IEnumerable<ListingES>, int>(Mapper.Map<IEnumerable<ListingES>>(listingESInfoList.Item1), listingESInfoList.Item2);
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

			var result = await _listingsDAL.GetDailyQuickLookListingsByRegionAsync(user.IdAppUser, region);

			return result;
		}

		public async Task<ListingImpressionsReportData> GetlistingImpressionsReportDataAsync(string idListing, int mode, DateTime? startDate, DateTime? endDate)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var shortIdListing = idListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
			var idAccountListing = Convert.ToInt32(shortIdListing.Split(new string[] { "-" }, StringSplitOptions.None)[0]);

			var listingImpressionsReportDataItems = await _listingsDAL.GetlistingImpressionsReportDataAsync(user.IdAccountGroup, idAccountListing, shortIdListing, mode, startDate, endDate);

			var listingImpressions = listingImpressionsReportDataItems.Item1.OrderBy(rec => Convert.ToDateTime(rec.ReportDate));

			var listingImpressionsByDate = listingImpressions
							.GroupBy(li => li.ReportDate)
							.Select(lg => new
							{
								ResultPageTotal = lg.Sum(r => r.ResultPageViews),
								DetailPageTotal = lg.Sum(r => r.DetailsPageViews),
								ClickThroughsTotal = lg.Sum(r => r.ClickThroughs),
								SitesResultPageImpressions = new[] { new KeyValuePair<Website, int>(new Website(lg.First().IdWebsite, lg.First().WebsiteUrl, lg.First().WebsiteName), lg.First().ResultPageViews) },
								SitesDetailPageImpressions = new[] { new KeyValuePair<Website, int>(new Website(lg.First().IdWebsite, lg.First().WebsiteUrl, lg.First().WebsiteName), lg.First().DetailsPageViews) },
								SitesClickTroughs = new[] { new KeyValuePair<Website, double>(new Website(lg.First().IdWebsite, lg.First().WebsiteUrl, lg.First().WebsiteName), Math.Round(lg.First().ResultPageViews != 0 ? (lg.First().ClickThroughs * 100.0) / lg.First().ResultPageViews : 0, 2)) },
								Date = lg.Select(r => r.ReportDate).FirstOrDefault()
							}).ToArray();

			var impressionsList = new List<Impressions>();
			for (int i = 0; i < listingImpressionsByDate.Count(); i++)
			{
				var impressionsData = listingImpressionsByDate[i];
				var prevImpressionsData = listingImpressionsByDate[(i == 0) ? i : (i - 1)];

				var clickThroughsTotal = Math.Round(impressionsData.ResultPageTotal != 0 ? (impressionsData.ClickThroughsTotal * 100.0) / impressionsData.ResultPageTotal : 0, 2);

				var impressions = new Impressions
				{
					ResultPageImpressionsTotal = string.Format("{0:n0}", impressionsData.ResultPageTotal),

					DetailPageImpressionsTotal = string.Format("{0:n0}", impressionsData.DetailPageTotal),

					ClickThroughsImpressionsTotal = string.Format("{0:0.00}", clickThroughsTotal),

					ClickThroughsTotal = clickThroughsTotal,

					ResultPageImpTotalRate = prevImpressionsData.ResultPageTotal != 0
												? Math.Round((impressionsData.ResultPageTotal - prevImpressionsData.ResultPageTotal) * 100.0 / prevImpressionsData.ResultPageTotal, 2)
												: 100.0,
					DetailPageImpTotalRate = prevImpressionsData.DetailPageTotal != 0
												? Math.Round((impressionsData.DetailPageTotal - prevImpressionsData.DetailPageTotal) * 100.0 / prevImpressionsData.DetailPageTotal, 2)
												: 100.0,
					ClickThroughsTotalRate = Math.Round((double)(impressionsData.ClickThroughsTotal - prevImpressionsData.ClickThroughsTotal), 2),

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

				Impressions = impressionsList
			};

			return listingImpressionsReportData;
		}
		
		public async Task<IEnumerable<PocketListing>> GetPocketListingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _listingsDAL.GetPocketListingsAsync(user.IdAccount, user.IdAccountGroup, user.IdAgent);

			var pocketListings = new List<PocketListing>();

			if (result != null)
			{
				pocketListings = result.ToList().ConvertAll(pl => _pocketListingByPocketListingInfoGetter.GetPocketListing(pl));
			}
			return pocketListings;

		}

		public async Task<PocketListing> GetPocketListingByIdAsync(int idListing, int idAppUserContext = -1)
		{
			if (idAppUserContext < 0)
				idAppUserContext = _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext;

			var result = await _listingsDAL.GetPocketListingByIdAsync(idAppUserContext, idListing);

			var pocketListing = new PocketListing();
			if (result != null)
			{
				pocketListing = _pocketListingByPocketListingInfoGetter.GetPocketListing(result);
			}

			return pocketListing;
		}
		
		public async Task<string> GetRegionalCorporateAddressAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingsDAL.GetRegionalCorporateAddressAsync(user.CurrentContext.IdAppUserContext);
		}

		public async Task<ListingES> GetListingByIdMLSAsync(string IdMLS, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingESInfo = await _listingsDAL.GetListingByIdMLSAsync(user.AccountHierarchy, IdMLS, elasticSearchType);

			var listingES = new ListingES();
			if (listingESInfo != null)
			{
				listingES = _listingESByListingESInfoGetter.GetListingES(listingESInfo, false);
			}

			return listingES;
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetFilteredListingsAsync(Dictionary<string, object> filters, ListingFilterType filterType = ListingFilterType.All, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			string accountHierarchy;
			bool showCompanyListingsOnly;

			switch (filterType)
			{
				case ListingFilterType.AgentListings:
					accountHierarchy = user.AccountHierarchy;
					showCompanyListingsOnly = (user.RecordType != RecordType.Agent);
					break;
				case ListingFilterType.CompanyListings:
					accountHierarchy = user.WebsiteAccountHierarchy;
					showCompanyListingsOnly = true;
					break;
				case ListingFilterType.AgentSoldListings:
					accountHierarchy = user.AccountHierarchy;
					showCompanyListingsOnly = (user.RecordType != RecordType.Agent);
					filters.Remove("channel");
					filters.Add("channel", MetaTypeValue.Sold + "," + MetaTypeValue.Rented);
					break;
				case ListingFilterType.MlsListings:
				case ListingFilterType.All:
					accountHierarchy = user.WebsiteAccountHierarchy;
					showCompanyListingsOnly = false;
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(filterType), filterType, null);
			}

			if (showCompanyListingsOnly)
			{
				filters.Remove("datasourcetype");
				filters.Add("datasourcetype", "Broker Listings");

				filters.Remove("existbrokerid");
				filters.Add("existbrokerid", true);

				filters.Remove("existagentid");
				filters.Add("existagentid", true);
			}

			if (filterType == ListingFilterType.MlsListings)
			{
				filters.Remove("datasourcetype");
				filters.Add("datasourcetype", "Local MLS Listings");

				filters.Remove("existbrokerid");
				filters.Add("existbrokerid", false);

				filters.Remove("existagentid");
				filters.Add("existagentid", false);
			}

			var idAgent = filterType == ListingFilterType.AgentListings || filterType == ListingFilterType.AgentSoldListings
					? user.IdAgent
					: null;

			if (filters.ContainsKey("agent"))
			{
				idAgent = filters["agent"] != null ? filters["agent"].ToString() : null;
				if (!string.IsNullOrEmpty(idAgent) && !idAgent.Contains("-a-"))
					idAgent = $"{user.Website.ClientIdWebsite}-a-{idAgent}";
			}

			if (!string.IsNullOrEmpty(idAgent))
			{
				filters.Remove("agent");
				filters.Add("agent", idAgent);
			}

			var maxRecords = 500;
			if (filters.ContainsKey("maxrecords"))
			{
				maxRecords = Convert.ToInt32(filters["maxrecords"]);
			}

			
			if (filters.ContainsKey("count"))
			{
				var count = Convert.ToInt32(filters["count"]);
				if (count > 0)
					maxRecords = count;
			}

			var listingESInfoList = await _listingsDAL.GetFilteredListingsAsync(accountHierarchy, user.Website.ClientIdWebsite, user.ListingsQueryAccountFilterType,  filters, null, elasticSearchType, 0, maxRecords);

			var listingESList = new List<ListingES>();
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				var usePriceLocal = _configurationBL.IsConfigurationFeatureEnabled("enableLocalCurrency");
				listingESList = listingESInfoList.Item1.ToList().ConvertAll(item => _listingESByListingESInfoGetter.GetListingES(item, usePriceLocal));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESList, listingESInfoList.Item2);
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GeRecordsByIdsAsync(string accountHierarchy, string[] ids, string[] fields = null, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var listingESInfoList = await _listingsDAL.GetRecordsByIdsAsync(accountHierarchy, ids, fields: fields, elasticSearchType: elasticSearchType);

			var listingESList = new List<ListingES>();
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				listingESList = listingESInfoList.Item1.ToList().ConvertAll(item => _listingESByListingESInfoGetter.GetListingES(item, false, int.MaxValue));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESList, listingESInfoList.Item2);
		}

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetListingsByIdMLSAndZipAsync(string accountHierarchy, string[] channels, string idMLS, string zip, string[] fields = null)
		{
			var listingESInfoList = await _listingsDAL.GetListingsByIdMLSAndZipAsync(accountHierarchy, channels, idMLS, zip, fields);

			var listingESList = new List<ListingES>();
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				listingESList = listingESInfoList.Item1.ToList().ConvertAll(item => _listingESByListingESInfoGetter.GetListingES(item, false, int.MaxValue));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESList, listingESInfoList.Item2);
		}		

		public async Task<Tuple<IEnumerable<ListingES>, int>> GetRecordByIdAgentAsync(string accountHierarchy, string idAgent, string[] fields = null, ElasticSearchType elasticSearchType = ElasticSearchType.Listings)
		{
			var listingESInfoList = await _listingsDAL.GetRecordByIdAgentAsync(accountHierarchy, idAgent, fields, elasticSearchType);

			var listingESList = new List<ListingES>();
			if (listingESInfoList != null && listingESInfoList.Item2 > 0)
			{
				listingESList = listingESInfoList.Item1.ToList().ConvertAll(item => _listingESByListingESInfoGetter.GetListingES(item, false, int.MaxValue));
			}

			return new Tuple<IEnumerable<ListingES>, int>(listingESList, listingESInfoList.Item2);
		}

		public async Task<IEnumerable<ListingAgent>> GetAgentContactInfoAsync(string accountHierarchy, IEnumerable<string> idAgents)
		{
			var result = await _listingsDAL.GetAgentContactInfoAsync(accountHierarchy, string.Join(",", idAgents));

			return Mapper.Map<IEnumerable<ListingAgent>>(result);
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

		public async Task<IEnumerable<ListingDataMultimedia>> GetListingMultimediaAsync(string accountHierarchy, string idListing)
		{
			var result = await _listingsDAL.GetListingMultimediaAsync(accountHierarchy, idListing);

			return Mapper.Map<IEnumerable<ListingDataMultimedia>>(result);
		}
	}
}
