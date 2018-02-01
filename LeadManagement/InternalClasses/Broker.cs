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
    public class Broker : LoginUserBase
    {
        #region Fields and Properties
        public override UserType UserType
        {
            get { return UserType.Broker; }
        }

        
        #endregion

        #region Constructor
        public Broker(int IdAppUser, string AppUserName, string AppUserFirstName, string AppUserLastName, int IdAccountGroup,
			int IdAccount,
			string UserEmail,
			string Token,
			int IdPermissionGroup,
			string RestrictedViews,
			string UserFacebookUrl,
			string UserTwitterUrl,
			string UserLinkedInUrl,
			string UserRealtorProfileUrl,
			Website Website,
			RecordType RecordType,
			string FeatureConfiguration,
			bool GoogleSyncEnabled,
			string TemplateHeaderLogo,
			string IdNotificationPreference,
			string ContactEmail,
			string ContactMobile, string ContactWebsite, string InstagramUrl)
			: base(IdAppUser, AppUserName, AppUserFirstName, AppUserLastName, IdAccountGroup,
				IdAccount.ToString(),
				IdAccount,
				UserEmail,
				Token,
				IdPermissionGroup,
				RestrictedViews,
				UserFacebookUrl,
				UserTwitterUrl,
				UserRealtorProfileUrl,
				UserLinkedInUrl,
				Website,
				RecordType,
				FeatureConfiguration,
				GoogleSyncEnabled,
				TemplateHeaderLogo,
				IdNotificationPreference,
				ContactEmail, ContactMobile, ContactWebsite, InstagramUrl)
		{
			IdUser = RecordType == RecordType.Broker ? string.Format("{0}-{1}", IdUser, "admin") : IdUser;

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
				ExceptionLogger.LogException(new CRMException(string.Format("Broker initialization: no record returned for WebsiteId [{0}], CRM UserId [{1}], Token [{2}] ", Website.IdWebsite, IdUser, Token)));
			}
		}
		#endregion

		#region Overrides
		public override QueueDripEmailPending GetQueueDripEmailPending(int Id)
        {
            return GetQueueDripEmail(Id);
        }
        public override AgentBlog GetAgentBlog(int Id)
        {
            //should we check if id is under the broker account?

            return GetAgentBlogById(Id);
        }
        public override List<Lead> GetLeads(int Mode, string IdLeads, string IdAgent)
        {
            if(string.IsNullOrEmpty(IdAgent))
            {
                //getting all broker leads
                return LeadController.GetLeads(null, this.IdAccount, this.IdAccountGroup, Mode, IdLeads);
            }
            else
            {
                //returning selected agent's leads
                return LeadController.GetLeads(IdAgent, this.IdAccount, this.IdAccountGroup, Mode, IdLeads);
            }
            
        }

        public override FilteredTableSearchResult GetContacts(string IdContacts = null, string IdAgent = null, int? IdContactGroup = null, string Tag = null, int RecordsFrom = 0, int? RecordsTo = null, string SearchTerm = null, string OrderBy = "name", bool OrderAscending = true)
        {
            return ContactController.GetContacts(Configuration.GetBool("enableAgentContactGroup"), IdAgent, IdAccount, IdAccountGroup, IdContacts, IdContactGroup, Tag, RecordsFrom, RecordsTo, SearchTerm, OrderBy, OrderAscending);
        }

        public override List<MyPortfolioUser> GetPortfolioUsers()
        {
            return LeadController.GetPortfolioUser(Website, IdAccount, IdAccountGroup);
        }

      
        
        public override Lead GetLead(int IdLead)
        {
            bool createSickOfficeEnvironment = Configuration.GetBool("allowAgentAccessBrokerContacts");
            Lead lead = LeadController.GetLead(IdLead, this.Token, createSickOfficeEnvironment ? "Y":"N") ;
            if(lead!=null)
            {
                AgentInfo agentInfo = LeadManagementHelper.AgentLookupById(this.Agents, lead.IdAgent);
                lead.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "[unassigned]" : agentInfo.AgentName;
                if (lead.AgentName == "[unassigned]") lead.IdAgent = ""; //change IdAgent if agent is not found (lead detail lead route logic discussion)
            }
            return lead;
        }
        public override bool RemoveContactsTag(string Tag)
        {
            return false;
        }
        protected override List<AgentInfo> GetAgents()
        {
            return GetDBAgents();
            //return GetAgentsByBrokerEndecaId(this.LoginUserEndecaId);
        }

        protected override List<AgentInfo> GetBrokerAgents()
        {
            return GetDBAgents();
            //return GetAgentsByBrokerEndecaId(this.LoginUserEndecaId);
        }
        public override List<AgentInfo> GetRegisteredAgents()
        {
            return GetDBAgents(null, true);
            //return GetAgentsByBrokerEndecaId(this.LoginUserEndecaId);
        }
        
        public override string GetAgentCMSWebsiteUrl()
        {
            return null;
        }

        #endregion
    }


    public class LeadRouting
    {
        public List<string> RoutingAgentList { get; set; }
        public bool Active { get; set; }
        public int RoutingMode { get; set; }
        public LeadRouting()
        {
            RoutingAgentList = new List<string>();
            Active = true;
            RoutingMode = 0;
        }
        public LeadRouting(DataRow Record)
        {
            string list = Convert.ToString(Record["RoutingAgentList"]);
            RoutingAgentList = String.IsNullOrEmpty(list) ? new List<string>() : new List<string>(list.Split(','));
            Active = Convert.ToChar(Record["Active"]) != 'N';
            RoutingMode = Convert.ToInt32(Record["RoutingMode"]);
            
        }
    }

    
}
