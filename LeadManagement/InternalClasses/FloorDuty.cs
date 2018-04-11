using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class FloorDuty
    {

        
        public String FloorDutyName { get; set; }
        public String StartDate { get; set; }
        public string EndDate { get; set; }
        public string RoutingIdAgents { get; set; }
        public string RoutingAgentNames { get; set; }
       

        public FloorDuty(DataRow Record)
        {
            this.FloorDutyName = Convert.ToString(Record["FloorDutyName"]);
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			StartDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["StartDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
			EndDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["EndDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
            this.RoutingIdAgents = Convert.ToString(Record["RoutingIdAgents"]);
            this.RoutingAgentNames = Convert.ToString(Record["RoutingAgentNames"]);
            
        }
    }

   


}