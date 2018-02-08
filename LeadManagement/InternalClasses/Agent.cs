using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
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

	    public Agent(int IdAppUser, string AppUserName, string AppUserFirstName, string AppUserLastName, int IdAccountGroup,
		    string IdAgent, int IdAccount, string Token,
		    int IdPermissionGroup,
		    string RestrictedViews,
		    string UserEmail,
		    string UserFacebookUrl,
		    string UserTwitterUrl,
		    string UserLinkedInUrl,
		    string UserRealtorProfileUrl,
		    Website Website,
		    String FeatureConfiguration,
		    bool GoogleSyncEnabled,
		    string TemplateHeaderLogo,
		    string IdNotificationPreference,
		    string ContactEmail,
		    string ContactMobile, string ContactWebsite, string InstagramUrl)
		    : base(IdAppUser, AppUserName, AppUserFirstName, AppUserLastName, IdAccountGroup,
			    IdAgent, IdAccount,
			    UserEmail, Token, IdPermissionGroup,
			    RestrictedViews, UserFacebookUrl,
			    UserTwitterUrl, UserLinkedInUrl, UserRealtorProfileUrl,
			    Website, RecordType.Agent, FeatureConfiguration,
			    GoogleSyncEnabled, TemplateHeaderLogo, IdNotificationPreference, ContactEmail,
			    ContactMobile, ContactWebsite, InstagramUrl)
	    {
			var ds = DbHelperSQL.RunProcedure("usp_Utility_GetAgentByAuthenticationToken", new IDataParameter[] { new SqlParameter("@AuthenticationToken", Token) }, "record");

			if (ds.Tables[0].Rows.Count > 0)
			{
				var row = ds.Tables[0].Rows[0];

				Name = row["AgentName"].ToString();
				Phone = row["AgentPhonePrimary"].ToString();
				OfficePhone = row["AgentPhoneOffice"].ToString();
				PhotoUrl = string.IsNullOrEmpty(row["AgentPhoto"].ToString()) ? "http://npgimages.gabriels.net/CRM/emails/profile.png" : row["AgentPhoto"].ToString();
				AgentDecodeSpokenLanguages = row.Table.Columns.Contains("AgentDecodeSpokenLanguages") ? row["AgentDecodeSpokenLanguages"].ToString() : "";
				ProfileImageUrl = row["ProfileImageUrl"].ToString();

				Exists = true;
			}
			else
			{
				ExceptionLogger.LogException(new CRMException(string.Format("Agent initialization: no record returned for WebsiteId [{0}], CRM UserId [{1}], Token [{2}] ", Website.IdWebsite, IdUser, Token)));
			}
		}
		#endregion

		#region Overrides
		public override QueueDripEmailPending GetQueueDripEmailPending(int id)
        {
            return null;
        }
        public override List<Lead> GetLeads(int mode = 1, string idLeads = null, string idAgent = null)
        {
            return LeadController.GetLeads(Configuration.GetBool("allowAgentAccessBrokerContacts") ? null:this.IdUser, this.IdAccount, this.IdAccountGroup, mode, idLeads);
        }

        public override FilteredTableSearchResult GetContacts(string idContacts = null, string idAgent = null, int? idContactGroup = null, string tag = null, int recordsFrom = 0, int? recordsTo = null, string searchTerm = null, string orderBy = "name", bool orderAscending = true)
        {
            return ContactController.GetContacts(Configuration.GetBool("enableAgentContactGroup"), Configuration.GetBool("allowAgentAccessBrokerContacts") ? null : IdUser, IdAccount, IdAccountGroup, idContacts, idContactGroup, tag, recordsFrom, recordsTo, searchTerm, orderBy, orderAscending);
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
            return GetDbAgents(this.IdUser);
        }
        protected override List<AgentInfo> GetBrokerAgents()
        {
            //return GetAgentsByBrokerEndecaId(String.Format("{0}-b-{1}", this.Website.IdWebsite, IdAccount)); 
            return GetDbAgents();
        }

        public override List<AgentInfo> GetRegisteredAgents()
        {
            return GetDbAgents(this.IdUser);
        }

        public override Lead GetLead(int idLead)
        {
            bool allowAgentMindOtherPeopleBusiness = this.Teams.Count > 0 || Configuration.GetBool("allowAgentAccessBrokerContacts");
            Lead lead = LeadController.GetLead(idLead, this.Token, allowAgentMindOtherPeopleBusiness ? "Y":"N") ;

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

        public override AgentBlog GetAgentBlog(int idRecurringEvent)
        {
            //should agent be able to get his own agent blog?
            return GetAgentBlogById(this.IdAppUser);
        }

        public override string GetAgentCMSWebsiteUrl()
        {
            return GetCmsWebsiteUrl();
        }
        #endregion

    }
}
