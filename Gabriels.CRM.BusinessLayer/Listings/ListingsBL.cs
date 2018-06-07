using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;


namespace Gabriels.CRM.BusinessLayer.Listings
{
    public class ListingsBL : BaseBL, IListingsBL
    {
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
        public async Task<BusinessLayer.Entities.Listings.Listings> GetListingsSummaryAsync(string Email)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            //once procedure is ready return the record
            //var listingsInfo = await _listingsDAL.GetListingsSummaryAsync(Email);
            //var listings = Mapper.Map<BusinessLayer.Entities.Listings.Listings>(listingsSummaryInfo);
            //-- add conversion for time
            //listings.MostRecentLogin = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listings.MostRecentLogin, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

            //
            BusinessLayer.Entities.Listings.Listings listings =  new BusinessLayer.Entities.Listings.Listings();
          
            listings.NumberOfSalesInquiries = 12;
            listings.NumberOfSavedSalesListings = 16;
            listings.PriceRangeSalesInquiriesSavedListings = "$525,000 - $1,500,000";
            listings.NumberOfSavedSalesSearches = 9;
            listings.NumberOfRentalInquiries = 1;
            listings.NumberOfSavedRentalListings = 2;
            listings.PriceRangeRentalInquiriesSavedListings = "$4,000 - $5,000";
            listings.NumberOfSavedRentalSearches = 3;
            listings.TotalWebsiteLogins = 65;
            listings.MostRecentLogin = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(DateTime.Now, user.UTCOffsetMinutes), "MM/dd/yyyy hh:mm tt") ?? String.Empty;
            listings.AreasOfMostInterest = "Chelcea, Westhampton, Upper West Side";
            return listings;
        }
    }
}
