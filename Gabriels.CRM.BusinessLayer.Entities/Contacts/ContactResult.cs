namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactResult
	{
		public int IdContact { get; set; }

		public bool IsDuplicate { get; set; }

		public string Message { get; set; }
	}
}