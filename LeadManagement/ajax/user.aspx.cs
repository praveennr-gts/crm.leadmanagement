using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.UI;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
    public class User : BaseAjaxPage
    {
		public IAccountBL AccountBL { get; set; }
		public IContactsBL ContactsBL { get; set; }
	    public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }
		public IListingsBL ListingsBL { get; set; }

		protected void Page_Load(object Sender, EventArgs E)
        {
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				var currentUser = AuthenticationManager.CurrentUser;

				String returnValue = "";
				ProcessActionResult actionResult;
				bool status = false;
				switch (Action)
				{

					#region Users
					case PageAction.GetStaticPage:
						{
							// int IdPage = ActionParameters.GetInt("id");
							string content = "<h1>Marketing Guide</h1>";
							actionResult = new ProcessActionResult { Status = content != null, Data = new { PageContent = content } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.ViewAllMessages:
						{
							int filterMonthLimit = 2;
							if (ActionParameters.GetBool("showall"))
								filterMonthLimit = 0;
							List<MessageQueueItem> messages = MessageCenterController.GetAllMessageQueueItem(filterMonthLimit);
							actionResult = new ProcessActionResult { Status = (messages != null), Data = new { messages = messages } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					case PageAction.PushLeadSMSMessage:
						{
							status = MessageCenterController.PushLeadSMSMessageQueue(ActionParameters.GetInt("IdLead"), ActionParameters.GetString("SmsMessageBody"), ActionParameters.GetString("ToPhoneNumber"));
							actionResult = new ProcessActionResult { Status = status, Message = status ? "" : "Error sending SML" };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.PushMessage:
						{
							int messageVia = ActionParameters.GetInt("MessageVia");
							string idAgents = ActionParameters.GetString("IdAgents");
							string body = ActionParameters.GetString("Body");
							status = false;
							if (messageVia == 30)
							{
								status = MessageCenterController.PushMessageQueue(idAgents, body, 10) && MessageCenterController.PushMessageQueue(idAgents, body, 20);
							}
							else
							{
								status = MessageCenterController.PushMessageQueue(idAgents, body, messageVia);
							}

							actionResult = new ProcessActionResult { Status = status };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					case PageAction.GetTempAuthenticationToken:
						{
							int idAppUser = ActionParameters.GetInt("idAppUser");
							string tempAuthToken = UserController.GetTempAuthenticationToken(idAppUser);
							actionResult = !String.IsNullOrEmpty(tempAuthToken) ?
								new ProcessActionResult { Status = true, Data = new { url = "Impersonate.aspx?token=" + tempAuthToken } } :
								new ProcessActionResult { Status = false, Data = null, Message = "Error" };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.UpdateAppUser:
						{
							int idAppUserPassed = ActionParameters.GetInt("IdAppUser");
							bool Active = ActionParameters.GetBool("Active");
							string password = ActionParameters.GetString("password");
							bool sendNotification = ActionParameters.Exists("ShouldNotifyAgentByEmail") && ActionParameters.GetString("ShouldNotifyAgentByEmail") == "Y";
							AppUserInfo appUser = UserController.UpdateAppUser(idAppUserPassed, Active, password, sendNotification);
							if (appUser != null)
							{

								actionResult = new ProcessActionResult
								{
									Status = true,
									Message = "Success updating appuser",
									Data = new { appUser }
								};
							}
							else
							{
								actionResult = new ProcessActionResult { Status = false, Message = "Error", Data = null };
							}

							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
				case PageAction.ViewAllUsers:
						{
							//gets the app users
							List<AppUserInfo> users = UserController.GetAppUsers();

							foreach (AppUserInfo u in users)
							{
								u.RecordTypeDisplay = (u.RecordType == 3) ? "Administrator" : "Agent";
                                u.AllowLoginUserFullControl = false;
                                if(AuthorizationManager.IsUserAuthorized(PermissionKey.ManageUsers))//user is an admin with lesser permission group
                                {
                                    u.AllowLoginUserFullControl = true;
                                }
							}
							//users = users.Where(U => (U.RecordType < (Int32)currentUser.RecordType) || (U.RecordType == (Int32)currentUser.RecordType) && U.IdPermissionGroup < currentUser.IdPermissionGroup).ToList();

                            actionResult = new ProcessActionResult { Status = true, Data = new { users = users.ToArray() } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					#endregion
					#region Offices
					case PageAction.GetOffices:
						{
							var offices = UserController.GetOffices();
							actionResult = new ProcessActionResult { Status = true, Data = new { offices } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					#endregion
					
					#region Agents
					case PageAction.GetAgentContactInfo:
					{
						actionResult = new ProcessActionResult { Status = true, Data = new { agentContactInfo = UserController.GetRenderContext() } };
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}
					case PageAction.ViewAll:
					{
						//gets the agent registered...
						actionResult = new ProcessActionResult
						{
							Status = true,
							Data =new { agents = UserController.GetAgents().Select(agent => new { Key = agent.AgentId, Value = agent.AgentName, agent.IdTeam, agent.Active, agent.IdAppUser }).ToArray() }
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}
					case PageAction.GetBrokerAgents:
					{
						var myagents = UserController.GetBrokerAgents().Select(A => new { Key = A.AgentId, Value = A.AgentName, Active = A.Active }).ToList();
						actionResult = new ProcessActionResult { Status = true, Data = new { brokerAgents = myagents.ToArray() } };
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetAgentsWithUserAccounts:
					{
						var agentsWithUserAccounts = UserController.GetAgentsWithUserAccounts().Select(agent => new { Key = agent.AgentId, Value = agent.AgentName, agent.IdAppUser }).ToList();
						actionResult = new ProcessActionResult { Status = true, Data = new { agents = agentsWithUserAccounts.ToArray() } };
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetAgentsDetailsByIds:
						var user = ApplicationUserProvider.GetApplicationUser();
						var ids = (List<string>)LeadManagementHelper.Deserialize(ActionParameters.GetString("idAgents", "[]"), typeof(List<string>)) ?? new List<string>();
						var agentsInfo = UserController.GetAgentsDetailsByIds(user.Website.IdWebsite, ids);

						actionResult = new ProcessActionResult { Status = true, Data = agentsInfo };
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					#endregion

					#region Teams
					case PageAction.AllowSiteSetup:
						var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
						List<AgentInfo> agents = TeamController.GetTeamAgentsByTeamId(2);
						AgentInfo a = agents.FirstOrDefault(A => A.AgentId == currentUser.IdUser);

						actionResult = new ProcessActionResult { Status = true, Data = new { allowSiteSetup = (lead.IdLeadStatus == 1200 && ((a != null) || (currentUser.RecordType != RecordType.Agent))) } };
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;

					case PageAction.GetTeamAgentsByTeamId:
						var idTeam = ActionParameters.GetInt("idTeam");
						List<AgentInfo> teamAgents = TeamController.GetTeamAgentsByTeamId(idTeam);
						//actionResult = new ProcessActionResult { Status = true, Data = new { teamAgents = teamAgents.Select(A => A.AgentId).ToArray() } };
						actionResult = new ProcessActionResult { Status = true, Data = new { teamAgents = teamAgents.ToArray() } };
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					case PageAction.GetTeams:
						{
							List<Team> teams = TeamController.GetAgentTeams();
							actionResult = new ProcessActionResult { Status = true, Data = new { teams = teams.ToArray() } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.CreateTeam:
						{
							var IdTeam = TeamController.CreateTeam(
								ActionParameters.GetString("Name"),
								ActionParameters.GetString("Description"),
								ActionParameters.GetString("IdAgentList"),
								ActionParameters.GetString("IdAgentTeamLeaderList"));

							if (IdTeam == -1)
							{
								actionResult = new ProcessActionResult
								{
									Data = null,
									Status = false
								};

							}

							actionResult = new ProcessActionResult
							{
								Data = new
								{
									idTeam = IdTeam
								},
								Status = true
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;

						}
					case PageAction.UpdateTeam:
						{
							status = TeamController.UpdateAgentTeam(ActionParameters.GetInt("IdTeam"),
								ActionParameters.GetString("Name"),
								ActionParameters.GetString("Description"),
								ActionParameters.GetString("IdAgentList"),
								ActionParameters.GetString("IdAgentTeamLeaderList"),
								ActionParameters.GetString("Active"));

							actionResult = new ProcessActionResult
							{
								Data = null,
								Status = status,
								Message = status ? "Error Updating Team" : "Success Updating Team"
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.DeleteTeam:
						{
							status = TeamController.DeleteTeam(ActionParameters.GetInt("IdTeam"));
							actionResult = new ProcessActionResult
							{
								Data = null,
								Status = status,
								Message = status ? "Error Deleting Team" : "Success Deleting Team"
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					#endregion
					#region User
					case PageAction.GetCMSWebsiteRedirect:
						{
							string websiteUrl = UserController.GetAgentCMSWebsiteUrl();
							actionResult = new ProcessActionResult { Status = !String.IsNullOrEmpty(websiteUrl), Data = new { websiteURL = websiteUrl } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.Detail:
						{
							var currUserDetailDataObject =
								new
								{
									IdAccount = currentUser.IdAccount,
									IdAccountGroup = currentUser.IdAccountGroup,
									IdUser = currentUser.IdUser,
									IdAppUser = currentUser.IdAppUser,
									AppUserName = currentUser.AppUserName,
									ProfileImageUrl = currentUser.ProfileImageUrl,
									//UserType = Enum.GetName(typeof(UserType), currentUser.UserType),
									RecordType = Enum.GetName(typeof(RecordType), currentUser.RecordType),
									Name = currentUser.Name,
									LastName = currentUser.LastName,
									FirstName = currentUser.FirstName,
									Email = currentUser.Email,
									PhotoUrl = currentUser.PhotoUrl,
									TwitterUrl = currentUser.TwitterUrl,
									FacebookUrl = currentUser.FacebookUrl,
									LinkedInUrl = currentUser.LinkedInUrl,
									RealtorProfileUrl = currentUser.RealtorProfileUrl,
									GoogleSyncEnabled = currentUser.GoogleSyncEnabled,
									ExchangeSyncEnabled = currentUser.ExchangeSyncEnabled,
									ExchangeServerSyncEnabled = currentUser.ExchangeServerSyncEnabled,
									ExchangeServerEmail = currentUser.ExchangeServerEmail,
									ExchangeServerLogin = currentUser.ExchangeServerLogin,
									ExchangeServerPassword = currentUser.ExchangeServerPassword,
									ExchangeServer = currentUser.ExchangeServer,
									InstagramUrl = currentUser.InstagramUrl,
									ContactEmail = currentUser.ContactEmail,
									ContactMobile = currentUser.ContactMobile,
									ContactWebsite = currentUser.ContactWebsite,
									LeadRoutingEnabled = currentUser.LeadRoutingEnabled,
									IdWebsite = currentUser.Website.IdWebsite,
									TemplateHeaderLogo = currentUser.TemplateHeaderLogo,
									TemplateHeaderLogoDark = currentUser.TemplateHeaderLogoDark,
									IdNotificationPreference = currentUser.IdNotificationPreference,
									AgentDecodeSpokenLanguages = currentUser.AgentDecodeSpokenLanguages,
									DateFormat = currentUser.DateFormat,
									TimeFormat = currentUser.TimeFormat,
									SalesGoal = currentUser.SalesGoal,
									RentalsGoal = currentUser.RentalsGoal,
									SalesCommissionGoal = currentUser.SalesCommissionGoal,
									RentalsCommissionGoal = currentUser.RentalsCommissionGoal,
									FollowUpSMS = currentUser.FollowUpSMS,
									FollowUpEmail = currentUser.FollowUpEmail,
									FollowUpCalendar = currentUser.FollowUpCalendar,
									IncludeMyListingInDailyQuickLook = currentUser.IncludeMyListingInDailyQuickLook,
									ConfluenceHelpEnabled = currentUser.ConfluenceHelpEnabled,
									LowResolutionLimit = currentUser.LowResolutionLimit
								};
							actionResult = new ProcessActionResult { Status = true, Data = new { user = currUserDetailDataObject } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					case PageAction.GetContextData:
						{
							var contextData =
								new
								{
									currentUser.CurrentContext,
									Contexts = currentUser.Contexts.Select(context => new { context.IdAppUserContext, context.IdAppUser, context.IdAccountGroup, context.IdAccount, context.IdAgent, context.Name, context.Permissions, context.Dashboard })
								};

							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = true, Data = new { contextData } });
							break;
						}
					case PageAction.SetContextData:
					{
					    var idAppUserContext = ActionParameters.GetInt("currentContext");

						currentUser.CurrentContext = currentUser.Contexts.FirstOrDefault(ctx => ctx.IdAppUserContext == idAppUserContext);

						await AccountBL.UpdateApplicationUserInfoContextAsync(currentUser.IdAppUser, currentUser.CurrentContext.IdAppUserContext);

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = true });

						break;
					}

					case PageAction.UpdateProfile:
						{

							status = await AccountBL.UpdateApplicationUserAsync(ApplicationUserProvider.GetApplicationUser().Email,
								ActionParameters.GetString("password"),
								ActionParameters.GetString("facebookurl"),
								ActionParameters.GetString("twitterurl"),
								ActionParameters.GetString("IdNotificationPreference"),
								ActionParameters.GetString("linkedinurl"),
								ActionParameters.GetString("RealtorProfileUrl"),
								googleSyncEnabled: ActionParameters.GetBoolorNull("googleSyncEnabled") ?? false,
								exchangeSyncEnabled: ActionParameters.GetBoolorNull("exchangeSyncEnabled") ?? false,
								exchangeServerSyncEnabled: ActionParameters.GetBoolorNull("exchangeServerSyncEnabled") ?? false,
								exchangeServerEmail: ActionParameters.GetString("exchangeServerEmail"), 
								exchangeServerLogin: ActionParameters.GetString("exchangeServerLogin"), 
								exchangeServerPassword: ActionParameters.GetString("exchangeServerPassword"), 
								exchangeServer: ActionParameters.GetString("exchangeServer"),
								leadRoutingEnabled: ActionParameters.GetString("LeadRoutingEnabled"),
								contactEmail: ActionParameters.GetString("ContactEmail"),
								contactMobile: ActionParameters.GetString("ContactMobile"),
								contactWebsite: ActionParameters.GetString("ContactWebsite"),
								instagramUrl: ActionParameters.GetString("InstagramUrl"),
								profileImageUrl: ActionParameters.GetString("ProfileImageUrl"),
								salesGoal: ActionParameters.GetDecimalOrNull("SalesGoal"),
								rentalsGoal: ActionParameters.GetDecimalOrNull("RentalsGoal"),
								salesCommissionGoal: ActionParameters.GetDoubleOrNull("SalesCommissionGoal"),
								rentalsCommissionGoal: ActionParameters.GetDoubleOrNull("RentalsCommissionGoal"),
								followUpSMS: ActionParameters.GetBoolorNull("FollowUpSMS") ?? false,
								followUpEmail: ActionParameters.GetBoolorNull("FollowUpEmail") ?? false,
								followUpCalendar: ActionParameters.GetBoolorNull("FollowUpCalendar") ?? false,
								includeMyListingInDailyQuickLook: ActionParameters.GetBoolorNull("includeMyListingInDailyQuickLook") ?? false,
								confluenceHelpEnabled: ActionParameters.GetBoolorNull("confluenceHelpEnabled") ?? true
								);
							
							string message = status ? "" : "Error Updating Profile";

							actionResult = new ProcessActionResult() { Status = status, Message = message };

							if (status)
							{
								DynamicDataProviderFactory.SessionDataProvider.UpdateProfileDateTime = DateTime.Now;
							}
							currentUser = AuthenticationManager.CurrentUser;

							var currUserDetailDataObject =
								new
								{
									IdAccount = currentUser.IdAccount,
									IdAccountGrop = currentUser.IdAccountGroup,
									IdUser = currentUser.IdUser,
									IdAppUser = currentUser.IdAppUser,
									AppUserName = currentUser.AppUserName,
									ProfileImageUrl = currentUser.ProfileImageUrl,
									RecordType = Enum.GetName(typeof(RecordType), currentUser.RecordType),
									Name = currentUser.Name,
									LastName = currentUser.LastName,
									FirstName = currentUser.FirstName,
									Email = currentUser.Email,
									PhotoUrl = currentUser.PhotoUrl,
									TwitterUrl = currentUser.TwitterUrl,
									FacebookUrl = currentUser.FacebookUrl,
									LinkedInUrl = currentUser.LinkedInUrl,
									RealtorProfileUrl = currentUser.RealtorProfileUrl,
									GoogleSyncEnabled = currentUser.GoogleSyncEnabled,
									ExchangeSyncEnabled = currentUser.ExchangeSyncEnabled,
									ExchangeServerSyncEnabled = currentUser.ExchangeServerSyncEnabled,
									ExchangeServerEmail = currentUser.ExchangeServerEmail,
									ExchangeServerLogin = currentUser.ExchangeServerLogin,
									ExchangeServerPassword = currentUser.ExchangeServerPassword,
									ExchangeServer = currentUser.ExchangeServer,
									InstagramUrl = currentUser.InstagramUrl,
									ContactEmail = currentUser.ContactEmail,
									ContactMobile = currentUser.ContactMobile,
									ContactWebsite = currentUser.ContactWebsite,
									LeadRoutingEnabled = currentUser.LeadRoutingEnabled,
									IdWebsite = currentUser.Website.IdWebsite,
									TemplateHeaderLogo = currentUser.TemplateHeaderLogo,
									TemplateHeaderLogoDark = currentUser.TemplateHeaderLogoDark,
									IdNotificationPreference = currentUser.IdNotificationPreference,
									SalesGoal = currentUser.SalesGoal,
									RentalsGoal = currentUser.RentalsGoal,
									SalesCommissionGoal = currentUser.SalesCommissionGoal,
									RentalsCommissionGoal = currentUser.RentalsCommissionGoal,
									FollowUpSMS = currentUser.FollowUpSMS,
									FollowUpEmail = currentUser.FollowUpEmail,
									FollowUpCalendar = currentUser.FollowUpCalendar,
									IncludeMyListingInDailyQuickLook = currentUser.IncludeMyListingInDailyQuickLook,
									ConfluenceHelpEnabled = currentUser.ConfluenceHelpEnabled,
									LowResolutionLimit = currentUser.LowResolutionLimit
								};

							actionResult.Data = new { user = currUserDetailDataObject };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					#endregion
					#region GetUtilityServiceContext
					case PageAction.GetUtilityServiceContext:
						{
							//TODO: once we need more broad usage we can change the name as well as what we return
							//TODO: right now we are using it only in upload-protected-manager and upload-manager module only 
							string fileServiceUrl = LeadManagementHelper.FileServiceUrl;
							string emailServiceUrl = LeadManagementHelper.EmailServiceUrl;
							string xcelerateConnectUrl = LeadManagementHelper.XcelerateConnectUrl;
							string chartingServiceUrl = LeadManagementHelper.ChartingServiceUrl;
							var uploadsettings =
								new
								{
									Token = currentUser.Token,
									ServiceUrl = fileServiceUrl,
									EmailServiceUrl = emailServiceUrl,
									XcelerateConnectUrl = xcelerateConnectUrl,
									ChartingServiceUrl = chartingServiceUrl

								};
							actionResult = new ProcessActionResult { Status = true, Data = new { utilityServiceSettings = uploadsettings } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					#endregion
					#region Files
					case PageAction.GetProtectedFiles:
						{
							List<UploadedProtectedFile> result = FileController.GetProtectedFiles(ActionParameters.GetString("idsource"), ActionParameters.GetInt("IdFileType"));
							actionResult = new ProcessActionResult { Status = true, Data = new { files = result } };
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					case PageAction.DeleteFile:
						{
							status = FileController.DeleteFile(ActionParameters.GetInt("IdFile"));
							actionResult = new ProcessActionResult
							{
								Status = status,
								Message = status ? "Document has been deleted" : "Error deleting document"
							};
							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}
					#endregion
					#region UpdateFile

					case PageAction.UpdateFile:
						{
							status = FileController.UpdateFile(ActionParameters.GetInt("IdFile"), ActionParameters.GetInt("IdParentFile"),
								ActionParameters.GetString("FileName"), ActionParameters.GetString("IdAgent"),
								ActionParameters.GetString("Tag"));

							actionResult = new ProcessActionResult
							{
								Status = status,
								Message = status ? "" : "Error Updating document"
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion

					#region UpdateProtectedFile

					case PageAction.UpdateProtectedFile:
						{
							status = FileController.UpdateProtectedFile(ActionParameters.GetInt("IdFile"),
								ActionParameters.GetInt("IdDocumentType"));

							actionResult = new ProcessActionResult
							{
								Status = status,
								Message = status ? "" : "Error Updating document"
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion
					#region DeleteProtectedFile

					case PageAction.DeleteProtectedFile:
						{
							status = FileController.DeleteProtectedFile(ActionParameters.GetInt("idfile"));
							actionResult = new ProcessActionResult
							{
								Status = status,
								Message = status ? "" : "Error Deleting document"
							};

							returnValue = LeadManagementHelper.Serialize(actionResult);
							break;
						}

					#endregion
					#region CreateFolder

					case PageAction.CreateFolder:
						{
							var idFile = FileController.CreateFolder(ActionParameters.GetInt("IdFileType"),
								ActionParameters.GetString("FileName"), ActionParameters.GetInt("IdParentFile"), ActionParameters.GetString("Tag", ""));

							if (idFile > -1)
							{
								status = true;
							}

							ProcessActionResult result = new ProcessActionResult
							{
								Status = status,
								Message = status ? "Document has been created" : "Error creating document",
								Data = new
								{
									idFile = idFile
								}
							};

							returnValue = LeadManagementHelper.Serialize(result);
							break;
						}

					#endregion

					#region SendSSOLoginData
					case PageAction.SendSSOLoginData:
						{

							//lets send the email with either fileurl or/and comments
							string ssotype = ActionParameters.GetString("ssotype");
							string userProvidedEmail = ActionParameters.GetString("email");
							try
							{

								Dictionary<string, object> renderData = new Dictionary<string, object>();
								renderData.Add("User", currentUser.IdUser);
								renderData.Add("Email", currentUser.Email);
								renderData.Add("Name", ActionParameters.GetString("name"));
								renderData.Add("UserProvidedEmail", userProvidedEmail);
								renderData.Add("OfficeName", ActionParameters.GetString("officename"));
								renderData.Add("ssotype", ssotype);

								string notificationdata = LeadManagementHelper.Serialize<Dictionary<string, object>>(renderData);
								bool notificationSent = NotificationController.AddEmailNotification(4, ActionParameters.GetString("comments"), currentUser.IdAppUser, notificationdata);
								returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult()
									{
										Status = notificationSent,
										Message = notificationSent ? "Your " + ssotype + " login request has been sent!" : "Your " + ssotype + " login request cannot be sent at this time. Please contact tech support!"
									});
							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(String.Format("Send toolkit/xpressdoc login data account: {0} user:{1}, comments:{2}", currentUser.IdAccount, currentUser.IdAgent, ActionParameters.GetString("comments")), ex));
								returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult()
									{
										Status = false,
										Message = "Error sending " + ssotype + " login request."
									});

							}


							break;

						}
					#endregion


					#region GetCustomerDocumentTypes
					case PageAction.GetCustomerDocumentTypes:
						{
							List<KeyValuePair<string, int>> types = LeadController.GetCustomerDocumentTypes();
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = true, Data = new { customerDocumentTypes = types.ToArray() } });
							break;
						}
					#endregion
					#region GetUserAdminSSOLoginToken
					case PageAction.GetUserAdminSSOLoginToken:
						{
							string section = ActionParameters.GetString("section");
							if (section == "paw.templates" && !AuthorizationManager.IsUserAuthorized(PermissionKey.ViewTemplate))
							{
								returnValue =
										LeadManagementHelper.Serialize(new ProcessActionResult()
										{
											Status = false,
											Message = "Unauthorize to login in paw section.",
											Data = null
										});
							}
							else
							{
								string pathRedirect = "/realestate-listings";
								String postData = "provider=xcelerate" +
												  "&action=getToken" +
												  "&section=" + section +
												  "&username=" + currentUser.Email +
									//"&email=" + currentUser.Email +
									//"&idAgent=" + currentUser.IdUser +
												  "&idAccount=" + (currentUser.IdAccount == 0 ? 1 : currentUser.IdAccount) +
												  "&idAccountGroup=" + currentUser.IdAccountGroup +
												  "&idWebsite=" + currentUser.Website.IdWebsite;
								if (section == "paw.templates")
								{
									pathRedirect = "/premium-agent-websites-view-profiles";
									postData = "provider=xcelerate" +
												  "&action=getToken" +
												  "&section=" + section +
												  "&username=" + currentUser.Email +
										//"&email=" + currentUser.Email +
												  "&idAgent=" + currentUser.IdUser +
												  "&idWebsite=" + currentUser.Website.IdWebsite;
								}
								String url = "http://" + LeadManagementHelper.AdminV4SSOUrl + "/SSOProvider.ashx";
								//String url = "http://admintool.cms-staging.gabriels.net" + "/SSOProvider.ashx";

								url += "?" + postData;
								HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(url);

								httpWReq.UserAgent = "Xcelerate";
								httpWReq.Timeout = 300000;
								httpWReq.Method = "GET";

								try
								{


									HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
									string adminV4SSOToken = response.GetResponseHeader("Token");
									string adminV4SSOBaseUrl = response.GetResponseHeader("BaseUrl");

									if (String.IsNullOrEmpty(adminV4SSOToken) || string.IsNullOrEmpty(adminV4SSOBaseUrl))
									{
										returnValue =
										   LeadManagementHelper.Serialize(new ProcessActionResult()
										   {
											   Status = false,
											   Message = "Error.",
											   Data = null
										   });

									}
									else
									{

										string ssoredirecturl = adminV4SSOBaseUrl + pathRedirect + "?&SSO=true&SSOProvider=xcelerate&SSOToken=" +
																adminV4SSOToken;
										returnValue =
											LeadManagementHelper.Serialize(new ProcessActionResult()
											{
												Status = true,
												Message = "",
												Data = new { ssoredirecturl = ssoredirecturl }
											});
									}

								}
								catch (Exception ex)
								{
									ExceptionLogger.LogException(new CRMException(String.Format("AdminV4SSOLogin error {0} for {1}", url, postData), ex));
									returnValue =
											LeadManagementHelper.Serialize(new ProcessActionResult()
											{
												Status = false,
												Message = "Error.",
												Data = null
											});
								}
							}

							break;

						}
					#endregion

					#region AgentBlog
					case PageAction.CreateAgentBlog:
						{
							int idAppUser = ActionParameters.GetInt("IdAppUser");
							AgentBlog agentBlog = UserController.GetAgentBlog(idAppUser);
							if (agentBlog.ProcessStatus == 1)
							{
								returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult
									{
										Data = new { agentBlog = agentBlog.ToAgentBlogWrapper() },
										Message = "",
										Status = true
									});
							}
							else if (agentBlog.ProcessStatus == -10)
							{
								//TODO: I need token by idAppUser
								string serviceUrl = "http://172.20.3.55:13000/GenerateAgentBlog?token=" + agentBlog.AuthenticationToken;

								HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(serviceUrl);
								httpWReq.Timeout = 300000;
								httpWReq.Method = "GET";
								try
								{

									HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
									Stream streamTxt = response.GetResponseStream();

									if (streamTxt != null)
									{
										string responseString = new StreamReader(streamTxt).ReadToEnd();
										GenerateAgentStatusResponse obj = (GenerateAgentStatusResponse)LeadManagementHelper.Deserialize(responseString, typeof(GenerateAgentStatusResponse));
										if (!obj.Equals(default(GenerateAgentStatusResponse)))
										{

											bool createBlogStatus = obj.Status;

											bool stat = false;
											if (createBlogStatus)
											{

												stat = UserController.AppendAgentBlogLog(agentBlog.IdAgent, obj.WebsiteUrl, obj.Username, obj.Password);

											}

											agentBlog = UserController.GetAgentBlog(idAppUser);

											returnValue = LeadManagementHelper.Serialize((createBlogStatus && stat) ?
												new ProcessActionResult { Data = new { agentBlog = agentBlog }, Message = "", Status = (agentBlog.ProcessStatus == 1) } :
												new ProcessActionResult { Data = new { agentBlog = new AgentBlog(-1) }, Message = obj.Message + "[" + obj.TimeStamp + "]", Status = false });
										}
									}

								}
								catch (Exception ex)
								{
									ExceptionLogger.LogException(new CRMException(String.Format("CRM GetHTTPResponse to generate AgentBlog  IdAppUser[ {0} ] Error ", idAppUser), ex));
									returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { agentBlog = new AgentBlog(-1) }, Message = "Service Error Setting Up Agent Blog", Status = false });
								}
							}
							else
							{
								returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { agentBlog = new AgentBlog(-1) }, Message = "Service Error Setting Up Agent Blog", Status = false });
							}

							break;
						}

					case PageAction.GetAgentBlog:
						{
							int idAppUser = ActionParameters.GetInt("IdAppUser");
							AgentBlog agentBlog = UserController.GetAgentBlog(idAppUser);
							returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult
									{
										Data = new { agentBlog = agentBlog.ToAgentBlogWrapper() },
										Message = "",
										Status = true
									});

							break;
						}
					#endregion



					#region RequestListingSupport
					case PageAction.RequestListingSupport:
						{
							try
							{
								Dictionary<string, object> renderData = new Dictionary<string, object>();

								if (!String.IsNullOrEmpty(ActionParameters.GetString("advertising")))
								{
									renderData.Add("advertising", ActionParameters.GetString("advertising").Split(';'));
								}
								if (!String.IsNullOrEmpty(ActionParameters.GetString("quicklisting")))
								{
									renderData.Add("quicklisting", ActionParameters.GetString("quicklisting").Split(';'));
								}
								if (!String.IsNullOrEmpty(ActionParameters.GetString("quicklisting")))
								{
									renderData.Add("postcard", ActionParameters.GetString("postcard").Split(';'));
								}
								if (!String.IsNullOrEmpty(ActionParameters.GetString("bookphotography")))
								{
									renderData.Add("bookphotography", ActionParameters.GetString("bookphotography").Split(';'));
								}
								if (!String.IsNullOrEmpty(ActionParameters.GetString("templates")))
								{
									renderData.Add("templates", ActionParameters.GetString("templates").Split(';'));
								}
								if (!String.IsNullOrEmpty(ActionParameters.GetString("copyforeblast")))
								{
									renderData.Add("copyforeblast", ActionParameters.GetString("copyforeblast").Split(';'));
								}
								if (!String.IsNullOrEmpty(ActionParameters.GetString("allselected")))
								{
									renderData.Add("allselected", ActionParameters.GetString("allselected"));
								}

								var listing = await ListingsBL.GetListingByIdMLSAsync(ActionParameters.GetString("IdMLS"));

								renderData.Add("listing", listing);

								string template = @"
   <table border='0' cellpadding='0' cellspacing='0' style='color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%' width='680'>
      <tbody>
      {{#listing}}
         <tr>
            <td colspan='2'><span style='color:#1c66c7;font-weight:bold'>{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span></td>
         </tr>
         <tr>
            <td valign='top' align='left' width='180'>
               <img alt='Property Thumnail' src='{{PropertyThumbnail}}' width='190' />
            </td>
            <td valign='top' width='480' align='left'>
               <p style='margin-bottom:0px;margin-top:0px;'><b>Price: </b> {{Price}}</p>        
               <p style='margin-bottom:0px;margin-top:0px;'><b>Bedrooms: </b> {{Bedroom}}</p>
               <p style='margin-bottom:0px;margin-top:0px;'><b>Bathrooms: </b> {{BathsFull}}</p>
               <p style='margin-bottom:0px;margin-top:0px;'><b>Bathrooms: </b> {{BathsFull}}</p>
               {{#DecodePropertyType}}
               <p style='margin-bottom:0px;margin-top:0px;'><b>Property Type: </b> {{DecodePropertyType}}</p>
               {{/DecodePropertyType}}
               {{#DecodeLifeStyle}}
               <p style='margin-bottom:0px;margin-top:0px;'><b>Life Style: </b> {{DecodeLifeStyle}}</p>
               {{/DecodeLifeStyle}}               
            </td>
         </tr>
         {{/listing}}   
         <tr>
            <td valign='top' colspan='2' style='font-weight:bold;padding-bottom:20px'>
              All: {{allselected}}
            </td>
         </tr>
         {{#advertising.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               Request Digital Advertising 
            </td>
            <td valign='top' width='480' align='left'>
               {{#advertising}}{{.}}<br/>{{/advertising}}
            </td>
         </tr>
         {{/advertising.0}}
         {{#templates.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               Request Digital EBlast Templates
            </td>
            <td valign='top' width='480' align='left'>
               {{#templates}}{{.}}</br>{{/templates}} 
            </td>
         </tr>
         {{/templates.0}}
         {{#copyforeblast}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               Request Digital EBlast Copy
            </td>
            <td valign='top' width='480' align='left'>
               {{.}}
            </td>
         </tr>
         {{/copyforeblast}}
         {{#bookphotography.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               Book Photography
            </td>
            <td valign='top' width='480' align='left'>
             {{#bookphotography}}{{.}} </br>{{/bookphotography}}
            </td>
         </tr>
         {{/bookphotography.0}}  
        {{#quicklistings.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               QuickListings
            </td>
            <td valign='top' width='480' align='left'>
             {{#quicklistings}}{{.}}<br/>{{/quicklistings}}
            </td>
         </tr>
         {{/quicklistings.0}}  
         {{#postcard.0}}
          <tr>
            <td valign='top' align='left' width='200'  style='font-weight:bold;'>
               PostCard
            </td>
            <td valign='top' width='480' align='left'>
             {{#postcard}}{{.}}<br/>{{/postcard}}
            </td>
         </tr>
         {{/postcard.0}}  
      </tbody>
   </table>
";

								string message =
									Nustache.Core.Render.StringToString(template, renderData);

								SmtpClient mailclient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
								MailMessage mailMessage = MailUtility.GetMailMessage(BaseConfiguration.LocalTestEmail,
																						"Request Listing Support", message);
								mailclient.Send(mailMessage);
								returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult()
									{
										Status = true,
										Message = "Your listing support request has been sent."
									});

							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(String.Format("Send listing support request account: {0} user:{1}, listing:{2}", currentUser.IdAccount, currentUser.IdAgent, ActionParameters.GetString("listing")), ex));
								returnValue =
									LeadManagementHelper.Serialize(new ProcessActionResult()
									{
										Status = false,
										Message = "Error sending listing support request."
									});

							}


							break;

						}
					#endregion

				}
				if (!Response.IsClientConnected) return;
				returnValue = returnValue.Trim();
				Response.Write(returnValue);

			}));
        }
    }
}