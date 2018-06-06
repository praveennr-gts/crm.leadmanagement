using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings
{
    public class ListingsBL : BaseBL, IListingsBL
    {
        private readonly IListingsDAL _listingsDAL;

        public ListingsBL(IListingsDAL listingsDAL)
        {
            _listingsDAL = listingsDAL;
        }
        public async Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate)
        {
            await _listingsDAL.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(idListing, idEmailTemplate);
        }
        public async Task<BusinessLayer.Entities.Listings.Listings> GetListingsSummaryAsync(string Email)
        {
            var listingsSummaryInfo = await _listingsDAL.GetListingsSummaryAsync(Email);
            var listingsSummary = Mapper.Map<BusinessLayer.Entities.Listings.Listings>(listingsSummaryInfo);
            return listingsSummary;
        }
    }
}
