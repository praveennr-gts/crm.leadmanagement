using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class ListingStatus : IBusinessEntity
    {
        public int IdListingStatus { get; set; }
        public string Name { get; set; }
    }
}
