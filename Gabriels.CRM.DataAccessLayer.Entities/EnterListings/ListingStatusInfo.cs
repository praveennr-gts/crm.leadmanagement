using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class ListingStatusInfo : IEntity
    {
        public int Code { get; set; }
        public string Title { get; set; }
    }
}
