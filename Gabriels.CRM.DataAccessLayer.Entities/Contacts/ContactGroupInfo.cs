using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactGroupInfo
	{
		public int IdContactGroup { get; set; }
		public String Name { get; set; }
		public string Key { get; set; }
		public String Description { get; set; }
		public bool IsShared { get; set; }
		public bool IsRestricted { get; set; }
	}
}
