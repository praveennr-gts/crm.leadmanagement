using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.Common.Utilities;
using System.Linq;

namespace LeadManagement.ajax
{
	public class TemplatesHandler : AjaxHandler
	{
		private const string GetTemplateDrafts = "GetTemplateDrafts";
		private const string SaveTemplateDraft = "SaveTemplateDraft";
		private const string DeleteTemplateDrafts = "DeleteTemplateDrafts";
		private const string GetTemplateShareOption = "GetTemplateShareOption";
		private const string SetTemplateShareOption = "SetTemplateShareOption";
		private const string GetTemplates = "GetTemplates";
		private const string AddTemplate = "AddTemplate";
		private const string UpdateTemplate = "UpdateTemplate";
		private const string DeleteTemplate = "DeleteTemplate";
		private const string EnableCrossMarketingSettingForTemplates = "EnableCrossMarketingSettingForTemplates";
		private const string GetTemplatesTags = "GetTemplatesTags";
		private const string GetCrossMarketingWebsiteTemplates = "GetCrossMarketingWebsiteTemplates";
		private const string GetEmailTemplates = "GetEmailTemplates";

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

						var idAppUsers = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("sharedIdAppUsers"));
						if (idAppUsers == null)
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'sharedIdAppUsers' parameter."
							};

						var result = await TemplatesBL.SaveTemplateShareOptionAsync(currentUser.IdAppUser, idTemplate.Value, isShared.Equals(0), idAppUsers);

						return new ProcessActionResult
						{
							Status = result > 0,
							Message = "Success"
						};
					}
				case GetTemplates:
					{
						var forEmail = ActionParameters.GetBoolorNull("forEmail");
						var idTemplateTags = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("idTemplateTags"));
						if (idTemplateTags == null)
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'idTemplateTags' parameter."
							};

						var templates = await TemplatesBL.GetTemplatesAsync(forEmail, idTemplateTags);

						return new ProcessActionResult
						{
							Status = true,
							Message = "Success",
							Data = new
							{
								templates
							}
						};
					}
				case AddTemplate:
					{
						var idTemplateTags = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("idTemplateTags"));
						if (idTemplateTags == null)
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'idTemplateTags' parameter."
							};

						var result = await TemplatesBL.AddTemplateAsync(ActionParameters.GetString("name"), ActionParameters.GetString("content"), ActionParameters.GetBool("forPrint"), ActionParameters.GetBool("forEmail"), idTemplateTags);

						return new ProcessActionResult
						{
							Status = result > 0,
							Message = result > 0 ? "Success" : "Error"
						};
					}
				case UpdateTemplate:
					{
						var idTemplateTags = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("idTemplateTags"));
						if (idTemplateTags == null)
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'idTemplateTags' parameter."
							};

						var result = await TemplatesBL.UpdateTemplateAsync(ActionParameters.GetInt("idTemplate"), ActionParameters.GetString("name"), ActionParameters.GetString("content"), ActionParameters.GetBool("forPrint"), ActionParameters.GetBool("forEmail"), idTemplateTags);

						return new ProcessActionResult
						{
							Status = result > 0,
							Message = result > 0 ? "Success" : "Error"
						};
					}
				case DeleteTemplate:
					{
						var result = await TemplatesBL.DeleteTemplateAsync(ActionParameters.GetInt("idTemplate"));

						return new ProcessActionResult
						{
							Status = result > 0,
							Message = result > 0 ? "Success" : "Error"
						};
					}
				case GetCrossMarketingWebsiteTemplates:
					{
						var templates = await TemplatesBL.GetCrossMarketingWebsiteTemplatesAync();

						return new ProcessActionResult
						{
							Status = true,
							Message = "Success",
							Data = new
							{
								templates
							}
						};
					}
				case EnableCrossMarketingSettingForTemplates:
					{
						var idTemplates = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("idTemplates"));
						if (idTemplates == null)
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'idTemplates' parameter."
							};

						var result = await TemplatesBL.EnableCrossMarketingSettingForTemplatesAync(idTemplates);

						return new ProcessActionResult
						{
							Status = result > 0,
							Message = result > 0 ? "Success" : "Error"
						};
					}
				case GetTemplatesTags:
					{
						var templatesTags = await TemplatesBL.GetTemplatesTagsAsync();

						return new ProcessActionResult
						{
							Status = true,
							Message = "Success",
							Data = new
							{
								templatesTags
							}
						};
					}
				case GetEmailTemplates:
					{
						var idEmailTemplateType = ActionParameters.GetIntOrNull("type");
						var recordsFrom = ActionParameters.GetIntOrNull("from");
						var recordsTo = ActionParameters.GetIntOrNull("to");

						var emailTemplates = await TemplatesBL.GetEmailTemplatesAsync(
							idEmailTemplateType ?? 20,
							ActionParameters.GetString("searchTerm"), 
							ActionParameters.GetBoolorNull("isShared"), 
							ActionParameters.GetIntOrNull("idEmailTemplateGroup"),						
							recordsFrom ?? 0,
							recordsTo ?? 50);

						return new ProcessActionResult
						{
							Status = true,
							Message = "Success",
							Data = new
							{
								templates = emailTemplates.Item1,
								totalResults = emailTemplates.Item2
							}
						};
					}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}