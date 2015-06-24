using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadCore;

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
        public Agent(int IdAccountGroup, string IdAgent, int IdAccount, string Token, int IdPermissionGroup, string RestrictedViews, string UserEmail, string UserFacebookUrl, string UserTwitterUrl, string UserLinkedInUrl, string UserLeadRoutingEnabled, Website Website, String FeatureConfiguration, bool GoogleSyncEnabled, string TemplateHeaderLogo)
            : base(IdAccountGroup, IdAgent, IdAccount, UserEmail, Token, IdPermissionGroup, RestrictedViews, UserFacebookUrl, UserTwitterUrl, UserLinkedInUrl, UserLeadRoutingEnabled, Website, RecordType.Agent, FeatureConfiguration, GoogleSyncEnabled, TemplateHeaderLogo)
        { }
        #endregion

        #region Overrides

        public override ProcessActionResult GetLeads(int Mode = 1, string IdLeads = null, string IdAgent = null)
        {
            return LeadController.GetLeads(Configuration.GetBool("allowAgentAccessBrokerContacts") ? null:this.IdUser, this.IdAccount, this.IdAccountGroup, Mode, IdLeads);
        }

        public override ProcessActionResult GetContacts(int Mode = 1, string IdContacts = null, string IdAgent = null)
        {
            return ContactController.GetContacts(Configuration.GetBool("allowAgentAccessBrokerContacts") ? null : this.IdUser, this.IdAccount, this.IdAccountGroup, Mode, IdContacts);
        }

        public override List<MyPortfolioUser> GetPortfolioUsers()
        {
            //no permissions
            return new List<MyPortfolioUser>();
        }

        public override Notification GetLeadRoutingList()
        {
            return NotificationController.GetLeadRoutingList(IdAccountGroup, IdAccount, this.IdUser);
        }

        protected override List<AgentInfo> GetAgents()
        {
            //List<AgentInfo> _agents = new List<AgentInfo>();
            //if (!this.Exists()) return _agents;
            //_agents.Add(new AgentInfo{AgentId=this.IdUser, AgentName=this.Name, Email= this.Email});
            //return _agents;
            return GetDBAgents(this.IdUser);
        }
        protected override List<AgentInfo> GetBrokerAgents()
        {
            //return GetAgentsByBrokerEndecaId(String.Format("{0}-b-{1}", this.Website.IdWebsite, IdAccount)); 
            return GetDBAgents();
        }

        public override List<AgentInfo> GetRegisteredAgents()
        {
            return GetDBAgents(this.IdUser);
        }

        public override Lead GetLead(int IdLead)
        {
            bool allowAgentMindOtherPeopleBusiness = Configuration.GetBool("allowAgentAccessBrokerContacts");
            Lead lead = LeadController.GetLead(IdLead, this.Token, allowAgentMindOtherPeopleBusiness ? "Y":"N") ;

            if(lead!=null)
            {
                if (this.Configuration.GetBool("enableGTS") || allowAgentMindOtherPeopleBusiness)
                {
                    AgentInfo agentInfo = LeadManagementHelper.AgentLookupById(this.BrokerAgents, lead.IdAgent);
                    lead.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
                }
                else
                {
                    lead.AgentName = this.Name;
                }
                
            }
            return lead;
        }
        #endregion

    }
}
