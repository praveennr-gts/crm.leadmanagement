using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class Amenities : IBusinessEntity
    {
        public int IdAmenities { get; set; }
        public string AmenitiesName { get; set; }
        public int IdAmenitiesCategory { get; set; }
        public bool IsActive { get; set; }
    }
}
