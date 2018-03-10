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
	public class LoginUserBase: ApplicationUser, ILoginUser
	{
		#region Fields And Properties

		public bool Exists { get; protected set; }
        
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

		protected LoginUserBase(int idAppUser, string appUserName, string firstName, string lastName, int idAccountGroup, string idUser, int idAccount, string userEmail, string token,
			int idPermissionGroup, string restrictedViews, string userFacebookUrl, string userTwitterUrl, string userLinkedInUrl, string userRealtorProfileUrl,
			Website website, RecordType recordType, string configuration = null, bool googleSyncEnabled = false, string templateHeaderLogo = "", string idNotificationPreference = "1",
			string userContactEmail = null, string userContactMobile = null, string userContactWebsite = null, string userInstagramUrl = null)
		{
			IdUser = idUser;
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

                    

				

					#region Case AddProjectSubmission

					case PageAction.AddProjectSubmission:
					{
						status = ProjectTaskController.AddProjectSubmission(ActionParameters.GetInt("IdTask"),
							ActionParameters.GetString("Comments"),
							ActionParameters.GetString("AttachmentUrl"),
							ActionParameters.GetString("AttachmentName"), IdAppUser) > 0;

						message = !status ? "Error Adding Project Submission" : "";
						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region AddProjectSubmission

					case PageAction.AddProjectSubmissionPM:
					{
						status = ProjectTaskController.AddProjectSubmissionPM(ActionParameters.GetInt("IdTask"),
							IdAppUser, ActionParameters.GetInt("IdTransition"),
							ActionParameters.GetString("Comments"),
							ActionParameters.GetString("AttachmentUrl"),
							ActionParameters.GetString("AttachmentName"),
							ActionParameters.GetInt("TimeSpent"),
							ActionParameters.GetIntOrNull("IsFinal")) > 0;

						message = !status ? "Error Adding Project Submission" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					
					#region AddProjectSubmission

					case PageAction.CompleteWithTimePM:
					{
						status = ProjectTaskController.CompleteWithTimePM(ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"),
							ActionParameters.GetString("Comments"),
							ActionParameters.GetInt("TimeSpent"),
							IdAppUser);

						message = !status ? "Error Completing Project" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region UpdateProjectSubmission

					case PageAction.UpdateProjectSubmission:
					{
						status = ProjectTaskController.UpdateProjectSubmission(ActionParameters.GetInt("IdSubmission"),
							ActionParameters.GetString("Comments"), IdAppUser);
						message = !status ? "Error Adding Project Submission" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region CompleteAEProject

					case PageAction.CompleteAEProject:
					{
						status = ProjectTaskController.CompleteAEProject(ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"),
							ActionParameters.GetString("Comments"),
							ActionParameters.GetInt("TimeSpent"),
							ActionParameters.GetInt("ProjectValue"),
							ActionParameters.GetString("InteractionVia"),
							ActionParameters.Exists("IsCharged") && ActionParameters.GetString("IsCharged") == "Y" ? 1 : 0,
							ActionParameters.Exists("ShowOnListingReport") && ActionParameters.GetString("ShowOnListingReport") == "Y"
								? 1
								: 0,
							ActionParameters.GetInt("Rating"),
							ActionParameters.GetString("AttachmentUrl"),
							ActionParameters.GetString("AttachmentName"),
							IdAppUser);

						message = !status ? "Error Completing AE Project Task" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region CompleteAODTask

					case PageAction.CompleteAODTask:
					{

						status = ProjectTaskController.CompleteAODTask(ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"),
							ActionParameters.GetString("Comments"),
							ActionParameters.GetInt("TimeSpent"),
							IdAppUser);

						message = !status ? "Error Completing AOD Task" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region RejectAODTask

					case PageAction.RejectAODTask:
					{
						status = ProjectTaskController.RejectAODTask(ActionParameters.GetInt("IdTask"), IdAppUser);
						message = !status ? "Error Rejecting AODTask" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region AcceptRequestPM

					case PageAction.AcceptRequestPM:
					{
						status = ProjectTaskController.AcceptRequestPM(ActionParameters.GetInt("IdTask"), IdAppUser,
							ActionParameters.GetInt("IdTransition"));
						message = !status ? "Error Accepting PM Request" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region RejectRequestPM

					case PageAction.RejectRequestPM:
					{
						status = ProjectTaskController.RejectRequestPM(ActionParameters.GetInt("IdTask"), IdAppUser);
						message = !status ? "Error Rejecting PM Request" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region CancelPM

					case PageAction.CancelPM:
					{
						status = ProjectTaskController.CancelRequestPM(ActionParameters.GetInt("IdTask"), IdAppUser,
							ActionParameters.GetInt("IdTransition"));
						message = !status ? "Error Canceling PM Request" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region ClosePM

					case PageAction.ClosePM:
					{
						status = ProjectTaskController.CloseRequestPM(ActionParameters.GetInt("IdTask"), IdAppUser,
							ActionParameters.GetInt("IdTransition"));
						message = !status ? "Error Closing PM Request" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region Reassign

					case PageAction.Reassign:
					{
						status = ProjectTaskController.ReAssignTask(ActionParameters.GetInt("IdTask"), ActionParameters.GetInt("Assignee"),
							IdAppUser);

						message = !status ? "Reassign Error" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region ReassignPM

					case PageAction.ReassignPM:
					{

						status = ProjectTaskController.ReAssignTaskPM(ActionParameters.GetInt("IdTask"), IdAppUser,
							ActionParameters.GetInt("Assignee"));

						message = !status ? "Reassign Error" : "";
						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region PushCustomFormSubmission

					case PageAction.PushCustomFormSubmission:
					{
						status = FormController.PushCustomFormSubmission(ActionParameters.GetInt("IdCustomForm"),
							ActionParameters.GetString("SubmissionData"), Token);
						message = !status ? "Error Processing Custom Form " : "";
						
						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region AddAssistantAvailability

					case PageAction.AddAssistantAvailability:
					{
						status = ProjectTaskController.AddAssistantAvailability(Token,
							ActionParameters.GetInt("IsRepeating"),
							ActionParameters.GetInt("RepeatType"),
							ActionParameters.GetString("StartDate"),
							ActionParameters.GetString("EndDate"),
							ActionParameters.Exists("IdAvailabilityType") ? ActionParameters.GetInt("IdAvailabilityType") : 0);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Availability has been set" : "Error setting availability"
						};
					}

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