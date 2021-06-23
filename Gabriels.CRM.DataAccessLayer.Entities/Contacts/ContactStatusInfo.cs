using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactStatusInfo
	{
		public int IdContactStatus { get; set; }
		public String Name { get; set; }
		public string Key { get; set; }
		public int NumberOfContacts { get; set; }
	}
}
