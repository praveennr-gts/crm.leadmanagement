using System;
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

		public ITemplatesBL TemplatesBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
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
					var itemCount = await TemplatesBL.SaveTemplateDraftAsync(ActionParameters.GetIntOrNull("idTemplate"), (TemplateType)ActionParameters.GetInt("templateType"), ActionParameters.GetString("templateContent"), ActionParameters.GetString("documentMetaData"));
					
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
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}