using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
	public class TemplatesHandler : AjaxHandler
	{
		private const string GetTemplateDrafts = "GetTemplateDrafts";
		private const string SaveTemplateDraft = "SaveTemplateDraft";
		private const string DeleteTemplateDrafts = "DeleteTemplateDrafts";
		private const string GetTemplateShareOption = "GetTemplateShareOption";
		private const string SetTemplateShareOption = "SetTemplateShareOption";

		public ITemplatesBL TemplatesBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			switch (action)
			{
				case GetTemplateDrafts:
				{
					var templateDrafts = await TemplatesBL.GetTemplateDraftsAsync(ActionParameters.GetIntOrNull("idTemplate"), (TemplateType)ActionParameters.GetInt("templateType"), ActionParameters.GetBoolorNull("includeTemplateContent") ?? false);
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							templateDrafts
						}
					};
				}
				case SaveTemplateDraft:
				{
					var itemCount = await TemplatesBL.SaveTemplateDraftAsync(ActionParameters.GetIntOrNull("idTemplate"), (TemplateType)ActionParameters.GetInt("templateType"), ActionParameters.GetString("templateContent"), ActionParameters.GetString("additionalData"));
					
					return new ProcessActionResult
					{
						Status = itemCount > 0,
					};
				}
				case DeleteTemplateDrafts:
				{
					var itemCount = await TemplatesBL.DeleteTemplateDraftsAsync(ActionParameters.GetIntOrNull("idTemplate"), (TemplateType)ActionParameters.GetInt("templateType"));
					
					return new ProcessActionResult
					{
						Status = itemCount > 0,
					};
				}
				case GetTemplateShareOption:
				{
					var templateShareOption = await TemplatesBL.GetTemplateShareOptionAsync(currentUser.IdAppUser, ActionParameters.GetInt("idTemplate"));
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							templateShareOption
						}
					};
				}
				case SetTemplateShareOption:
				{
					var sharedIdAppUsers = !String.IsNullOrEmpty(ActionParameters.GetString("sharedIdAppUsers"))
						? ActionParameters.GetString("sharedIdAppUsers").Split(new[] {","}, StringSplitOptions.RemoveEmptyEntries)
							.Select(
								id =>
								{
									int i;
									return int.TryParse(id, out i) ? i : 0;
								})
							.Where(u => u > 0)
						: new List<int>();

					var result = await TemplatesBL.SaveTemplateShareOptionAsync(
											currentUser.IdAppUser, 
											ActionParameters.GetInt("idTemplate"), 
											ActionParameters.GetInt("idTemplate").Equals(0), 
											sharedIdAppUsers);
					
					return new ProcessActionResult
					{
						Status = result > 0
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}