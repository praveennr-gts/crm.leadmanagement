using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;



namespace Gabriels.CRM.LeadManagement
{

    public class ProcessActionResult
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        

        public ProcessActionResult(bool Status,  string Message)
        {
            this.Status = Status;
            this.Message = Message;
            //we can add more properties say error enum to find a matching prompt on js to display
        }

        
    }

    public interface LoginUser
    {
        string GetName();
        List<Lead> GetLeads();
        List<Listing> GetListings();
        Lead GetLead(int IdLead);
        Listing GetListing(string IdListing);
        List<LatestLeadMessage> GetLatestLeadMessage();
        List<int>  GetLatestLeadCount();
        List<Listing> GetListingsByIds(string Ids);
        ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters);
        List<KeyValuePair<string, string>> GetAgents(); 
        Website Website { get; }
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

        public string AgentEmail
        {
            get { return !_EneAgent.ContainsKey("Agent1Email") ? "" : Convert.ToString(_EneAgent["Agent1Email"]); }
            set { }
        }

        private Dictionary<string, string> _EneAgent { get; set; }

      

        public Listing GetListing(string IdListing)
        {
            return ListingController.GetListing(IdListing, this._Website);
        }

        public List<int> GetLatestLeadCount()
        {
            return LeadController.GetAgentLatestLeadCount(this.IdAgent, this.IdAccountGroup);
        }

        public List<Listing> GetListingsByIds(string Ids)
        {
            return ListingController.GetListingsByIds(Ids, this._Website.WebsiteUrl);
        }

        public List<LatestLeadMessage> GetLatestLeadMessage()
        {
            return LeadController.GetAgentLatestLeadMessage(IdAgent, IdAccountGroup);
        }
        public ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters)
        {
            //TODO: deside on the functionality - whether its supported by broker or agent or both - for now added in both
            try
            {
                bool status = false;
                string message = "";
                switch (Action)
                {
                    case PageAction.CreateLead:
                        status = LeadController.CreateLead(IdAccount, IdAccountGroup, Parameters.name, Parameters.email, Parameters.phone, IdAgent, Parameters.comments, Parameters.leadstatus, Parameters.leadtype);
                        message = (status) ? "" : "Error Creating Lead";
                        return new ProcessActionResult(status, message);
                    case PageAction.UpdateLead:
                        status = LeadController.UpdateLead(Parameters.idlead, Parameters.name, Parameters.email, Parameters.phone, Parameters.comments, Parameters.leadstatus, Parameters.leadtype);
                       message = (status) ? "" : "Error Editing Lead";
                        return new ProcessActionResult(status, message);
                    case PageAction.ReassignLead:
                        return new ProcessActionResult(false,  "UnauthorizedAction");
                    case PageAction.AddLeadActivity:
                        status =  LeadController.AddLeadActivity(Parameters.idlead, Parameters.activitytype, Parameters.idagent,
                                                 String.IsNullOrEmpty(Parameters.idrecord) ? "" : Parameters.idrecord,
                                                 String.IsNullOrEmpty(Parameters.comments) ? "" : Parameters.comments);
                        
                        message = (!status)? "Error Adding Lead Activity" : "";

                        return new ProcessActionResult(status, message);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("ProcessAction Agent ", ex));
                return new ProcessActionResult(false, "Error Processing Action");
            }
            return new ProcessActionResult(false, "");
        }

        public List<KeyValuePair<string, string>> GetAgents()
        {
            List<KeyValuePair<string, string>> _agents = new List<KeyValuePair<string, string>>();
            if (!this.Exists()) return _agents;
            
            _agents.Add(new KeyValuePair<string, string>(this.IdAgent, this.AgentName));
            return _agents;
        }
        
        private Website _Website;
        public Website Website
        {
            get { return _Website; }
        }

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
            EndecaAgentId = String.Format("{0}-a-{1}", _Website.IdWebsite, IdAgent);
            //EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
            EndecaUtility.SetConnection(_Website.IdWebsite);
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
            return ListingController.GetAgentActiveListings(this.EndecaAgentId, this.Website);
        }

        public string GetName()
        {
            return this.AgentName;
        }
    }
}
