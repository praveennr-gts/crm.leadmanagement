using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
	public class AODAssistantAvailability
	{
		#region fields and properties
		public int IdAvailability { get; set; }
		public int IdAppUser { get; set; }
		public string Title { get; set; }
		public string StartDate { get; set; }
		public string EndDate { get; set; }
		public string Name { get; set; }
		public int IdAvailabilityType { get; set; }
		#endregion
		#region Constructors
		public AODAssistantAvailability() { }

		public AODAssistantAvailability(DataRow Record)
		{
			IdAppUser = (!Record.Table.Columns.Contains("IdAppUser") || Record["IdAppUser"] is DBNull) ? 0 : Convert.ToInt32(Record["IdAppUser"]);
			IdAvailability = (!Record.Table.Columns.Contains("IdAvailability") || Record["IdAvailability"] is DBNull) ? 0 : Convert.ToInt32(Record["IdAvailability"]);
			Title = (Record.Table.Columns.Contains("Title")) ? Convert.ToString(Record["Title"]) : "";

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			StartDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));
			EndDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["EndDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));
			StartDate = Convert.ToString(Record["StartDate"]);
			EndDate = Convert.ToString(Record["EndDate"]);

			Name = (!Record.Table.Columns.Contains("Name") || Record["Name"] is DBNull) ? "" : Convert.ToString(Record["Name"]);
			IdAvailabilityType = (!Record.Table.Columns.Contains("AvailabilityType") || Record["AvailabilityType"] is DBNull) ? 1 : Convert.ToInt32(Record["AvailabilityType"]);
		}
		#endregion
	}
}