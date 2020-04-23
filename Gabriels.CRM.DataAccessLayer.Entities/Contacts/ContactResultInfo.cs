namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactResultInfo
	{
		public int IdContact { get; set; }

		public int IdLead { get; set; }

		public bool IsDuplicate { get; set; }

		public bool IsDuplicatedPhone { get; set; }

		public string Message { get; set; }
	}
}