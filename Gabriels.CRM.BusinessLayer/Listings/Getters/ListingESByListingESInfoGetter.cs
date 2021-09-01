using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BusinessLayer.WebsiteSettings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;

namespace Gabriels.CRM.BusinessLayer.Listings.Getters
{
	public class ListingESByListingESInfoGetter : BaseBL, IListingESByListingESInfoGetter
	{
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IWebsiteSettingsBL _websiteSettingsBL;

		public ListingESByListingESInfoGetter(ITimeZoneBL timeZoneBL, IWebsiteSettingsBL websiteSettingsBL)
		{
			_timeZoneBL = timeZoneBL;
			_websiteSettingsBL = websiteSettingsBL;
		}

		public async Task<ListingES> GetListingES(ListingESInfo listingESInfo, bool usePriceLocal = false, int noOfPhotos = 6)
		{
			try
			{
				var websiteSettings = await _websiteSettingsBL.GetWebsiteSettingsAsync();

				var listingES = Mapper.Map<ListingES>(listingESInfo);

				listingES.DateNewGTS = listingES.DateAdded > DateTime.MinValue
					? _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingES.DateAdded, websiteSettings.UTCOffSetMinutes), DateFormat)
					: string.Empty;
				listingES.DateNewSource = listingES.DateNewGTS;

				listingES.SoldOrRentedDate = listingESInfo.Meta.Date.SoldOrRented != null && listingESInfo.Meta.Date.SoldOrRented > DateTime.MinValue
					? _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingESInfo.Meta.Date.SoldOrRented, websiteSettings.UTCOffSetMinutes), DateFormat)
					: string.Empty;

				if (string.IsNullOrEmpty(listingES.SeoURL))
				{
					listingES.SeoURL = string.Format("http://{0}/id/{1}", websiteSettings.WebsiteURL, listingES.IdListing);
				}


				if (listingES.OpenHousesFrom != null && listingES.OpenHousesFrom.Length > 0)
				{
					var openHouseList = new List<string>();
					for (var i = 0; i < 4; i++)
					{
						if (listingES.OpenHousesFrom != null && listingES.OpenHousesFrom.Length > i)
						{
							DateTime? openHouseDateFrom = _timeZoneBL.ConvertToLocalDateTime(listingES.OpenHousesFrom[i], websiteSettings.UTCOffSetMinutes);
							DateTime? openHouseDateTo = listingES.OpenHousesTo != null && listingES.OpenHousesTo.Length > i
								? _timeZoneBL.ConvertToLocalDateTime(listingES.OpenHousesTo[i], websiteSettings.UTCOffSetMinutes)
								: null;
							var openHouseCustom = listingESInfo?.OpenHouses[i]?.Custom ?? string.Empty;

							var (date, time) = ParseCustomDT(openHouseDateFrom, openHouseDateTo, openHouseCustom);
							openHouseList.Add($"{date} {time}");

							if (i == 0)
							{
								listingES.OpenHouseDate = date;
								listingES.OpenHouseTime = time;
							}
							else if (i == 1)
							{
								listingES.OpenHouseDate2 = date;
								listingES.OpenHouseTime2 = time;
							}
							else if (i == 2)
							{
								listingES.OpenHouseDate3 = date;
								listingES.OpenHouseTime3 = time;
							}
							else if (i == 3)
							{
								listingES.OpenHouseDate4 = date;
								listingES.OpenHouseTime4 = time;
							}
						}
					}
					listingES.OpenHouse = openHouseList.ToArray();
				}

				if (string.IsNullOrEmpty(listingES.Price))
				{
					var price = usePriceLocal ? listingES.PriceLocal : listingES.PriceUnformatted;
					if (price > 0)
					{
						listingES.Price = FormatCurrency(listingES.PriceLocalCurrency, price);
					}
				}

				if (listingES.PriceLocal > 0 && !string.IsNullOrEmpty(listingES.PriceLocalCurrency))
				{
					listingES.PriceLocalFormatted = FormatCurrency(listingES.PriceLocalCurrency, listingES.PriceLocal);
				}

				if (listingES.Photos != null && listingES.Photos.Count >= noOfPhotos)
				{
					listingES.Photos = listingES.Photos.Take(noOfPhotos).ToList();
					listingES.PhotosUrlEncoded = listingES.PhotosUrlEncoded.Take(noOfPhotos).ToList();
				}

				if (noOfPhotos == int.MaxValue && listingES.Floorplans != null && listingES.Floorplans.Count > 0)
				{
					var FloorplanImages = listingES.Floorplans.Where(fp => !fp.Value.ToLower().Contains(".pdf")).ToList();
					if (FloorplanImages.Any())
					{
						listingES.Photos.AddRange(FloorplanImages);
						listingES.PhotosUrlEncoded.AddRange(FloorplanImages.Select((t, j) => new KeyValuePair<int, string>(j + 1, HttpUtility.UrlEncode(t.Value))));
					}
				}

				return listingES;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("Error mapping listing with id = {0}", listingESInfo.Id), ex));
				return new ListingES();
			}
		}

		private (string Date, string Time) ParseCustomDT(DateTime? DateFrom, DateTime? DateTo, string Custom)
		{
			var date = _timeZoneBL.ConvertDateTimeToString(DateFrom, DateFormat);
			var time = _timeZoneBL.ConvertDateTimeToString(DateFrom, TimeFormat);

			if (DateTo != null)
			{
				time += "-" + _timeZoneBL.ConvertDateTimeToString(DateTo, TimeFormat);
			}

			if (!string.IsNullOrEmpty(Custom))
			{
				time = Custom;
			}

			return (date, time);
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
}
