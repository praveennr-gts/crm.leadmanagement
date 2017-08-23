using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadCore;
using LeadManagement.InternalClasses;

namespace Gabriels.CRM.LeadManagement
{
    public class Agent : LoginUserBase
    {
        #region Fields and Properties
       
        public override UserType UserType
        {
            get { return UserType.Agent; }
        }
        

        #endregion

        #region Constructor
        public Agent(int IdAppUser, string AppUserName,string AppUserFirstName, string AppUserLastName, int IdAccountGroup, string IdAgent, int IdAccount, string Token, 
            int IdPermissionGroup, 
            string RestrictedViews, 
            string UserEmail, 
            string UserFacebookUrl, 
            string UserTwitterUrl, 
            string UserLinkedInUrl,
            string UserRealtorProfileUrl,
            string UserLeadRoutingEnabled, 
            Website Website, 
            String FeatureConfiguration, 
            bool GoogleSyncEnabled, 
            string TemplateHeaderLogo, 
            string IdNotificationPreference,
            string ContactEmail, string ContactMobile, string ContactWebsite, string InstagramUrl)
            : base(IdAppUser, AppUserName,  AppUserFirstName, AppUserLastName, IdAccountGroup, 
            IdAgent, IdAccount, 
            UserEmail, Token, IdPermissionGroup, 
            RestrictedViews, UserFacebookUrl, 
            UserTwitterUrl, UserLinkedInUrl, UserRealtorProfileUrl,
            UserLeadRoutingEnabled, Website, RecordType.Agent, 
            FeatureConfiguration, GoogleSyncEnabled, TemplateHeaderLogo, IdNotificationPreference,
            ContactEmail, ContactMobile,  ContactWebsite,  InstagramUrl)
        { }
        #endregion

        #region Overrides
        public override QueueDripEmailPending GetQueueDripEmailPending(int id)
        {
            return null;
        }
        public override List<Lead> GetLeads(int Mode = 1, string IdLeads = null, string IdAgent = null)
        {
            return LeadController.GetLeads(Configuration.GetBool("allowAgentAccessBrokerContacts") ? null:this.IdUser, this.IdAccount, this.IdAccountGroup, Mode, IdLeads);
        }

        public override FilteredTableSearchResult GetContacts(string IdContacts = null, string IdAgent = null, int? IdContactGroup = null, string Tag = null, int RecordsFrom = 0, int? RecordsTo = null, string SearchTerm = null, string OrderBy = "name", bool OrderAscending = true)
        {
            return ContactController.GetContacts(Configuration.GetBool("enableAgentContactGroup"), Configuration.GetBool("allowAgentAccessBrokerContacts") ? null : IdUser, IdAccount, IdAccountGroup, IdContacts, IdContactGroup, Tag, RecordsFrom, RecordsTo, SearchTerm, OrderBy, OrderAscending);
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
        public override bool RemoveContactsTag(string Tag)
        {
            return ContactController.RemoveContactsTag(this.IdUser, IdAccount, IdAccountGroup, Tag);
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
            bool allowAgentMindOtherPeopleBusiness = this.Teams.Count > 0 || Configuration.GetBool("allowAgentAccessBrokerContacts");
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

        public override AgentBlog GetAgentBlog(int Id)
        {
            //should agent be able to get his own agent blog?
            return GetAgentBlogById(this.IdAppUser);
        }

        public override string GetAgentCMSWebsiteUrl()
        {
            return GetCMSWebsiteUrl();
        }
        #endregion

    }
}
