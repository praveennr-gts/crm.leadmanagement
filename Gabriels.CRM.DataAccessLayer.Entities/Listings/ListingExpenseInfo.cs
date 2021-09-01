using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class ListingExpenseInfo
	{
		public string Category { get; set; }
		public double? Amount { get; set; }
		public DateTime DateCreated { get; set; }
		public string Comments { get; set; }
		public string IdListing { get; set; }
		public string Attachments { get; set; }
		public int? IdListingExpense { get; set; }
	}
}
