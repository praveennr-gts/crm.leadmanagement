using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Tasks
{
	public class Task
	{
		public int IdTask { get; set; }
		public string Subject { get; set; }
		public string Notes { get; set; }
		public int IdContact { get; set; }
		public string ContactName { get; set; }
		public string dueDate { get; set; }
		public string TaskCompletedDate { get; set; }
		public int IdTaskPriority { get; set; }
		public int IdTaskStatus { get; set; }
	}
}


