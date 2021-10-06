using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.MarketingRequests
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
		public async Task<Entities.Listings.ListingMarketingRequest> GetListingMarketingRequestAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _listingMarketingRequestDAL.GetListingMarketingRequestAsync(idListing);
			var marketingRequest = Mapper.Map<ListingMarketingRequest>(result);

			marketingRequest.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(marketingRequest.DateCreated, user.UTCOffsetMinutes), "M/d/yyyy h:mm tt");

			return marketingRequest;
		}

		public async Task<bool> CreateListingMarketingRequestAsync(string idListing, string marketingRequestData, int preferredDesigner, string comments)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var rowsAffected = await _listingMarketingRequestDAL.CreateListingMarketingRequestAsync(idListing, marketingRequestData, preferredDesigner, comments, user.CurrentContext.IdAppUser);

			return (rowsAffected > 0);
		}
	}
}
