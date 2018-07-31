using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.EmailTemplates;
using Gabriels.CRM.BusinessLayer.Entities.EmailTemplates;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
	public class EmailTemplatesHandler : AjaxHandler
	{
		private const string GetEmailTemplateDrafts = "GetEmailTemplateDrafts";
		private const string SaveEmailTemplateDraft = "SaveEmailTemplateDraft";
		private const string DeleteEmailTemplateDrafts = "DeleteEmailTemplateDrafts";

		public IEmailTemplatesBL EmailTemplatesBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetEmailTemplateDrafts:
				{
					var emailTemplateDrafts = await EmailTemplatesBL.GetEmailTemplateDraftsAsync(ActionParameters.GetIntOrNull("idEmailTemplate"), ActionParameters.GetBoolorNull("includeTemplateContent") ?? false);
					
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							emailTemplateDrafts
						}
					};
				}
				case SaveEmailTemplateDraft:
				{
					var itemCount = await EmailTemplatesBL.SaveEmailTemplateDraftAsync(ActionParameters.GetIntOrNull("idEmailTemplate"), ActionParameters.GetString("templateContent"));
					
					return new ProcessActionResult
					{
						Status = itemCount > 0,
					};
				}
				case DeleteEmailTemplateDrafts:
				{
					var itemCount = await EmailTemplatesBL.DeleteEmailTemplateDraftsAsync(ActionParameters.GetIntOrNull("idEmailTemplate"));
					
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