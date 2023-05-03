using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class AmenitiesCategory : IBusinessEntity
    {
        public int IdAmenitiesCategory { get; set; }
        public string AmenitiesCategoryName { get; set; }
    }
}
