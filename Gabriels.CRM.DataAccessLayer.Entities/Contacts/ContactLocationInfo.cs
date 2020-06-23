using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ContactLocationInfo
	{
		public int IdContactLocation { get; set; }
		public string Name { get; set; }
		public decimal IdRegion { get; set; }
		public string Action { get; set; }
	}
}
