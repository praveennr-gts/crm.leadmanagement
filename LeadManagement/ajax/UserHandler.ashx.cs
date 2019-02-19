using System;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
	public class UserHandler : AjaxHandler
	{
		private const string CanLoginAs = "CanLoginAs";
		private const string GetSalesPipelineInfo = "GetSalesPipelineInfo";
		private const string GetRentalsPipelineInfo = "GetRentalsPipelineInfo";
		private const string GetAgentsByTeam = "GetAgentsByTeam";
		private const string GetAgentsByAccountData = "GetAgentsByAccountData";
		private const string GetAgentsBySearchTerm = "GetAgentsBySearchTerm";


		public IAccountBL AccountBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case CanLoginAs:
				{
					var result = await AccountBL.CanLoginAsAsync(ActionParameters.GetInt("idAppUser"));
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							result = result
						}
					};
				}
				case GetSalesPipelineInfo:
				{
					var result = await AccountBL.GetSalesPipelineInfoAsync((DateTime)ActionParameters.GetDateTimeOrNull("startDate"), (DateTime)ActionParameters.GetDateTimeOrNull("endDate"));
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							result = result
						}
					};
				}
				case GetRentalsPipelineInfo:
				{
					var result =  await AccountBL.GetRentalsPipelineInfoAsync((DateTime)ActionParameters.GetDateTimeOrNull("startDate"), (DateTime)ActionParameters.GetDateTimeOrNull("endDate"));
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							result = result
						}
					};
				}
				case GetAgentsByTeam:
				{
					var result = await AccountBL.GetAgentsByTeamAsync(ActionParameters.GetInt("idTeam"), ActionParameters.GetString("searchTerm"), ActionParameters.GetIntOrNull("maxNoOfAgents"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new { Key = agent.IdAgent, Value = agent.AgentName, agent.IdAppUser }).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}
				case GetAgentsByAccountData:
				{
					var result = await AccountBL.GetAgentsByAccountDataAsync(ActionParameters.GetInt("idAccount"), ActionParameters.GetString("searchTerm"), ActionParameters.GetIntOrNull("maxNoOfAgents"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = result.Item1.Select(agent => new { Key = agent.IdAgent, Value = agent.AgentName, agent.IdAppUser }).ToArray(),
							totalNoOfAgents = result.Item2
						}
					};
				}
				case GetAgentsBySearchTerm:
				{
					var agents = await AccountBL.GetAgentsBySearchTermAsync(ActionParameters.GetString("searchTerm"), ActionParameters.GetIntOrNull("count") ?? 20);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							agents = agents.Select(agent => new { Key = agent.IdAgent, Value = agent.AgentName }).ToArray(),
						}
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}