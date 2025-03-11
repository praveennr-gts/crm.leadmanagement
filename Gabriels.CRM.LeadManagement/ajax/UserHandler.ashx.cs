using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.MessageCenter;
using Gabriels.CRM.BusinessLayer.SSOUrlProvider;
using Gabriels.CRM.BusinessLayer.Teams;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using System.Web.SessionState;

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
		private const string GetCompanyAgentsBySearchTerm = "GetCompanyAgentsBySearchTerm";
		private const string GetAgentsByIdRegion = "GetAgentsByIdRegion";
		private const string GetAgentsByIdRole = "GetAgentsByIdRole";

		private const string GetAgentsWithOrWithoutUserAccountsByAccountData =
			"GetAgentsWithOrWithoutUserAccountsByAccountData";

		private const string GetBrokerAgentsWithOrWithoutUserAccountsByAccountData =
			"GetBrokerAgentsWithOrWithoutUserAccountsByAccountData";

		private const string GetDEClearingCenterUsers = "GetDEClearingCenterUsers";
		private const string GetDECityRealtyUsers = "GetDECityRealtyUsers";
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
		private const string UpdateBulkUserStatus = "UpdateBulkUserStatus";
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
		private const string SendSSOLoginData = "SendSSOLoginData";
		private const string GetCustomerDocumentTypes = "GetCustomerDocumentTypes";
		private const string UpdatePassword = "UpdatePassword";

		private const string SetHelpVisibility = "SetHelpVisibility";

		private const string GetRegionsByTerm = "GetRegionsByTerm";
		private const string GetOfficesByTerm = "GetOfficesByTerm";
		private const string GetRolesByTerm = "GetRolesByTerm";

		private const string GetAgentByIdMLSOrEmail = "GetAgentByIdMLSOrEmail";
		private const string GetAppUserRecurringPayments = "GetAppUserRecurringPayments";
		private const string GetMyActiveSubscriptions = "GetMyActiveSubscriptions";
		private const string RegisterCityHomesUser = "RegisterCityHomesUser";

		private const string SendDataLinkNotCompletedEmail = "SendDataLinkNotCompletedEmail";
		private const string CloseDataLinkModal = "CloseDataLinkModal";
		private const string ResendVerificationEmail = "ResendVerificationEmail";
		private const string IsDataLinkCompleted = "IsDataLinkCompleted";

		private const string GetAgentWebsiteDomainName = "GetAgentWebsiteDomainName";
		private const string SetAgentWebsiteDomainName = "SetAgentWebsiteDomainName";
		private const string GetAgentWebsiteDomainStatusCheck = "GetAgentWebsiteDomainStatusCheck";

        private const string IsDisplayFeedbackModelByProduct = "IsDisplayFeedbackModelByProduct";        
        private const string SaveFeedback = "SaveFeedback";

        private const string GetBrokerWebsiteDomainName = "GetBrokerWebsiteDomainName";
        private const string SetBrokerWebsiteDomainName = "SetBrokerWebsiteDomainName";
        private const string GetBrokerWebsiteDomainStatusCheck = "GetBrokerWebsiteDomainStatusCheck";

        public IAccountBL AccountBL { get; set; }
		public IAdminToolSSOBL AdminToolSingleSignOnBl { get; set; }
		public IWelcomeCardsBL WelcomeCardsBL { get; set; }
		public IContactsBL ContactsBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }
		public ITeamsBL TeamsBL { get; set; }
		public ILeadStatsBL LeadStatsBL { get; set; }
		public IMessageCenterBL MessageCenterBL { get; set; }
		public ISSOUrlProviderBL SSOUrlProviderBL { get; set; }
		public IUserBL UserBL { get; set; }
		public IAgentBL AgentBL { get; set; }
        public IBrokerBL BrokerBL { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			bool status;
			var siteSettings = await WebsiteSettingsBL.GetWebsiteSettingsAsync();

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
					var result = await AccountBL.GetSalesPipelineInfoAsync(
						ActionParameters.GetDateTimeOrNull("startDate") ?? DateTime.Now,
						ActionParameters.GetDateTimeOrNull("endDate") ?? DateTime.Now);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { result }
					};
				}

				case GetRentalsPipelineInfo:
				{
					var result = await AccountBL.GetRentalsPipelineInfoAsync(
						ActionParameters.GetDateTimeOrNull("startDate") ?? DateTime.Now,
						ActionParameters.GetDateTimeOrNull("endDate") ?? DateTime.Now);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { result }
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
							agents = result.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								agent.IdAppUser
							}).ToArray()
						}
					};
				}

				case GetAgentsByAccountData:
				{
					var result = await AccountBL.GetAgentsByAccountDataAsync(
						ActionParameters.GetIntOrNull("idAccount") ?? currentUser.CurrentContext.IdAccount,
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
						ActionParameters.GetBoolOrNull("includeAgentsWithoutUserAccounts") ?? true);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = agents.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,								
								agent.Email,
								agent.Phone1,
								agent.Phone2,
                                Phone1Type = agent.IdPhone1Type,
                                Phone2Type = agent.IdPhone2Type,
                                agent.IdAppUser
                            }).ToArray(),
						}
					};
				}

				case GetCompanyAgentsBySearchTerm:
				{
					var agents = await AccountBL.GetCompanyAgentsBySearchTermAsync(
						ActionParameters.GetString("searchTerm"),
						ActionParameters.GetIntOrNull("count") ?? 20,
						ActionParameters.GetBoolOrNull("includeAgentsWithoutUserAccounts") ?? true);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = agents.Select(agent => new
							{
								Key = agent.IdAgent,
								Value = agent.AgentName,
								agent.IdAppUser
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
								agent.IdAppUser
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
								agent.IdAppUser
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

				case GetDEClearingCenterUsers:
				{
					var result = ShouldMockData
						? new Tuple<IEnumerable<Agent>, int>(Builder<Agent>.CreateListOfSize(10).Build(), 10)
						: await AccountBL.GetDEClearingCenterUsersAsync(ActionParameters.GetString("searchTerm"),
							ActionParameters.GetIntOrNull("maxNoOfAgents") ?? 20);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAppUser,
								Value = agent.AgentName,
								agent.IdAgent,
								agent.IdAccountGroup,
								agent.IdAccount,
								agent.AccountHierarchy
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetDECityRealtyUsers:
				{
					var result = ShouldMockData
						? new Tuple<IEnumerable<Agent>, int>(Builder<Agent>.CreateListOfSize(10).Build(), 10)
						: await AccountBL.GetDECityRealtyUsersAsync(ActionParameters.GetString("searchTerm"),
							ActionParameters.GetIntOrNull("maxNoOfAgents") ?? 20);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAppUser,
								Value = agent.AgentName,
								agent.IdAgent,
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
						ActionParameters.GetIntOrNull("idAccount") ?? currentUser.CurrentContext.IdAccount,
						ActionParameters.GetString("idAgent") ?? currentUser.CurrentContext.IdAgent,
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
								agent.IdTeam,
								agent.Active,
								agent.IdAppUser
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetBrokerAgentsWithOrWithoutUserAccountsByAccountData:
				{
					var result = await AccountBL.GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(
						ActionParameters.GetIntOrNull("idAccount") ?? currentUser.CurrentContext.IdAccount,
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
						siteSettings.AdminV4SSOUrl);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {ssoredirecturl = url}
					};
				}

				case GetSSORedirectUrlForHomepageCarousel:
				{
					var url = await AdminToolSingleSignOnBl.GetSSORedirectUrlForHomepageCarouselAsync(
						siteSettings.AdminV4SSOUrl);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {ssoredirecturl = url}
					};
				}

				case SendWelcomeCard:
				{
					await WelcomeCardsBL.SendWelcomeCardAsync(siteSettings.AdminV4SSOUrl,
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
					if (!Enum.TryParse(ActionParameters.GetString("MessageVia"), out MessageType messageVia))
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
					var tempAuthToken = await AccountBL.GetTempAuthenticationTokenAsync(idAppUser);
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
					var appUser =
						await AccountBL.UpdateAppUserSync(idAppUserPassed, active, password, sendNotification);
					if (appUser != null)
					{
						return new ProcessActionResult
						{
							Status = true,
							Message = "Success updating appuser",
							Data = new {appUser}
						};
					}

					return new ProcessActionResult
					{
						Status = false,
						Message = "Error updating user",
						Data = null
					};
				}

				case UpdateBulkUserStatus:
				{
					if (!AuthorizationManager.UserHasPermissions(new[] {PermissionKey.UpdateUserStatus}))
					{
						throw new AuthorizationException();
					}

					var idAppUsers = (List<IntValue>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("IdAppUsers", "[]"), typeof(List<IntValue>));
					var idAppUsersList = idAppUsers?.ToList();
					if (idAppUsersList?.Any() == false)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'IdAppUsers' parameter."
						};
					}

					var activate = ActionParameters.GetBoolOrNull("Activate");
					if (activate == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'Activate' parameter."
						};
					}

					var success = await AccountBL.UpdateBulkUserStatusAsync(idAppUsers, (bool) activate);

					return new ProcessActionResult
					{
						Status = success,
						Message = success ? "Success" : "Error"
					};
				}

				case ViewAllUsers:
				{
					var recordsFrom = ActionParameters.GetIntOrNull("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");
					var searchTerm = ActionParameters.GetString("SearchTerm");
					var idRole = ActionParameters.GetIntOrNull("IdRole");
					var idUserStatus = ActionParameters.GetIntOrNull("IdUserStatus");
					var idCompany = ActionParameters.GetIntOrNull("IdCompany");
					var idOffice = ActionParameters.GetIntOrNull("IdOffice");
					var orderBy = ActionParameters.GetString("OrderBy");
					var orderAscending = ActionParameters.GetBoolOrNull("OrderAscending");

					var result = await AccountBL.GetUsersAsync(recordsFrom, recordsTo, searchTerm, idRole, idUserStatus,
						idCompany, idOffice, orderBy, orderAscending);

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
						Data = new {agentContactInfo = await AccountBL.GetRenderContextAsync()}
					};
				}

				case GetAgentsDetailsByIds:
				{
					var idAgents = HelperMethods.ConvertFromObjectToStringValueList(
						ActionParameters.GetObject("idAgents"));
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
					var agents = await TeamsBL.GetTeamAgentsByTeamIdAsync("2");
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
					var teamAgents = await TeamsBL.GetTeamAgentsByTeamIdAsync(idTeam);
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
						ActionParameters.GetBoolOrNull("orderAscending") ?? true);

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
					var websiteUrl = await SSOUrlProviderBL.GetAgentCmsWebsiteUrlAsync();
					return new ProcessActionResult
					{
						Status = !string.IsNullOrEmpty(websiteUrl),
						Data = new {websiteURL = websiteUrl}
					};
				}

				case Detail:
				{
					var userDetailDataObject = GetUserProfileDetail(currentUser);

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
					await AccountBL.SetCurrentContextData(currentUser, idAppUserContext);
					DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
					return new ProcessActionResult
					{
						Status = true
					};
				}

				case UpdateProfile:
				{
					status = await AccountBL.UpdateApplicationUserAsync(
						email: ApplicationUserProvider.GetApplicationUser().Email,
						password: ActionParameters.GetString("password"),
						facebookUrl: ActionParameters.GetString("facebookurl"),
						twitterUrl: ActionParameters.GetString("twitterurl"),
						idNotificationPreference: ActionParameters.GetString("IdNotificationPreference"),
						linkedInUrl: ActionParameters.GetString("linkedinurl"),
						realtorProfileUrl: ActionParameters.GetString("RealtorProfileUrl"),
						authenticationToken: ApplicationUserProvider.GetApplicationUser().Token,
						googleSyncEnabled: ActionParameters.GetBoolOrNull("googleSyncEnabled"),
						exchangeSyncEnabled: ActionParameters.GetBoolOrNull("exchangeSyncEnabled"),
						exchangeServerSyncEnabled: ActionParameters.GetBoolOrNull("exchangeServerSyncEnabled"),
						exchangeServerEmail: ActionParameters.GetString("exchangeServerEmail"),
						exchangeServerLogin: ActionParameters.GetString("exchangeServerLogin"),
						exchangeServerPassword: ActionParameters.GetString("exchangeServerPassword"),
						exchangeServer: ActionParameters.GetString("exchangeServer"),
						leadRoutingEnabled: ActionParameters.GetString("LeadRoutingEnabled"),
						primaryEmail: ActionParameters.GetString("PrimaryEmail"),
						primaryPhone: ActionParameters.GetString("PrimaryPhone"),
						secondaryPhone: ActionParameters.GetString("SecondaryPhone"),
						primaryPhoneType: ActionParameters.GetIntOrNull("PrimaryPhoneType"),
						secondaryPhoneType: ActionParameters.GetIntOrNull("SecondaryPhoneType"),
						websiteName: ActionParameters.GetString("Website"),
						instagramUrl: ActionParameters.GetString("InstagramUrl"),
						profileImageUrl: ActionParameters.GetString("ProfileImageUrl"),
						profileRoundelImageUrl: ActionParameters.GetString("ProfileRoundelImageUrl"),
						salesGoal: ActionParameters.GetDecimalOrNull("SalesGoal"),
						rentalsGoal: ActionParameters.GetDecimalOrNull("RentalsGoal"),
						salesCommissionGoal: ActionParameters.GetDoubleOrNull("SalesCommissionGoal"),
						rentalsCommissionGoal: ActionParameters.GetDoubleOrNull("RentalsCommissionGoal"),
						followUpSMS: ActionParameters.GetBoolOrNull("FollowUpSMS") ?? false,
						followUpEmail: ActionParameters.GetBoolOrNull("FollowUpEmail") ?? false,
						followUpCalendar: ActionParameters.GetBoolOrNull("FollowUpCalendar") ?? false,
						includeMyListingInDailyQuickLook: ActionParameters.GetBoolOrNull(
							"includeMyListingInDailyQuickLook") ?? false,
						authorizeLogInAs: ActionParameters.GetBoolOrNull("AuthorizeLogInAs") ?? false,
						exchangeAutoSyncEnabled: ActionParameters.GetBoolOrNull("ExchangeAutoSyncEnabled"),
						agentTitle: ActionParameters.GetString("AgentTitle"),
						agentLogo: ActionParameters.GetString("AgentLogo"),
						bio: ActionParameters.GetString("Bio"), /*called Agent Profile in the Affinity Admin tool*/
						address1: ActionParameters.GetString("Address1"),
						address2: ActionParameters.GetString("Address2"),
						country: ActionParameters.GetString("Country"),
						state: ActionParameters.GetString("State"),
						city: ActionParameters.GetString("City"),
						neighborhood: ActionParameters.GetString("Neighborhood"),
						zip: ActionParameters.GetString("Zip"),
						secondaryEmail: ActionParameters.GetString("SecondaryEmail"),
						videos: (List<ProfileVideo>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("Video", "[]"), typeof(List<ProfileVideo>)),
						serviceAreas: (List<ServiceArea>)LeadManagementHelper.Deserialize(
							ActionParameters.GetString("ServiceAreas", "[]"), typeof(List<ServiceArea>)),
						testimonials: (List<Testimonial>)LeadManagementHelper.Deserialize(
							ActionParameters.GetString("Testimonials", "[]"), typeof(List<Testimonial>)),
						press: (List<Press>)LeadManagementHelper.Deserialize(
							ActionParameters.GetString("Press", "[]"), typeof(List<Press>)),
						youtubeUrl: ActionParameters.GetString("YoutubeUrl"),
						vimeoUrl: ActionParameters.GetString("VimeoUrl"),
						pinterestUrl: ActionParameters.GetString("PinterestUrl"),
						utcOffsetMinutes: ActionParameters.GetIntOrNull("UTCOffsetMinutes"),
						isMainUpdate: true);

					var message = "Error Updating Profile";
					if (status)
					{
						message = string.Empty;
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
						DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
					}

					currentUser = AuthenticationManager.CurrentUser;
					var userDetailDataObject = GetUserProfileDetail(currentUser);

					var actionResult = new ProcessActionResult
					{
						Status = status,
						Message = message,
						Data = new {user = userDetailDataObject}
					};
					return actionResult;
				}

				case SetHelpVisibility:
				{
					var actionResult = new ProcessActionResult {Status = false};

					var confluenceHelpEnabled = ActionParameters.GetBoolOrNull("confluenceHelpEnabled");
					if (confluenceHelpEnabled == null)
					{
						actionResult.Message = "Invalid parameters for action";
					}
					else
					{
						actionResult.Message = "Error setting Help visibility";

						actionResult.Status = await AccountBL.SetHelpVisibility((bool) confluenceHelpEnabled);

						if (actionResult.Status)
						{
							actionResult.Message = string.Empty;

							// refresh the cache for AuthenticationManager.CurrentUser
							DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
						}
					}

					return actionResult;
				}

				case UpdatePassword:
				{
					var password = ActionParameters.GetString("password");
					var passwordUpdated = await AccountBL.UpdatePasswordAsync(password);
					if (passwordUpdated)
					{						
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
						DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
					}
					return new ProcessActionResult
					{
						Status = passwordUpdated,
						Message = passwordUpdated ? "Success updating password" : "Error updating password"
					};
					}

				#endregion

				#region City Homes User Registration

				case GetAgentByIdMLSOrEmail:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agent = await AccountBL.GetAgentByIdMLSOrEmailAsync(ActionParameters.GetString("IdMLS"),
								ActionParameters.GetString("Email"))
						}
					};
				}

				case GetAppUserRecurringPayments:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							userRecurringPayments = await UserBL.GetAppUserRecurringPaymentsAsync()
						}
					};
				}

				case GetMyActiveSubscriptions:
				{
					var activeSubscriptions = (await UserBL.GetMyActiveSubscriptionsAsync()).ToList();

					// TODO: this shouldn't be necessary once the DB is fixed and working correctly
					var subscriptions = activeSubscriptions.Any()
						? activeSubscriptions.Where(p => !string.IsNullOrWhiteSpace(p.SubscriptionName))
							//.ToDictionary(p => p.SubscriptionName, p => p)
							.GroupBy(p => p.SubscriptionName, StringComparer.OrdinalIgnoreCase)
							.ToDictionary(p => p.Key, p => p.First(), StringComparer.OrdinalIgnoreCase)
						: new Dictionary<string, Payment>();

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							subscriptions
						}
					};
				}

				case RegisterCityHomesUser:
				{
					var newAppUser = await UserBL.RegisterCityHomesUserAsync(
						ActionParameters.GetString("Name"),
						ActionParameters.GetString("Email"),
						ActionParameters.GetString("Password")?.Trim(),
						ActionParameters.GetString("PhoneNumber"),
						serviceAreas: (List<ServiceArea>)LeadManagementHelper.Deserialize(
							ActionParameters.GetString("ServiceArea", "[]"), typeof(List<ServiceArea>)));

					var notificationSent = false;

					if (newAppUser != null && newAppUser.IdAppUser > 0)
					{
						notificationSent = await AccountBL.SendEmailConfirmationNotification(newAppUser);
					}

					return new ProcessActionResult
					{
						Status = notificationSent,
						Message = newAppUser == null || newAppUser.IdAppUser == 0
							? "User couldn't be created!"
							: notificationSent
								? "Message has been sent!"
								: "Message cannot be sent at this time. Please contact tech support!"
					};
				}

				case SendDataLinkNotCompletedEmail:
				{
					var notificationSent = await AccountBL.SendDataLinkNotCompletedNotification(currentUser);
					return new ProcessActionResult
					{
						Status = notificationSent,
						Message = notificationSent
							? "Message has been sent!"
							: "Message cannot be sent at this time. Please contact tech support!"
					};
				}

				case CloseDataLinkModal:
				{
					var doNotResendVerificationEmail = await AccountBL.CloseDataLinkModal(currentUser);
					if (doNotResendVerificationEmail)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message =
								"Message has not been sent! This is not the first time when you're closing this modal."
						};
					}

					// if the DoNotResendVerificationEmail field was set as true in the DB
					// we need to force update the user's profile data
					DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
					DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;

					var notificationSent = await AccountBL.SendDataLinkNotCompletedNotification(currentUser);
					return new ProcessActionResult
					{
						Status = notificationSent,
						Message = notificationSent
							? "Message has been sent!"
							: "Message cannot be sent at this time. Please contact tech support!"
					};
				}

				/* Obsolete? */
				case ResendVerificationEmail:
				{
					var notificationSent = await AccountBL.SendEmailConfirmationNotification(currentUser);
					return new ProcessActionResult
					{
						Status = notificationSent,
						Message = notificationSent
							? "Message has been sent!"
							: "Message cannot be sent at this time. Please contact tech support!"
					};
				}

				case IsDataLinkCompleted:
				{
					return new ProcessActionResult
					{
						Status = await AccountBL.IsDataLinkCompletedAsync()
					};
				}

				#endregion

				#region GetUtilityServiceContext

				case GetUtilityServiceContext:
				{
					//TODO: once we need more broad usage we can change the name as well as what we return
					//TODO: right now we are using it only in upload-protected-manager and upload-manager module only 
					var fileServiceUrl = LeadManagementHelper.FileServiceUrl;
					var emailServiceUrl = siteSettings.EmailServiceUrl;
					var chartingServiceUrl = LeadManagementHelper.ChartingServiceUrl;
					var uploadSettings = new
					{
						currentUser.Token,
						currentUser.CurrentContext.IdAppUserContext,
						ServiceUrl = fileServiceUrl,
						EmailServiceUrl = emailServiceUrl,
						ChartingServiceUrl = chartingServiceUrl
					};
					return new ProcessActionResult
					{
						Status = true,
						Data = new { utilityServiceSettings = uploadSettings }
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
							ActionParameters.GetString("comments"), currentUser.CurrentContext.IdAppUserContext,
							notificationData);
						return new ProcessActionResult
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
							$"Send toolkit/xpressdoc login data account: {currentUser.CurrentContext.IdAccount} user:{currentUser.CurrentContext.IdAgent}, comments:{ActionParameters.GetString("comments")}",
							ex));
						return new ProcessActionResult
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
					var types = await LeadStatsBL.GetCustomerDocumentTypesAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							customerDocumentTypes = types.Select(item =>
								new KeyValuePair<string, int>(item.Name, item.IdDocumentType)).ToArray()
						}
					};
				}

				#endregion

				#region Regions, Offices and Roles Filters - Workflows, Templates and Users

				case GetRegionsByTerm:
				{
					var res = new ProcessActionResult();

					try
					{
						var searchTerm = ActionParameters.GetString("searchTerm") ?? string.Empty;
						var resultCount = ActionParameters.GetIntOrNull("resultCount") ?? 20;

						var regions = await AccountBL.GetRegionsBySearchTermAsync(searchTerm, resultCount);

						res.Data = regions;
						res.Status = true;
					}
					catch (Exception ex)
					{
						res.Message = ex.Message;
						res.Status = false;
					}

					return res;
				}

				case GetOfficesByTerm:
				{
					var res = new ProcessActionResult();

					try
					{
						var searchTerm = ActionParameters.GetString("searchTerm") ?? string.Empty;
						var resultCount = ActionParameters.GetIntOrNull("resultCount") ?? 20;
						var idRegion = ActionParameters.GetIntOrNull("idRegion");

						var offices = await AccountBL.GetOfficesBySearchTermAsync(searchTerm, resultCount, idRegion);

						res.Data = offices;
						res.Status = true;
					}
					catch (Exception ex)
					{
						res.Message = ex.Message;
						res.Status = false;
					}

					return res;
				}

				case GetRolesByTerm:
				{
					var res = new ProcessActionResult();

					try
					{
						var searchTerm = ActionParameters.GetString("searchTerm") ?? string.Empty;
						var resultCount = ActionParameters.GetIntOrNull("resultCount") ?? 20;

						var userRoles = await AccountBL.GetRolesBySearchTermAsync(searchTerm, resultCount);

						res.Data = userRoles;
						res.Status = true;
					}
					catch (Exception ex)
					{
						res.Message = ex.Message;
						res.Status = false;
					}

					return res;
				}

				#endregion

				#region Agent Website Management Studio

				case GetAgentWebsiteDomainName:
				{
					var result = await AgentBL.GetDomainNameAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = result
					};
				}

				case SetAgentWebsiteDomainName:
				{
					var domainName = ActionParameters.GetString("DomainName");
					var subscriptionId = ActionParameters.GetString("SubscriptionId");
					var sslCertificateEnabled = ActionParameters.GetBoolOrNull("SSLCertificateEnabled") ?? false;
					var isOwnDomain = ActionParameters.GetBoolOrNull("IsOwnDomain") ?? true;

					var response = await AgentBL.SetDomainNameAsync(domainName, subscriptionId,
						sslCertificateEnabled, isOwnDomain);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};

				}

				case GetAgentWebsiteDomainStatusCheck:
				{
					var result = await AgentBL.GetAgentWebsiteDomainStatusCheckAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = result
					};
				}

				#endregion

                #region Feedback

				case IsDisplayFeedbackModelByProduct:
				{
					var idProduct = ActionParameters.GetInt("IdProduct");

					var result = await UserBL.IsDisplayFeedbackModelByProductAsync(idProduct);

					return new ProcessActionResult
                    {
						Status = true,
                        Data = result
                    };
				}

				case SaveFeedback:
				{
					var idProduct = ActionParameters.GetInt("IdProduct");
					var rating = ActionParameters.GetInt("Rating");
					var comment = ActionParameters.GetString("Comment");
					var idListing = ActionParameters.GetString("IdListing");

					var response = await UserBL.SaveFeedbackAsync(idProduct, rating, comment, idListing);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

                #endregion

                #region Broker Website Management Studio

				case GetBrokerWebsiteDomainName:
				{
					var result = await BrokerBL.GetDomainNameAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = result
					};
				}

				case SetBrokerWebsiteDomainName:
				{
					var domainName = ActionParameters.GetString("DomainName");
					var sslCertificateFileName = ActionParameters.GetString("SSLCertificateFileName");
					var sslCertificateFilePath = ActionParameters.GetString("SSLCertificateFilePath");

					if(string.IsNullOrEmpty(domainName))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Domain name is missing"
						};
					}

					var response = await BrokerBL.SetDomainNameAsync(domainName,
						sslCertificateFileName, sslCertificateFilePath);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				case GetBrokerWebsiteDomainStatusCheck:
				{
					var result = await BrokerBL.GetBrokerWebsiteDomainStatusCheckAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = result
					};
				}

                #endregion

                default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}

		[SuppressMessage("Style", "IDE0037:Use inferred member name",
			Justification = "<Pending>")]
		object GetUserProfileDetail(ApplicationUser user = null)
		{
			user = user ?? AuthenticationManager.CurrentUser;

			return new
			{
				user.CurrentContext.IdAccount,
				user.CurrentContext.IdAccountGroup,
				user.IdUser,
				user.IdAppUser,
				user.CurrentContext.IdAppUserContext,
				user.AppUserName,
				user.ProfileImageUrl,
				user.ProfileRoundelImageUrl,
				//UserType = Enum.GetName(typeof(UserType), currentUser.UserType),
				RecordType = Enum.GetName(typeof(RecordType), user.RecordType),
				user.Name,
				user.LastName,
				user.FirstName,
				user.Email,
				user.PhotoUrl,
				user.TwitterUrl,
				user.FacebookUrl,
				user.LinkedInUrl,
				user.RealtorProfileUrl,
				user.GoogleSyncEnabled,
				user.ExchangeSyncEnabled,
				user.ExchangeAutoSyncEnabled,
				user.ExchangeServerSyncEnabled,
				user.ExchangeServerEmail,
				user.ExchangeServerLogin,
				user.ExchangeServerPassword,
				user.ExchangeServer,
				user.InstagramUrl,
				user.PrimaryEmail,
				user.PrimaryPhone,
				user.SecondaryPhone,
				user.PrimaryPhoneType,
				user.SecondaryPhoneType,
				user.MobilePhone,
				Website = user.WebsiteName,
				user.LeadRoutingEnabled,
				user.Website.IdWebsite,
				user.TemplateHeaderLogo,
				user.TemplateHeaderLogoDark,
				user.IdNotificationPreference,
				user.AgentDecodeSpokenLanguages,
				user.DateFormat,
				user.TimeFormat,
				user.SalesGoal,
				user.RentalsGoal,
				user.SalesCommissionGoal,
				user.RentalsCommissionGoal,
				user.FollowUpSMS,
				user.FollowUpEmail,
				user.FollowUpCalendar,
				user.IncludeMyListingInDailyQuickLook,
				user.ConfluenceHelpEnabled,
				user.LowResolutionLimit,
				user.AuthorizeLogInAs,
				user.ReferenceAgentId,
				user.Year,
				user.PAWIdAgent,
				user.AgentTitle,
				user.AgentLogo,
				user.Bio,
				user.SecondaryEmail,
				Video = user.ProfileVideos,
				user.ServiceAreas,
				user.Testimonials,
				user.Press,
				user.YoutubeUrl,
				user.VimeoUrl,
				user.PinterestUrl,
				user.Address1,
				user.Address2,
				user.Country,
				user.State,
				user.City,
				user.Neighborhood,
				user.Zip,
				user.UTCOffsetMinutes,
				/* coordinate correction with FE team */
				IsEmailSESVerfied = user.IsEmailSESVerified,
				user.IsAffinityAgent,
				user.IsDataLinkCompleted,
				user.DoNotResendVerificationEmail,
				user.DoNotShowPrimaryServiceAreaModel,
				user.AgentAddress,
				user.BrokerName,
				user.IsPasswordUpdated
			};
		}
	}
}