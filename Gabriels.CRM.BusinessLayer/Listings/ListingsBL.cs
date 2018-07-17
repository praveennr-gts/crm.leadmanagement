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

        public async Task<BusinessLayer.Entities.Listings.AccountSummary> GetAccountSummaryAsync(string email, int idLead)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            var listingsInfo = await _listingsDAL.GetListingsSummaryAsync(email, idLead, user.Website.IdWebsite);
            var listings = Mapper.Map<BusinessLayer.Entities.Listings.AccountSummary>(listingsInfo);
            if (listings != null)
            {
                listings.MostRecentLogin = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listings.MostRecentLogin, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
            }
            
            return listings;
        }
    }
}
