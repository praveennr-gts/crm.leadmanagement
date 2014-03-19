using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;



namespace Gabriels.CRM.LeadManagement
{

    public class ProcessActionResult
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public Object Data { get; set; }
    }

    public interface LoginUser
    {
        string Token { get; }
        string Name { get; }
        KeyValuePair<string, string> Country { get; }
        string IdUser { get; }
        int IdAccount { get;  }
        UserType UserType { get; }
        string Phone { get;  }
        string Fax { get;  }
        string OfficePhone { get; }

        string Email { get; set; }
        string FacebookUrl { get; set; }
        string TwitterUrl { get; set; }
        string LinkedInUrl { get; set;  }

        List<KeyValuePair<string, string>> Agents { get; }

        
        List<Lead> GetLeads(int Mode = 1, string IdLeads = null);
        List<Listing> GetFilteredListings(ActionParams Parameters);
        
        Lead GetLead(int IdLead);
        Listing GetListing(string IdListing);
        List<LatestLeadMessage> GetLatestLeadMessage(int RecordCount);
        List<KeyValuePair<string, int>> GetLatestLeadCount(int Mode);
        List<KeyValuePair<string, int>> GetLeadStatusCount();
        List<KeyValuePair<string, int>> GetLeadStatus();
        List<KeyValuePair<string, int>> GetLeadType(); 
        List<Listing> GetListingsByIds(string Ids);
        ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters, string SerializedParams = null);

        bool Exists();
        
        Website Website { get; }        
    }
    public class Agent : LoginUser
    {
        #region Fields and Properties
        private Dictionary<string, string> _EneAgent { get; set; }
        private Website _Website;
        private List<KeyValuePair<string, string>> _Agents { get; set; }
        private string _Token { get; set; }

        public string IdAgent { get; set; }

        public string Token
        {
            get { return _Token; }
        }

        public string Name
        {
            get { return !_EneAgent.ContainsKey("Agent1Name") ? "" : Convert.ToString(_EneAgent["Agent1Name"]); }

        }

        KeyValuePair<string, string> LoginUser.Country
        {
           get { return !_EneAgent.ContainsKey("AddrCountry") ? new KeyValuePair<string, string>() : new KeyValuePair<string, string>(Convert.ToString(_EneAgent["AddrCountry"]).Split(':')[0], Convert.ToString(_EneAgent["AddrCountry"]).Split(':')[1]); }
        }

        public KeyValuePair<string, int> Country
        {
            get { throw new NotImplementedException(); }
        }

        public string Email { get; set; }
        public string FacebookUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string LinkedInUrl { get; set; }

        public string EndecaAgentId { get; set; }
        public UserType UserType
        {
            get { return UserType.Agent; }
        }

        public string Phone
        {
            get { return !_EneAgent.ContainsKey("AgentPhonePrimary") ? "" : Convert.ToString(_EneAgent["AgentPhonePrimary"]); }
        }

        public string Fax
        {
            get { return !_EneAgent.ContainsKey("AgentFax") ? "" : Convert.ToString(_EneAgent["AgentFax"]); }
        }

        public string OfficePhone
        {
            get { return !_EneAgent.ContainsKey("AgentPhoneBroker") ? "" : Convert.ToString(_EneAgent["AgentPhoneBroker"]); }
        }

        public List<KeyValuePair<string, string>> Agents
        {
            get { return _Agents ?? (_Agents = GetAgents()); }
        }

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
        public string IdUser
        {
            get { return IdAgent; }

        }
        #endregion

        #region Constructor
        public Agent(string IdAgent, string UserEmail, string UserFacebookUrl, string UserTwitterUrl,  string UserLinkedInUrl,  Website Website)
        {
            this.IdAgent = IdAgent;
            _Website = Website;
            EndecaAgentId = String.Format("{0}-a-{1}", _Website.IdWebsite, IdAgent);
            EndecaUtility.SetConnection(_Website.IdWebsite);
            _EneAgent = EndecaUtility.GetRecord(EndecaAgentId);
           
           if(_EneAgent.Count > 0)
           {
               _Token = Guid.NewGuid().ToString().Replace("-", "");
           }

           Email = UserEmail;
           FacebookUrl = UserFacebookUrl;
           TwitterUrl = UserTwitterUrl;
           LinkedInUrl = UserLinkedInUrl;
           
           
        }
        #endregion

        #region Methods

        #region ProcessAction
        public ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters, string SerializedParams = null)
        {
            //TODO: deside on the functionality - whether its supported by broker or agent or both - for now added in both
            try
            {
                bool status = false;
                string message = "";
                switch (Action)
                {
                    case PageAction.AddLeadCampaign:
                        EndecaUtility.SetConnection(Website.IdWebsite);
                        Dictionary<string, List<KeyValuePair<string, string>>> lookup = EndecaUtility.GetWebsiteFilters(Website.IdWebsite,
                                                                                   new List<string> { "Property Type", "Channel" });
                        string propertyTypes = "";
                        string channel = "";
                        string idregion = "";
                        string priceMax = String.IsNullOrEmpty(Parameters.pricemax) ? "" : Parameters.pricemax;
                        string priceMin = String.IsNullOrEmpty(Parameters.pricemin) ? "" : Parameters.pricemin;
                        string beds = String.IsNullOrEmpty(Parameters.beds) ? "" : Parameters.beds;
                        string baths = String.IsNullOrEmpty(Parameters.baths) ? "" : Parameters.baths;
                        string keyword = String.IsNullOrEmpty(Parameters.keyword) ? "" : Parameters.keyword;

                        if (!String.IsNullOrEmpty(Parameters.propertytype))
                        {
                            //lookup for selected values
                            string[] arrTypes = Parameters.propertytype.Split(',');
                            List<KeyValuePair<string, string>> proptypes = lookup["Property Type"];
                            propertyTypes = string.Join(",", proptypes.Where(Kvp => arrTypes.Contains(Kvp.Value.Split('|')[0])).Select(Kvp => Kvp.Key).Distinct().ToArray());
                        }
                        if (!String.IsNullOrEmpty(Parameters.channel))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> channels = lookup["Channel"];
                            var kvChannel = channels.FirstOrDefault(Kvp => Kvp.Value.Split('|')[0] == Parameters.channel);
                            channel = (kvChannel.Equals(default(KeyValuePair<string, string>))) ? "" : kvChannel.Key;
                        }
                        if (!String.IsNullOrEmpty(Parameters.location))
                        {
                            idregion = Parameters.location.Split(':')[1];
                        }

                        status = LeadController.AddLeadCompaign(Parameters.idlead, IdUser, Parameters.name, Parameters.mode, propertyTypes, channel,
                                                       idregion, priceMax, priceMin, beds, baths, keyword, SerializedParams);

                        return new ProcessActionResult { Status = status, Message = (status) ? "Campaign has been added successfully" : "Error Adding Campaign" };
                    case PageAction.GetSearchFilters:
                        EndecaUtility.SetConnection(Website.IdWebsite);
                        Dictionary<string, List<KeyValuePair<string, string>>> filters = EndecaUtility.GetWebsiteFilters(Website.IdWebsite,
                                                                                   new List<string> { "Property Type", "Channel" });
                        if (filters != null)
                        {
                            status = true;
                        }
                    return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error Getting Search Filters", Data = filters };
                    case PageAction.UpdateProfile:
                        DataRow appUser = AuthenticationManager.UpdateAppUser(Email, Parameters.password,
                                                                              Parameters.facebookurl,
                                                                              Parameters.twitterurl,
                                                                              Parameters.linkedinurl);
                        if (appUser != null)
                        {
                            status = true;
                            FacebookUrl = Parameters.facebookurl;
                            TwitterUrl = Parameters.twitterurl;
                            LinkedInUrl = Parameters.linkedinurl;
                        }
                        message = (status) ? "" : "Error Updating Profile";
                        return new ProcessActionResult() { Status = status, Message = message };
                    case PageAction.CreateLead:
                        int idLead = LeadController.CreateLead(IdAccount, IdAccountGroup, Parameters.name, Parameters.email, Parameters.phone, IdAgent, Parameters.comments, Parameters.leadstatus, Parameters.leadtype);
                        if (idLead > 0)
                        { 
                            status = true;
                        }
                        message = (status) ? "" : "Error Creating Lead";
                        return new ProcessActionResult(){Status=status, Message= message, Data = GetLead(idLead)};
                    case PageAction.Update:
                        status = LeadController.UpdateLead(Parameters.idlead, Parameters.name, Parameters.email, Parameters.phone, Parameters.comments, Parameters.leadstatus, Parameters.leadtype);
                        message = (status) ? "" : "Error Editing Lead";
                        return new ProcessActionResult(){Status=status, Message= message, Data = GetLead(Parameters.idlead)};
                    case PageAction.ReassignLead:
                        return new ProcessActionResult(){Status=false, Message= "UnauthorizedAction"};
                    case PageAction.AddLeadActivity:
                        status = LeadController.AddLeadActivity(Parameters.idlead, Parameters.activitytype, Parameters.idagent,
                                                 String.IsNullOrEmpty(Parameters.idrecord) ? "" : Parameters.idrecord,
                                                 String.IsNullOrEmpty(Parameters.comments) ? "" : Parameters.comments);

                        message = (!status) ? "Error Adding Lead Activity" : "";

                        return new ProcessActionResult() { Status = status, Message = message, Data = GetLead(Parameters.idlead) };
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("ProcessAction Agent ", ex));
                return new ProcessActionResult() { Status = false, Message = "Error Processing Action" };
            }
            return new ProcessActionResult() { Status = false, Message = "" };
        }
        #endregion

        /// <summary>
        ///  returns true if Agent is initialized and eneRecord contains data
        /// </summary>
        public bool Exists()
        {
            return _EneAgent.Count > 0;
        }

        public List<KeyValuePair<string, int>> GetLatestLeadCount(int Mode)
        {
            return LeadController.GetLatestLeadCount(IdAccount, IdAccountGroup, Mode, IdAgent );
        }

        public List<KeyValuePair<string, int>> GetLeadStatusCount()
        {
            return LeadController.GetLeadStatusCount(IdAccountGroup,  IdAccount, IdAgent);
        }

        public List<KeyValuePair<string, int>> GetLeadStatus()
        {
            return LeadController.GetLeadStatus(IdAccount, IdAccountGroup);
        }

        public List<KeyValuePair<string, int>> GetLeadType()
        {
            return LeadController.GetLeadType(IdAccount, IdAccountGroup);
        }

        public List<LatestLeadMessage> GetLatestLeadMessage(int RecordCount)
        {
            return LeadController.GetAgentLatestLeadMessage(IdAgent, IdAccountGroup, Website, RecordCount);
        }
       
        public List<Lead> GetLeads(int Mode = 1, string IdLeads = null)
        {
            return LeadController.GetLeadsByAgentId(this.IdAgent, this.IdAccountGroup, Mode, IdLeads);
        }
        public Lead GetLead(int IdLead)
        {
            Lead lead = LeadController.GetAgentLead(IdLead, this.IdAgent);
            lead.ContactNameAgent = this.Name;
            return lead;
        }

        public Listing GetListing(string IdListing)
        {
            return ListingController.GetListing(IdListing, this._Website);
        }
        public List<Listing> GetFilteredListings(ActionParams Parameters)
        {
            return ListingController.GetAgentFilteredListings(this.EndecaAgentId, this.Website, Parameters);
        }

        public List<Listing> GetListingsByIds(string Ids)
        {
            return ListingController.GetListingsByIds(Ids, this._Website.WebsiteUrl);
        }

        #endregion

        #region HelperMethods
        private List<KeyValuePair<string, string>> GetAgents()
        {
            List<KeyValuePair<string, string>> _agents = new List<KeyValuePair<string, string>>();
            if (!this.Exists()) return _agents;
            _agents.Add(new KeyValuePair<string, string>(this.IdAgent, this.Name));
            return _agents;
        }
        #endregion

    }
}
