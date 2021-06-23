namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactListingInfo
	{
		public string Action { get; set; }
		public string IdListing { get; set; }
		public string ListingAddress { get; set; }
		public string Address1 { get; set; }
		public string Address2 { get; set; }
		public string City { get; set; }
		public string State { get; set; }
		public string Zip { get; set; }
		public string Country { get; set; }
		public int IdEntryType { get; set; }
		public string Channel { get; set; }
	}
}
