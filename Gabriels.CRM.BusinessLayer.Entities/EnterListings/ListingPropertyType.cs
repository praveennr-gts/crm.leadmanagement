using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class ListingPropertyType : IBusinessEntity
    {
        public int IdPropertyType { get; set; }
        public string Name { get; set; }
    }
}
