using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{

    public class LoginUserBase : ILoginUser
    {
        #region Fields And Properties
        protected Dictionary<string, string> _EneRecord { get; set; }
        public bool Exists()
        {
            return _EneRecord.Count > 0;
        }

        private List<KeyValuePair<string, string>> _Agents { get; set; }
        public List<KeyValuePair<string, string>> Agents
        {
            get { return _Agents ?? (_Agents = GetAgents()); }
        }
        
        private Website _Website;
        public  Website Website
        {
            get { return _Website; }
        }
        
        private string _Token { get; set; }
        public string Token
        {
            get { return _Token; }
        }

        

        public string IdUser { get; set; }
        public KeyValuePair<string, string> Country
        {
            get { return !_EneRecord.ContainsKey("AddrCountry") ? new KeyValuePair<string, string>() : new KeyValuePair<string, string>(Convert.ToString(_EneRecord["AddrCountry"]).Split(':')[0], Convert.ToString(_EneRecord["AddrCountry"]).Split(':')[1]); }
        }
        public int IdAccount
        {
            get { return !_EneRecord.ContainsKey("IdAccount") ? -1 : Convert.ToInt32(_EneRecord["IdAccount"]); }
        }
        public string Fax
        {
            get { return !_EneRecord.ContainsKey("AgentFax") ? "" : Convert.ToString(_EneRecord["AgentFax"]); }
        }
        public int IdAccountGroup
        {
            get { return !_EneRecord.ContainsKey("IdAccountGroup") ? -1 : Convert.ToInt32(_EneRecord["IdAccountGroup"]); }
        }
        
        public string Email{ get; set; }
        public string FacebookUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string LinkedInUrl { get; set; }
        public string LoginUserEndecaId { get; set; }

        #endregion

        #region Constructor

        protected LoginUserBase(string IdUser, string UserEmail, string UserFacebookUrl, string UserTwitterUrl, string UserLinkedInUrl, Website Website, RecordType RecordType)
        {
            _Website = Website;
            LoginUserEndecaId = (RecordType == RecordType.Broker) ? String.Format("{0}-b-{1}", this.Website.IdWebsite, IdUser) : String.Format("{0}-a-{1}", this.Website.IdWebsite, IdUser);
            this.IdUser = (RecordType == RecordType.Broker) ? String.Format("{0}-{1}", IdUser, "admin") : IdUser;
            
            EndecaUtility.SetConnection(_Website.IdWebsite);
            _EneRecord = EndecaUtility.GetRecord(LoginUserEndecaId,"IdListing", RecordType);
            
            if (_EneRecord.Count > 0)
            {
                _Token = Guid.NewGuid().ToString().Replace("-", "");
            }
            Email = UserEmail;
            FacebookUrl = UserFacebookUrl;
            TwitterUrl = UserTwitterUrl;
            LinkedInUrl = UserLinkedInUrl;
        }
        #endregion

        #region Virtual Members - Must be overriden in inherited class
        public virtual string Name { get; set; }
        public virtual UserType UserType { get; set; }
        public virtual string Phone { get; set; }
        public virtual string OfficePhone { get; set; }
        protected virtual List<KeyValuePair<string, string>> GetAgents()
        {
            throw new NotImplementedException();
        }
        public virtual Lead GetLead(int IdLead)
        {
            throw new NotImplementedException();
        }

        

        public virtual List<Listing> GetFilteredListings(ActionParams Parameters)
        {
            throw new NotImplementedException();
        }
        public virtual List<Lead> GetLeads(int Mode = 1, string IdLeads = null)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Methods
        #region ProcessAction
        public ProcessActionResult ProcessAction(PageAction Action, ActionParams Parameters)
        {
            try
            {
                bool status = false;
                string message = "";
               

                switch (Action)
                {
                    #region Case UpdateCampaign
                    case PageAction.UpdateCampaignName:

                        CampaignType type = CampaignType.ListingSearch;
                        try
                        {
                            type = (CampaignType) Convert.ToInt32(Parameters.name);
                        }catch
                        {
                            //do nothing 
                        }
                        status = CampaignController.UpdateCampaignName(Parameters.pk, type, Parameters.value);
                        return new ProcessActionResult { Status = status, Message = (status) ? "Campaign name has been updated successfully" : "Error Updating Campaign Name", Data = new { id = Parameters.pk } };
                    
                    case PageAction.UpdateCampaignFreequency:
                        status = CampaignController.UpdateFreequency(Parameters.pk, Convert.ToInt32(Parameters.value));
                        return new ProcessActionResult { Status = status, Message = (status) ? "Campaign freequency has been updated successfully" : "Error Updating Campaign Freequency" };
                    
                    case PageAction.UpdateCampaignStatus:
                        
                        status = CampaignController.UpdateCampaignStatus(Parameters.idcampaign, (CampaignType)Parameters.campaigntype,  Parameters.status);
                        return new ProcessActionResult { Status = status, Message = (status) ? "Campaign status has been updated successfully" : "Error Updating Campaign Status" };
                    case PageAction.UpdateCampaignFilters:

                        EndecaUtility.SetConnection(Website.IdWebsite);
                        Dictionary<string, List<KeyValuePair<string, string>>> searchlookup = EndecaUtility.GetWebsiteFilters(Website.IdWebsite,
                                                                                   new List<string> { "Property Type", "Channel" });
                        string searchPropertyTypes = "";
                        string searchChannel = "";
                        string searchIdregion = "";
                        string searchPriceMax = String.IsNullOrEmpty(Parameters.pricemax) ? "999000000" : Parameters.pricemax;
                        string searchPriceMin = String.IsNullOrEmpty(Parameters.pricemin) ? "0" : Parameters.pricemin;
                        string searchBeds = String.IsNullOrEmpty(Parameters.beds) ? "" : Parameters.beds;
                        string searchBaths = String.IsNullOrEmpty(Parameters.baths) ? "" : Parameters.baths;
                        string searchKeyword = String.IsNullOrEmpty(Parameters.keyword) ? "" : Parameters.keyword;
                        string searchFilters = String.IsNullOrEmpty(Parameters.filters) ? "" : Parameters.filters;

                        if (!String.IsNullOrEmpty(Parameters.propertytype))
                        {
                            //lookup for selected values
                            string[] arrTypes = Parameters.propertytype.Split(',');
                            List<KeyValuePair<string, string>> proptypes = searchlookup["Property Type"];
                            searchPropertyTypes = string.Join(",", proptypes.Where(Kvp => arrTypes.Contains(Kvp.Value.Split('|')[0])).Select(Kvp => Kvp.Key).Distinct().ToArray());
                        }
                        if (!String.IsNullOrEmpty(Parameters.channel))
                        {
                            //lookup for selected values
                            List<KeyValuePair<string, string>> channels = searchlookup["Channel"];
                            var kvChannel = channels.FirstOrDefault(Kvp => Kvp.Value.Split('|')[0] == Parameters.channel);
                            searchChannel = (kvChannel.Equals(default(KeyValuePair<string, string>))) ? "" : kvChannel.Key;
                        }
                        if (!String.IsNullOrEmpty(Parameters.location))
                        {
                            searchIdregion = Parameters.location.Split(':')[1];
                        }

                        status = CampaignController.UpdateFilters(Parameters.idcampaign, searchIdregion, searchKeyword, searchPropertyTypes, searchChannel, Convert.ToInt16(searchBeds), Convert.ToInt16(searchBaths), searchPriceMin, searchPriceMax, searchFilters);

                        return new ProcessActionResult { Status = status, Message = (status) ? "Campaign filters have been updated successfully" : "Error Updating Campaign Filters" };
                   
                    #endregion
                    #region Case AddLeadCampaign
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
                        string serializedFilters = String.IsNullOrEmpty(Parameters.filters) ? "" : Parameters.filters;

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

                        status = CampaignController.AddLeadCompaign(Parameters.idlead, IdUser, Parameters.name, Parameters.mode, propertyTypes, channel,
                                                       idregion, priceMax, priceMin, beds, baths, keyword, serializedFilters);

                        return new ProcessActionResult { Status = status, Message = (status) ? "Campaign has been added successfully" : "Error Adding Campaign" };
                    #endregion
                    #region Case GetSearchFilters
                    case PageAction.GetSearchFilters:
                        EndecaUtility.SetConnection(Website.IdWebsite);
                        Dictionary<string, List<KeyValuePair<string, string>>> filters = EndecaUtility.GetWebsiteFilters(Website.IdWebsite,
                                                                                   new List<string> { "Property Type", "Channel" });
                        if (filters != null)
                        {
                            status = true;
                        }
                        return new ProcessActionResult { Status = status, Message = (status) ? "" : "Error Getting Search Filters", Data = filters };
                    #endregion
                    #region Case UpdateProfile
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
                    #endregion
                    #region Case CreateLead - No IdUser is passed for Broker
                    case PageAction.CreateLead:
                        int idLead = LeadController.CreateLead(IdAccount, IdAccountGroup, Parameters.name, Parameters.email, Parameters.phone, (UserType == UserType.Agent) ? IdUser : "", Parameters.comments, Parameters.leadstatus, Parameters.leadtype);
                        if (idLead > 0)
                        {
                            status = true;
                        }
                        message = (status) ? "" : "Error Creating Lead";
                        return new ProcessActionResult() { Status = status, Message = message, Data = GetLead(idLead) };
                    #endregion
                    #region Case Update
                    case PageAction.Update:
                        status = LeadController.UpdateLead(Parameters.idlead, Parameters.name, Parameters.email, Parameters.phone, Parameters.comments, Parameters.leadstatus, Parameters.leadtype);
                        message = (status) ? "" : "Error Editing Lead";
                        return new ProcessActionResult() { Status = status, Message = message, Data = GetLead(Parameters.idlead) };
                    #endregion
                    #region Case ReassignLead - agent is not authorized
                    case PageAction.ReassignLead:
                        if (UserType == UserType.Agent)
                            return new ProcessActionResult() { Status = false, Message = "UnauthorizedAction" };

                        status = LeadController.ReassignAgentLead(Parameters.idlead, Parameters.idagent);
                        message = (status) ? "" : "Error Reassinging the Lead";
                        return new ProcessActionResult { Status = status, Message = message, Data = GetLead(Parameters.idlead) };
                    #endregion
                    #region Case AddLeadActivity
                    case PageAction.AddLeadActivity:
                        status = LeadController.AddLeadActivity(Parameters.idlead, Parameters.activitytype, Parameters.idagent,
                                                 String.IsNullOrEmpty(Parameters.idrecord) ? "" : Parameters.idrecord,
                                                 String.IsNullOrEmpty(Parameters.comments) ? "" : Parameters.comments);

                        message = (!status) ? "Error Adding Lead Activity" : "";
                        return new ProcessActionResult() { Status = status, Message = message, Data = GetLead(Parameters.idlead) };
                    #endregion
                    #region Delete Lead

                    case PageAction.DeleteLead:
                        status = LeadController.DeleteLead(Parameters.idlead, Parameters.idcontact);
                        return new ProcessActionResult { Status = status, Message = (status) ? "Lead has been deleted" : "Error deleting lead" };
                    

                    #endregion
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
            public List<KeyValuePair<string, int>> GetLatestLeadCount(int Mode)
            {
                return LeadController.GetLatestLeadCount(IdAccount, IdAccountGroup, Mode, (UserType == UserType.Agent) ? IdUser : null);
            }
            public List<KeyValuePair<string, int>> GetLeadStatusCount()
            {
                return LeadController.GetLeadStatusCount(IdAccountGroup, IdAccount, (UserType == UserType.Agent) ? IdUser : null);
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
                return LeadController.GetLatestLeadMessage(IdAccountGroup, Website, (UserType == UserType.Agent) ? -1 : IdAccount, RecordCount, (UserType == UserType.Agent) ? IdUser : null);

            }
            public Listing GetListing(string IdListing)
            {
                return ListingController.GetListing(IdListing, this._Website);
            }
            public List<Listing> GetListingsByIds(string Ids)
            {
                return ListingController.GetListingsByIds(Ids, this._Website.WebsiteUrl);
            }
            public List<ListingSearch> GetListingSearches()
            {
                return CampaignController.GetListingSearches(IdAccount, IdAccountGroup, (UserType == UserType.Agent) ? IdUser : null);
            }
            public List<Workflow> GetWorkflows()
            {
                return CampaignController.GetWorkflows(IdAccount, IdAccountGroup, (UserType == UserType.Agent) ? IdUser : null);
            }
        #endregion
       
    }
}