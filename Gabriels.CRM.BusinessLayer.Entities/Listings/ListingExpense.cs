namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class ListingExpense
	{
		public string Category { get; set; }
		public double Amount { get; set; }
		public string Date { get; set; }
		public string Comments { get; set; }
		public string IdListing { get; set; }
		public string Attachments { get; set; }
		public int IdListingExpense { get; set; }
	}
}
