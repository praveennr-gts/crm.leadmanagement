using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.MarketingRequest
{
	public class ListingMarketingRequestBL: BaseBL, IListingMarketingRequestBL
	{
		private readonly IListingMarketingRequestDAL _listingMarketingRequestDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ListingMarketingRequestBL(IListingMarketingRequestDAL listingMarketingRequestDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_listingMarketingRequestDAL = listingMarketingRequestDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}
		public async Task<Entities.Listings.MarketingRequest> GetListingMarketingRequestAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _listingMarketingRequestDAL.GetListingMarketingRequestAsync(idListing);
			var marketingRequest = Mapper.Map<Entities.Listings.MarketingRequest>(result);

			marketingRequest.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(marketingRequest.DateCreated, user.UTCOffsetMinutes), "M/d/yyyy h:mm tt");

			return marketingRequest;
		}

		public async Task<bool> CreateListingMarketingRequestAsync(string idListing, string marketingRequestData, int preferredDesigner, string comments)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var rowsAffected = await _listingMarketingRequestDAL.CreateListingMarketingRequestAsync(idListing, marketingRequestData, preferredDesigner, comments, user.CurrentContext.IdAppUser);

			return (rowsAffected > 0);
		}

		public async Task<string> GetListingRawDataByIdAsync(string idListing)
		{
			if (string.IsNullOrEmpty(idListing))
			{
				return "{\"Status\":false,\"Data\":null,\"Message\":\"Error\"}";
			}
			var user = _applicationUserProvider.GetApplicationUser();
			var idListingPart = idListing.Split(new[] { "-l-" }, StringSplitOptions.None);
			idListing = idListingPart.Length > 1
				? idListing.Split(new[] {"-l-"}, StringSplitOptions.None)[1].ToUpper()
				: idListing;

			var listingRawData = await _listingMarketingRequestDAL.GetListingRawDataByIdAsync(idListing);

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

	}
}
