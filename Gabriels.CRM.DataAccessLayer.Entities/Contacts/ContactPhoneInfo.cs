namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactPhoneInfo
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
