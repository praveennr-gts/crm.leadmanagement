using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings
{
    public class ListingsBL : IListingsBL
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
    }
}
