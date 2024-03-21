
namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class ListingAdditionalInfo
	{
		public string IdListing { get; set; }
		public int SellerIdContact { get; set; }
		public string SellerName { get; set; }
		public bool IsPropertyWebsiteAvailable { get; set; }
        public bool IsManuallyEntered { get; set; }
    }
}
