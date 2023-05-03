using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class AmenitiesInfo : IEntity
    {
        public int IdType { get; set; }
        public int IdAmenities { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }
}
