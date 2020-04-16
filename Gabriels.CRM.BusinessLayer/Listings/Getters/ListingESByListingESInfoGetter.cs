using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;

namespace Gabriels.CRM.BusinessLayer.Listings.Getters
{
	public class ListingESByListingESInfoGetter : BaseBL, IListingESByListingESInfoGetter
	{
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ListingESByListingESInfoGetter(ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public ListingES GetListingES(ListingESInfo listingESInfo, bool usePriceLocal = false, int noOfPhotos = 6)
		{
			try
			{
				var user = _applicationUserProvider.GetApplicationUser();

				var listingES = Mapper.Map<ListingES>(listingESInfo);

				listingES.DateNewGTS = listingES.DateAdded > DateTime.MinValue
												? _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingES.DateAdded, user.UTCOffsetMinutes), DateFormat)
												: string.Empty;
				listingES.DateNewSource = listingES.DateLastUpdated > DateTime.MinValue
											? _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingES.DateLastUpdated, user.UTCOffsetMinutes), DateFormat)
											: string.Empty;

				listingES.SoldOrRentedDate = listingESInfo.Meta.Date.SoldOrRented != null && listingESInfo.Meta.Date.SoldOrRented > DateTime.MinValue
					? _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingESInfo.Meta.Date.SoldOrRented, user.UTCOffsetMinutes), DateFormat)
					: string.Empty;

				if (string.IsNullOrEmpty(listingES.SeoURL) && !string.IsNullOrEmpty(listingESInfo.Meta.Website))
				{
					listingES.SeoURL = string.Format("http://{0}/id/{1}", listingESInfo.Meta.Website, listingES.IdListing);
				}


				if (listingES.OpenHousesFrom != null && listingES.OpenHousesFrom.Length > 0)
				{
					DateTime? openHouseDateFrom = null;
					DateTime? openHouseDateTo = null;
					var openHouseList = new List<string>();
					for (var i = 0; i < 4; i++)
					{
						if (listingES.OpenHousesFrom != null && listingES.OpenHousesFrom.Length > i)
						{
							openHouseDateFrom = _timeZoneBL.ConvertToLocalDateTime(listingES.OpenHousesFrom[i], user.UTCOffsetMinutes);
							openHouseDateTo = listingES.OpenHousesTo != null && listingES.OpenHousesTo.Length > i ? _timeZoneBL.ConvertToLocalDateTime(listingES.OpenHousesTo[i], user.UTCOffsetMinutes) : null;
							if (i == 0)
							{
								listingES.OpenHouseDate = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, DateFormat);
								listingES.OpenHouseTime = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, TimeFormat);
								if (openHouseDateTo != null)
								{
									listingES.OpenHouseTime += "-" + _timeZoneBL.ConvertDateTimeToString(openHouseDateTo, TimeFormat);
								}

								openHouseList.Add(listingES.OpenHouseDate + " " + listingES.OpenHouseTime);
							}
							if (i == 1)
							{
								listingES.OpenHouseDate2 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, DateFormat);
								listingES.OpenHouseTime2 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, TimeFormat);
								if (openHouseDateTo != null)
								{
									listingES.OpenHouseTime2 += "-" + _timeZoneBL.ConvertDateTimeToString(openHouseDateTo, TimeFormat);
								}

								openHouseList.Add(listingES.OpenHouseDate2 + " " + listingES.OpenHouseTime2);
							}
							if (i == 2)
							{
								listingES.OpenHouseDate3 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, DateFormat);
								listingES.OpenHouseTime3 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, TimeFormat);
								if (openHouseDateTo != null)
								{
									listingES.OpenHouseTime3 += "-" + _timeZoneBL.ConvertDateTimeToString(openHouseDateTo, TimeFormat);
								}

								openHouseList.Add(listingES.OpenHouseDate3 + " " + listingES.OpenHouseTime3);
							}
							if (i == 3)
							{
								listingES.OpenHouseDate4 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, DateFormat);
								listingES.OpenHouseTime4 = _timeZoneBL.ConvertDateTimeToString(openHouseDateFrom, TimeFormat);
								if (openHouseDateTo != null)
								{
									listingES.OpenHouseTime4 += "-" + _timeZoneBL.ConvertDateTimeToString(openHouseDateTo, TimeFormat);
								}

								openHouseList.Add(listingES.OpenHouseDate4 + " " + listingES.OpenHouseTime4);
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
					listingES.Photos.AddRange(listingES.Floorplans);
				}

				return listingES;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("Error mapping listing with id = {0}", listingESInfo.Id), ex));
				return new ListingES();
			}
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
