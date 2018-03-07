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
	

        public override Lead GetLead(int idLead)
        {
            bool allowAgentMindOtherPeopleBusiness = this.Teams.Count > 0 || Configuration.GetBool("allowAgentAccessBrokerContacts");
            Lead lead = LeadController.GetLead(idLead, this.Token, allowAgentMindOtherPeopleBusiness ? "Y":"N") ;

            if(lead!=null)
            {
                if (this.Configuration.GetBool("enableGTS") || allowAgentMindOtherPeopleBusiness)
                {
                    AgentInfo agentInfo = LeadManagementHelper.AgentLookupById(UserController.GetBrokerAgents(), lead.IdAgent);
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
