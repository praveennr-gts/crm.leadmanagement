namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	public class ContactSyncModel
	{
		public int IdContactChangeLog { get; set; }

		public int IdContact { get; set; }

		public string Action { get; set; }
	}
}