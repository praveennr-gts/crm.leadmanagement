using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class FollowUpLeadConfiguration
	{
		public int IdWebsite { get; set; }

		public String Rules { get; set; }

		public TimeSpan DailyRunTime { get; set; }
		
		public TimeSpan WeeklyRunTime { get; set; }
		
		public TimeSpan MonthlyRunTime{ get; set; }

		public String Configuration { get; set; }
	}
}
