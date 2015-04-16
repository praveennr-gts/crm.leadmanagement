using System;
using System.Collections.Generic;
using System.Data;




namespace Gabriels.CRM.LeadManagement
{
    public class Team
    {
        public int IdTeam { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<AgentInfo> Agents { get; set; }
        public bool Active { get; set; }

        public Team()
        {
        }
        public Team(DataRow Record)
        {
            IdTeam = (Record.Table.Columns.Contains("IdTeam")) ? Convert.ToInt16(Record["IdTeam"]) : 0;
            Name = (Record.Table.Columns.Contains("Name")) ? Convert.ToString(Record["Name"]) : "";
            Description = (Record.Table.Columns.Contains("Description")) ? Convert.ToString(Record["Description"]) : "";
            Active = (Record.Table.Columns.Contains("Active")) && (Convert.ToString(Record["Description"]) == "Y");
            Agents = new List<AgentInfo>();
        }

    }

   

}
