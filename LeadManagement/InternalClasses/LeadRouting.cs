using System;
using System.Collections.Generic;
using System.Data;



namespace Gabriels.CRM.LeadManagement
{
    
    public class LeadRouting
    {
        public List<string> RoutingAgentList { get; set; }
        public bool Active { get; set; }
        public int RoutingMode { get; set; }
        public LeadRouting()
        {
            RoutingAgentList = new List<string>();
            Active = true;
            RoutingMode = 0;
        }
        public LeadRouting(DataRow Record)
        {
            string list = Convert.ToString(Record["RoutingAgentList"]);
            RoutingAgentList = String.IsNullOrEmpty(list) ? new List<string>() : new List<string>(list.Split(','));
            Active = Convert.ToChar(Record["Active"]) != 'N';
            RoutingMode = Convert.ToInt32(Record["RoutingMode"]);

        }
    }


}
