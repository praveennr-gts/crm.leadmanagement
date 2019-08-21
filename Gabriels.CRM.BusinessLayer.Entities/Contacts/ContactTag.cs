namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactTag
	{
		public string Action { get; set; }
		public int IdTag { get; set; }
		public string Name { get; set; }
		public string Key { get; set; }
		public bool IsPredefined { get; set; }
		public bool IsCompany { get; set; }
		public bool IsCompanySendOnly { get; set; }
		public bool IsRestricted { get; set; }
		public long? NumberOfContacts { get; set; }
	}
}
