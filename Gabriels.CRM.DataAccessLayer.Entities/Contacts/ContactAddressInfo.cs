namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactAddressInfo
	{
		public string Action { get; set; }
		public int IdContactAddress { get; set; }
		public int IdContact { get; set; }
		public string Address1 { get; set; }
		public string Address2 { get; set; }
		public string City { get; set; }
		public string State { get; set; }
		public string Zip { get; set; }
		public string Country { get; set; }
	}
}
