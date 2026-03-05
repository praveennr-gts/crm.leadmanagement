using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax.broker
{
	public class AgentHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetAgentWebsiteDefaultPayload = "GetAgentWebsiteDefaultPayload";
		private const string AgentWebsiteActivation = "AgentWebsiteActivation";
		private const string AgentWebsiteDeActivation = "AgentWebsiteDeActivation";
        private const string GetAgentWebsitePlan = "GetAgentWebsitePlan";

        public IAgentWebsiteSettingsBL AgentWebsiteSettingsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetAgentWebsiteDefaultPayload:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							defaultPayload = await AgentWebsiteSettingsBL.GetDefaultPayloadAsync()
						}
					};
				}

				case AgentWebsiteActivation:
				{
					return new ProcessActionResult
					{
						Status = await AgentWebsiteSettingsBL.ActivateAsync(
							ActionParameters.GetString("IdAgent"),
							ActionParameters.GetBoolOrNull("IsTeam") ?? false
						),
						Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case AgentWebsiteDeActivation:
				{
					return new ProcessActionResult
					{
						Status = await AgentWebsiteSettingsBL.DeActivateAsync(
							ActionParameters.GetString("IdAgent")
						),
						Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case GetAgentWebsitePlan:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
                            agentWebsite = await AgentWebsiteSettingsBL.GetAgentWebsitePlanByIdAgentAsync(ActionParameters.GetString("IdAgent"))
						}
					};
				}

				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
