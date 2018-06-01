namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactPhone
	{
		public string Action { get; set; }
		public int IdContactPhone { get; set; }
		public int IdContact { get; set; }
		public int IdPhoneType { get; set; }
		public string Phone { get; set; }
		public bool Verified { get; set; }
		public bool Primary { get; set; }
	}
}
