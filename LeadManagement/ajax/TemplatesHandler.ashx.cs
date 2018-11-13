using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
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
					var idTemplate = ActionParameters.GetIntOrNull("idTemplate");
					if (idTemplate == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idTemplate' parameter."
						};
					}

					var templateShareOption = await TemplatesBL.GetTemplateShareOptionAsync(currentUser.IdAppUser, idTemplate.Value);
					
					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new
						{
							templateShareOption
						}
					};
				}
				case SetTemplateShareOption:
				{
					var idTemplate = ActionParameters.GetIntOrNull("idTemplate");
					if (idTemplate == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idTemplate' parameter."
						};
					}

					var isShared = ActionParameters.GetIntOrNull("isShared");
					// should have one of these values: 0 - for public template, 1 - for private template, 2 - for custom shared template
					if (isShared == null || !Enum.IsDefined(typeof(ShareType), isShared))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'isShared' parameter."
						};
					}

					var sharedIdAppUsers = (ArrayList)ActionParameters.GetObject("sharedIdAppUsers");
					List<IntValue> idAppUsers;
					try
					{
						idAppUsers = sharedIdAppUsers.Cast<int>().Select(value => new IntValue {Value = value}).ToList();
					}
					catch (Exception)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'sharedIdAppUsers' parameter."
						};
					}

					var result = await TemplatesBL.SaveTemplateShareOptionAsync(currentUser.IdAppUser, idTemplate.Value, isShared.Equals(0), idAppUsers);
					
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