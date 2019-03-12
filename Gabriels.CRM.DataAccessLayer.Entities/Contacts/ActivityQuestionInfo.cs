using System;
namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ActivityQuestionInfo
	{
		public int IdActivityTypeQuestion { get; set; }
		public string Question { get; set; }
		public int ActivityType { get; set; }
		public bool Enabled { get; set; }
	}
}
