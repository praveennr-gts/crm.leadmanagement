using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class FollowUpLeadConfigurationInfo
	{
		public int IdWebsite { get; set; }

		public String Rules { get; set; }

		public TimeSpan DailyRunTime { get; set; }
		
		public TimeSpan WeeklyRunTime { get; set; }
		
		public TimeSpan MonthlyRunTime{ get; set; }

		public String Configuration { get; set; }
	}
}
