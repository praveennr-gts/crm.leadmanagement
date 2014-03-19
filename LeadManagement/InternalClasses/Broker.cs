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
    public class Broker : LoginUser
    {
        #region Fields and Properties

        private Dictionary<string, string> _EneBroker { get; set; }
        private Website _Website;
        private List<KeyValuePair<string, string>> _Agents { get; set; }
        private string _Token { get; set; }
        public Website Website
        {
            get { return _Website; }
        }
        public int IdAccountGroup
        {
            get { return !_EneBroker.ContainsKey("IdAccountGroup") ? -1 : Convert.ToInt32(_EneBroker["IdAccountGroup"]); }
            set { }
        }
        public int IdAccount
        {
            get { return !_EneBroker.ContainsKey("IdAccount") ? -1 : Convert.ToInt32(_EneBroker["IdAccount"]); }
            set { }
        }
        public UserType UserType
        {
            get { return UserType.Broker; }
        }

        public string Phone
        {
            get { return !_EneBroker.ContainsKey("Agent1Phone2") ? "" : Convert.ToString(_EneBroker["Agent1Phone2"]); }
        }

        public string Fax
        {
            get { return !_EneBroker.ContainsKey("AgentFax") ? "" : Convert.ToString(_EneBroker["AgentFax"]); }
        }

        public string OfficePhone
        {
            get { return !_EneBroker.ContainsKey("BrokerPhonePrimary") ? "" : Convert.ToString(_EneBroker["BrokerPhonePrimary"]); }
        }

        public List<KeyValuePair<string, string>> Agents
        {
            get { return _Agents ?? (_Agents = GetAgents()); }
        }

        public string Token
        {
            get { return _Token; }
        }

        public string Name
        {
            get { return !_EneBroker.ContainsKey("BrokerName") ? "" : Convert.ToString(_EneBroker["BrokerName"]); }
        }

        public KeyValuePair<string, string> Country
        {
            get { return !_EneBroker.ContainsKey("AddrCountry") ? new KeyValuePair<string, string>() : new KeyValuePair<string, string>(Convert.ToString(_EneBroker["AddrCountry"]).Split(':')[0], Convert.ToString(_EneBroker["AddrCountry"]).Split(':')[1]); }
        }

        public string Email { get; set; }
        public string FacebookUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string LinkedInUrl { get; set; }
        public string IdUser
        {
            get { return String.Format("{0}-{1}", IdAccount.ToString(), "admin"); }

        }
        public string EndecaBrokerId
        {
            get { return !_EneBroker.ContainsKey("IdListing") ? "" : Convert.ToString(_EneBroker["IdListing"]); }
        }
        
        #endregion

        #region Constructor
        public Broker(int IdAccount, string UserEmail, string UserFacebookUrl, string UserTwitterUrl, string UserLinkedInUrl, Website Website)
        {
            
            _Website = Website;
            string EndecaAccountId = String.Format("{0}-b-{1}", this.Website.IdWebsite, IdAccount);
            EndecaUtility.SetConnection(_Website.IdWebsite);
            _EneBroker = EndecaUtility.GetRecord(EndecaAccountId, "IdListing", RecordType.Broker);
            if(_EneBroker.Count > 0 )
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
        public bool Exists()
        {
            return _EneBroker.Count > 0;
        }
       
        #region ProcessAction
        public ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters, String SerializedParams = null)
        {
            try
            {
                bool status = false;
                string message = "";


                switch (Action)
                {
                    case PageAction.AddLeadCampaign:
                        //identical to agent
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
                        

                        if(!String.IsNullOrEmpty(Parameters.propertytype))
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
                            channel = (kvChannel.Equals(default(KeyValuePair<string, string>))) ? "": kvChannel.Key;
                        }
                        if(!String.IsNullOrEmpty(Parameters.location))
                        {
                            idregion = Parameters.location.Split(':')[1];
                        }

                        status = LeadController.AddLeadCompaign(Parameters.idlead, IdUser, Parameters.name, Parameters.mode, propertyTypes, channel,
                                                       idregion, priceMax, priceMin, beds, baths, keyword, SerializedParams);

                        return new ProcessActionResult { Status = status, Message = (status) ? "Campaign has been added successfully" : "Error Adding Campaign" };
                    case PageAction.GetSearchFilters :
                        EndecaUtility.SetConnection(Website.IdWebsite);
                        Dictionary<string, List<KeyValuePair<string, string>>> filters = EndecaUtility.GetWebsiteFilters(Website.IdWebsite,
                                                                                   new List<string>
                                                                                     {"Property Type", "Channel"});
                        if(filters != null)
                        {
                            status = true;
                        }
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error Getting Search Filters", Data = filters};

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
                        return new ProcessActionResult() { Status = status, Message = message};
                        break;
                    case PageAction.CreateLead:
                       int idLead = LeadController.CreateLead(IdAccount, IdAccountGroup, Parameters.name, Parameters.email, Parameters.phone, "", Parameters.comments, Parameters.leadstatus, Parameters.leadtype);
                       if (idLead > 0)
                        { 
                            status = true;
                        }
                        message = (status) ? "" : "Error Creating Lead";
                        return new ProcessActionResult{Status=status, Message= message, Data = GetLead(idLead)};
                    case PageAction.Update:
                        status = LeadController.UpdateLead(Parameters.idlead, Parameters.name, Parameters.email, Parameters.phone, Parameters.comments, Parameters.leadstatus, Parameters.leadtype);
                        message = (status) ? "" : "Error Editing Lead";
                        return new ProcessActionResult { Status = status, Message = message, Data = GetLead(Parameters.idlead) };
                    case PageAction.ReassignLead:
                        status = LeadController.ReassignAgentLead(Parameters.idlead, Parameters.idagent);
                        message = (status) ? "" : "Error Reassinging the Lead";
                        return new ProcessActionResult{ Status = status, Message = message, Data = GetLead(Parameters.idlead) };
                    case PageAction.AddLeadActivity:
                        status = LeadController.AddLeadActivity(Parameters.idlead, Parameters.activitytype, Parameters.idagent,
                                             String.IsNullOrEmpty(Parameters.idrecord) ? "" : Parameters.idrecord,
                                             String.IsNullOrEmpty(Parameters.comments) ? "" : Parameters.comments);
                        message = (status) ? "" : "Error Adding Lead Activity";
                        return new ProcessActionResult { Status = status, Message = message, Data = GetLead(Parameters.idlead) };
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("ProcessAction ", ex));
                return new ProcessActionResult() { Status = false, Message = "Error Process Action" };
               
            }
            return new ProcessActionResult() { Status = false, Message = "Error Process Action" };
        }
        #endregion

        public List<KeyValuePair<string, int>> GetLatestLeadCount(int Mode)
        {
            return LeadController.GetLatestLeadCount(IdAccount, IdAccountGroup, Mode);
        }

        public List<KeyValuePair<string, int>> GetLeadStatusCount()
        {
            return LeadController.GetLeadStatusCount(IdAccountGroup, IdAccount);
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
            return LeadController.GetBrokerLatestLeadMessage(IdAccount, IdAccountGroup, Website, RecordCount);
        }
       
        public List<Listing> GetListingsByIds(string Ids)
        {
            return ListingController.GetListingsByIds(Ids, this._Website.WebsiteUrl);
        }
        
        public List<Lead> GetLeads(int Mode, string IdLeads)
        {
            return LeadController.GetLeadsByBrokerId(this.IdAccount, this.IdAccountGroup, Mode , IdLeads);
        }
        public Lead GetLead(int IdLead)
        {
             Lead lead = LeadController.GetBrokerLead(IdLead, this.IdAccount);
             KeyValuePair<string, string> kvpIdName =
                                     LeadManagementHelper.AgentLookupById(this.Agents, lead.ContactIdAgent);

             lead.ContactNameAgent = kvpIdName.Value;
             return lead;
        }
        public Listing GetListing(string IdListing)
        {
            return ListingController.GetListing(IdListing, this._Website);
        }
        public List<Listing> GetFilteredListings(ActionParams Parameters)
        {
            return ListingController.GetBrokerFilteredListings(this.EndecaBrokerId, this.Website, Parameters);
        }

        #endregion

        #region HelperMethod

        private List<KeyValuePair<string, string>> GetAgents()
        {
            List<KeyValuePair<string, string>> agents = new List<KeyValuePair<string, string>>();
            if (this.Exists())
            {
                EndecaUtility.SetConnection(Website.IdWebsite);
                IEnumerable<Dictionary<string, string>> eneResult = EndecaUtility.GetBrokerAgents(this.EndecaBrokerId, new List<string>
                                                                 {
                                                                     "AdvertiserListingURL",
                                                                     "AdvertiserName",
                                                                     "Agent1Email",
                                                                     "Agent1Email2",
                                                                     "Agent1Name",
                                                                     "Agent1Phone1",
                                                                     "Agent1Phone2",
                                                                     "Agent1Photo",
                                                                     "AgentActiveListingsCount",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdAgentForeignKey",
                                                                     "IdBroker",
                                                                     "IdClient",
                                                                     "IdListing"
                                                                 });

                foreach (Dictionary<string, string> record in eneResult)
                {
                    string idAgent = Convert.ToString(record["IdListing"]);
                    if (!String.IsNullOrEmpty(idAgent))
                    {
                        string[] parts = idAgent.Split('-');
                        idAgent = (parts.Length > 3) ? String.Format("{0}-{1}", parts[2], parts[3]) : idAgent;
                    }
                    agents.Add(new KeyValuePair<string, string>(idAgent, Convert.ToString(record["Agent1Name"])));
                }
                agents = agents.OrderBy(A => A.Value).ToList();
            }
            return agents;
        }
        #endregion
    }

}
