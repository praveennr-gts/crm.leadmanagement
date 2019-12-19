using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
	public class UserHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string CanLoginAs = "CanLoginAs";
		private const string GetSalesPipelineInfo = "GetSalesPipelineInfo";
		private const string GetRentalsPipelineInfo = "GetRentalsPipelineInfo";
		private const string GetAgentsByTeam = "GetAgentsByTeam";
		private const string GetAgentsByAccountData = "GetAgentsByAccountData";
		private const string GetAgentsBySearchTerm = "GetAgentsBySearchTerm";

		private const string GetDeClearingCenterAgents = "GetDEClearingCenterAgents";
		private const string GetDeCityRealtyAgents = "GetDECityRealtyAgents";
		private const string GetApplicationUsersByIds = "GetApplicationUsersByIds";
		private const string IsValidExchangeServerAccount = "IsValidExchangeServerAccount";
		private const string GetAgentsForReportFilter = "GetAgentsForReportFilter";
		private const string GetRegions = "GetRegions";
		private const string GetSSORedirectUrlForRealEstateListings = "GetSSORedirectUrlForRealestateListings";
		private const string GetSSORedirectUrlForHomepageCarousel = "GetSSORedirectUrlForHomepageCarousel";
		private const string SendWelcomeCard = "SendWelcomeCard";

		public IAccountBL AccountBL { get; set; }
		public IAdminToolSSOBL AdminToolSingleSignOnBl { get; set; }
		public IWelcomeCardsBL WelcomeCardsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case CanLoginAs:
				{
					var result = await AccountBL.CanLoginAsAsync(ActionParameters.GetInt("idAppUser"));

					return new ProcessActionResult
					{
						Status = true, Data = new {result}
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
						Status = true, Data = new {result}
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
						Status = true, Data = new {result}
					};
				}

				case GetAgentsByTeam:
				{
					var result = await AccountBL.GetAgentsByTeamAsync(ActionParameters.GetInt("idTeam"),
						ActionParameters.GetString("searchTerm"), ActionParameters.GetIntOrNull("maxNoOfAgents"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAgent, Value = agent.AgentName, agent.IdAppUser
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetAgentsByAccountData:
				{
					var result = await AccountBL.GetAgentsByAccountDataAsync(ActionParameters.GetInt("idAccount"),
						ActionParameters.GetString("searchTerm"), ActionParameters.GetIntOrNull("maxNoOfAgents"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new
							{
								Key = agent.IdAgent, Value = agent.AgentName, agent.IdAppUser
							}).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}

				case GetAgentsBySearchTerm:
				{
					var agents = await AccountBL.GetAgentsBySearchTermAsync(ActionParameters.GetString("searchTerm"),
						ActionParameters.GetIntOrNull("count") ?? 20);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = agents.Select(agent => new
							{
								Key = agent.IdAgent, Value = agent.AgentName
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
								Key = agent.IdAgent, Value = agent.AgentName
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
								agent.IdAppUser, agent.IdAccountGroup,
								agent.IdAccount, agent.AccountHierarchy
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
								agent.IdAppUser, agent.IdAccountGroup,
								agent.IdAccount, agent.AccountHierarchy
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
						Status = true, Data = new {users = result}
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
						Status = result, Message = result ? "Success!" : "Error validating exchange server credentials"
					};
				}

				case GetRegions:
				{
					var result = await AccountBL.GetRegionsAsync();
					return new ProcessActionResult
					{
						Data = new {regions = result}, Status = true
					};
				}

				case GetSSORedirectUrlForRealEstateListings:
				{
					var url = await AdminToolSingleSignOnBl.GetSSORedirectUrlForRealestateListingsAsync(
						LeadManagementHelper.AdminV4SSOUrl);

					return new ProcessActionResult
					{
						Status = true, Data = new {ssoredirecturl = url}
					};
				}

				case GetSSORedirectUrlForHomepageCarousel:
				{
					var url = await AdminToolSingleSignOnBl.GetSSORedirectUrlForHomepageCarouselAsync(
						LeadManagementHelper.AdminV4SSOUrl);

					return new ProcessActionResult
					{
						Status = true, Data = new {ssoredirecturl = url}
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

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}