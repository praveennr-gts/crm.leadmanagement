namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class ListingMarketingRequest
	{
		public int IdListingMarketingRequest { get; set; }
		public string IdListing { get; set; }
		public string MarketingRequestData { get; set; }
		public string DateCreated { get; set; }
		public int CreatedBy { get; set; }
		public int Designer { get; set; }
		public string Comments { get; set; }
		public int ProcessStatus { get; set; }
    }
}
