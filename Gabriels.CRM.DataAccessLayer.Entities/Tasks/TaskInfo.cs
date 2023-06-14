using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Tasks
{
	public class TaskInfo
	{
		public int IdTask { get; set; }
		public string Subject { get; set; }
		public string Notes { get; set; }
		public int IdContact { get; set; }
		public string ContactName { get; set; }
		public DateTime? DueDate { get; set; }
		public DateTime? TaskCompletedDate { get; set; }
		public int IdTaskPriority { get; set; }
		public int IdTaskStatus { get; set; }
		
	}
}

