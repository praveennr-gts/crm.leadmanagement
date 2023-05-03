using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class ListingType : IBusinessEntity
    {
        public int IdListingType { get; set; }
        public string Name { get; set; }
    }
}
