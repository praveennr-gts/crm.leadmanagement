using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.UI;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.Includes.ajax
{
	public class User : BaseAjaxPage
	{
		public IAccountBL AccountBL { get; set; }
		public IContactsBL ContactsBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

		protected void Page_Load(object Sender, EventArgs E)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				var currentUser = AuthenticationManager.CurrentUser;

				var returnValue = string.Empty;
				ProcessActionResult actionResult;
				var status = false;
				switch (Action)
				{
					#region Users

					case PageAction.GetStaticPage:
					{
						// int IdPage = ActionParameters.GetInt("id");
						const string content = "<h1>Marketing Guide</h1>";
						actionResult = new ProcessActionResult
						{
							Status = content != null, Data = new {PageContent = content}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ViewAllMessages:
					{
						var filterMonthLimit = 2;
						if (ActionParameters.GetBool("showall"))
						{
							filterMonthLimit = 0;
						}

						var messages = MessageCenterController.GetAllMessageQueueItem(filterMonthLimit);
						actionResult = new ProcessActionResult
						{
							Status = (messages != null), Data = new {messages}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.PushLeadSMSMessage:
					{
						status = MessageCenterController.PushLeadSMSMessageQueue(
							ActionParameters.GetInt("IdLead"),
							ActionParameters.GetString("SmsMessageBody"),
							ActionParameters.GetString("ToPhoneNumber"));
						actionResult = new ProcessActionResult
						{
							Status = status, Message = status ? string.Empty : "Error sending SML"
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.PushMessage:
					{
						var messageVia = ActionParameters.GetInt("MessageVia");
						var idAgents = ActionParameters.GetString("IdAgents");
						var body = ActionParameters.GetString("Body");
						status = messageVia == 30
							? MessageCenterController.PushMessageQueue(idAgents, body) &&
							MessageCenterController.PushMessageQueue(idAgents, body, 20)
							: MessageCenterController.PushMessageQueue(idAgents, body, messageVia);
						actionResult = new ProcessActionResult
						{
							Status = status
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetTempAuthenticationToken:
					{
						var idAppUser = ActionParameters.GetInt("idAppUser");
						var tempAuthToken = UserController.GetTempAuthenticationToken(idAppUser);
						actionResult = !string.IsNullOrEmpty(tempAuthToken)
							? new ProcessActionResult
							{
								Status = true, Data = new {url = "Impersonate.aspx?token=" + tempAuthToken}
							}
							: new ProcessActionResult
							{
								Status = false, Data = null, Message = "Error"
							};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.UpdateAppUser:
					{
						var idAppUserPassed = ActionParameters.GetInt("IdAppUser");
						var active = ActionParameters.GetBool("Active");
						var password = ActionParameters.GetString("password");
						var sendNotification = ActionParameters.Exists("ShouldNotifyAgentByEmail") &&
												ActionParameters.GetString("ShouldNotifyAgentByEmail") == "Y";
						var appUser = UserController.UpdateAppUser(idAppUserPassed, active, password, sendNotification);
						if (appUser != null)
						{
							actionResult = new ProcessActionResult
							{
								Status = true,
								Message = "Success updating appuser",
								Data = new {appUser}
							};
						}
						else
						{
							actionResult = new ProcessActionResult
							{
								Status = false, Message = "Error", Data = null
							};
						}

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ViewAllUsers:
					{
						//gets the app users
						var users = UserController.GetAppUsers();

						foreach (var userInfo in users)
						{
							userInfo.RecordTypeDisplay = (userInfo.RecordType == 3) ? "Administrator" : "Agent";
							userInfo.AllowLoginUserFullControl = false ||
																AuthorizationManager.IsUserAuthorized(PermissionKey
																	.ManageUsers); //user is an admin with lesser permission group
						}
						//users = users.Where(U => (U.RecordType < (Int32)currentUser.RecordType) || (U.RecordType == (Int32)currentUser.RecordType) && U.IdPermissionGroup < currentUser.IdPermissionGroup).ToList();

						actionResult = new ProcessActionResult {Status = true, Data = new {users = users.ToArray()}};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					#endregion

					#region Offices

					case PageAction.GetOffices:
					{
						var offices = UserController.GetOffices();
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {offices}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					#endregion

					#region Agents

					case PageAction.GetAgentContactInfo:
					{
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {agentContactInfo = UserController.GetRenderContext()}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ViewAll:
					{
						//gets the agent registered...
						actionResult = new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								agents = UserController.GetAgents().Select(agent => new
								{
									Key = agent.AgentId, Value = agent.AgentName,
									agent.IdTeam, agent.Active,
									agent.IdAppUser
								}).ToArray()
							}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetBrokerAgents:
					{
						var myAgents = UserController.GetBrokerAgents().Select(agentInfo => new
						{
							Key = agentInfo.AgentId, Value = agentInfo.AgentName, Active = agentInfo.Active
						}).ToList();
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {brokerAgents = myAgents.ToArray()}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetAgentsWithUserAccounts:
					{
						var agentsWithUserAccounts = UserController.GetAgentsWithUserAccounts().Select(agent => new
						{
							Key = agent.AgentId, Value = agent.AgentName, agent.IdAppUser
						}).ToList();
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {agents = agentsWithUserAccounts.ToArray()}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetAgentsDetailsByIds:
					{
						var user = ApplicationUserProvider.GetApplicationUser();
						var ids = (List<string>) LeadManagementHelper.Deserialize(
									ActionParameters.GetString("idAgents", "[]"), typeof(List<string>))
								?? new List<string>();
						var agentsInfo = UserController.GetAgentsDetailsByIds(user.Website.IdWebsite, ids);
						actionResult = new ProcessActionResult
						{
							Status = true, Data = agentsInfo
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					#endregion

					#region Teams

					case PageAction.AllowSiteSetup:
					{
						var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
						var agents = TeamController.GetTeamAgentsByTeamId(2);
						var agentInfo = agents.FirstOrDefault(agent => agent.AgentId == currentUser.IdUser);
						actionResult = new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								allowSiteSetup = lead.IdContactStatus == 1200 &&
												(agentInfo != null || currentUser.RecordType != RecordType.Agent)
							}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetTeamAgentsByTeamId:
					{
						var idTeam = ActionParameters.GetInt("idTeam");
						var teamAgents = TeamController.GetTeamAgentsByTeamId(idTeam);
						//actionResult = new ProcessActionResult { Status = true, Data = new { teamAgents = teamAgents.Select(A => A.AgentId).ToArray() } };
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {teamAgents = teamAgents.ToArray()}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetTeams:
					{
						var teams = TeamController.GetAgentTeams();
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {teams = teams.ToArray()}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.CreateTeam:
					{
						var idTeam = TeamController.CreateTeam(
							ActionParameters.GetString("Name"),
							ActionParameters.GetString("Description"),
							ActionParameters.GetString("IdAgentList"),
							ActionParameters.GetString("IdAgentTeamLeaderList"));

						if (idTeam == -1)
						{
							actionResult = new ProcessActionResult
							{
								Data = null, Status = false
							};
						}

						actionResult = new ProcessActionResult
						{
							Data = new {idTeam}, Status = true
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
						actionResult = new ProcessActionResult
						{
							Status = !String.IsNullOrEmpty(websiteUrl), Data = new {websiteURL = websiteUrl}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.Detail:
					{
						var userDetailDataObject = new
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
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {user = userDetailDataObject}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetContextData:
					{
						var contextData = new
						{
							currentUser.CurrentContext,
							Contexts = currentUser.Contexts.Select(context => new
							{
								context.IdAppUserContext, context.IdAppUser, context.IdAccountGroup,
								context.IdAccount, context.IdAgent, context.Name, context.Permissions,
								context.Dashboard
							})
						};
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = true, Data = new {contextData}
						});
						break;
					}

					case PageAction.SetContextData:
					{
						var idAppUserContext = ActionParameters.GetInt("currentContext");
						currentUser.CurrentContext = currentUser.Contexts.FirstOrDefault(
							ctx => ctx.IdAppUserContext == idAppUserContext);
						await AccountBL.UpdateApplicationUserInfoContextAsync(
							currentUser.IdAppUser, currentUser.CurrentContext.IdAppUserContext);
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = true
						});
						break;
					}

					case PageAction.UpdateProfile:
					{

						status = await AccountBL.UpdateApplicationUserAsync(
							ApplicationUserProvider.GetApplicationUser().Email,
							ActionParameters.GetString("password"),
							ActionParameters.GetString("facebookurl"),
							ActionParameters.GetString("twitterurl"),
							ActionParameters.GetString("IdNotificationPreference"),
							ActionParameters.GetString("linkedinurl"),
							ActionParameters.GetString("RealtorProfileUrl"),
							googleSyncEnabled: ActionParameters.GetBoolorNull("googleSyncEnabled") ?? false,
							exchangeSyncEnabled: ActionParameters.GetBoolorNull("exchangeSyncEnabled") ?? false,
							exchangeServerSyncEnabled: ActionParameters.GetBoolorNull("exchangeServerSyncEnabled") ??
														false,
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
							includeMyListingInDailyQuickLook: ActionParameters.GetBoolorNull(
																"includeMyListingInDailyQuickLook") ?? false,
							confluenceHelpEnabled: ActionParameters.GetBoolorNull("confluenceHelpEnabled") ?? true
						);
						var message = status ? string.Empty : "Error Updating Profile";
						actionResult = new ProcessActionResult()
						{
							Status = status, Message = message
						};

						if (status)
						{
							DynamicDataProviderFactory.SessionDataProvider.UpdateProfileDateTime = DateTime.Now;
						}

						currentUser = AuthenticationManager.CurrentUser;
						var userDetailDataObject = new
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
						actionResult.Data = new
						{
							user = userDetailDataObject
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					#endregion

					#region GetUtilityServiceContext

					case PageAction.GetUtilityServiceContext:
					{
						//TODO: once we need more broad usage we can change the name as well as what we return
						//TODO: right now we are using it only in upload-protected-manager and upload-manager module only 
						var fileServiceUrl = LeadManagementHelper.FileServiceUrl;
						var emailServiceUrl = LeadManagementHelper.EmailServiceUrl;
						var chartingServiceUrl = LeadManagementHelper.ChartingServiceUrl;
						var uploadSettings = new
						{
							Token = currentUser.Token,
							ServiceUrl = fileServiceUrl,
							EmailServiceUrl = emailServiceUrl,
							ChartingServiceUrl = chartingServiceUrl
						};
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {utilityServiceSettings = uploadSettings}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					#endregion

					#region Files

					case PageAction.GetProtectedFiles:
					{
						var result = FileController.GetProtectedFiles(
							ActionParameters.GetString("idsource"),
							ActionParameters.GetInt("IdFileType"));
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {files = result}
						};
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
						status = FileController.UpdateFile(ActionParameters.GetInt("IdFile"),
							ActionParameters.GetInt("IdParentFile"),
							ActionParameters.GetString("FileName"), ActionParameters.GetString("IdAgent"),
							ActionParameters.GetString("Tag"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error Updating document"
						};

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					#endregion

					#region UpdateProtectedFile

					case PageAction.UpdateProtectedFile:
					{
						status = FileController.UpdateProtectedFile(
							ActionParameters.GetInt("IdFile"),
							ActionParameters.GetInt("IdDocumentType"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error Updating document"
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
							Message = status ? string.Empty : "Error Deleting document"
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					#endregion

					#region CreateFolder

					case PageAction.CreateFolder:
					{
						var idFile = FileController.CreateFolder(ActionParameters.GetInt("IdFileType"),
							ActionParameters.GetString("FileName"), ActionParameters.GetInt("IdParentFile"),
							ActionParameters.GetString("Tag", string.Empty));
						if (idFile > -1)
						{
							status = true;
						}

						var result = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Document has been created" : "Error creating document",
							Data = new {idFile}
						};

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					#endregion

					#region SendSSOLoginData

					case PageAction.SendSSOLoginData:
					{
						//lets send the email with either fileurl or/and comments
						var ssoType = ActionParameters.GetString("ssotype");
						var userProvidedEmail = ActionParameters.GetString("email");
						try
						{
							var renderData = new Dictionary<string, object>
							{
								{"User", currentUser.IdUser},
								{"Email", currentUser.Email},
								{"Name", ActionParameters.GetString("name")},
								{"UserProvidedEmail", userProvidedEmail},
								{"OfficeName", ActionParameters.GetString("officename")},
								{"ssotype", ssoType}
							};
							var notificationData = LeadManagementHelper.Serialize(renderData);
							var notificationSent = NotificationController.AddEmailNotification(4,
								ActionParameters.GetString("comments"), currentUser.IdAppUser, notificationData);
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult()
							{
								Status = notificationSent,
								Message = notificationSent
									? $"Your {ssoType} login request has been sent!"
									: $"Your {ssoType} login request cannot be sent at this time. Please contact tech support!"
							});
						}
						catch (Exception ex)
						{
							ExceptionLogger.LogException(new CRMException(
								$"Send toolkit/xpressdoc login data account: {currentUser.IdAccount} user:{currentUser.IdAgent}, comments:{ActionParameters.GetString("comments")}",
								ex));
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult()
							{
								Status = false, Message = "Error sending " + ssoType + " login request."
							});
						}

						break;
					}

					#endregion

					#region GetCustomerDocumentTypes

					case PageAction.GetCustomerDocumentTypes:
					{
						var types = LeadController.GetCustomerDocumentTypes();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = true, Data = new {customerDocumentTypes = types.ToArray()}
						});
						break;
					}

					#endregion

					#region AgentBlog

					case PageAction.CreateAgentBlog:
					{
						var idAppUser = ActionParameters.GetInt("IdAppUser");
						var agentBlog = UserController.GetAgentBlog(idAppUser);

						if (agentBlog.ProcessStatus == 1)
						{
							returnValue = LeadManagementHelper.Serialize(
								new ProcessActionResult
								{
									Data = new {agentBlog = agentBlog.ToAgentBlogWrapper()},
									Message = string.Empty,
									Status = true
								});
						}
						else if (agentBlog.ProcessStatus == -10)
						{
							//TODO: I need token by idAppUser
							var serviceUrl = "http://172.20.3.55:13000/GenerateAgentBlog?token=" +
											agentBlog.AuthenticationToken;
							var httpWReq = (HttpWebRequest) WebRequest.Create(serviceUrl);
							httpWReq.Timeout = 300000;
							httpWReq.Method = "GET";
							try
							{
								var response = (HttpWebResponse) httpWReq.GetResponse();
								var streamTxt = response.GetResponseStream();

								if (streamTxt != null)
								{
									var responseString = new StreamReader(streamTxt).ReadToEnd();
									var obj = (GenerateAgentStatusResponse) LeadManagementHelper.Deserialize(
										responseString, typeof(GenerateAgentStatusResponse));
									if (!obj.Equals(default(GenerateAgentStatusResponse)))
									{
										var createBlogStatus = obj.Status;
										var stat = false;
										if (createBlogStatus)
										{
											stat = UserController.AppendAgentBlogLog(
												agentBlog.IdAgent, obj.WebsiteUrl,
												obj.Username, obj.Password);
										}

										agentBlog = UserController.GetAgentBlog(idAppUser);
										returnValue = LeadManagementHelper.Serialize((createBlogStatus && stat)
											? new ProcessActionResult
											{
												Data = new {agentBlog},
												Message = string.Empty,
												Status = (agentBlog.ProcessStatus == 1)
											}
											: new ProcessActionResult
											{
												Data = new {agentBlog = new AgentBlog(-1)},
												Message = obj.Message + "[" + obj.TimeStamp + "]",
												Status = false
											});
									}
								}
							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(
									$"CRM GetHTTPResponse to generate AgentBlog  IdAppUser[ {idAppUser} ] Error ", ex));
								returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
								{
									Data = new {agentBlog = new AgentBlog(-1)},
									Message = "Service Error Setting Up Agent Blog", Status = false
								});
							}
						}
						else
						{
							returnValue = LeadManagementHelper.Serialize(
								new ProcessActionResult
								{
									Data = new {agentBlog = new AgentBlog(-1)},
									Message = "Service Error Setting Up Agent Blog",
									Status = false
								});
						}

						break;
					}

					case PageAction.GetAgentBlog:
					{
						var idAppUser = ActionParameters.GetInt("IdAppUser");
						var agentBlog = UserController.GetAgentBlog(idAppUser);
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {agentBlog = agentBlog.ToAgentBlogWrapper()},
							Message = string.Empty,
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
							var renderData = new Dictionary<string, object>();
							if (!string.IsNullOrEmpty(ActionParameters.GetString("advertising")))
							{
								renderData.Add("advertising", ActionParameters.GetString("advertising").Split(';'));
							}

							if (!string.IsNullOrEmpty(ActionParameters.GetString("quicklisting")))
							{
								renderData.Add("quicklisting", ActionParameters.GetString("quicklisting").Split(';'));
							}

							if (!string.IsNullOrEmpty(ActionParameters.GetString("quicklisting")))
							{
								renderData.Add("postcard", ActionParameters.GetString("postcard").Split(';'));
							}

							if (!string.IsNullOrEmpty(ActionParameters.GetString("bookphotography")))
							{
								renderData.Add("bookphotography",
									ActionParameters.GetString("bookphotography").Split(';'));
							}

							if (!string.IsNullOrEmpty(ActionParameters.GetString("templates")))
							{
								renderData.Add("templates", ActionParameters.GetString("templates").Split(';'));
							}

							if (!string.IsNullOrEmpty(ActionParameters.GetString("copyforeblast")))
							{
								renderData.Add("copyforeblast", ActionParameters.GetString("copyforeblast").Split(';'));
							}

							if (!string.IsNullOrEmpty(ActionParameters.GetString("allselected")))
							{
								renderData.Add("allselected", ActionParameters.GetString("allselected"));
							}

							var listing = ListingController.GetListingByIdMLS(ActionParameters.GetString("IdMLS"));
							renderData.Add("listing", listing);
							var template = @"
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
							var message = Nustache.Core.Render.StringToString(template, renderData);
							var emailClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort,
								BaseConfiguration.SmtpHost);
							var mailMessage = MailUtility.GetMailMessage(
								BaseConfiguration.LocalTestEmail, "Request Listing Support", message);
							emailClient.Send(mailMessage);
							returnValue = LeadManagementHelper.Serialize(
								new ProcessActionResult()
								{
									Status = true,
									Message = "Your listing support request has been sent."
								});
						}
						catch (Exception ex)
						{
							ExceptionLogger.LogException(new CRMException(
								$"Send listing support request account: {currentUser.IdAccount} user:{currentUser.IdAgent}, listing:{ActionParameters.GetString("listing")}",
								ex));
							returnValue =
								LeadManagementHelper.Serialize(new ProcessActionResult()
								{
									Status = false, Message = "Error sending listing support request."
								});
						}

						break;
					}

					#endregion

				}

				if (!Response.IsClientConnected)
				{
					return;
				}

				returnValue = returnValue.Trim();
				Response.Write(returnValue);
			}));
		}
	}
}