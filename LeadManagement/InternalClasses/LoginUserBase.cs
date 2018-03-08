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

		public ProcessActionResult ProcessAction(PageAction action, ActionParams actionParameters)
		{
			try
			{
				bool status = false;
				string message;

				// get campaign type from call
				var campaignTypeId = actionParameters.GetInt("campaigntype");
				var campaignType = Enum.IsDefined(typeof(CampaignType), campaignTypeId) ? (CampaignType)campaignTypeId : CampaignType.ListingSearch;

				switch (action)
				{
				
					#region Update RsvpEvent

					case PageAction.UpdateRsvpEvent:
					{
						status = CalendarController.UpdateRsvpEvent(
							actionParameters.GetInt("idRsvpEvent"),
							actionParameters.GetString("name"),
							actionParameters.GetString("description"),
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? "Y"
									: "N")
								: null,
							actionParameters.GetInt("ParticipantLimit"),
							actionParameters.GetString("Active"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating RSVP event" : "Error updating RSVP event"
						};

					}

					#endregion

					#region Case CreateTeam

					case PageAction.CreateTeam:
					{
						var idTeam = TeamController.CreateTeam(IdAccountGroup,
							IdAccount,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("IdAgentList"),
							actionParameters.GetString("IdAgentTeamLeaderList"));

						if (idTeam == -1)
						{
							return new ProcessActionResult
							{
								Data = null,
								Status = false
							};

						}

						return new ProcessActionResult
						{
							Data = new
							{
								idTeam = idTeam
							},
							Status = true
						};
					}

					#endregion

					#region Case UpdateTeam

					case PageAction.UpdateTeam:
					{
						status = TeamController.UpdateAgentTeam(actionParameters.GetInt("IdTeam"),
							actionParameters.GetString("Name"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("IdAgentList"),
							actionParameters.GetString("IdAgentTeamLeaderList"),
							actionParameters.GetString("Active"));

						return new ProcessActionResult
						{
							Data = null,
							Status = status,
							Message = status ? "Error Updating Team" : "Success Updating Team"
						};
					}

					#endregion

					#region Case DeleteTeam

					case PageAction.DeleteTeam:
					{
						status = TeamController.DeleteTeam(actionParameters.GetInt("IdTeam"));
						return new ProcessActionResult
						{
							Data = null,
							Status = status,
							Message = status ? "Error Deleting Team" : "Success Deleting Team"
						};
					}

					#endregion

					#region Case AddServiceProvider

					case PageAction.AddServiceProvider:
					{
						string strerror;

						var kvpStatus = ServiceProviderController.AddServiceProvider(actionParameters.GetInt("IdServiceProviderCategory"),
							IdAccount,
							IdAccountGroup,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Email"),
							actionParameters.GetString("Phone"),
							actionParameters.GetString("Company"),
							actionParameters.GetString("ExtraInfo"),
							actionParameters.GetString("Tag"));

						if (kvpStatus.Key > -1)
						{
							status = true;
							strerror = "";

						}
						else
						{
							strerror = kvpStatus.Value;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = strerror
						};
					}

					#endregion

					#region Case ReviewServiceProvider

					case PageAction.ReviewServiceProvider:
					{
						status = ServiceProviderController.ReviewServiceProvider(
							actionParameters.GetInt("IdServiceProvider"),
							IdUser,
							actionParameters.GetInt("Rating"),
							actionParameters.GetString("Comments"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Reviewing Service Provider"
						};
					}

					#endregion

					#region Case UpdateServiceProvider

					case PageAction.UpdateServiceProvider:
					{
						status = ServiceProviderController.UpdateServiceProvider(IdAppUser, actionParameters.GetInt("IdServiceProvider"),
							actionParameters.GetInt("IdServiceProviderCategory"),
							actionParameters.GetString("Name"),
							actionParameters.GetString("Email"),
							actionParameters.GetString("Phone"),
							actionParameters.GetString("Company"),
							actionParameters.GetString("ExtraInfo"),
							actionParameters.GetString("Tag"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success Updating Service Provider" : "Error Updating Service Provider",
							Data = new {serviceProvider = status ? ServiceProviderController.GetServiceProvider(actionParameters.GetInt("IdServiceProvider")) : null}
						};
					}

					#endregion

					#region Case DeleteServiceProvider

					case PageAction.DeleteServiceProvider:
					{
						status = ServiceProviderController.DeleteServiceProvider(actionParameters.GetInt("IdServiceProvider"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success Deleting Service Provider" : "Error Deleting Service Provider"
						};
					}

					#endregion

					#region Case AddPocketListing

					case PageAction.AddPocketListing:
					{
						var idListing = ListingController.AddPocketListing(actionParameters.GetString("listinginfo"),
							IdAccountGroup, IdAccount,
                            RecordType == RecordType.Agent ? IdUser: null );
						status = idListing != -1;

						return new ProcessActionResult
						{
							Status = status,
							Data = idListing,
							Message = status ? "" : "Error Adding Pocket Listing"
						};
					}

					#endregion

					#region Case UpdatePocketListing

					case PageAction.UpdatePocketListing:
					{
						status = ListingController.UpdatePocketListing(actionParameters.GetInt("idlisting"), Token,
							actionParameters.GetString("listinginfo"), actionParameters.GetString("active"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "" : "Error Updating Pocket Listing"
						};
					}

					#endregion

					#region Case UpdateCampaign - Status
			

					case PageAction.CreateDripMarketingWorkflow:
					{
						var iddripmarketingworkflow =
							CampaignController.CreateDripMarketingWorkflow(actionParameters.GetString("Name"),
								actionParameters.GetString("Description"),
								actionParameters.GetIntOrNull(
									"IdDripMarketingWorkflow"), IdAccount,
								IdAccountGroup,
                                RecordType == RecordType.Agent ? IdUser : null,
								FixedDate: actionParameters.Exists("FixedDate") ? actionParameters.GetString("FixedDate") : "N");
						var success = iddripmarketingworkflow > 0;

						return new ProcessActionResult
						{
							Status = success,
							Data = new {id = iddripmarketingworkflow},
							Message = success ? "Success Creating Drip Workflow" : "Error Creating Drip Workflow"
						};
					}

					case PageAction.UpdateDripMarketingWorkflow:
					{
						var updateDripWorkflowStatus =
							CampaignController.UpdateDripMarketingWorkflow(actionParameters.GetInt("IdDripMarketingWorkflow"),
								actionParameters.GetString("Name"),
								actionParameters.GetString("Description"),
								Token,
								actionParameters.Exists("FixedDate") ? (actionParameters.GetString("FixedDate") == "Y" ? 'Y' : 'N') : 'N');

						return new ProcessActionResult
						{
							Status = updateDripWorkflowStatus,
							Message = updateDripWorkflowStatus ? "Success Updating Drip Workflow" : "Error Updating Drip Workflow"
						};
					}

					case PageAction.CreateDripMarketingWorkflowTask:
					{
						var idDripMarketingWorkflowTask = CampaignController.CreateDripMarketingWorkflowTask(Token,
							actionParameters.GetInt("IdDripMarketingWorkflow"),
							actionParameters.GetInt("TaskType"),
							actionParameters.Exists("DelayUnit") ? actionParameters.GetInt("DelayUnit") : -1,
							actionParameters.Exists("DelayValue") ? actionParameters.GetInt("DelayValue") : -1,
							actionParameters.GetString("ScheduledDate"),
							actionParameters.GetString("WorkflowTaskDescription"),
							actionParameters.GetString("Email_Subject"),
							actionParameters.GetString("Email_Body"),
							actionParameters.GetString("CalendarEvent_Title"),
							actionParameters.GetString("CalendarEvent_Description"));

						return new ProcessActionResult
						{
							Status = idDripMarketingWorkflowTask > 0,
							Data = new {id = idDripMarketingWorkflowTask},
							Message =
								idDripMarketingWorkflowTask > 0 ? "Success Creating Drip Workflow Task" : "Error Creating Drip Workflow Task"
						};
					}

					case PageAction.UpdateDripMarketingWorkflowTask:
					{
						var statusUpdateTask = CampaignController.UpdateDripMarketingWorkflowTask(Token,
							actionParameters.GetInt("IdDripMarketingWorkflow"),
							actionParameters.GetInt("IdDripMarketingWorkflowTask"),
							actionParameters.GetInt("TaskType"),
							actionParameters.Exists("DelayUnit") ? actionParameters.GetInt("DelayUnit") : -1,
							actionParameters.Exists("DelayValue") ? actionParameters.GetInt("DelayValue") : -1,
							actionParameters.GetString("ScheduledDate"),
							actionParameters.GetString("WorkflowTaskDescription"),
							actionParameters.GetString("Email_Subject"),
							actionParameters.GetString("Email_Body"),
							actionParameters.GetString("CalendarEvent_Title"),
							actionParameters.GetString("CalendarEvent_Description"));

						return new ProcessActionResult
						{
							Status = statusUpdateTask,
							Data = null,
							Message = statusUpdateTask ? "Success Updating Drip Workflow Task" : "Error Updating Drip Workflow Task"
						};
					}

					
					case PageAction.UpdateCampaignStatus:
					{
						status = CampaignController.UpdateCampaignStatus(actionParameters.GetInt("idcampaign"), campaignType,
							actionParameters.GetBool("status"));
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Campaign status has been updated successfully"
									: "Error Updating Campaign Status"
						};
					}

                    #endregion

                 

					#region Case UpdateDripMarketingCampaign:

					case PageAction.UpdateDripMarketingCampaign:
					{
						status = CampaignController.UpdateDripMarketingCampaign(
							actionParameters.GetInt("IdDripEmail"),
							actionParameters.GetString("Subject"),
							actionParameters.GetString("Body"),
							actionParameters.GetString("ProcessStatus"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Updating Campaign"
						};
					}

					#endregion

					#region Case AddDripMarketingCampaignRecipients

					case PageAction.AddDripMarketingCampaignRecipients:
					{
						var dtype = actionParameters.Exists("type")
							? actionParameters.GetInt("type")
							: (int) CampaignType.DripMarketing;

						var idleads = actionParameters.GetString("idleads");

						if (!string.IsNullOrEmpty(idleads))
						{
							var leads = idleads.Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries);
							foreach (var idlead in leads)
							{
								status = CampaignController.AddDripMarketingCampaign(IdAppUser, Convert.ToInt32(idlead),
									actionParameters.GetInt("dripmarketingworkflow"),
									IdUser,
									actionParameters.GetString("StartDate"),
									actionParameters.GetString("IdListing"),
									IdAccount,
									IdAccountGroup,
                                    RecordType == RecordType.Agent ? IdUser: ""  ,
                                    dtype);
							}

							return new ProcessActionResult
							{
								Status = status,
								Message =
									status ? "" : "Error Adding Some of the selected recipients"
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Error Adding Recipients"
							};
						}
					}

					#endregion

					#region Case AddDripMarketingCampaign

					case PageAction.AddDripMarketingCampaign:
					{
						var driptype = actionParameters.Exists("type")
							? actionParameters.GetInt("type")
							: (int) CampaignType.DripMarketing;

						status = CampaignController.AddDripMarketingCampaign(IdAppUser, actionParameters.GetInt("idlead"),
							actionParameters.GetInt("dripmarketingworkflow"),
							IdUser,
							actionParameters.GetString("StartDate"),
							actionParameters.GetString("IdListing"),
							IdAccount,
							IdAccountGroup,
                            RecordType == RecordType.Agent ? IdUser : "",
							driptype);

						List<DripMarketingCampaign> dripMarketing = null;
						if (status)
						{
							if (driptype == (int) CampaignType.DripMarketing)
							{
								dripMarketing = CampaignController.GetDripMarketingCampaignsByIdLead(actionParameters.GetInt("idlead"), Token);
							}
							else if (driptype == (int) CampaignType.ListingDripWorkflow)
							{
								dripMarketing =
									CampaignController.GetDripMarketingCampaignsByIdListing(
										actionParameters.GetString("IdListing"), Token);
							}
						}

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "" : "Error Adding Campaign",
							Data = new {DripCampaigns = status ? dripMarketing : null}
						};
					}

					#endregion

					#region Case UpdateProfile

					case PageAction.UpdateProfile:
					{
						var appUser = AuthenticationManager.UpdateAppUser(Email, actionParameters.GetString("password"),
							actionParameters.GetString("facebookurl"),
							actionParameters.GetString("twitterurl"),
							actionParameters.GetString("IdNotificationPreference"),
							actionParameters.GetString("linkedinurl"),
							actionParameters.GetString("RealtorProfileUrl"),
							leadRoutingEnabled: actionParameters.GetString("LeadRoutingEnabled"),
							contactEmail: actionParameters.GetString("ContactEmail"),
							contactMobile: actionParameters.GetString("ContactMobile"),
							contactWebsite: actionParameters.GetString("ContactWebsite"),
							instagramUrl: actionParameters.GetString("InstagramUrl"),
							profileImageUrl: actionParameters.GetString("ProfileImageUrl"));
						if (appUser != null)
						{
							status = true;
							FacebookUrl = actionParameters.GetString("facebookurl");
							TwitterUrl = actionParameters.GetString("twitterurl");
							LinkedInUrl = actionParameters.GetString("linkedinurl");
							RealtorProfileUrl = actionParameters.GetString("RealtorProfileUrl");
							IdNotificationPreference = actionParameters.GetString("IdNotificationPreference");
							ContactEmail = actionParameters.GetString("ContactEmail");
							ContactMobile = actionParameters.GetString("ContactMobile");
							ContactWebsite = actionParameters.GetString("ContactWebsite");
							InstagramUrl = actionParameters.GetString("InstagramUrl");
							LeadRoutingEnabled = actionParameters.GetString("LeadRoutingEnabled");
							ProfileImageUrl = Convert.ToString(appUser["ProfileImageUrl"]);
							
						}
						message = status ? "" : "Error Updating Profile";
						return new ProcessActionResult() {Status = status, Message = message};
					}

					#endregion

					#region Case CreateLead - No IdUser is passed for Broker

					case PageAction.CreateLead:
					{
						var idLead = LeadController.CreateLead(Token, IdAccount, IdAccountGroup, actionParameters.GetString("name"),
							actionParameters.GetString("email"),
							actionParameters.GetString("phone"),
                            RecordType == RecordType.Agent ? IdUser : actionParameters.GetString("idagent"),
							actionParameters.GetString("comments"),
							actionParameters.GetInt("leadstatus"),
							actionParameters.GetInt("leadtype"),
                            RecordType == RecordType.Agent ? null : actionParameters.GetString("leadflag"));
                            

                        if (idLead > 0)
						{
							status = true;
						}

						message = status ? "" : "Error Creating Lead";
						return new ProcessActionResult() {Status = status, Message = message, Data = LeadController.GetLead(idLead)};
					}

					#endregion

					#region Case CreateOpenHouse Lead

					case PageAction.CreateOpenHouseLead:
					{
						var id = LeadController.CreateOpenHouseLead(Website,
							IdAccount,
							IdAccountGroup,
							actionParameters.GetString("name"),
							actionParameters.GetString("email"),
							actionParameters.GetString("phone"),
							actionParameters.GetString("idrecord"));

						if (id > 0)
						{
							status = true;
						}

						message = status ? "" : "Error Creating Lead";

						//TODO: maybe later we will need the lead object ; for now lets return id only
						return new ProcessActionResult() {Status = status, Message = message, Data = id};
					}

					#endregion

					//TODO: Remove - the functionality of ImportLead will be moved to utility
					#region ImportLead

					case PageAction.ImportLead:
					{
						var idImportedLead = LeadController.ImportLead(actionParameters.GetString("name"),
							actionParameters.GetString("location"),
							actionParameters.GetString("office"),
							actionParameters.GetString("url"));
						
							if (idImportedLead > 0)
						{
							status = true;
						}

						message = status ? "" : "Error Creating Lead";
						return new ProcessActionResult
						{
							Status = status, Message = message, Data = LeadController.GetLead(idImportedLead)
						};
					}

					#endregion

					#region Case Update

					case PageAction.Update:
					{
						status = LeadController.UpdateLead(Token, actionParameters.GetInt("idlead"), actionParameters.GetString("name"),
							actionParameters.GetString("email"), actionParameters.GetString("phone"),
							actionParameters.GetString("comments"),
							actionParameters.GetInt("leadstatus"),
							actionParameters.GetInt("leadtype"),
                            RecordType == RecordType.Agent ? null: actionParameters.GetString("LeadFlag"));

						message = status ? "" : "Error Editing Lead";
						return new ProcessActionResult
						{
							Status = status,
							Message = message,
							Data = new {lead = LeadController.GetLead(actionParameters.GetInt("idlead"))}
						};
					}

					#endregion

					#region UpdateLeadStatus (Converts GTSLead To Customer, Converts GTSLead to Lost)

					case PageAction.UpdateLeadStatus:
					{
						status = LeadController.UpdateLeadStatus(Token, actionParameters.GetInt("IdLead"),
							actionParameters.GetInt("leadstatus"),
							actionParameters.GetString("Reason"),
							actionParameters.GetString("Competitor"),
							actionParameters.GetString("Comments"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Success converting the lead",
							Data = null
						};
					}

					#endregion

					#region Case ReassignLead - agent is not authorized

					case PageAction.ReassignLead:
					{
						if (RecordType == RecordType.Agent && Teams.Count == 0 && !Configuration.GetBool("enableGTS"))
							return new ProcessActionResult() {Status = false, Message = "ErrorAuthorizingAction"};

						status = LeadController.ReassignAgentLead(IdAppUser, actionParameters.GetInt("idlead"),
							actionParameters.GetString("idagent"),
							actionParameters.GetString("comments"),
							string.IsNullOrEmpty(actionParameters.GetString("ShouldNotifyAgentByEmail"))
								? "Y"
								: actionParameters.GetString("ShouldNotifyAgentByEmail"));

						return new ProcessActionResult
						{
							Status = status, Message = "", Data = new {lead = LeadController.GetLead(actionParameters.GetInt("idlead"))}
						};
					}

					#endregion

					#region Case AddLeadActivity

					case PageAction.AddLeadActivity:
					{
						status = LeadController.AddLeadActivity(IdAppUser, actionParameters.GetInt("idlead"),
							actionParameters.GetInt("activitytype"),
                            RecordType == RecordType.Agent ? IdUser : null,
							string.IsNullOrEmpty(actionParameters.GetString("comments"))
								? ""
								: actionParameters.GetString("comments"),
							actionParameters.Exists("idcontact")
								? actionParameters.GetInt("IdContact")
								: -1,
							actionParameters.GetString("idrecord"));

						message = !status ? "Error Adding Lead Activity" : "";
						return new ProcessActionResult()
						{
							Status = status,
							Message = message,
							Data = new {lead = LeadController.GetLead(actionParameters.GetInt("idlead"))}
						};
					}

					#endregion

					#region Case Delete Lead

					case PageAction.DeleteLead:
					{
						var markAsSpam = !string.IsNullOrEmpty(actionParameters.GetString("markAsSpam")) && actionParameters.GetString("markAsSpam") == "Yes";

						status = LeadController.DeleteLead(actionParameters.GetInt("idlead"), actionParameters.GetInt("idcontact"), markAsSpam);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Lead has been deleted " + (markAsSpam ? " and marked as spam" : "") : "Error deleting lead"
						};
					}
					#endregion

					#region Case Delete Contacts

					case PageAction.DeleteLeads:
					{
						var leadstodelete = actionParameters.GetString("idleads").Contains(",")
							? actionParameters.GetString("idleads").Split(new[] {","}, StringSplitOptions.RemoveEmptyEntries)
							: new[] {actionParameters.GetString("idleads")};
						var statusDeleteLeads = true;

						foreach (var l in leadstodelete)
						{
							statusDeleteLeads = LeadController.DeleteLead(Convert.ToInt32(l), 0);
						}

						return new ProcessActionResult
						{
							Status = statusDeleteLeads,
							Message = statusDeleteLeads ? "Leads have been deleted" : "Error deleting some leads"
						};
					}

					#endregion

					#region Case Add LeadReferrals

					case PageAction.AddLeadReferralSources:
					{
						status = LeadController.AddLeadReferralSources(IdAppUser,
							actionParameters.GetString("Sources"));

						message = status ? "" : "Error Adding Lead Referral Sources";
						return new ProcessActionResult() {Status = status, Message = message};
					}

					#endregion

					#region Case Add LeadReferrals

					case PageAction.AddLeadReferralInfo:
					{
						status = LeadController.AddLeadReferralInfo(IdAppUser,
							actionParameters.GetInt("IdLead"),
							actionParameters.GetString("Date"),
							actionParameters.GetString("ReferralSource"),
							actionParameters.GetString("ReferralAgent"),
							actionParameters.GetString("ReceivingBroker"),
							actionParameters.GetString("BrokerContact"),
							actionParameters.GetString("PhoneNo"),
							actionParameters.GetString("ClientName"),
							actionParameters.GetString("ClientPhoneNo"),
							actionParameters.GetString("Service"),
							actionParameters.GetString("Address"),
							actionParameters.GetString("Category"),
							actionParameters.GetDecimalOrNull("AgentFee"),
							actionParameters.GetString("FollowUp"),
							actionParameters.GetDecimalOrNull("ReferralDueOut"),
							actionParameters.GetString("Notes"),
							actionParameters.GetString("Status"),
							actionParameters.GetDecimalOrNull("ContractPrice"),
							actionParameters.GetString("ClosingDate"),
							actionParameters.GetDecimalOrNull("SalePrice"),
							actionParameters.GetDecimalOrNull("ActionCommission"),
							actionParameters.GetDecimalOrNull("ReferralReceived"),
							actionParameters.GetDecimalOrNull("ReferralPaidOut"),
							actionParameters.GetString("Property"),
							actionParameters.GetDecimalOrNull("PaidToCartus"),
							actionParameters.GetDecimalOrNull("PaidToAgent"),
							actionParameters.GetString("CheckMailed"),
							actionParameters.GetIntOrNull("ReferralType"),
							actionParameters.GetString("IdAgent"),
							actionParameters.GetIntOrNull("Registered"));

						message = status ? "" : "Error Adding Lead Referral Info";
						return new ProcessActionResult() {Status = status, Message = message};
					}

					#endregion

					#region Case AddContactGroup

					case PageAction.AddContactGroup:
					{
						var idContactGroup = ContactController.AddContactGroup(IdAccount, IdAccountGroup,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("IsShared"),
                            RecordType == RecordType.Agent
                                ? IdUser
								: null);
						status = idContactGroup > -1;

						return new ProcessActionResult
						{
							Status = status,
							Data = new {IdContactGroup = idContactGroup},
							Message = status ? "New contact group has been created" : "Error creating group"
						};
					}

					#endregion

					#region Case DeleteContactGroup

					case PageAction.DeleteContactGroup:
					{
						if (actionParameters.GetInt("IdContactGroup") == 0)
						{
							return new ProcessActionResult
							{Status = false, Message = "The Default Group cannot be removed"};
						}

						status = ContactController.DeleteContactGroup(actionParameters.GetInt("IdContactGroup"), IdAccount,
							IdAccountGroup,
                            RecordType == RecordType.Agent ? IdUser : null);

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success Deleting Contact Group" : "Error Deleting Contact Group"
						};
					}

					#endregion

					#region Case AddContact

					case PageAction.AddContact:
					{
						string errMessage;
						var autoConvertToLead = actionParameters.Exists("LeadMode") && actionParameters.GetBool("LeadMode");
						var kvpResult = ContactController.AddContact(actionParameters.GetInt("IdContactGroup"),
							IdAccount,
							IdAccountGroup,
							actionParameters.GetString("Name"),
							actionParameters.GetString("Email"),
							actionParameters.GetString("Phone"),
							actionParameters.GetString("ExtraInfo"),
							actionParameters.GetString("Tag"),
							actionParameters.Exists("IdParentContact")
								? actionParameters.GetInt("IdParentContact")
								: 0,
                            RecordType == RecordType.Agent ? IdUser : actionParameters.GetString("idagent"),
							actionParameters.GetIntOrNull("LeadType"),
							actionParameters.GetIntOrNull("LeadStatus"),
                            RecordType == RecordType.Agent ?null: actionParameters.GetString("LeadFlag"),
							autoConvertToLead,
							actionParameters.GetString("ContactFlag"));

						if (kvpResult.Key < 0)
						{
							errMessage = kvpResult.Value;
						}
						else
						{
							status = true;
							errMessage = "";
						}

						ProcessActionResult actResult;
						if (autoConvertToLead)
						{
							actResult = new ProcessActionResult
							{
								Status = status,
								Message = errMessage,
								Data = new {lead = LeadController.GetLead(kvpResult.Key)}
							};
						}
						else
						{
							actResult = new ProcessActionResult
							{
								Status = status,
								Message = errMessage,
								Data = new {contact = ContactController.GetContact(kvpResult.Key)}
							};
						}
						return actResult;
					}

					#endregion

					#region Case MoveContactGroup

					case PageAction.MoveContactGroup:
					{
						status = ContactController.MoveContactGroup(actionParameters.GetString("IdContacts"),
							actionParameters.GetString("IdContactGroup"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success Moving Contact to Group" : "Error Moving Contact to Group"
						};
					}

					#endregion

					#region Case UpdatedContact

					case PageAction.UpdateContact:
					{
						status = ContactController.UpdateContact(Token,
							actionParameters.GetInt("IdContact"),
							actionParameters.GetInt("IdContactGroup"),
							actionParameters.GetString("Name"),
							actionParameters.GetString("Email"),
							actionParameters.GetString("Phone"),
							actionParameters.GetString("ExtraInfo"),
							actionParameters.GetString("IdAgent"),
							actionParameters.GetIntOrNull("IdEmailPreference"),
							actionParameters.GetString("Tag"),
							actionParameters.GetString("Active"),
							actionParameters.GetString("ContactFlag"));
						var leadMode = actionParameters.Exists("LeadMode") && actionParameters.GetBool("LeadMode");
						var includeLeadData = actionParameters.GetInt("IdLead") > 0 && leadMode;

						if (includeLeadData & status)
						{
							status = LeadController.UpdateLead(Token,
								actionParameters.GetInt("IdLead"),
								actionParameters.GetString("Name"),
								actionParameters.GetString("Email"),
								actionParameters.GetString("Phone"),
								"",
								actionParameters.GetInt("LeadStatus"),
								actionParameters.GetInt("LeadType"),
                                RecordType == RecordType.Agent ? null:actionParameters.GetString("LeadFlag"));
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success Updating Contact" : "Error Updating Contact",
							Data = new
							{
								contact = status ? ContactController.GetContact(actionParameters.GetInt("IdContact")) : null,
								lead = includeLeadData && status ? LeadController.GetLead(actionParameters.GetInt("IdLead")) : null
							}
						};
					}

					#endregion

					#region Case Delete Contact

					case PageAction.DeleteContact:
					{
						status = ContactController.DeleteContact(actionParameters.GetInt("idcontact"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Contact has been deleted" : "Error deleting contact"
						};
					}

					#endregion

					#region Case Delete Contacts

					case PageAction.DeleteContacts:
					{
						var contacts = actionParameters.GetString("idcontacts").Contains(",")
							? actionParameters.GetString("idcontacts").Split(new[] {","}, StringSplitOptions.RemoveEmptyEntries)
							: new[] {actionParameters.GetString("idcontacts")};
						var statusDeleteContacts = true;
						
						foreach (var c in contacts)
						{
							statusDeleteContacts = ContactController.DeleteContact(Convert.ToInt32(c));
						}

						return new ProcessActionResult
						{
							Status = statusDeleteContacts,
							Message = statusDeleteContacts ? "Contacts have been deleted" : "Error deleting some contacts"
						};
					}

					#endregion

					#region Case Add RecurringEvent

					case PageAction.AddRecurringEvent:
					{
						var idRecurringEvent = CalendarController.CreateCalendarRecurringEvent(
							IdAppUser,
							IdAccountGroup,
							IdAccount,
							actionParameters.GetString("title"),
							actionParameters.GetString("description"),
							actionParameters.Exists("isprivate")
								? (actionParameters.GetString("isPrivate") == "Y"
									? 'Y'
									: 'N')
								: 'Y',
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.Exists("isrepeating")
								? (actionParameters.GetString("isrepeating") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.GetString("repeattype"),
							actionParameters.GetString("repeatdays"),
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.GetString("starttime"),
							actionParameters.GetString("endtime"),
							!actionParameters.Exists("ideventtype")
								? 10
								: actionParameters.GetInt("ideventtype"),
							!actionParameters.Exists("idlead")
								? -1
								: actionParameters.GetInt("idlead"),
                            RecordType == RecordType.Agent ? IdUser : null);

						if (idRecurringEvent > 0)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "New recurring event is added" : "Error recurring calendar event",
							Data = new {IdRecurringEvent = idRecurringEvent}
						};
					}

					#endregion

					#region Case Add Calendar Event

					case PageAction.AddEvent:
					{
						var idCalendarEvent = CalendarController.AddEvent(IdAppUser, IdAccountGroup,
							IdAccount,
							actionParameters.GetString("eventtitle"),
							actionParameters.GetString("description"),
							actionParameters.Exists("isprivate")
								? (actionParameters.GetString("isPrivate") == "Y"
									? 'Y'
									: 'N')
								: 'Y',
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							!actionParameters.Exists("ideventtype")
								? 10
								: actionParameters.GetInt("ideventtype"),
							!actionParameters.Exists("idlead")
								? 0
								: actionParameters.GetInt("idlead"),
                            RecordType == RecordType.Agent ? IdUser : null,
							actionParameters.GetString("idlisting"));

						if (idCalendarEvent > 0)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "New calendar event is added" : "Error creating calendar event",
							Data = new {IdCalendarEvent = idCalendarEvent}
						};
					}

					#endregion

					
					#region Case Update RecurringEvent

					case PageAction.UpdateRecurringEvent:
					{
						status = CalendarController.UpdateRecurringEvent(
							Token,
							actionParameters.GetInt("idrecurringevent"),
							actionParameters.GetString("title"),
							actionParameters.GetString("description"),
							actionParameters.Exists("isprivate")
								? (actionParameters.GetString("isPrivate") == "Y"
									? 'Y'
									: 'N')
								: 'Y',
							actionParameters.Exists("isallday")
								? (actionParameters.GetString("isallday") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.Exists("isrepeating")
								? (actionParameters.GetString("isrepeating") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.GetString("repeattype"),
							actionParameters.GetString("repeatdays"),
							actionParameters.Exists("forceupdate")
								? (actionParameters.GetString("forceupdate") == "Y"
									? 'Y'
									: 'N')
								: 'N',
							actionParameters.GetString("startdate"),
							actionParameters.GetString("enddate"),
							actionParameters.GetString("starttime"),
							actionParameters.GetString("endtime"),
							!actionParameters.Exists("ideventtype")
								? 10
								: actionParameters.GetInt("ideventtype"),
							actionParameters.GetString("idlead"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating calendar event" : "Error updating calendar event"
						};
					}

					#endregion

					#region Case Delete Calendar Event

					case PageAction.DeleteEvent:
					{
						status = CalendarController.UpdateEventStatus(Token, actionParameters.GetInt("idevent"), EventStatus.Deleted);
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success deleting calendar event" : "Error deleting calendar event"
						};
					}

					#endregion

					#region Case Delete Recurring Event

					case PageAction.DeleteRecurringEvent:
					{
						status = CalendarController.DeleteRecurringEvent(Token,
							actionParameters.GetInt("idrecurringevent"),
							actionParameters.Exists("forceupdate")
								? (actionParameters.GetString("forceupdate") == "Y"
									? 'Y'
									: 'N')
								: 'N');
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success deleting recurring event" : "Error deleting recurring event"
						};
					}

					#endregion

					#region Case MarkAsCompleted Calendar Event

					case PageAction.MarkAsCompleted:
					{
						status = CalendarController.UpdateEventStatus(Token, actionParameters.GetInt("idevent"),
							EventStatus.Completed);
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Success completing calendar event"
									: "Error completing calendar event"
						};
					}

					#endregion

					#region Case MoveEmailTemplateGroup

					case PageAction.MoveEmailTemplateGroup:
					{
						status = TemplateController.MoveEmailTemplateGroup(actionParameters.GetString("IdEmailTemplates"),
							actionParameters.GetInt("IdEmailTemplateGroup"));
						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success Moving Contact to Group" : "Error Moving Contact to Group"
						};
					}

					#endregion

					#region Case AddTemplate

					case PageAction.AddTemplate:
					{
						var idEmailTemlate = TemplateController.AddTemplate(IdAccount,
							IdAccountGroup,
                            RecordType == RecordType.Agent ? IdUser : "",
							actionParameters.GetString("Name"),
							actionParameters.Exists("IdEmailTemplateGroup")
								? actionParameters.GetInt("IdEmailTemplateGroup")
								: 0, //default by default :)
							actionParameters.Exists("DefaultCC")
								? actionParameters.GetString("DefaultCC")
								: null,
							actionParameters.Exists("DefaultBCC")
								? actionParameters.GetString("DefaultBCC")
								: null,
							actionParameters.Exists("IsShared")
								? actionParameters.GetString("IsShared")
								: null,
							actionParameters.Exists("UseTemplateStudio")
								? actionParameters.GetString("UseTemplateStudio")
								: "N",
							actionParameters.GetString("Subject"),
							actionParameters.GetString("Body"),
							actionParameters.Exists("IdEmailTemplateType") &&
							actionParameters.GetInt("IdEmailTemplateType") > 0
								? actionParameters.GetInt("IdEmailTemplateType")
								: 20,
							actionParameters.GetString("IdListing"));

						return new ProcessActionResult
						{
							Status = idEmailTemlate > 0,
							Message = status ? "New template has been created" : "Error creating template",
							Data = new {IdEmailTemplate = idEmailTemlate}
						};
					}

					#endregion

					#region Case UpdateTemplate

					case PageAction.UpdateTemplate:
					{
						string defaultFrom = null;

						if (actionParameters.Exists("DefaultFromName"))
						{
							if (actionParameters.GetString("DefaultFromName") != null)
							{
								defaultFrom = actionParameters.GetString("DefaultFromName");
							}
						}

						status = TemplateController.UpdateTemplate(Token, actionParameters.GetInt("IdEmailTemplate"),
							actionParameters.Exists("Name")
								? actionParameters.GetString("Name")
								: null,
							actionParameters.GetIntOrNull("IdEmailTemplateGroup"),
							actionParameters.Exists("DefaultCC")
								? actionParameters.GetString("DefaultCC")
								: null,
							actionParameters.Exists("DefaultBCC")
								? actionParameters.GetString("DefaultBCC")
								: null,
							defaultFrom,
							actionParameters.Exists("IsShared")
								? actionParameters.GetString("IsShared")
								: null,
							actionParameters.Exists("Subject")
								? actionParameters.GetString("Subject")
								: null,
							actionParameters.Exists("Body")
								? actionParameters.GetString("Body")
								: null);

						Template template = null;
						if (status)
						{
							template = TemplateController.GetTemplate(actionParameters.GetInt("IdEmailTemplate"));
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success updating template" : "Error updating template",
							Data = new {template = template}
						};
					}

					#endregion

					#region Case DeleteTemplate

					case PageAction.DeleteTemplate:
					{
						status = TemplateController.DeleteTemplate(actionParameters.GetInt("IdEmailTemplate"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Template has been deleted" : "Error deleting Template"
						};
					}

					#endregion

					#region UpdateLeadRouting

					case PageAction.UpdateLeadRouting:
					{
						if (RecordType != RecordType.Agent)
						{
							var listIds = new List<string>(actionParameters.GetString("RoutingAgentList").Split(','));
							if (listIds.Count > 0)
							{
								status = LeadController.UpdateLeadRouting(IdAccountGroup, IdAccount,
									actionParameters.Exists("Active") &&
									actionParameters.GetBool("Active"),
									actionParameters.GetInt("RoutingMode"),
									string.Join(",", listIds), DateTime.Now);
							}
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success updating lead routing" : "Error updating lead routing"
						};
					}

					#endregion

					#region RequestFloorDuty

					case PageAction.RequestFloorDuty:
					{
						if (RecordType == RecordType.Agent)
						{
							status = LeadController.UpdateLeadRouting(IdAccountGroup, IdAccount, true, 2, IdUser, DateTime.Now, Token);
						}
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success requesting floor duty" : "Error requesting floor duty"
						};
					}

					#endregion

					#region Case AcknowledgeLeadRouting

					case PageAction.AcknowledgeLeadRouting:
					{
						if (RecordType == RecordType.Agent)
						{
							var idlead = NotificationController.AcknowledgeLeadRouting(
								actionParameters.GetString("verificationcode"));
							status = idlead > -1;
							message = status ? "" : "Error Acknowledging LeadRouting";
							
							return new ProcessActionResult
							{
								Status = status, Message = message, Data = new {IdLead = idlead}
							};
						}

						return new ProcessActionResult();
					}

					#endregion

					#region Case UpdateInstructions

					case PageAction.UpdateInstructions:
					{
						status = ListingController.UpdateInstructions(actionParameters.GetString("idlisting"),
							actionParameters.GetString("ifActive") == "No"
								? 'N'
								: 'Y',
							actionParameters.GetString("ifVacant") == "No"
								? 'N'
								: 'Y',
							actionParameters.GetInt("showingInstruct"),
							actionParameters.GetInt("entryInstruct"),
							actionParameters.GetString("instructDetails"),
							actionParameters.GetString("Note"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status
									? "Success updating showing instructions"
									: "Error updating showing instructions"
						};
					}

					#endregion

					#region Case UpdateShowings

					case PageAction.UpdateShowing:
					{
						var idContct = actionParameters.GetInt("agentName");

						if (idContct == -1)
						{
							//create a new contact first and pass the id of a new contact 
							var kvpIdErrorMessage = ContactController.AddContact(0, IdAccount, IdAccountGroup,
								actionParameters.GetString("Name"),
								actionParameters.GetString("Email"),
								actionParameters.GetString("Phone"),
								actionParameters.GetString("extrainfo"), "Showing Agent");
							idContct = kvpIdErrorMessage.Key;
						}

						if (idContct > -1)
						{
							status = ListingController.UpdateShowing(actionParameters.GetInt("IdShowing"),
								actionParameters.GetString("startDate"),
								actionParameters.GetString("endDate"),
								idContct,
								actionParameters.GetInt("status"),
								actionParameters.GetString("note"),
								actionParameters.GetString("Buyer"));
						}
						else
							status = false;

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success updating showing " : "Error updating showing"
						};
					}

					#endregion

					#region DeleteShowing

					case PageAction.DeleteShowing:
					{
						status = ListingController.DeleteShowing(actionParameters.GetInt("idshowing"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Showing has been deleted" : "Error deleting showing"
						};
					}

					#endregion

					#region AppendRecordLookup

					case PageAction.AppendRecordLookup:
					{
						status = ListingController.AppendRecordLookup(actionParameters.GetString("idlisting"),
							actionParameters.GetString("thumbnail"),
							actionParameters.GetString("channel"),
							actionParameters.GetString("title"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success" : "Error"
						};
					}

					#endregion

					#region RequestMarketPackage

					case PageAction.RequestMarketingPackage:
					{
						status = ListingController.CreateListingMarketingRequest(actionParameters.GetString("IdListing"),
							actionParameters.GetString("MarketingRequestData"),
							IdAppUser,
							actionParameters.GetInt("Designer"),
							actionParameters.GetString("Comments"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success" : "Error"
						};
					}

					#endregion

					#region AddShowing

					case PageAction.AddShowing:
					{
						var idContact = actionParameters.GetInt("agentName");
						if (idContact == -1)
						{
							//create a new contact first and pass the id of a new contact 
							idContact = ContactController.AddShowingAgent(IdAccount, IdAccountGroup,
								actionParameters.GetString("Name"),
								actionParameters.GetString("Email"),
								actionParameters.GetString("Phone"),
								actionParameters.GetString("extrainfo"));

						}

						if (idContact > -1)
						{
							status = ListingController.AddShowing(actionParameters.GetString("idlisting"),
								actionParameters.GetString("startDate"),
								actionParameters.GetString("endDate"),
								idContact,
								actionParameters.GetInt("status"),
								actionParameters.GetString("note"),
								actionParameters.GetString("IdListingAgent"),
								actionParameters.GetString("Buyer"));
						}
						else
							status = false;

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success adding showing" : "Error adding showing"
						};
					}

					#endregion

					#region RunReportAction

					case PageAction.RunReportAction:
					{
						var statusActionReport = ReportController.RunReportAction(actionParameters.GetString("action"),
							actionParameters.GetString("id"));

						return new ProcessActionResult {Data = null, Status = statusActionReport};
					}

					#endregion

					#region RunReport

					case PageAction.RunReport:
					case PageAction.ToCSV:
					{
						var config = ReportController.GetReportConfigById(actionParameters.GetInt("IdReport"));
						if (config.IdReport > 0)
						{
							var procedure = config.StoredProcedureName;
							var sqlParams = new List<SqlParameter>();
							var prm =
								config.StoredProcedureParams.Where(
									s => s != "" || s != "IdAccount" || s != "IdAccountGroup" || s != "IdUser").
									ToArray();
							if (prm.Length > 0)
							{
								sqlParams.AddRange(from param in prm
									select new SqlParameter(param, actionParameters.GetObjectOrNull(param)));
							}

							sqlParams.Add(new SqlParameter("IdAccount", IdAccount));
							sqlParams.Add(new SqlParameter("IdAccountGroup", IdAccountGroup));
							sqlParams.Add(new SqlParameter("IdUser", IdAppUser));


							var rd = ReportController.RunReport(Website.IdWebsite, procedure, sqlParams);
							if (rd.DataRows.Count > 0)
							{
								return new ProcessActionResult {Data = new {reportData = rd}, Message = "", Status = true};
							}
						}

						return new ProcessActionResult {Data = null, Message = "No report", Status = false};
					}

					#endregion

					#region UpdateLaunchStatus

					case PageAction.UpdateLaunchStatus:
					{
						status = LeadController.UpdateLaunchStatus(actionParameters.GetInt("IdLead"),
							actionParameters.GetInt("IdLaunchStatus"),
							actionParameters.GetString("date"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating launch status" : "Error updating lunch status"
						};
					}

					#endregion

					#region DeleteFile

					case PageAction.DeleteFile:
					{
						status = FileController.DeleteFile(actionParameters.GetInt("IdFile"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Document has been deleted" : "Error deleting document"
						};
					}

					#endregion

					#region UpdateFile

					case PageAction.UpdateFile:
					{
						status = FileController.UpdateFile(actionParameters.GetInt("IdFile"), actionParameters.GetInt("IdParentFile"),
							actionParameters.GetString("FileName"), actionParameters.GetString("IdAgent"), Token,
							actionParameters.GetString("Tag"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Updating document"
						};
					}

					#endregion

					#region UpdateProtectedFile

					case PageAction.UpdateProtectedFile:
					{
						status = FileController.UpdateProtectedFile(actionParameters.GetInt("IdFile"),
							actionParameters.GetInt("IdDocumentType"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Updating document"
						};
					}

					#endregion

					#region DeleteProtectedFile

					case PageAction.DeleteProtectedFile:
					{
						status = FileController.DeleteProtectedFile(actionParameters.GetInt("idfile"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Deleting document"
						};
					}

					#endregion

					#region DeletePocketListing

					case PageAction.DeletePocketListing:
					{
						status = ListingController.DeletePocketListing(actionParameters.GetInt("idlisting"), Token);
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Deleting Listing"
						};
					}

					#endregion

					#region CreateFolder

					case PageAction.CreateFolder:
					{
						var idFile = FileController.CreateFolder(actionParameters.GetInt("IdFileType"), Token,
							actionParameters.GetString("FileName"), actionParameters.GetInt("IdParentFile"));
						
						if (idFile > -1)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Document has been deleted" : "Error deleting document",
							Data = new
							{
								idFile = idFile
							}
						};
					}

					#endregion

					#region AddDeal

					case PageAction.AddDeal:
					{
						status = DealController.AddDeal(IdAccount, IdAccountGroup,
							actionParameters.GetInt("IdLead"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetIntOrNull("IdDealStatus"),
							actionParameters.GetString("DisplayAddress"),
							actionParameters.GetDouble("ListingPrice"),
							actionParameters.GetString("MLSID"),
							actionParameters.GetDouble("ContractPrice"),
							actionParameters.GetString("ClosingDate"),
							actionParameters.GetInt("IdDealSide"),
							actionParameters.GetInt("IdAgentBuy"),
							actionParameters.GetString("IdAgentList"),
							IdUser,
							actionParameters.GetIntOrNull("IdDealType")
						);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Deal has been created" : "Error creating deal"
						};
					}

					#endregion

					#region UpdatePrintOrderStatus

					case PageAction.UpdatePrintOrderStatus:
					{
						status = PrintController.UpdatePrintOrderStatus(actionParameters.GetInt("IdPrintOrder"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Print order was resent" : "Error resending print order"
						};
					}

					#endregion

					#region UpdateDeal

					case PageAction.UpdateDeal:
					{
						status = DealController.UpdateDeal(actionParameters.GetInt("IdDeal"),
							actionParameters.GetIntOrNull("IdLead"),
							actionParameters.GetIntOrNull("IdDealStatus"),
							actionParameters.GetDoubleOrNull("ListingPrice"),
							actionParameters.GetDoubleOrNull("ContractPrice"),
							actionParameters.GetString("ClosingDate"),
							actionParameters.GetString("DealSide"),
							actionParameters.GetString("IdAgentBuy"),
							actionParameters.GetString("IdAgentList"),
							actionParameters.GetDoubleOrNull("CommissionBuy"),
							actionParameters.GetDoubleOrNull("CommissionList"),
							actionParameters.GetIntOrNull("IdDealType"),
							actionParameters.GetString("PaidDate")
						);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Deal has been updated" : "Error updating deal"
						};
					}

					#endregion

					#region DeleteDeal

					case PageAction.DeleteDeal:
					{
						status = DealController.DeleteDeal(actionParameters.GetInt("IdDeal"));
						return new ProcessActionResult {Status = status, Message = status ? "" : "Error deleting deal", Data = null};
					}

					#endregion

					#region RemoveWorkflowTask

					case PageAction.RemoveWorkflowTask:
					{
						status = CampaignController.RemoveWorkflowTask(Token, actionParameters.GetInt("idTask"),
							actionParameters.GetInt("idWorkflow"));
						return new ProcessActionResult {Status = status, Message = status ? "" : "Error removing task", Data = null};
					}

					#endregion

					#region UpdateQueueDripEmail

					case PageAction.UpdateQueueDripEmail:
					{
						status = CampaignController.UpdateQueueDripEmail(actionParameters.GetInt("IdDripEmail"),
							actionParameters.GetString("Subject"), actionParameters.GetString("Body"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error updating pending drip email",
							Data = null
						};
					}

					#endregion

					#region RemoveWorkflow

					case PageAction.RemoveWorkflow:
					{
						status = CampaignController.RemoveWorkflow(Token, actionParameters.GetInt("idWorkflow"));
						return new ProcessActionResult {Status = status, Message = status ? "" : "Error removing workflow", Data = null};
					}

					#endregion

					#region SaveCustomerInfo

					case PageAction.UpdateCustomerInfo:
					{
						status = LeadController.UpdateCustomerInfo(actionParameters.GetInt("IdLead"),
							actionParameters.GetString("IdAgentSales"),
							actionParameters.GetString("IdAgentCsm"),
							actionParameters.GetInt("IdContractTerm"),
							actionParameters.GetInt("IdWebsite"),
							actionParameters.GetInt("ImplementationCycle"),
							actionParameters.GetInt("ImplementationType"),
							actionParameters.GetIntOrNull("Monthly_AdvanceAgentWebsite"),
							actionParameters.GetIntOrNull("Powering_Affinity"),
							actionParameters.GetIntOrNull("Powering_Xcelerate"),
							actionParameters.GetIntOrNull("Implementation_Affinity"),
							actionParameters.GetIntOrNull("Implementation_Xcelerate"),
							actionParameters.GetIntOrNull("CustomerTier"),
							actionParameters.GetString("BetaSiteUrl"),
							actionParameters.GetString("ProductionLaunchUrl"),
							actionParameters.GetString("EstimatedLaunchDate"));

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error saving customer info",
							Data = null
						};
					}

					#endregion

					#region ConvertContactToLead

					case PageAction.ConvertContactToLead:
					{
						var convertResult = ContactController.ConvertContactToLead(Token, actionParameters.GetInt("IdContact"));
						status = convertResult.Key > -1;

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : convertResult.Value,
							Data = new {idLead = convertResult.Key}
						};
					}

					#endregion

					#region AddEventTemplateAssociation

					case PageAction.AddEventTemplateAssociation:
					{
						var eventTypeAssociations =
							(List<EventTemplateAssociation>)
								actionParameters.GetJSONParsed("associations", typeof(List<EventTemplateAssociation>));
						var allstatus = true;

						foreach (var eAss in eventTypeAssociations)
						{
							if (!TemplateController.AddEventTemplateAssociation(IdAccountGroup, IdAccount, eAss.IdEventType, eAss.IdEmailTemplate))
								allstatus = false;
						}
						status = allstatus;

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error adding event template association",
							Data = null
						};
					}

					#endregion

					#region XcelerateConnect

					case PageAction.XcelerateConnect:
					{
						status = LeadController.XcelerateConnect(actionParameters.GetInt("IdLead"),
							actionParameters.GetString("IdListings"));
						return new ProcessActionResult {Status = status, Message = status ? "" : "Error connecting listings", Data = null};
					}

					#endregion

					#region SubmitSurveyData

					case PageAction.SaveCustomerAccountHealthSurvey:
					{
						status = LeadController.SaveCustomerAccountHealthSurvey(actionParameters.GetInt("IdLead"),
							IdUser,
							actionParameters.GetInt("RatingOverall"),
							actionParameters.GetString("CommentsOverall"),
							actionParameters.GetInt("RatingAffinity"),
							actionParameters.GetString("CommentsAffinity"),
							actionParameters.GetInt("RatingXcelerate"),
							actionParameters.GetString("CommentsXcelerate"),
							actionParameters.GetInt("RatingCustomerService"),
							actionParameters.GetString("CommentsCustomerService")
							);

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Error Saving Customer Account Health Survey",
							Data = null
						};
					}

					#endregion

					#region AddLeadListingAssociation

					case PageAction.AddLeadListingAssociation:
					{
						status = LeadController.AddLeadListingAssociation(actionParameters.GetInt("IdLead"),
							actionParameters.GetString("message"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetString("title"),
							actionParameters.GetString("PropertyThumbnail"),
							actionParameters.GetString("Channel")

							);
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success adding lead listing association" : "",
							Data = null
						};
					}

					#endregion

					#region UpdateWidget

					case PageAction.UpdateWidget:
					{
						status = CustomWidgetController.UpdateCustomWidgetbyId(actionParameters.GetInt("IdCustomWidget"),
							actionParameters.GetString("WidgetConfiguration"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "" : "Success updating widget configuration",
							Data = null
						};
					}

					#endregion

					#region UpdateAppUser

					case PageAction.UpdateAppUser:
					{
						var password = actionParameters.GetString("password") == null ? null : actionParameters.GetString("password").Trim();
						var hashedPwd = password == null ? null : AuthenticationManager.GenerateMD5Hash(password);
						var sendNotification = actionParameters.Exists("ShouldNotifyAgentByEmail") && actionParameters.GetString("ShouldNotifyAgentByEmail") == "Y";
						
						IDataParameter[] parameters =
						{
							new SqlParameter("@IdAppUser", actionParameters.GetInt("IdAppUser")),
							new SqlParameter("@Password", hashedPwd),
							new SqlParameter("@IdPermissionGroup",
								actionParameters.Exists("IdPermissionGroup") ? actionParameters.GetIntOrNull("IdPermissionGroup") : null),
							new SqlParameter("@Active", actionParameters.GetBool("Active") ? "Y" : "N")
						};

						try
						{
							var aUser = DbHelperSQL.RunProcedure("usp_Admin_UpdateUser", parameters, "AppUser");
							if (aUser.Tables.Count > 0)
							{
								var rows = aUser.Tables[0].Rows;
								// the id is unique identifier we should have one contact
								if (rows.Count > 0)
								{
									var record = rows[0];
									if (sendNotification)
									{
										var nameparts = new List<string> {record["FirstName"].ToString(), record["LastName"].ToString()};
										nameparts.RemoveAll(string.IsNullOrEmpty);

										var agentName = string.Join(" ", nameparts.ToArray());
										AuthenticationManager.SendUserConfirmationEmail(Convert.ToInt32(record["IdAppUser"]), agentName,
											record["Email"].ToString(), password, false, record["TemplateHeaderLogo"].ToString());
									}

									// this will reset the agents and broker agents and update the permissions as well as active /inactive properties
									
                                        //AGENTS AND BROKER AGENTS ARE NO LONGER CACHED
                                    //_agents = null;
									//_brokerAgents = null;

									return new ProcessActionResult
									{
										Status = true,
										Message = "Success updating appuser",
										Data = new {appUser = new AppUserInfo(record)}
									};

								}
							}
						}
						catch (Exception ex)
						{
							ExceptionLogger.LogException(new CRMException(string.Format("usp_Admin_UpdateUser {0}", IdUser), ex));
						}

						return new ProcessActionResult {Status = false, Message = "Error", Data = null};
					}

					#endregion

					#region Update Listing Document 

					case PageAction.UpdateListingDocument:
					{
						status = ListingDocumentController.UpdateListingDocument(
							actionParameters.GetInt("IdDocument"),
							Token,
							actionParameters.GetString("IdDocumentTemplate"),
							actionParameters.GetInt("IdDocumentType"),
							actionParameters.GetString("DocumentName"),
							actionParameters.GetString("DocumentContent"),
							actionParameters.GetString("DocumentMetaData"));

						return new ProcessActionResult
						{
							Status = status,
							Message =
								status ? "Success updating listing document" : "Error updating listing document"
						};
					}

					#endregion

					#region Add Listing Document

					case PageAction.AddListingDocument:
					{
						var idlistingdocument = ListingDocumentController.AddListingDocument(
							actionParameters.GetString("IdListing"),
							IdAppUser,
							actionParameters.GetString("IdDocumentTemplate"),
							actionParameters.GetInt("IdDocumentType"),
							actionParameters.GetString("DocumentName"),
							actionParameters.GetString("DocumentContent"),
							actionParameters.GetString("DocumentMetaData"));

						if (idlistingdocument > 0)
						{
							status = true;
						}

						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "New listing document is added" : "Error adding new listing document",
							Data = new {IdDocument = idlistingdocument}
						};
					}

					#endregion

					#region Delete Listing Document

					case PageAction.DeleteListingDocument:
					{
						status = ListingDocumentController.DeleteListingDocument(actionParameters.GetInt("IdDocument"), Token);
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? "Success deleting listing document" : "Error deleting listing document"
						};
					}

					#endregion

					#region UpdateProjectTask

					case PageAction.UpdateProjectTask:
					{
						status = ProjectTaskController.UpdateProjectTask(actionParameters.GetInt("IdTask"),
							actionParameters.GetString("IdAgent"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetString("Title"),
							actionParameters.GetString("Description"),
							actionParameters.GetInt("Status"),
							actionParameters.GetString("DueDate"),
							IdAppUser,
							actionParameters.GetString("Watchers"),
							actionParameters.GetIntOrNull("Assignee") > 0 ? actionParameters.GetIntOrNull("Assignee") : null
							);

						message = !status ? "Error Updating Project Task" : "";
						return new ProcessActionResult() {Status = status, Message = message, Data = null};
					}

					#endregion

					#region AddAEProjectTask 

					case PageAction.AddAEProjectTask:
					{
						var idTask = ProjectTaskController.AddAEProjectTask(actionParameters.GetString("IdAgent"),
							actionParameters.GetString("IdListing"),
							actionParameters.GetString("Address"),
							Website.IdWebsite,
							actionParameters.GetString("Title"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("Notes"),
							actionParameters.GetString("DueDate"),
							actionParameters.GetString("StartDate"),
							IdAppUser,
							actionParameters.GetInt("IdType"),
							actionParameters.GetIntOrNull("IdTaskType"),
							actionParameters.Exists("Reporter") && actionParameters.GetIntOrNull("Reporter") > 0
								? actionParameters.GetIntOrNull("Reporter")
								: null,
							actionParameters.Exists("Assignee") && actionParameters.GetIntOrNull("Assignee") > 0
								? actionParameters.GetIntOrNull("Assignee")
								: null,
							actionParameters.Exists("IdParentTask") && actionParameters.GetIntOrNull("IdParentTask") > 0
								? actionParameters.GetIntOrNull("IdParentTask")
								: null
							);

						message = idTask < 0 ? "Error Adding AE Project Task" : "";

						return new ProcessActionResult
						{
							Status = idTask > 0, Message = message, Data = new {IdTask = idTask}
						};
					}

					#endregion

					#region AddProjectTask 

					case PageAction.AddProjectTask:
					{
						var idTask = ProjectTaskController.AddProjectTask(actionParameters.GetString("IdListing"),
							actionParameters.GetString("Address"),
							Website.IdWebsite,
							actionParameters.GetString("Title"),
							actionParameters.GetString("Description"),
							actionParameters.GetString("Notes"),
							actionParameters.GetString("DueDate"),
							actionParameters.GetString("StartDate"),
							IdAppUser,
							actionParameters.GetInt("IdType"),
							actionParameters.GetInt("IdTaskType"),
							actionParameters.Exists("Reporter") && actionParameters.GetIntOrNull("Reporter") > 0
								? actionParameters.GetIntOrNull("Reporter")
								: null,
							actionParameters.Exists("Assignee") && actionParameters.GetIntOrNull("Assignee") > 0
								? actionParameters.GetIntOrNull("Assignee")
								: null,
							actionParameters.Exists("IdParentTask") && actionParameters.GetIntOrNull("IdParentTask") > 0
								? actionParameters.GetIntOrNull("IdParentTask")
								: null
							);

						message = idTask < 0 ? "Error Adding Project Task" : "";

						return new ProcessActionResult
						{
							Status = idTask > 0, Message = message, Data = new {IdTask = idTask}
						};
					}

					#endregion

					#region Case AddProjectSubmission

					case PageAction.AddProjectSubmission:
					{
						status = ProjectTaskController.AddProjectSubmission(actionParameters.GetInt("IdTask"),
							actionParameters.GetString("Comments"),
							actionParameters.GetString("AttachmentUrl"),
							actionParameters.GetString("AttachmentName"), IdAppUser) > 0;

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
						status = ProjectTaskController.AddProjectSubmissionPM(actionParameters.GetInt("IdTask"),
							IdAppUser, actionParameters.GetInt("IdTransition"),
							actionParameters.GetString("Comments"),
							actionParameters.GetString("AttachmentUrl"),
							actionParameters.GetString("AttachmentName"),
							actionParameters.GetInt("TimeSpent"),
							actionParameters.GetIntOrNull("IsFinal")) > 0;

						message = !status ? "Error Adding Project Submission" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region ImportToListingDocumentsPM

					case PageAction.ImportToListingDocumentsPM:
					{
						status = ProjectTaskController.ImportToListingDocumentsPM(actionParameters.GetInt("IdTask"),
							actionParameters.GetInt("IdTransition"),
							IdAppUser) > 0;

						message = !status ? "Error Importing to Listing Documents" : "";

						return new ProcessActionResult
						{
							Status = status, Message = message, Data = null
						};
					}

					#endregion

					#region AddProjectSubmission

					case PageAction.CompleteWithTimePM:
					{
						status = ProjectTaskController.CompleteWithTimePM(actionParameters.GetInt("IdTask"),
							actionParameters.GetInt("IdTransition"),
							actionParameters.GetString("Comments"),
							actionParameters.GetInt("TimeSpent"),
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
						status = ProjectTaskController.UpdateProjectSubmission(actionParameters.GetInt("IdSubmission"),
							actionParameters.GetString("Comments"), IdAppUser);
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
						status = ProjectTaskController.CompleteAEProject(actionParameters.GetInt("IdTask"),
							actionParameters.GetInt("IdTransition"),
							actionParameters.GetString("Comments"),
							actionParameters.GetInt("TimeSpent"),
							actionParameters.GetInt("ProjectValue"),
							actionParameters.GetString("InteractionVia"),
							actionParameters.Exists("IsCharged") && actionParameters.GetString("IsCharged") == "Y" ? 1 : 0,
							actionParameters.Exists("ShowOnListingReport") && actionParameters.GetString("ShowOnListingReport") == "Y"
								? 1
								: 0,
							actionParameters.GetInt("Rating"),
							actionParameters.GetString("AttachmentUrl"),
							actionParameters.GetString("AttachmentName"),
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

						status = ProjectTaskController.CompleteAODTask(actionParameters.GetInt("IdTask"),
							actionParameters.GetInt("IdTransition"),
							actionParameters.GetString("Comments"),
							actionParameters.GetInt("TimeSpent"),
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
						status = ProjectTaskController.RejectAODTask(actionParameters.GetInt("IdTask"), IdAppUser);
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
						status = ProjectTaskController.AcceptRequestPM(actionParameters.GetInt("IdTask"), IdAppUser,
							actionParameters.GetInt("IdTransition"));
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
						status = ProjectTaskController.RejectRequestPM(actionParameters.GetInt("IdTask"), IdAppUser);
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
						status = ProjectTaskController.CancelRequestPM(actionParameters.GetInt("IdTask"), IdAppUser,
							actionParameters.GetInt("IdTransition"));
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
						status = ProjectTaskController.CloseRequestPM(actionParameters.GetInt("IdTask"), IdAppUser,
							actionParameters.GetInt("IdTransition"));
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
						status = ProjectTaskController.ReAssignTask(actionParameters.GetInt("IdTask"), actionParameters.GetInt("Assignee"),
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

						status = ProjectTaskController.ReAssignTaskPM(actionParameters.GetInt("IdTask"), IdAppUser,
							actionParameters.GetInt("Assignee"));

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
						status = FormController.PushCustomFormSubmission(actionParameters.GetInt("IdCustomForm"),
							actionParameters.GetString("SubmissionData"), Token);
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
							actionParameters.GetInt("IsRepeating"),
							actionParameters.GetInt("RepeatType"),
							actionParameters.GetString("StartDate"),
							actionParameters.GetString("EndDate"),
							actionParameters.Exists("IdAvailabilityType") ? actionParameters.GetInt("IdAvailabilityType") : 0);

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
				ExceptionLogger.LogException( new CRMException(string.Format("ProcessAction [{0}] - actionParameters [{1}]", Enum.GetName(typeof(PageAction), action), LeadManagementHelper.Serialize(actionParameters)), ex));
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