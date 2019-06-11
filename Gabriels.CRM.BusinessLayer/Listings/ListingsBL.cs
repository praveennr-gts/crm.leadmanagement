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
using Gabriels.CRM.Common.Logging;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Configuration;
using System.Globalization;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	public class ListingsBL : BaseBL, IListingsBL
	{
		private const int NoOfPhotos = 6;

		private readonly IListingsDAL _listingsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ListingsBL(IListingsDAL listingsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_listingsDAL = listingsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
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

		public async Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetFilteredListingsAsync(int idWebsite, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo)
		{
			return await _listingsDAL.GetFilteredListingsAsync(idWebsite, minPrice, maxPrice, bedrooms, bathrooms, refinements, attributes, recordsFrom, recordsTo);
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

			return await _listingsDAL.CreatePocketListingAsync(user.IdAccountGroup, user.IdAccount, user.IdAgent, listingInfo, zipCode,  address,  addrDisplay,  city,  state,  country,  channel);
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

		public async Task<IEnumerable<Dictionary<string, string>>> GetCrossMarketingListingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var listingIds = Mapper.Map<IEnumerable<CrossMarketingListing>>(await _listingsDAL.GetCrossMarketingListingsAsync(user.CurrentContext.IdAppUserContext)).Select(l => l.IdListing);

			return await _listingsDAL.GetListingsByIdsAsync(user.Website.IdWebsite, listingIds);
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

			var listingImpressionsReportDataItems = await _listingsDAL.GetlistingImpressionsReportDataAsync(user.IdAccountGroup, user.IdAccount, idListing, mode, startDate, endDate);

			var listingImpressions = listingImpressionsReportDataItems.Item1.OrderBy(rec => Convert.ToDateTime(rec.ReportDate));

			var listingImpressionsByDate = listingImpressions
							.GroupBy(li => li.ReportDate)
							.Select(lg => new
							{
								ResultPageTotal = lg.Sum(r => r.ResultPageViews),
								DetailPageTotal = lg.Sum(r => r.DetailsPageViews),
								ClickThroughsTotal = lg.Sum(r => r.ClickThroughs),
								SitesResultPageImpressions = lg.Select(r => new KeyValuePair<Website, int>(Mapper.Map<Website>(r.Website), r.ResultPageViews)),
								SitesDetailPageImpressions = lg.Select(r => new KeyValuePair<Website, int>(Mapper.Map<Website>(r.Website), r.DetailsPageViews)),
								SitesClickTroughs = lg.Select(r => new KeyValuePair<Website, double>(Mapper.Map<Website>(r.Website), Math.Round(r.ResultPageViews != 0 ? (r.ClickThroughs * 100.0) / r.ResultPageViews : 0, 2))),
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

					DetailPageImpressionsTotal= string.Format("{0:n0}", impressionsData.DetailPageTotal),

					ClickThroughsImpressionsTotal = string.Format("{0:0.00}", clickThroughsTotal),

					ClickThroughsTotal = clickThroughsTotal,

					ResultPageImpTotalRate = listingImpressionsByDate[i - 1].ResultPageTotal != 0
												? Math.Round((impressionsData.ResultPageTotal - prevImpressionsData.ResultPageTotal) * 100.0 / prevImpressionsData.ResultPageTotal, 2)
												: 100.0,
					DetailPageImpTotalRate = listingImpressionsByDate[i - 1].DetailPageTotal != 0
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

				Sites = listingImpressions.Select(li => Convert.ToString(li.Website.WebsiteName)).Distinct(),

				LeadData = Mapper.Map<IEnumerable<ListingLead>>(listingImpressionsReportDataItems.Item2),

				Impressions = impressionsList
			};

			return listingImpressionsReportData;
		}

		public async Task<IEnumerable<ListingES>> GetFilteredListingsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			int IdAccount = user.IdAccount;
			int IdAccountGroup = user.IdAccountGroup;
			Website Website = user.Website;

			string IdAgent = user.IdAgent;

			var fields = new Dictionary<string, object>();
			fields.Add("idBrokerPartial", Website.IdWebsite + "-b");
			fields.Add("type", MetaTypeValue.Sales);
			fields.Add("ids", new[] { "5EE7R3", "5N6P4H" });

			fields.Add("lotAcreageValue", 0.25);
			fields.Add("lotAcreageOperation", NumericRangeOperations.GreaterThanOrEquals);
			//fields.Add("lotAcreageOperation", NumericRangeOperations.LessThanOrEquals);

			fields.Add("customFilters", new[]{ 1, 2, 3, 4});

			var listingInfoList = await _listingsDAL.GetFilteredListingsAsync(IdAccountGroup, Website.IdWebsite, IdAccount, IdAgent, fields, 0, 10, "datecreated", false);

			return Mapper.Map<IEnumerable<ListingES>>(listingInfoList.Item1);
		}

		public async Task<ListingES> GetListingByIdMLSAsync(string IdMLS, PipelineType PipelineInfo = PipelineType.ActiveListings)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			Website website = user.Website;

			var listingESInfo = await _listingsDAL.GetListingByIdMLSAsync(user.IdAccountGroup, website.IdWebsite, IdMLS, (int)PipelineInfo);

			var listingES  = new ListingES();
			if (listingESInfo != null)
			{
				listingES = Mapper.Map<ListingES>(listingESInfo);

				listingES.DateNewGTS = listingES.DateAdded > DateTime.MinValue
											? _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingES.DateAdded, user.UTCOffsetMinutes), "M/d/yyyy")
											: string.Empty;
				listingES.DateNewSource = listingES.DateLastUpdated > DateTime.MinValue
											? _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingES.DateLastUpdated, user.UTCOffsetMinutes), "M/d/yyyy")
											: string.Empty;

				if (string.IsNullOrEmpty(listingES.SeoURL) && !string.IsNullOrEmpty(website.WebsiteUrl))
				{
					listingES.SeoURL = string.Format("http://{0}/id/{1}", website.WebsiteUrl, listingES.IdListing);
				}


				if (listingES.OpenHousesFrom != null && listingES.OpenHousesFrom.Length > 0)
				{
					DateTime? openHouseDateFrom = null;
					DateTime? openHouseDateTo = null;
					for (var i = 0; i < 4; i++)
					{
						openHouseDateFrom = _timeZoneBL.ConvertToLocalDateTime(listingES.OpenHousesFrom[i], user.UTCOffsetMinutes);
						openHouseDateTo = listingES.OpenHousesTo != null && listingES.OpenHousesTo.Length > i ? _timeZoneBL.ConvertToLocalDateTime(listingES.OpenHousesTo[i], user.UTCOffsetMinutes) : null;
						if (i == 0)
						{
							listingES.OpenHouseDate = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, "M/d/yyyy");
							listingES.OpenHouseTime = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, "hh:mm tt");
							if (openHouseDateTo != null)
							{
								listingES.OpenHouseTime += "-" + _timeZoneBL.ConvertDateTimeToString(openHouseDateTo, "hh:mm tt");
							}

							listingES.OpenHouse[i] = listingES.OpenHouseDate + " " + listingES.OpenHouseTime;
						}
						if (i == 1)
						{
							listingES.OpenHouseDate2 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, "M/d/yyyy");
							listingES.OpenHouseTime2 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, "hh:mm tt");
							if (openHouseDateTo != null)
							{
								listingES.OpenHouseTime2 += "-" + _timeZoneBL.ConvertDateTimeToString(openHouseDateTo, "hh:mm tt");
							}

							listingES.OpenHouse[i] = listingES.OpenHouseDate2 + " " + listingES.OpenHouseTime2;
						}
						if (i == 2)
						{
							listingES.OpenHouseDate3 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, "M/d/yyyy");
							listingES.OpenHouseTime3 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, "hh:mm tt");
							if (openHouseDateTo != null)
							{
								listingES.OpenHouseTime3 += "-" + _timeZoneBL.ConvertDateTimeToString(openHouseDateTo, "hh:mm tt");
							}

							listingES.OpenHouse[i] = listingES.OpenHouseDate3 + " " + listingES.OpenHouseTime3;
						}
						if (i == 3)
						{
							listingES.OpenHouseDate4 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, "M/d/yyyy");
							listingES.OpenHouseTime4 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, "hh:mm tt");
							if (openHouseDateTo != null)
							{
								listingES.OpenHouseTime4 += "-" + _timeZoneBL.ConvertDateTimeToString(openHouseDateTo, "hh:mm tt");
							}

							listingES.OpenHouse[i] = listingES.OpenHouseDate4 + " " + listingES.OpenHouseTime4;
						}
					}
				}

				var usePriceLocal = false; //&& _configurationBL.IsConfigurationFeatureEnabled("enableLocalCurrency"); // pass usePriceLocal as param to getter
				if (string.IsNullOrEmpty(listingES.Price))
				{
					var price = usePriceLocal ? listingES.PriceLocal : listingES.PriceUnformatted;
					if (price > 0)
					{
						listingES.Price = FormatCurrency(listingES.PriceLocalCurrency, price);
					}
				}

				if (listingES.Photos.Count >= NoOfPhotos)
				{
					listingES.Photos = listingES.Photos.Take(NoOfPhotos).ToList();
					listingES.PhotosUrlEndcoded = listingES.PhotosUrlEndcoded.Take(NoOfPhotos).ToList();
				}
			}

			return listingES;
		}

		private string FormatCurrency(string CurrencyCode, double Amount)
		{
			var culture = (from c in CultureInfo.GetCultures(CultureTypes.SpecificCultures)
						   let r = new RegionInfo(c.LCID)
						   where r != null && r.ISOCurrencySymbol.ToUpper() == CurrencyCode.ToUpper()
						   select c).FirstOrDefault();
			if (culture == null)
			{
				return Amount.ToString("0.00");
			}

			if (CurrencyCode.ToUpper() == "EUR")
			{
				culture.NumberFormat.CurrencyGroupSeparator = ".";
			}

			culture.NumberFormat.CurrencyPositivePattern = 2;
			return string.Format(culture, "{0:C0}", Amount);

		}
	}

	public class MetaTypeValue
	{
		public const string Sales = "Sales";
		public const string SalesCommunities = "Sales Communities";
		public const string Rentals = "Rentals";
		public const string Sold = "Sold";
		public const string Rented = "Rented";
		public const string VacationRentals = "Vacation Rentals";
	}

	public class NumericRangeOperations
	{
		public const string GreaterThan = "GreaterThan";
		public const string GreaterThanOrEquals = "GreaterThanOrEquals";
		public const string LessThan = "LessThan";
		public const string LessThanOrEquals = "LessThanOrEquals";
	}
}
