using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;



namespace Gabriels.CRM.LeadManagement
{
    public class AgentInfo
    {
        public string AgentName { get; set; }
        public string AgentId { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public int IdTeam { get; set; }
        public string TeamName { get; set; }

        public AgentInfo()
        {
        }
        public AgentInfo(DataRow Record, bool SetToken = false)
        {
                AgentName = (Record.Table.Columns.Contains("AgentNameFirst")) ? Convert.ToString(Record["AgentNameFirst"]) : "";
                AgentName +=  (Record.Table.Columns.Contains("AgentNameLast")) ? " " + Convert.ToString(Record["AgentNameLast"]) : "";
                AgentName = AgentName.Trim();

                AgentId = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
                TeamName =  "";
                IdTeam = (Record.Table.Columns.Contains("IdTeam")) ? Convert.ToInt16(Record["IdTeam"]) : 0;
                Email = (Record.Table.Columns.Contains("AgentEmail")) ? Convert.ToString(Record["AgentEmail"]) : "";
                Token = "";
                if (SetToken)
                {
                    Token = (Record.Table.Columns.Contains("AuthenticationToken")) ? Convert.ToString(Record["AuthenticationToken"]) : "";
                }
            
        }
    }

    public class CSVAgentInfo
    {
        public string AdvertiserName { get; set; }
        public string AgentAddress { get; set; }
        public string AgentAddress2 { get; set; }
        public string AgentName { get; set; }
        public string AgentEmail1 { get; set; }
        public string AgentPhone1 { get; set; }
        public string AgentPhone2 { get; set; }

    }

}
