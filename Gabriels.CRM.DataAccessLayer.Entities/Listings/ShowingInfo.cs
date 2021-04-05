namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
    public class ShowingInfo
    {
		public string IdListingAgent { get; set; }
		public int IdShowingType { get; set; }
		public int IdShowing { get; set; }
		public string IdListing { get; set; }
		public string StartDate { get; set; }
		public string EndDate { get; set; }
		public double? UnixStartDate { get; set; }
		public double? UnixEndDate { get; set; }
		public string Buyer { get; set; }
		public int IdShowingStatusOption { get; set; }
		public string Note { get; set; }
		public int IdContactShowingAgent { get; set; }
		public string ShowingAgentName { get; set; }
		public string ShowingAgentEmail { get; set; }
		public string ShowingAgentPhone { get; set; }
		public string ShowingAgentCompany { get; set; }
		public string ListingTitle { get; set; }
	}
}
