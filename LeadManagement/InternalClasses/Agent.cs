using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadCore.Exceptions;


namespace Gabriels.CRM.LeadManagement
{
    public class Agent
    {
        /// <summary>
        /// IdAgent - contains account and id
        /// </summary>
        public string IdAgent { get; set; }

        /// <summary>
        /// Endeca agent id - contains websiteid, recordtype and idagent
        /// </summary>
        public string EndecaAgentId { get; set; }

        /// <summary>
        /// calls Endeca and checks if Agent exists in Endeca
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public bool Exists()
        {
          return _EneAgent.Count > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        public String AgentName
        {
            get { return !_EneAgent.ContainsKey("Agent1Name") ? "" : Convert.ToString(_EneAgent["Agent1Name"]); }
            set { }
        }
       
        private Dictionary<string, string> _EneAgent { get; set; }
        
        public int IdWebsite { get; set; }
        public int IdAccountGroup
        {
            get { return !_EneAgent.ContainsKey("IdAccountGroup") ? -1 : Convert.ToInt32(_EneAgent["IdAccountGroup"]); }
            set { }
        }
        public int IdAccount
        {
            get { return !_EneAgent.ContainsKey("IdAccount") ? -1 : Convert.ToInt32(_EneAgent["IdAccount"]); }
            set { }
        }

        public Agent(Dictionary<string, string> EneAgent, int WebsiteId)
        {
            _EneAgent = EneAgent;
            IdWebsite = WebsiteId;
        }
        public Agent(string ID, int WebsiteId)
        {
            EndecaAgentId = String.Format("{0}-a-{1}",  WebsiteId, ID);
            IdAgent = ID;
            IdWebsite = WebsiteId;
            EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
            _EneAgent = EndecaUtility.GetRecord(EndecaAgentId);
        }
        }

    }
