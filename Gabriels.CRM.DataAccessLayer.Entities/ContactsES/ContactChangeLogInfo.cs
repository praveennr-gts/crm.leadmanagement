namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class ContactChangeLogInfo
	{
		public int IdContactChangeLog { get; set; }
		public int IdContact { get; set; }
		public string Action { get; set; }
		public bool IsProcessed { get; set; }
		public string Source { get; set; }
		public string DateCreated { get; set; }
	}
}
