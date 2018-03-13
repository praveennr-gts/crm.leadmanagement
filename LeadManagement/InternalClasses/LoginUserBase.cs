using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using System.Security.Cryptography;
using System.Text;
using LeadManagement.InternalClasses;
using LeadManagement.Utilities;

// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
	public class LoginUserBase: ApplicationUser
	{
		#region Fields And Properties

		
        
		public List<Team> Teams { get; }
		public Website Website { get; }
		public int IdPermissionGroup { get; }
		public string IdUser { get; set; }
		public string Name { get; protected set; }
		public  string Phone { get; protected set; }
		public  string OfficePhone { get; protected set; }
		public string PhotoUrl { get; protected set; }
		public string AgentDecodeSpokenLanguages { get; protected set; }
		public string ProfileImageUrl { get; set; }
		

		#endregion

		#region Constructor

		public LoginUserBase(
            int idAppUser, 
            string appUserName, 
            string firstName, 
            string lastName, 
            int idAccountGroup, 
            string idUser, 
            int idAccount, 
            string userEmail, 
            string token,
			int idPermissionGroup, 
            string restrictedViews, 
            string userFacebookUrl, 
            string userTwitterUrl, 
            string userLinkedInUrl, 
            string userRealtorProfileUrl,
			Website website, 
            RecordType recordType, 
            string configuration = null, 
            bool googleSyncEnabled = false, 
            string templateHeaderLogo = "", 
            string idNotificationPreference = "1",
			string userContactEmail = null, 
            string userContactMobile = null, 
            string userContactWebsite = null, 
            string userInstagramUrl = null)
		{
			
			IdAccount = idAccount;
			IdAccountGroup = idAccountGroup;
			IdAppUser = idAppUser;
			AppUserName = appUserName;
			FirstName = firstName;
			LastName = lastName;
			RecordType = recordType;
			Token = token;
			Email = userEmail;

			ContactEmail = userContactEmail;
			ContactMobile = userContactMobile;
			ContactWebsite = userContactWebsite;

			Website = website;
			IdPermissionGroup = idPermissionGroup;
			RestrictedViews = string.IsNullOrEmpty(restrictedViews) ? new List<string>() : restrictedViews.Split(',').ToList();

			FacebookUrl = userFacebookUrl;
			TwitterUrl = userTwitterUrl;
			LinkedInUrl = userLinkedInUrl;
			RealtorProfileUrl = userRealtorProfileUrl;
			InstagramUrl = userInstagramUrl;
			IdNotificationPreference = idNotificationPreference;
			Configuration = new Configuration(configuration, website, idAccountGroup, idAccount);

			HeaderLogo = templateHeaderLogo;
			GoogleSyncEnabled = googleSyncEnabled;
            
            IdUser = idUser;

			switch (recordType)
			{
				case RecordType.Virtual:
					{
						IDataParameter[] parameters = { new SqlParameter("@IdAccount", idAccount), new SqlParameter("@IdAccountGroup", idAccountGroup) };

						try
						{
							var ds = DbHelperSQL.RunProcedure("usp_CRM_GetVirtualAccount", parameters, "record");
							if (ds.Tables[0].Rows.Count > 0)
							{
								ProfileImageUrl = ds.Tables[0].Rows[0]["ProfileImageUrl"].ToString();
							}
						}
						catch (Exception)
						{
							//log the error
						}

						IdUser = string.Format("{0}-{1}", idUser, "virtual");
						break;
					}
                default: {
                        //Agent and Broker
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


                        }
                        else
                        {
                            ExceptionLogger.LogException(new CRMException(string.Format("User initialization: no record returned for WebsiteId [{0}], CRM UserId [{1}], Token [{2}] ", Website.IdWebsite, IdUser, Token)));
                        }
                        break;
                        
                    }
			}
		}

        #endregion

		
		#region ProcessAction

		public ProcessActionResult ProcessAction(PageAction action, ActionParams ActionParameters)
		{
			try
			{
				bool status = false;
				string message;

				switch (action)
				{
				
					#region Case UpdateProfile

					/*case PageAction.UpdateProfile:
					{
						var appUser = AuthenticationManager.UpdateAppUser(Email, ActionParameters.GetString("password"),
							ActionParameters.GetString("facebookurl"),
							ActionParameters.GetString("twitterurl"),
							ActionParameters.GetString("IdNotificationPreference"),
							ActionParameters.GetString("linkedinurl"),
							ActionParameters.GetString("RealtorProfileUrl"),
							leadRoutingEnabled: ActionParameters.GetString("LeadRoutingEnabled"),
							contactEmail: ActionParameters.GetString("ContactEmail"),
							contactMobile: ActionParameters.GetString("ContactMobile"),
							contactWebsite: ActionParameters.GetString("ContactWebsite"),
							instagramUrl: ActionParameters.GetString("InstagramUrl"),
							profileImageUrl: ActionParameters.GetString("ProfileImageUrl"));
						if (appUser != null)
						{
							status = true;
							FacebookUrl = ActionParameters.GetString("facebookurl");
							TwitterUrl = ActionParameters.GetString("twitterurl");
							LinkedInUrl = ActionParameters.GetString("linkedinurl");
							RealtorProfileUrl = ActionParameters.GetString("RealtorProfileUrl");
							IdNotificationPreference = ActionParameters.GetString("IdNotificationPreference");
							ContactEmail = ActionParameters.GetString("ContactEmail");
							ContactMobile = ActionParameters.GetString("ContactMobile");
							ContactWebsite = ActionParameters.GetString("ContactWebsite");
							InstagramUrl = ActionParameters.GetString("InstagramUrl");
							LeadRoutingEnabled = ActionParameters.GetString("LeadRoutingEnabled");
							ProfileImageUrl = Convert.ToString(appUser["ProfileImageUrl"]);
							
						}
						message = status ? "" : "Error Updating Profile";
						return new ProcessActionResult() {Status = status, Message = message};
					}*/

					#endregion
                    

				
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException( new CRMException(string.Format("ProcessAction [{0}] - ActionParameters [{1}]", Enum.GetName(typeof(PageAction), action), LeadManagementHelper.Serialize(ActionParameters)), ex));
				return new ProcessActionResult
				{
					Status = false, Message = "ErrorProcessingAction"
				};
			}

			return new ProcessActionResult
			{
				Status = false, Message = "ErrorProcessingAction"
			};
		}

		#endregion
	   
	}

}
                            
       

   
                        



                    

                   