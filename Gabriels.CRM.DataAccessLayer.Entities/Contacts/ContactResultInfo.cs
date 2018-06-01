namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactResultInfo
	{
		public int Id { get; set; }

		public bool IsDuplicate { get; set; }

		public string Message { get; set; }
	}
}