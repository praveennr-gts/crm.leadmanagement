using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactNoteInfo
	{
		public int IdContactNote { get; set; }
		public int IdContact { get; set; }
		public String Note { get; set; }
		public string CreatedBy { get; set; }
		public int IdAppUserCreator { get; set; }
		public DateTime DateCreated { get; set; }
		public string Action { get; set; }
	}
}

