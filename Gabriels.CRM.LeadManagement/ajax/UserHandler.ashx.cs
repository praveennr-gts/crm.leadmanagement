using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.SessionState;
using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.MessageCenter;
using Gabriels.CRM.BusinessLayer.Teams;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.ajax
{
	public class UserHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string GetTeamAgentsByTeamId = "GetTeamAgentsByTeamId";
		internal const string GetTeams = "GetTeams";
		internal const string CreateTeam = "CreateTeam";
		internal const string UpdateTeam = "UpdateTeam";
		internal const string DeleteTeam = "DeleteTeam";

		private const string CanLoginAs = "CanLoginAs";
		private const string GetSalesPipelineInfo = "GetSalesPipelineInfo";
		private const string GetRentalsPipelineInfo = "GetRentalsPipelineInfo";
		private const string GetAgentsByTeam = "GetAgentsByTeam";
		private const string GetAgentsByTeamLeader = "GetAgentsByTeamLeader"; 
		private const string GetAgentsByAccountData = "GetAgentsByAccountData";
		private const string GetAgentsBySearchTerm = "GetAgentsBySearchTerm";
		private const string GetAgentsByIdRegion = "GetAgentsByIdRegion";
		private const string GetAgentsByIdRole = "GetAgentsByIdRole";

		private const string GetAgentsWithOrWithoutUserAccountsByAccountData =
			"GetAgentsWithOrWithoutUserAccountsByAccountData";

		private const string GetBrokerAgentsWithOrWithoutUserAccountsByAccountData =
			"GetBrokerAgentsWithOrWithoutUserAccountsByAccountData";

		private const string GetDeClearingCenterAgents = "GetDEClearingCenterAgents";
		private const string GetDeCityRealtyAgents = "GetDECityRealtyAgents";
		private const string GetDECityRealtyAndClearingCenterUsers = "GetDECityRealtyAndClearingCenterUsers";
		private const string GetApplicationUsersByIds = "GetApplicationUsersByIds";
		private const string IsValidExchangeServerAccount = "IsValidExchangeServerAccount";
		private const string GetAgentsForReportFilter = "GetAgentsForReportFilter";
		private const string GetRegions = "GetRegions";
		private const string GetSSORedirectUrlForRealEstateListings = "GetSSORedirectUrlForRealestateListings";
		private const string GetSSORedirectUrlForHomepageCarousel = "GetSSORedirectUrlForHomepageCarousel";
		private const string SendWelcomeCard = "SendWelcomeCard";

		private const string GetStaticPage = "GetStaticPage";
		private const string ViewAllMessages = "ViewAllMessages";
		private const string PushLeadSMSMessage = "PushLeadSMSMessage";
		private const string PushMessage = "PushMessage";
		private const string GetTempAuthenticationToken = "GetTempAuthenticationToken";
		private const string UpdateAppUser = "UpdateAppUser";
		private const string ViewAllUsers = "ViewAllUsers";
		private const string GetUserRoles = "GetUserRoles";
		private const string GetOffices = "GetOffices";
		private const string GetAgentContactInfo = "GetAgentContactInfo";
		private const string GetAgentsDetailsByIds = "GetAgentsDetailsByIds";
		private const string AllowSiteSetup = "AllowSiteSetup";
		private const string GetCMSWebsiteRedirect = "GetCMSWebsiteRedirect";
		private const string Detail = "Detail";
		private const string GetContextData = "GetContextData";
		private const string SetContextData = "SetContextData";
		private const string UpdateProfile = "UpdateProfile";
		private const string GetUtilityServiceContext = "GetUtilityServiceContext";
		private const string GetProtectedFiles = "GetProtectedFiles";
		private const string DeleteFile = "DeleteFile";
		private const string UpdateFile = "UpdateFile";
		private const string UpdateProtectedFile = "UpdateProtectedFile";
		private const string DeleteProtectedFile = "DeleteProtectedFile";
		private const string CreateFolder = "CreateFolder";
		private const string SendSSOLoginData = "SendSSOLoginData";
		private const string GetCustomerDocumentTypes = "GetCustomerDocumentTypes";
		private const string CreateAgentBlog = "CreateAgentBlog";
		private const string GetAgentBlog = "GetAgentBlog";
		private const string RequestListingSupport = "RequestListingSupport";

		private const string SetHelpVisibility = "SetHelpVisibility";

		public IAccountBL AccountBL { get; set; }
		public IAdminToolSSOBL AdminToolSingleSignOnBl { get; set; }
		public IWelcomeCardsBL WelcomeCardsBL { get; set; }
		public IContactsBL ContactsBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }
		public ITeamsBL TeamsBL { get; set; }
		public IListingsBL ListingsBL { get; set; }

		public IMessageCenterBL MessageCenterBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var status = false;

			switch (action)
			{
				case CanLoginAs:
				{
					var result = await AccountBL.CanLoginAsAsync(ActionParameters.GetInt("idAppUser"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new {result}
					};
				}

				case GetSalesPipelineInfo:
				{
					//TODO: what happens if the action params are null?
					var result = await AccountBL.GetSalesPipelineInfoAsync(
						(DateTime) ActionParameters.GetDateTimeOrNull("startDate"),
						(DateTime) ActionParameters.GetDateTimeOrNull("endDate"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new {result}
					};
				}

				case GetRentalsPipelineInfo:
				{
					//TODO: what happens if the action params are null?
					var result = await AccountBL.GetRentalsPipelineInfoAsync(
						(DateTime) ActionParameters.GetDateTimeOrNull("startDate"),
						(DateTime) ActionParameters.GetDateTimeOrNull("endDate"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new {result}
					};
				}

				case GetAgentsByTeam:
				{
					var result = await AccountBL.GetAgentsByTeamAsync(ActionParameters.GetString("idTeam"),
						ActionParameters.GetString("searchTerm"), ActionParameters.GetIntOrNull("maxNoOfAgents"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								agent.IdAppUser
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetAgentsByTeamLeader: 
					{
						var result = await AccountBL.GetAgentsByTeamLeaderAsync(
							ActionParameters.GetString("searchTerm"),
							ActionParameters.GetIntOrNull("maxNoOfAgents") ?? 50);

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								agents = result.Item1.Select(agent => new
								{
									Key = agent.IdAgent,
									Value = agent.AgentName,
									agent.IdAppUser
								}).ToArray(),
								totalNoOfAgents = result.Item2 // TODO remove???
							}
						};
					}

				case GetAgentsByAccountData:
				{
					var result = await AccountBL.GetAgentsByAccountDataAsync(
						ActionParameters.GetIntOrNull("idAccount") ?? currentUser.IdAccount,
						ActionParameters.GetString("searchTerm"), ActionParameters.GetIntOrNull("maxNoOfAgents"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								agent.IdAppUser
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetAgentsBySearchTerm:
				{
					var agents = await AccountBL.GetAgentsBySearchTermAsync(ActionParameters.GetString("searchTerm"),
						ActionParameters.GetIntOrNull("count") ?? 20,
						ActionParameters.GetBoolorNull("includeAgentsWithoutUserAccounts") ?? true);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = agents.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								IdAppUser = agent.IdAppUser
							}).ToArray(),
						}
					};
				}

				case GetAgentsByIdRegion:
				{
					var agents = await AccountBL.GetAgentsByIdRegionAsync(ActionParameters.GetInt("idRegion"),
						ActionParameters.GetString("searchTerm"),
						ActionParameters.GetIntOrNull("count") ?? 50);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = agents.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								IdAppUser = agent.IdAppUser
							}).ToArray(),
						}
					};
				}

				case GetAgentsByIdRole:
				{
					var agents = await AccountBL.GetAgentsByIdRoleAsync(ActionParameters.GetInt("idRole"),
						ActionParameters.GetString("searchTerm"),
						ActionParameters.GetIntOrNull("count") ?? 50);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = agents.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								IdAppUser = agent.IdAppUser
							}).ToArray(),
						}
					};
				}

				case GetAgentsForReportFilter:
				{
					var agents = await AccountBL.GetAgentsForReportFilterAsync(ActionParameters.GetString("searchTerm"),
						ActionParameters.GetIntOrNull("count") ?? 20);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = agents.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName
							}).ToArray(),
						}
					};
				}

				case GetDeClearingCenterAgents:
				{
					var result = ShouldMockData
						? new Tuple<IEnumerable<Agent>, int>(Builder<Agent>.CreateListOfSize(10).Build(), 10)
						: await AccountBL.GetDEClearingCenterAgentsAsync(ActionParameters.GetString("searchTerm"),
							ActionParameters.GetIntOrNull("maxNoOfAgents") ?? 20);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								agent.IdAppUser,
								agent.IdAccountGroup,
								agent.IdAccount,
								agent.AccountHierarchy
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetDeCityRealtyAgents:
				{
					var result = ShouldMockData
						? new Tuple<IEnumerable<Agent>, int>(Builder<Agent>.CreateListOfSize(10).Build(), 10)
						: await AccountBL.GetDECityRealtyAgentsAsync(ActionParameters.GetString("searchTerm"),
							ActionParameters.GetIntOrNull("maxNoOfAgents") ?? 20);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								agent.IdAppUser,
								agent.IdAccountGroup,
								agent.IdAccount,
								agent.AccountHierarchy
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetDECityRealtyAndClearingCenterUsers:
				{
					var result = ShouldMockData
						? new Tuple<IEnumerable<Agent>, int>(Builder<Agent>.CreateListOfSize(10).Build(), 10)
						: await AccountBL.GetDECityRealtyAndClearingCenterUsersAsync(
							ActionParameters.GetString("searchTerm"),
							ActionParameters.GetIntOrNull("maxNoOfAgents") ?? 20);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								agent.IdAppUser,
								agent.IdAccountGroup,
								agent.IdAccount,
								agent.AccountHierarchy
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetApplicationUsersByIds:
				{
					var ids = (int[]) LeadManagementHelper.Deserialize(ActionParameters.GetString("ids", "[]"),
						typeof(int[]));

					var result = await AccountBL.GetApplicationUsersByIdsAsync(ids);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {users = result}
					};
				}
				case GetAgentsWithOrWithoutUserAccountsByAccountData:
				{
					var result = await AccountBL.GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(
						ActionParameters.GetIntOrNull("idAccount") ?? currentUser.IdAccount,
						ActionParameters.GetString("idAgent") ?? currentUser.IdAgent,
						ActionParameters.GetString("searchTerm"),
						ActionParameters.GetIntOrNull("maxNoOfAgents") ?? 50);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAgent, Value = agent.AgentName, agent.IdTeam, agent.Active,
								agent.IdAppUser
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}
				case GetBrokerAgentsWithOrWithoutUserAccountsByAccountData:
				{
					var result = await AccountBL.GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(
						ActionParameters.GetIntOrNull("idAccount") ?? currentUser.IdAccount,
						ActionParameters.GetString("searchTerm"),
						ActionParameters.GetIntOrNull("maxNoOfAgents") ?? 50);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent =>
								new {Key = agent.IdAgent, Value = agent.AgentName, agent.IdAppUser}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case IsValidExchangeServerAccount:
				{
					var result = AccountBL.IsValidExchangeServerAccount(
						ActionParameters.GetString("exchangeServer"),
						ActionParameters.GetString("exchangeServerLogin"),
						ActionParameters.GetString("exchangeServerPassword"),
						BaseConfiguration.EWSDefaultUrl);

					return new ProcessActionResult
					{
						Status = result,
						Message = result ? "Success!" : "Error validating exchange server credentials"
					};
				}

				case GetRegions:
				{
					var result = await AccountBL.GetRegionsAsync();
					return new ProcessActionResult
					{
						Data = new {regions = result},
						Status = true
					};
				}

				case GetSSORedirectUrlForRealEstateListings:
				{
					var url = await AdminToolSingleSignOnBl.GetSSORedirectUrlForRealEstateListingsAsync(
						LeadManagementHelper.AdminV4SSOUrl);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {ssoredirecturl = url}
					};
				}

				case GetSSORedirectUrlForHomepageCarousel:
				{
					var url = await AdminToolSingleSignOnBl.GetSSORedirectUrlForHomepageCarouselAsync(
						LeadManagementHelper.AdminV4SSOUrl);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {ssoredirecturl = url}
					};
				}

				case SendWelcomeCard:
				{
					await WelcomeCardsBL.SendWelcomeCardAsync(LeadManagementHelper.AdminV4SSOUrl,
						ActionParameters.GetString("imageUrl"));

					return new ProcessActionResult
					{
						Status = true,
					};
				}

				#region Users

				case GetStaticPage:
				{
					// int IdPage = ActionParameters.GetInt("id");
					const string content = "<h1>Marketing Guide</h1>";
					return new ProcessActionResult
					{
						Status = content != null,
						Data = new {PageContent = content}
					};
				}

				case ViewAllMessages:
				{
					var filterMonthLimit = 2;
					if (ActionParameters.GetBool("showall"))
					{
						filterMonthLimit = 0;
					}

					var messages = await MessageCenterBL.GetAllMessageQueueItem(filterMonthLimit);
					return new ProcessActionResult
					{
						Status = (messages != null),
						Data = new {messages}
					};
				}

				case PushLeadSMSMessage:
				{
					status = await MessageCenterBL.PushLeadSMSMessageQueue(
						ActionParameters.GetInt("IdContact"),
						ActionParameters.GetString("SmsMessageBody"),
						ActionParameters.GetString("ToPhoneNumber"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error sending SML"
					};
				}

				case PushMessage:
				{

					MessageType messageVia;
					if (!Enum.TryParse(ActionParameters.GetString("MessageVia"), out messageVia))
					{
						messageVia = MessageType.Email;
					}

					var idAgents = ActionParameters.GetString("IdAgents");
					var body = ActionParameters.GetString("Body");
					status = (messageVia == MessageType.EmailAndSMS)
						? await MessageCenterBL.PushMessageQueue(idAgents, body) &&
						  await MessageCenterBL.PushMessageQueue(idAgents, body, MessageType.SMS)
						: await MessageCenterBL.PushMessageQueue(idAgents, body, messageVia);
					return new ProcessActionResult
					{
						Status = status
					};
				}

				case GetTempAuthenticationToken:
				{
					var idAppUser = ActionParameters.GetInt("idAppUser");
					var tempAuthToken = UserController.GetTempAuthenticationToken(idAppUser);
					return !string.IsNullOrEmpty(tempAuthToken)
						? new ProcessActionResult
						{
							Status = true,
							Data = new {url = "Impersonate.aspx?token=" + tempAuthToken}
						}
						: new ProcessActionResult
						{
							Status = false,
							Data = null,
							Message = "Error"
						};
				}

				case UpdateAppUser:
				{
					var idAppUserPassed = ActionParameters.GetInt("IdAppUser");
					var active = ActionParameters.GetBool("Active");
					var password = ActionParameters.GetString("password");
					var sendNotification = ActionParameters.Exists("ShouldNotifyAgentByEmail") &&
					                       ActionParameters.GetString("ShouldNotifyAgentByEmail") == "Y";
					var appUser = await AccountBL.UpdateAppUserSync(idAppUserPassed, active, password, sendNotification);
					if (appUser != null)
					{
						return new ProcessActionResult
						{
							Status = true,
							Message = "Success updating appuser",
							Data = new {appUser}
						};
					}
					else
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Error",
							Data = null
						};
					}
				}

				case ViewAllUsers:
				{
					var recordsFrom = ActionParameters.GetIntOrNull("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");
					var searchTerm = ActionParameters.GetString("SearchTerm");
					var idRole = ActionParameters.GetIntOrNull("IdRole");
					var idUserStatus = ActionParameters.GetIntOrNull("IdUserStatus");
					var orderBy = ActionParameters.GetString("OrderBy");
					var orderAscending = ActionParameters.GetBoolorNull("OrderAscending");

					var result = await AccountBL.GetUsersAsync(recordsFrom, recordsTo, searchTerm, idRole, idUserStatus,
						orderBy, orderAscending);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {users = result.Item1, totalResults = result.Item2}
					};
				}

				case GetUserRoles:
				{
					var roles = await AccountBL.GetUserRolesAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = roles
					};
				}

				#endregion

				#region Offices

				case GetOffices:
				{
					var offices = await AccountBL.GetOfficesForReassignAsync(ActionParameters.GetIntOrNull("idRegion"));
					return new ProcessActionResult
					{
						Status = true,
						Data = offices
					};
				}

				#endregion

				#region Agents

				case GetAgentContactInfo:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new {agentContactInfo = UserController.GetRenderContext()}
					};
				}

				case GetAgentsDetailsByIds:
				{
					var idAgents =
						HelperMethods.ConvertFromObjectToStringValueList(ActionParameters.GetObject("idAgents"));
					if (idAgents == null)
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idAgents' parameter."
						};

					var result = await AccountBL.GetAgentsDetailsByIdsAsync(idAgents);

					return new ProcessActionResult
					{
						Status = true,
						Data = result
					};
				}

				#endregion

				#region Teams

				case AllowSiteSetup:
				{
					var lead = await ContactsBL.GetContactByIdLeadAsync(ActionParameters.GetInt("idlead"));
					var agents = TeamController.GetTeamAgentsByTeamId("2");
					var agentInfo = agents.FirstOrDefault(agent => agent.AgentId == currentUser.IdUser);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							allowSiteSetup = lead.IdContactStatus == 1200 &&
							                 (agentInfo != null || currentUser.RecordType != RecordType.Agent)
						}
					};
				}

				case GetTeamAgentsByTeamId:
				{
					var idTeam = ActionParameters.GetString("idTeam");
					var teamAgents = TeamController.GetTeamAgentsByTeamId(idTeam);
					//return new ProcessActionResult { Status = true, Data = new { teamAgents = teamAgents.Select(A => A.AgentId).ToArray() } };
					return new ProcessActionResult
					{
						Status = true,
						Data = new {teamAgents = teamAgents.ToArray()}
					};
				}

				case GetTeams:
				{
					var teams = await TeamsBL.GetTeamsAsync(
						ActionParameters.GetIntOrNull("from") ?? 0,
						ActionParameters.GetIntOrNull("to") ?? 50,
						ActionParameters.GetString("searchTerm"),
						ActionParameters.GetString("orderBy") ?? "Name",
						ActionParameters.GetBoolorNull("orderAscending") ?? true);

					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new
						{
							teams = teams.Item1,
							totalResults = teams.Item2
						}
					};
				}

				#endregion

				#region User

				case GetCMSWebsiteRedirect:
				{
					var websiteUrl = UserController.GetAgentCMSWebsiteUrl();
					return new ProcessActionResult
					{
						Status = !string.IsNullOrEmpty(websiteUrl),
						Data = new {websiteURL = websiteUrl}
					};
				}

				case Detail:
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
						LowResolutionLimit = currentUser.LowResolutionLimit,
						AuthorizeLogInAs = currentUser.AuthorizeLogInAs,
						ReferenceAgentId = currentUser.ReferenceAgentId
					};
					return new ProcessActionResult
					{
						Status = true,
						Data = new {user = userDetailDataObject}
					};
				}

				case GetContextData:
				{
					var contextAccounts = currentUser.CurrentContext.ContextAccounts.FirstOrDefault();
					var idAccountGroup = contextAccounts?.IdAccountGroup ?? 0;
					var idAccount = contextAccounts?.IdAccount ?? 0;

					var contextData = new
					{
						currentUser.CurrentContext,
						Contexts = currentUser.Contexts.Select(context => new
						{
							context.IdAppUserContext,
							context.IdAppUser,
							idAccountGroup,
							idAccount,
							context.IdAgent,
							context.Name,
							context.Permissions,
							context.Dashboard
						})
					};
					return new ProcessActionResult
					{
						Status = true,
						Data = new {contextData}
					};
				}

				case SetContextData:
				{
					var idAppUserContext = ActionParameters.GetInt("currentContext");
					idAppUserContext = AccountBL.GetOrAddCurrentContextIdAppUserContext(currentUser, idAppUserContext);
					AccountBL.SetCurrentContextData(currentUser, idAppUserContext);
					DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case UpdateProfile:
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
						includeMyListingInDailyQuickLook: ActionParameters.GetBoolorNull(
							                                  "includeMyListingInDailyQuickLook") ?? false,
						authorizeLogInAs: ActionParameters.GetBoolorNull("AuthorizeLogInAs") ?? false
					);

					var message = "Error Updating Profile";
					if (status)
					{
						message = string.Empty;
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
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
						LowResolutionLimit = currentUser.LowResolutionLimit,
						AuthorizeLogInAs = currentUser.AuthorizeLogInAs,
						ReferenceAgentId = currentUser.ReferenceAgentId
					};

					var actionResult = new ProcessActionResult()
					{
						Status = status,
						Message = message,
						Data = new {user = userDetailDataObject}
					};
					return actionResult;
				}

				case SetHelpVisibility:
					{
						var actionResult = new ProcessActionResult() { Status = false };

						var confluenceHelpEnabled = ActionParameters.GetBoolorNull("confluenceHelpEnabled");
						if (confluenceHelpEnabled == null)
						{
							actionResult.Message = "Invalid parameters for action";
						}
						else
						{
							actionResult.Message = "Error setting Help visibility";

							actionResult.Status = await AccountBL.SetHelpVisibility((bool)confluenceHelpEnabled);

							if (actionResult.Status)
							{
								actionResult.Message = string.Empty;

								// refresh the cache for AuthenticationManager.CurrentUser
								DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
							}
						}

						return actionResult;
					}

				#endregion

				#region GetUtilityServiceContext

				case GetUtilityServiceContext:
				{
					//TODO: once we need more broad usage we can change the name as well as what we return
					//TODO: right now we are using it only in upload-protected-manager and upload-manager module only 
					var fileServiceUrl = LeadManagementHelper.FileServiceUrl;
					var emailServiceUrl = SiteSettings.Current.EmailServiceUrl;
					var chartingServiceUrl = LeadManagementHelper.ChartingServiceUrl;
					var uploadSettings = new
					{
						Token = currentUser.Token,
						ServiceUrl = fileServiceUrl,
						EmailServiceUrl = emailServiceUrl,
						ChartingServiceUrl = chartingServiceUrl
					};
					return new ProcessActionResult
					{
						Status = true,
						Data = new {utilityServiceSettings = uploadSettings}
					};
				}

				#endregion

				#region Files

				case GetProtectedFiles:
				{
					var result = FileController.GetProtectedFiles(
						ActionParameters.GetString("idsource"),
						ActionParameters.GetInt("IdFileType"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new {files = result}
					};
				}

				case DeleteFile:
				{
					status = FileController.DeleteFile(ActionParameters.GetInt("IdFile"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Document has been deleted" : "Error deleting document"
					};
				}

				#endregion

				#region UpdateFile

				case UpdateFile:
				{
					status = FileController.UpdateFile(ActionParameters.GetInt("IdFile"),
						ActionParameters.GetInt("IdParentFile"),
						ActionParameters.GetString("FileName"), ActionParameters.GetString("IdAgent"),
						ActionParameters.GetString("Tag"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Updating document"
					};
				}

				#endregion

				#region UpdateProtectedFile

				case UpdateProtectedFile:
				{
					status = FileController.UpdateProtectedFile(
						ActionParameters.GetInt("IdFile"),
						ActionParameters.GetInt("IdDocumentType"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Updating document"
					};
				}

				#endregion

				#region DeleteProtectedFile

				case DeleteProtectedFile:
				{
					status = FileController.DeleteProtectedFile(ActionParameters.GetInt("idfile"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error Deleting document"
					};
				}

				#endregion

				#region CreateFolder

				case CreateFolder:
				{
					var idFile = FileController.CreateFolder(ActionParameters.GetInt("IdFileType"),
						ActionParameters.GetString("FileName"), ActionParameters.GetInt("IdParentFile"),
						ActionParameters.GetString("Tag", string.Empty));
					if (idFile > -1)
					{
						status = true;
					}

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Document has been created" : "Error creating document",
						Data = new {idFile}
					};
				}

				#endregion

				#region SendSSOLoginData

				case SendSSOLoginData:
				{
					//lets send the email with either file url or/and comments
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
						return new ProcessActionResult()
						{
							Status = notificationSent,
							Message = notificationSent
								? $"Your {ssoType} login request has been sent!"
								: $"Your {ssoType} login request cannot be sent at this time. Please contact tech support!"
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Send toolkit/xpressdoc login data account: {currentUser.IdAccount} user:{currentUser.IdAgent}, comments:{ActionParameters.GetString("comments")}",
							ex));
						return new ProcessActionResult()
						{
							Status = false,
							Message = "Error sending " + ssoType + " login request."
						};
					}
				}

				#endregion

				#region GetCustomerDocumentTypes

				case GetCustomerDocumentTypes:
				{
					var types = LeadController.GetCustomerDocumentTypes();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {customerDocumentTypes = types.ToArray()}
					};
				}

				#endregion

				#region AgentBlog

				case CreateAgentBlog:
				{
					var idAppUser = ActionParameters.GetInt("IdAppUser");
					var agentBlog = UserController.GetAgentBlog(idAppUser);

					if (agentBlog.ProcessStatus == 1)
					{
						return new ProcessActionResult
						{
							Data = new {agentBlog = agentBlog.ToAgentBlogWrapper()},
							Message = string.Empty,
							Status = true
						};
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
									return createBlogStatus && stat
										? new ProcessActionResult
										{
											Data = new {agentBlog},
											Message = string.Empty,
											Status = agentBlog.ProcessStatus == 1
										}
										: new ProcessActionResult
										{
											Data = new {agentBlog = new AgentBlog(-1)},
											Message = obj.Message + "[" + obj.TimeStamp + "]",
											Status = false
										};
								}
							}

							return new ProcessActionResult
							{
								Status = false,
								Data = new {agentBlog = new AgentBlog(-1)},
								Message = "Service Error Setting Up Agent Blog - No Response Stream"
							};
						}
						catch (Exception ex)
						{
							ExceptionLogger.LogException(new CRMException(
								$"CRM GetHTTPResponse to generate AgentBlog  IdAppUser[ {idAppUser} ] Error ", ex));
							return new ProcessActionResult
							{
								Data = new {agentBlog = new AgentBlog(-1)},
								Message = "Service Error Setting Up Agent Blog",
								Status = false
							};
						}
					}
					else
					{
						return new ProcessActionResult
						{
							Data = new {agentBlog = new AgentBlog(-1)},
							Message = "Service Error Setting Up Agent Blog",
							Status = false
						};
					}
				}

				case GetAgentBlog:
				{
					var idAppUser = ActionParameters.GetInt("IdAppUser");
					var agentBlog = UserController.GetAgentBlog(idAppUser);
					return new ProcessActionResult
					{
						Data = new {agentBlog = agentBlog.ToAgentBlogWrapper()},
						Message = string.Empty,
						Status = true
					};
				}

				#endregion

				#region RequestListingSupport

				case RequestListingSupport:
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

						var listing = await ListingsBL.GetListingByIdMLSAsync(ActionParameters.GetString("IdMLS"));
						renderData.Add("listing", listing);
						const string template = @"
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
						return new ProcessActionResult()
						{
							Status = true,
							Message = "Your listing support request has been sent."
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Send listing support request account: {currentUser.IdAccount} user:{currentUser.IdAgent}, listing:{ActionParameters.GetString("listing")}",
							ex));
						return new ProcessActionResult()
						{
							Status = false,
							Message = "Error sending listing support request."
						};
					}
				}

				#endregion

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}