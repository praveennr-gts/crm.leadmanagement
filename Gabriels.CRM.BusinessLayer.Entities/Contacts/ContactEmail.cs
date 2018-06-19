namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactEmail
	{
		public string Action { get; set; }
		public int IdContactEmail { get; set; }
		public string Email { get; set; }
		public bool Verified { get; set; }
		public bool Primary { get; set; }
	}
}
