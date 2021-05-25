using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.MessageCenter;
using Gabriels.CRM.BusinessLayer.Teams;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.SessionState;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using Gabriels.CRM.BusinessLayer.Entities.Common;

namespace LeadManagement.ajax
{
	using Gabriels.CRM.Common.Entities.Enums;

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
		private const string CreateAgentBlog = "CreateAgentBlog";
		private const string GetAgentBlog = "GetAgentBlog";
		private const string RequestListingSupport = "RequestListingSupport";

		private const string SetHelpVisibility = "SetHelpVisibility";

		private const string GetRegionsByTerm = "GetRegionsByTerm";
		private const string GetOfficesByTerm = "GetOfficesByTerm";
		private const string GetRolesByTerm = "GetRolesByTerm";

		private const string GetAgentByIdMLSOrEmail = "GetAgentByIdMLSOrEmail";
		private const string GetAppUserSubscriptions = "GetAppUserSubscriptions";
		private const string RegisterCityHomesUser = "RegisterCityHomesUser";

		public IAccountBL AccountBL { get; set; }
		public IAdminToolSSOBL AdminToolSingleSignOnBl { get; set; }
		public IWelcomeCardsBL WelcomeCardsBL { get; set; }
		public IContactsBL ContactsBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }
		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }
		public ITeamsBL TeamsBL { get; set; }
		public IListingsBL ListingsBL { get; set; }
		public ILeadStatsBL LeadStatsBL { get; set; }
		public IMessageCenterBL MessageCenterBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var status = false;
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
								IdAppUser = agent.IdAppUser
							}).ToArray(),
						}
					};
				}

				case GetCompanyAgentsBySearchTerm:
					{
						var agents = await AccountBL.GetCompanyAgentsBySearchTermAsync(ActionParameters.GetString("searchTerm"),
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
							Message = "Error updating user",
							Data = null
						};
					}
				}

				case UpdateBulkUserStatus:
					{
						if (!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.UpdateUserStatus }))
						{
							throw new AuthorizationException();
						}

						var idAppUsers = (List<IntValue>)LeadManagementHelper.Deserialize(
							ActionParameters.GetString("IdAppUsers", "[]"), typeof(List<IntValue>));
						var idAppUsersList = idAppUsers?.ToList() ?? new List<IntValue>();
						if (!idAppUsersList.Any())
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

						var success = await AccountBL.UpdateBulkUserStatusAsync(idAppUsers, (bool)activate);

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
						Data = new {agentContactInfo = UserController.GetRenderContext()}
					};
				}

				case GetAgentsDetailsByIds:
				{
					var idAgents = HelperMethods.ConvertFromObjectToStringValueList(ActionParameters.GetObject("idAgents"));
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

				case GetAgentByIdMLSOrEmail:
					{
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								agent = await AccountBL.GetAgentByIdMLSOrEmailAsync(ActionParameters.GetString("IdMLS"), ActionParameters.GetString("Email"))
							}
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
					var websiteUrl = UserController.GetAgentCMSWebsiteUrl();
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
						Data = new { user = userDetailDataObject }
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
						googleSyncEnabled: ActionParameters.GetBoolOrNull("googleSyncEnabled") ?? false,
						exchangeSyncEnabled: ActionParameters.GetBoolOrNull("exchangeSyncEnabled") ?? false,
						exchangeServerSyncEnabled: ActionParameters.GetBoolOrNull("exchangeServerSyncEnabled") ?? false,
						exchangeServerEmail: ActionParameters.GetString("exchangeServerEmail"),
						exchangeServerLogin: ActionParameters.GetString("exchangeServerLogin"),
						exchangeServerPassword: ActionParameters.GetString("exchangeServerPassword"),
						exchangeServer: ActionParameters.GetString("exchangeServer"),
						leadRoutingEnabled: ActionParameters.GetString("LeadRoutingEnabled"),
						primaryEmail: ActionParameters.GetString("PrimaryEmail"),
						primaryPhone: ActionParameters.GetString("PrimaryPhone"),
						mobilePhone: ActionParameters.GetString("MobilePhone"),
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
						officePhone: ActionParameters.GetString("OfficePhone"),
						homePhone: ActionParameters.GetString("HomePhone"),
						fax: ActionParameters.GetString("Fax"),
						secondaryEmail: ActionParameters.GetString("SecondaryEmail"),
						videos: (List<ProfileVideo>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("Video", "[]"), typeof(List<ProfileVideo>)),
						youtubeUrl: ActionParameters.GetString("YoutubeUrl"),
						vimeoUrl: ActionParameters.GetString("VimeoUrl"),
						pinterestUrl: ActionParameters.GetString("PinterestUrl"));
					
					var message = "Error Updating Profile";
					if (status)
					{
						message = string.Empty;
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
					}

					currentUser = AuthenticationManager.CurrentUser;
					var userDetailDataObject = GetUserProfileDetail(currentUser);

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

						var confluenceHelpEnabled = ActionParameters.GetBoolOrNull("confluenceHelpEnabled");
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

				case GetAppUserSubscriptions:
					{
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								subscriptions = await AccountBL.GetAppUserSubscriptionsAsync()
							}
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
						Token = currentUser.Token,
						IdAppUserContext = currentUser.CurrentContext.IdAppUserContext,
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
							ActionParameters.GetString("comments"), currentUser.CurrentContext.IdAppUserContext, notificationData);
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
							$"Send toolkit/xpressdoc login data account: {currentUser.CurrentContext.IdAccount} user:{currentUser.CurrentContext.IdAgent}, comments:{ActionParameters.GetString("comments")}",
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
					var types = await LeadStatsBL.GetCustomerDocumentTypesAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {customerDocumentTypes = types.Select(item => new KeyValuePair<string, int>(item.Name, item.IdDocumentType)).ToArray()}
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
							$"Send listing support request account: {currentUser.CurrentContext.IdAccount} user:{currentUser.CurrentContext.IdAgent}, listing:{ActionParameters.GetString("listing")}",
							ex));
						return new ProcessActionResult()
						{
							Status = false,
							Message = "Error sending listing support request."
						};
					}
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


				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}

		[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0037:Use inferred member name",
			Justification = "<Pending>")]
		object GetUserProfileDetail(ApplicationUser user = null)
		{
			user = user ?? AuthenticationManager.CurrentUser;

			return new
			{
				IdAccount = user.CurrentContext.IdAccount,
				IdAccountGroup = user.CurrentContext.IdAccountGroup,
				IdUser = user.IdUser,
				IdAppUser = user.IdAppUser,
				IdAppUserContext = user.CurrentContext.IdAppUserContext,
				AppUserName = user.AppUserName,
				ProfileImageUrl = user.ProfileImageUrl,
				ProfileRoundelImageUrl = user.ProfileRoundelImageUrl,
				//UserType = Enum.GetName(typeof(UserType), currentUser.UserType),
				RecordType = Enum.GetName(typeof(RecordType), user.RecordType),
				Name = user.Name,
				LastName = user.LastName,
				FirstName = user.FirstName,
				Email = user.Email,
				PhotoUrl = user.PhotoUrl,
				TwitterUrl = user.TwitterUrl,
				FacebookUrl = user.FacebookUrl,
				LinkedInUrl = user.LinkedInUrl,
				RealtorProfileUrl = user.RealtorProfileUrl,
				GoogleSyncEnabled = user.GoogleSyncEnabled,
				ExchangeSyncEnabled = user.ExchangeSyncEnabled,
				ExchangeAutoSyncEnabled = user.ExchangeAutoSyncEnabled,
				ExchangeServerSyncEnabled = user.ExchangeServerSyncEnabled,
				ExchangeServerEmail = user.ExchangeServerEmail,
				ExchangeServerLogin = user.ExchangeServerLogin,
				ExchangeServerPassword = user.ExchangeServerPassword,
				ExchangeServer = user.ExchangeServer,
				InstagramUrl = user.InstagramUrl,
				ContactEmail = user.PrimaryEmail,
				PrimaryPhone = user.PrimaryPhone,
				MobilePhone = user.MobilePhone,
				Website = user.WebsiteName,
				LeadRoutingEnabled = user.LeadRoutingEnabled,
				IdWebsite = user.Website.IdWebsite,
				TemplateHeaderLogo = user.TemplateHeaderLogo,
				TemplateHeaderLogoDark = user.TemplateHeaderLogoDark,
				IdNotificationPreference = user.IdNotificationPreference,
				AgentDecodeSpokenLanguages = user.AgentDecodeSpokenLanguages,
				DateFormat = user.DateFormat,
				TimeFormat = user.TimeFormat,
				SalesGoal = user.SalesGoal,
				RentalsGoal = user.RentalsGoal,
				SalesCommissionGoal = user.SalesCommissionGoal,
				RentalsCommissionGoal = user.RentalsCommissionGoal,
				FollowUpSMS = user.FollowUpSMS,
				FollowUpEmail = user.FollowUpEmail,
				FollowUpCalendar = user.FollowUpCalendar,
				IncludeMyListingInDailyQuickLook = user.IncludeMyListingInDailyQuickLook,
				ConfluenceHelpEnabled = user.ConfluenceHelpEnabled,
				LowResolutionLimit = user.LowResolutionLimit,
				AuthorizeLogInAs = user.AuthorizeLogInAs,
				ReferenceAgentId = user.ReferenceAgentId,
				Year = user.Year,
				PAWIdAgent = user.PAWIdAgent,
				AgentTitle = user.AgentTitle,
				AgentLogo = user.AgentLogo,
				Bio = user.Bio,
				SecondaryEmail = user.SecondaryEmail,
				Video = user.ProfileVideos,
				YoutubeUrl = user.YoutubeUrl,
				VimeoUrl = user.VimeoUrl,
				PinterestUrl = user.PinterestUrl,
				Address1 = user.Address1,
				Address2 = user.Address2,
				Country = user.Country,
				State = user.State,
				City = user.City,
				Neighborhood = user.Neighborhood,
				Zip = user.Zip,
				HomePhone = user.HomePhone,
				Fax = user.Fax
			};
		}
	}
}