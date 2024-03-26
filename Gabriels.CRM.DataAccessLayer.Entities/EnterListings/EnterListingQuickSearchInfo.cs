using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class EnterListingQuickSearchInfo : IEntity
    {
        public string IdListing { get; set; }
        public string Address { get; set; }
        public string AddrDisplay { get; set; }
        public string IdMLS { get; set; }
        public string Path { get; set; }
    }
}
