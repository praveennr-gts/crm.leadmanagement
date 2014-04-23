using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;


namespace Gabriels.CRM.LeadManagement
{
    public class Agent : LoginUserBase
    {
        #region Fields and Properties
       
        
        public override string Name
        {
            get { return !_EneRecord.ContainsKey("Agent1Name") ? "" : Convert.ToString(_EneRecord["Agent1Name"]); }
        }
        public override UserType UserType
        {
            get { return UserType.Agent; }
        }
        public override string Phone
        {
            get { return !_EneRecord.ContainsKey("AgentPhonePrimary") ? "" : Convert.ToString(_EneRecord["AgentPhonePrimary"]); }
        }
        public override string OfficePhone
        {
            get { return !_EneRecord.ContainsKey("AgentPhoneBroker") ? "" : Convert.ToString(_EneRecord["AgentPhoneBroker"]); }
        }
        
        
        #endregion

        #region Constructor
        public Agent(string IdAgent, string UserEmail, string UserFacebookUrl, string UserTwitterUrl, string UserLinkedInUrl, Website Website, String FeatureConfiguration)
            : base(IdAgent, UserEmail, UserFacebookUrl, UserTwitterUrl, UserLinkedInUrl, Website, RecordType.Agent, FeatureConfiguration)
        { }
        #endregion

        #region Overrides

        public override List<Lead> GetLeads(int Mode = 1, string IdLeads = null)
        {
            return LeadController.GetLeadsByAgentId(this.IdUser, this.IdAccountGroup, Mode, IdLeads);
        }
        public override List<Listing> GetFilteredListings(ActionParams Parameters)
        {
            return ListingController.GetAgentFilteredListings(this.LoginUserEndecaId, this.Website, Parameters);
        }

        protected override List<KeyValuePair<string, string>> GetAgents()
        {
            List<KeyValuePair<string, string>> _agents = new List<KeyValuePair<string, string>>();
            if (!this.Exists()) return _agents;
            _agents.Add(new KeyValuePair<string, string>(this.IdUser, this.Name));
            return _agents;
        }
        public override Lead GetLead(int IdLead)
        {
            Lead lead = LeadController.GetAgentLead(IdLead, this.IdUser);
            lead.AgentName = this.Name;
            return lead;
        }
        #endregion

    }
}
