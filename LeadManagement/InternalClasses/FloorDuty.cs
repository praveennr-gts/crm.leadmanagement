using System;
using System.Data;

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
            this.StartDate = Convert.ToDateTime(Record["StartDate"]).ToShortDateString() + " " + Convert.ToDateTime(Record["StartDate"]).ToShortTimeString();
            this.EndDate = Convert.ToDateTime(Record["EndDate"]).ToShortDateString() + " " + Convert.ToDateTime(Record["EndDate"]).ToShortTimeString();
            this.RoutingIdAgents = Convert.ToString(Record["RoutingIdAgents"]);
            this.RoutingAgentNames = Convert.ToString(Record["RoutingAgentNames"]);
            
        }
    }

   


}