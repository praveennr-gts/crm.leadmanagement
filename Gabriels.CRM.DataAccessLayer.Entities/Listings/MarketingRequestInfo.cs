namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
    public class MarketingRequestInfo
    {
        public int IdListingMarketingRequest { get; set; }
        public string IdListing { get; set; }
        public string MarketingRequestData { get; set; }
        public string DateCreated { get; set; }
        public int CreatedBy { get; set; }
        public int PreferredDesigner { get; set; }
        public string Comments { get; set; }
        public int ProcessStatus { get; set; }
    }
}
