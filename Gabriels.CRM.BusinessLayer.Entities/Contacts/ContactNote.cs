using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactNote
	{
		public int IdContactNote { get; set; }
		public int IdContact { get; set; }
		public String Note { get; set; }
		public DateTime DateCreated { get; set; }
		public string Action { get; set; }
	}
}
