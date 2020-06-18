using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ContactLocation
	{
		public int IdContactLocation { get; set; }
		public string Name { get; set; }
		public decimal IdRegion { get; set; }
		public string Action { get; set; }
	}
}
