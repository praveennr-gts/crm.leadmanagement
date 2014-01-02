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
    public interface LoginUser
    {
        string GetName();
        List<Lead> GetLeads();
        List<Listing> GetListings();
        Lead GetLead(int IdLead);

        Listing GetListing(string IdListing);
        List<Listing> GetListingsByIds(string Ids); 
        bool ProcessAction(PageAction Action, ActionParams Parameters);
        List<KeyValuePair<string, string>> GetAgents(); 

        int IdWebsite { get;  }
        string WebsiteUrl { get;  }
    }

    public class Agent : LoginUser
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

        private Website _Website;

        public Listing GetListing(string IdListing)
        {
            return ListingController.GetListing(IdListing, this.WebsiteUrl);
        }

        public List<Listing> GetListingsByIds(string Ids)
        {
            return ListingController.GetListingsByIds(Ids, this.WebsiteUrl);
        }

        public bool ProcessAction(PageAction Action, ActionParams Parameters)
        {
            return false;
        }

        public List<KeyValuePair<string, string>> GetAgents()
        {
            List<KeyValuePair<string, string>> _agents = new List<KeyValuePair<string, string>>();
            if (!this.Exists()) return _agents;
            
            _agents.Add(new KeyValuePair<string, string>(this.IdAgent, this.AgentName));
            return _agents;
        }

        public int IdWebsite { get { return _Website.IdWebsite; } }
        public string WebsiteUrl { get { return _Website.WebsiteUrl; }         }

        public int IdAccountGroup
        {
            get { return !_EneAgent.ContainsKey("IdAccountGroup") ? -1 : Convert.ToInt32(_EneAgent["IdAccountGroup"]); }
        }
        public int IdAccount
        {
            get { return !_EneAgent.ContainsKey("IdAccount") ? -1 : Convert.ToInt32(_EneAgent["IdAccount"]); }
        }

        public Agent(Dictionary<string, string> EneAgent, Website Website)
        {
            _EneAgent = EneAgent;
            _Website = Website;
        }

        public Agent(string IdAgent, Website Website)
        {
            this.IdAgent = IdAgent;
            _Website = Website;
            EndecaAgentId = String.Format("{0}-a-{1}", IdWebsite, IdAgent);
            EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
            _EneAgent = EndecaUtility.GetRecord(EndecaAgentId);
        }

        public List<Lead> GetLeads()
        {
            return LeadController.GetLeadsByAgentId(this.IdAgent, this.IdAccountGroup);
        }

        public Lead GetLead(int IdLead)
        {
            return LeadController.GetAgentLead(IdLead, this.IdAgent);
        }

        public List<Listing> GetListings()
        {
            return ListingController.GetAgentActiveListings(this.EndecaAgentId, this.WebsiteUrl);
        }

        public string GetName()
        {
            return this.AgentName;
        }
    }
}
