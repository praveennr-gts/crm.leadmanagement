using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.LeadManagement;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;
using HomePageTemplate = Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage.Template;

namespace LeadManagement.ajax.broker
{
	public class AgentHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetAgentWebsiteDefaultPayload = "GetAgentWebsiteDefaultPayload";
		private const string AgentWebsiteActivation = "AgentWebsiteActivation";
		private const string AgentWebsiteDeActivation = "AgentWebsiteDeActivation";
        private const string GetAgentWebsitePlan = "GetAgentWebsitePlan";

		private const string GetHomePageTemplateById = "GetHomePageTemplateById";
		private const string GetHomePageTemplates = "GetHomePageTemplates";
		private const string RemoveHomePageTemplate = "RemoveHomePageTemplate";
		private const string SaveHomePageTemplate = "SaveHomePageTemplate";
		private const string SetActiveHomePageTemplate = "SetActiveHomePageTemplate";
		private const string GetHomePageActiveTemplate = "GetHomePageActiveTemplate";
		private const string IsSaveButtonEnabled = "IsSaveButtonEnabled";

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
							ActionParameters.GetBoolOrNull("IsTeam") ?? false,
                            ActionParameters.GetString("Email"),
                            ActionParameters.GetString("FirstName"),
                            ActionParameters.GetString("LastName")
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
						Data = await AgentWebsiteSettingsBL.GetAgentWebsitePlanByIdAgentAsync(ActionParameters.GetString("IdAgent"))
					};
				}

				case GetHomePageTemplates:
				{
					var idCategory = ActionParameters.GetIntOrNull("idCategory");

					return new ProcessActionResult
					{
						Status = true,
						Data = await AgentWebsiteSettingsBL.GetHomePageTemplatesAsync(idCategory),
					};
				}

				case GetHomePageTemplateById:
				{
					var idTemplate = ActionParameters.GetInt("idTemplate");

					return new ProcessActionResult
					{
						Status = true,
						Data = await AgentWebsiteSettingsBL.GetHomePageTemplateByIdAsync(idTemplate),
					};
				}

				case SaveHomePageTemplate:
				{
					var homePageTemplate = JsonConvert.DeserializeObject<HomePageTemplate>(
						ActionParameters.GetString("data"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							TemplateId = await AgentWebsiteSettingsBL.SaveHomePageTemplateAsync(homePageTemplate)
						},
					};
				}

				case SetActiveHomePageTemplate:
				{
					var idTemplate = ActionParameters.GetInt("idTemplate");

					return new ProcessActionResult
					{
						Status = await AgentWebsiteSettingsBL.SetActiveHomePageTemplateAsync(idTemplate),
						Data = null
					};
				}

				case RemoveHomePageTemplate:
				{
					var idTemplate = ActionParameters.GetInt("idTemplate");

					return new ProcessActionResult
					{
						Status = await AgentWebsiteSettingsBL.RemoveHomePageTemplateAsync(idTemplate),
						Data = null
					};
				}

				case GetHomePageActiveTemplate:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await AgentWebsiteSettingsBL.GetHomePageActiveTemplateAsync(),
					};
				}

				case IsSaveButtonEnabled:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							IsSaveButtonEnabled = await AgentWebsiteSettingsBL.IsSaveButtonEnabledAsync()
						}
					};
				}

				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
