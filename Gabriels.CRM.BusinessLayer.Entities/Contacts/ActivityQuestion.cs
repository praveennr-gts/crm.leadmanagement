using System;
namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class ActivityQuestion
	{
		public int IdActivityTypeQuestion { get; set; }
		public string  Question { get; set; }
		public int ActivityType { get; set; }
		public bool Enabled { get; set; }
	}
}
