using System;
using System.Threading.Tasks;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.BusinessLayer.MarketingAutomationSettings;
using Gabriels.CRM.Common.Utilities;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Common;

namespace LeadManagement.ajax
{
	public class MarketingAutomationHandler : AjaxHandler
	{
		private const string GetMkAutomationSettings = "GetMkAutomationSettings";
		private const string SaveMkAutomationSettings = "SaveMkAutomationSettings";

		public IMarketingAutomationSettingsBL MarketingAutomationSettingsBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			switch (action)
			{
				case GetMkAutomationSettings:
					{
						var mkAutomationSettings = await MarketingAutomationSettingsBL.GetMkAutomationSettingsAsync();

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								mkAutomationSettings
							}
						};
					}
				case SaveMkAutomationSettings:
					{
						var printTemplates = (IEnumerable<TypeIdValue<string>>)LeadManagementHelper.Deserialize(ActionParameters.GetString("printTemplates", "[]"), typeof(IEnumerable<TypeIdValue<string>>));
						if (printTemplates == null)
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'printTemplates' parameter."
							};

						var idCompanySendOnlyTags = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("idCompanySendOnlyTags"));
						var idCustomTags = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("idCustomTags"));
						
						var result = await MarketingAutomationSettingsBL.SaveMkAutomationSettingsAsync(
							printTemplates,
							ActionParameters.GetInt("idTemplateEmail"),
							ActionParameters.GetString("templateName"),
							ActionParameters.GetBool("automaticallySendEblast"),
							ActionParameters.GetBool("sendToNonCompanyAgents"),
							ActionParameters.GetBool("sendToAllCompanyAgents"),
							ActionParameters.GetBool("sendToCompanyAgentsArea"),
							ActionParameters.GetBool("sendToMatchingBuyers"),
							ActionParameters.GetBool("sendToPrivateGroup"),
							idCompanySendOnlyTags,
							idCustomTags,
							ActionParameters.GetBool("createPropertyWebsite"),
							ActionParameters.GetInt("idPropertyWebsiteTemplate"),
							ActionParameters.GetBool("shareOnSocialMedia")
							);

						return new ProcessActionResult
						{
							Status = result > 0,
							Message = "Success"
						};
					}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}