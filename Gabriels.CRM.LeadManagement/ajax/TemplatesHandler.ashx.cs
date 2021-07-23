using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.BusinessLayer.Templates;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Template = Gabriels.CRM.LeadManagement.Template;

// ReSharper disable once CheckNamespace
namespace LeadManagement.ajax
{
	using Gabriels.CRM.Common.Entities.Enums;

	public class TemplatesHandler : AjaxHandler
	{
		private const string GetTemplateDrafts = "GetTemplateDrafts";
		private const string SaveTemplateDraft = "SaveTemplateDraft";
		private const string DeleteTemplateDrafts = "DeleteTemplateDrafts";
		private const string GetEmailTemplateDrafts = "GetEmailTemplateDrafts";
		private const string SaveEmailTemplateDraft = "SaveEmailTemplateDraft";
		private const string DeleteEmailTemplateDrafts = "DeleteEmailTemplateDrafts";

		private const string GetTemplateShareOption = "GetTemplateShareOption";
		private const string SetTemplateShareOption = "SetTemplateShareOption";
		private const string GetEmailTemplateShareOption = "GetEmailTemplateShareOption";
		private const string SetEmailTemplateShareOption = "SetEmailTemplateShareOption";

		private const string GetTemplateById = "GetTemplateById";
		private const string GetTemplates = "GetTemplates";
		private const string GetTemplatesTags = "GetTemplatesTags";
		private const string GetCrossMarketingWebsiteTemplates = "GetCrossMarketingWebsiteTemplates";
		private const string EnableCrossMarketingSettingForTemplates = "EnableCrossMarketingSettingForTemplates";
		private const string GetEmailTemplates = "GetEmailTemplates";

		internal const string AddTemplate = "AddTemplate";
		internal const string UpdateTemplate = "UpdateTemplate";
		internal const string DeleteTemplate = "DeleteTemplate";

		private const string AddEmailTemplate = "AddEmailTemplate";
		private const string UpdateEmailTemplate = "UpdateTemplate2";
		private const string DeleteEmailTemplate = "DeleteTemplate2";

		internal const string Detail = "Detail";
		private const string AddEventTemplateAssociation = "AddEventTemplateAssociation";
		private const string GetEventTemplateAssociations = "GetEventTemplateAssociations";
		private const string GetEmailTemplateGroups = "GetEmailTemplateGroups";
		private const string MoveEmailTemplateGroup = "MoveEmailTemplateGroup";
		private const string GetEmailTemplateListingSection = "GetEmailTemplateListingSection";
		private const string GetThemes = "GetThemes";

		private const string GetFavoriteTemplates = "GetFavoriteTemplates";
		private const string SetFavoriteEmailTemplate = "SetFavoriteEmailTemplate";

		private const string GetEmailSubjectInvalidTerms = "GetEmailSubjectInvalidTerms";

		private const string GetTemplateFooterHtml = "GetTemplateFooterHtml";

		public ITemplatesBL TemplatesBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			bool status;

			switch (action)
			{
				case GetTemplateDrafts:
				{
					var templateDrafts = await TemplatesBL.GetTemplateDraftsAsync(
						ActionParameters.GetIntOrNull("idTemplate"),
						ActionParameters.GetInt("idTemplateTag"),
						ActionParameters.GetIntOrNull("idTemplateDraft"),
						ActionParameters.GetBoolOrNull("isAutoDraft") ?? false);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { templateDrafts }
					};
				}

				case GetEmailTemplateDrafts:
				{
					var emailTemplateDrafts = await TemplatesBL.GetEmailTemplateDraftsAsync(
						ActionParameters.GetIntOrNull("idTemplate"),
						(TemplateType) ActionParameters.GetInt("templateType"),
						ActionParameters.GetBoolOrNull("includeTemplateContent") ?? false);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {templateDrafts = emailTemplateDrafts}
					};
				}

				case SaveTemplateDraft:
				{
					var itemCount = await TemplatesBL.SaveTemplateDraftAsync(
						ActionParameters.GetIntOrNull("idTemplate"),
						ActionParameters.GetInt("idTemplateTag"),
						ActionParameters.GetString("templateContent") ?? string.Empty,
						ActionParameters.GetString("documentMetaData"),
						ActionParameters.GetIntOrNull("idTemplateDraft"),
						ActionParameters.GetString("templateName"),
						ActionParameters.GetBoolOrNull("isAutoDraft") ?? false);

					return new ProcessActionResult
					{
						Status = itemCount > 0,
					};
				}

				case SaveEmailTemplateDraft:
				{
					var itemCount = await TemplatesBL.SaveEmailTemplateDraftAsync(
						ActionParameters.GetIntOrNull("idTemplate"),
						(TemplateType) ActionParameters.GetInt("templateType"),
						ActionParameters.GetString("templateContent") ?? string.Empty,
						ActionParameters.GetString("additionalData"));

					return new ProcessActionResult
					{
						Status = itemCount > 0,
					};
				}

				case DeleteTemplateDrafts:
				{
					var itemCount = await TemplatesBL.DeleteTemplateDraftsAsync(
						ActionParameters.GetIntOrNull("idTemplate"),
						(TemplateType) ActionParameters.GetInt("templateType"));

					return new ProcessActionResult
					{
						Status = itemCount > 0,
					};
				}

				case DeleteEmailTemplateDrafts:
				{
					var itemCount = await TemplatesBL.DeleteEmailTemplateDraftsAsync(
						ActionParameters.GetIntOrNull("idTemplate"),
						(TemplateType) ActionParameters.GetInt("templateType"));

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

					var shareOption = await TemplatesBL.GetTemplateShareOptionAsync(currentUser.IdAppUser,
						idTemplate.Value);
					var sharingRules = (await TemplatesBL.GetTemplateSharingRulesAsync(idTemplate.Value)).ToList();
					if (sharingRules.Any())
					{
						shareOption.Type = ShareType.ByRules;
					}

					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new {shareOption, sharingRules}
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
					/* isShared should have one of these values:
					 *		0 - for public template,
					 *		1 - for private template,
					 *		2 - for custom shared template with agents,
					 *		3 - for custom shared template by rules
					 */
					if (isShared == null || !Enum.IsDefined(typeof(ShareType), isShared))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'isShared' parameter."
						};
					}

					var shareType = (ShareType) isShared;
					var idAppUsers = HelperMethods.ConvertFromObjectToIntValueList(
						ActionParameters.GetObject("sharedIdAppUsers"));
					if (idAppUsers == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'sharedIdAppUsers' parameter."
						};
					}

					var sharingRules = new List<SharingRule>();
					if (shareType == ShareType.ByRules)
					{
						var rulesPresent = ActionParameters.Exists("sharingRules");
						var rules = (ArrayList) (rulesPresent ? ActionParameters.GetObject("sharingRules") : null);

						if (rules != null)
						{
							foreach (Dictionary<string, object> rule in rules)
							{
								var tempSharingRule = new SharingRule();

								int.TryParse(Convert.ToString(rule["Id"]), out var t);
								tempSharingRule.Id = t;

								int.TryParse(Convert.ToString(rule["IdRegion"]), out t);
								tempSharingRule.IdRegion = t;
								tempSharingRule.RegionName = Convert.ToString(rule["RegionName"]);

								int.TryParse(Convert.ToString(rule["IdAccount"]), out t);
								tempSharingRule.IdAccount = t;
								tempSharingRule.AccountName = Convert.ToString(rule["AccountName"]);

								int.TryParse(Convert.ToString(rule["IdRole"]), out t);
								tempSharingRule.IdRole = t;
								tempSharingRule.RoleName = Convert.ToString(rule["RoleName"]);

								sharingRules.Add(tempSharingRule);
							}
						}
					}

					var result = await TemplatesBL.SaveTemplateShareOptionAsync(idTemplate.Value, isShared.Equals(0),
						idAppUsers, sharingRules);

					return new ProcessActionResult
					{
						Status = result > 0,
						Message = "Success"
					};
				}

				case GetEmailTemplateShareOption:
				{
					var idEmailTemplate = ActionParameters.GetIntOrNull("idEmailTemplate");
					if (idEmailTemplate == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idEmailTemplate' parameter."
						};
					}

					var shareOption = await TemplatesBL.GetEmailTemplateShareOptionAsync(currentUser.IdAppUser,
						idEmailTemplate.Value);
					var sharingRules = (await TemplatesBL.GetEmailTemplateSharingRulesAsync(idEmailTemplate.Value))
						.ToList();
					if (sharingRules.Any())
					{
						shareOption.Type = ShareType.ByRules;
					}

					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new {shareOption, sharingRules}
					};
				}

				case SetEmailTemplateShareOption:
				{
					var idEmailTemplate = ActionParameters.GetIntOrNull("idEmailTemplate");
					if (idEmailTemplate == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idEmailTemplate' parameter."
						};
					}

					var isShared = ActionParameters.GetIntOrNull("isShared");
					/* isShared should have one of these values:
					 *		0 - for public template,
					 *		1 - for private template,
					 *		2 - for custom shared template with agents,
					 *		3 - for custom shared template by rules
					 */
					if (isShared == null || !Enum.IsDefined(typeof(ShareType), isShared))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'isShared' parameter."
						};
					}

					var shareType = (ShareType) isShared;
					var idAppUsers = HelperMethods.ConvertFromObjectToIntValueList(
						ActionParameters.GetObject("sharedIdAppUsers"));
					if (idAppUsers == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'sharedIdAppUsers' parameter."
						};
					}

					var sharingRules = new List<SharingRule>();
					if (shareType == ShareType.ByRules)
					{
						var rulesPresent = ActionParameters.Exists("sharingRules");
						var rules = (ArrayList) (rulesPresent ? ActionParameters.GetObject("sharingRules") : null);

						if (rules != null)
						{
							foreach (Dictionary<string, object> rule in rules)
							{
								var tempSharingRule = new SharingRule();

								int.TryParse(Convert.ToString(rule["Id"]), out var t);
								tempSharingRule.Id = t;

								int.TryParse(Convert.ToString(rule["IdRegion"]), out t);
								tempSharingRule.IdRegion = t;
								tempSharingRule.RegionName = Convert.ToString(rule["RegionName"]);

								int.TryParse(Convert.ToString(rule["IdAccount"]), out t);
								tempSharingRule.IdAccount = t;
								tempSharingRule.AccountName = Convert.ToString(rule["AccountName"]);

								int.TryParse(Convert.ToString(rule["IdRole"]), out t);
								tempSharingRule.IdRole = t;
								tempSharingRule.RoleName = Convert.ToString(rule["RoleName"]);

								sharingRules.Add(tempSharingRule);
							}
						}
					}

					var result = await TemplatesBL.SaveEmailTemplateShareOptionAsync(idEmailTemplate.Value,
						isShared.Equals(0), idAppUsers, sharingRules);

					return new ProcessActionResult
					{
						Status = result > 0,
						Message = "Success"
					};
				}

				case GetTemplateById:
				{
					var template = await TemplatesBL.GetTemplateByIdAsync(ActionParameters.GetInt("idTemplate"));
					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new {template}
					};
				}

				case GetTemplates:
				{
					var idTemplateTags = HelperMethods.ConvertFromObjectToIntValueList(
						ActionParameters.GetObject("idTemplateTags"));
					if (idTemplateTags == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idTemplateTags' parameter."
						};
					}

					var forEmail = ActionParameters.GetBoolOrNull("forEmail");
					var searchTerm = ActionParameters.GetString("searchTerm");
					var recordsFrom = ActionParameters.GetIntOrNull("from") ?? 0;
					var recordsTo = ActionParameters.GetIntOrNull("to") ?? 50;

					var templatesRet = await TemplatesBL.GetTemplatesAsync(forEmail, idTemplateTags, searchTerm,
						recordsFrom, recordsTo);
					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new
						{
							templates = templatesRet.Item1,
							totalRecords = templatesRet.Item2
						}
					};
				}

				case AddTemplate:
				{
					var idTemplateTags = HelperMethods.ConvertFromObjectToIntValueList(
						ActionParameters.GetObject("idTemplateTags"));
					if (idTemplateTags == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idTemplateTags' parameter."
						};
					}

					var result = await TemplatesBL.AddTemplateAsync(
						ActionParameters.GetString("name"),
						ActionParameters.GetString("content"),
						ActionParameters.GetString("documentMetaData"),
						ActionParameters.GetBoolOrNull("forPrint") ?? false,
						ActionParameters.GetBoolOrNull("forEmail") ?? false,
						idTemplateTags);
					return new ProcessActionResult
					{
						Status = result > 0,
						Message = result > 0 ? "Success" : "Error"
					};
				}

				case UpdateTemplate:
				{
					var idTemplateTags = HelperMethods.ConvertFromObjectToIntValueList(
						ActionParameters.GetObject("idTemplateTags"));
					if (idTemplateTags == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idTemplateTags' parameter."
						};
					}

					var result = await TemplatesBL.UpdateTemplateAsync(
						ActionParameters.GetInt("idTemplate"),
						ActionParameters.GetString("name"),
						ActionParameters.GetString("content"),
						ActionParameters.GetString("documentMetaData"),
						ActionParameters.GetBoolOrNull("forPrint") ?? false,
						ActionParameters.GetBoolOrNull("forEmail") ?? false,
						idTemplateTags);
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
					var templates = await TemplatesBL.GetCrossMarketingWebsiteTemplatesAsync();

					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new {templates}
					};
				}

				case EnableCrossMarketingSettingForTemplates:
				{
					var idTemplates = HelperMethods.ConvertFromObjectToIntValueList(
						ActionParameters.GetObject("idTemplates"));
					if (idTemplates == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idTemplates' parameter."
						};
					}

					var result = await TemplatesBL.EnableCrossMarketingSettingForTemplatesAsync(idTemplates);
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
						Data = new {templatesTags}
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
						ActionParameters.GetBoolOrNull("isShared"),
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

				case Detail:
				{
					var emailTemplate =
						await TemplatesBL.GetEmailTemplateByIdAsync(ActionParameters.GetInt("IdEmailTemplate"));

					if (emailTemplate == null)
					{
						return new ProcessActionResult
						{
							Status = false, Data = null, Message = "Unauthorized"
						};
					}

					var template = new Template(emailTemplate);
					return new ProcessActionResult
					{
						Status = true, Data = new {template}
					};
				}

				case AddEmailTemplate:
				{
					var isClone = ActionParameters.Exists("IsClone") && ActionParameters.GetBool("IsClone");
					var idListing = ActionParameters.GetString("IdListing");
					if (!isClone && string.IsNullOrEmpty(idListing) &&
					    !AuthorizationManager.IsUserAuthorized(PermissionKey.AddTemplates))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "ErrorAuthorizingAction"
						};
					}

					var idEmailTemplate = await TemplatesBL.AddEmailTemplateAsync(
						ActionParameters.GetString("Name"),
						ActionParameters.Exists("IdEmailTemplateGroup")
							? ActionParameters.GetInt("IdEmailTemplateGroup")
							: 0, //default by default :)
						ActionParameters.Exists("DefaultCC") ? ActionParameters.GetString("DefaultCC") : null,
						ActionParameters.Exists("DefaultBCC") ? ActionParameters.GetString("DefaultBCC") : null,
						ActionParameters.Exists("UseTemplateStudio")
							? ActionParameters.GetString("UseTemplateStudio")
							: "N",
						ActionParameters.GetString("Subject"),
						ActionParameters.GetString("Body"),
						ActionParameters.Exists("IdEmailTemplateType") &&
						ActionParameters.GetInt("IdEmailTemplateType") > 0
							? ActionParameters.GetInt("IdEmailTemplateType")
							: 20,
						ActionParameters.GetIntOrNull("NoOfPages"),
						idListing,
						ActionParameters.GetString("AdditionalData"),
						ActionParameters.GetString("SocialMediaShareImageUrl"),
						ActionParameters.GetString("SourceTemplateId"));

					return new ProcessActionResult
					{
						Status = idEmailTemplate > 0,
						Message = idEmailTemplate > 0 ? "New template has been created" : "Error creating template",
						Data = new {IdEmailTemplate = idEmailTemplate}
					};
				}

				case UpdateEmailTemplate:
				{
					string defaultFrom = null;
					if (ActionParameters.Exists("DefaultFromName"))
					{
						if (ActionParameters.GetString("DefaultFromName") != null)
						{
							defaultFrom = ActionParameters.GetString("DefaultFromName");
						}
					}

					status = await TemplatesBL.UpdateEmailTemplateAsync(ActionParameters.GetInt("IdEmailTemplate"),
						ActionParameters.Exists("Name")
							? ActionParameters.GetString("Name")
							: null,
						ActionParameters.GetIntOrNull("IdEmailTemplateGroup"),
						ActionParameters.Exists("DefaultCC")
							? ActionParameters.GetString("DefaultCC")
							: null,
						ActionParameters.Exists("DefaultBCC")
							? ActionParameters.GetString("DefaultBCC")
							: null,
						defaultFrom,
						ActionParameters.Exists("Subject")
							? ActionParameters.GetString("Subject")
							: null,
						ActionParameters.Exists("Body")
							? ActionParameters.GetString("Body")
							: null,
						ActionParameters.Exists("UseTemplateStudio")
							? ActionParameters.GetString("UseTemplateStudio")
							: null,
						ActionParameters.Exists("AdditionalData")
							? ActionParameters.GetString("AdditionalData")
							: null,
						ActionParameters.Exists("SocialMediaShareImageUrl")
							? ActionParameters.GetString("SocialMediaShareImageUrl")
							: null);


					var emailTemplate = status
						? await TemplatesBL.GetEmailTemplateByIdAsync(ActionParameters.GetInt("IdEmailTemplate"))
						: null;

					var template = emailTemplate != null
						? new Template(emailTemplate)
						: null;

					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success updating template" : "Error updating template",
						Data = new {template}
					};
				}

				case DeleteEmailTemplate:
				{
					status = TemplateController.DeleteEmailTemplate(ActionParameters.GetInt("IdEmailTemplate"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Template has been deleted" : "Error deleting Template"
					};
				}

				case AddEventTemplateAssociation:
				{
					var eventTypeAssociations = (List<EventTemplateAssociation>) ActionParameters.GetJSONParsed(
						"associations", typeof(List<EventTemplateAssociation>));
					var allStatus = true;

					foreach (var eAss in eventTypeAssociations)
					{
						if (!TemplateController.AddEventTemplateAssociation(eAss.IdEventType, eAss.IdEmailTemplate))
						{
							allStatus = false;
						}
					}

					status = allStatus;
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? string.Empty : "Error adding event template association",
						Data = null
					};
				}

				case GetEventTemplateAssociations:
				{
					var associations = TemplateController.GetEventTemplateAssociations();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {associations}
					};
				}

				case GetEmailTemplateGroups:
				{
					var templateGroups = TemplateController.GetEmailTemplateGroups();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {templateGroups = templateGroups.ToArray()}
					};
				}

				case MoveEmailTemplateGroup:
				{
					status = TemplateController.MoveEmailTemplateGroup(
						ActionParameters.GetString("IdEmailTemplates"),
						ActionParameters.GetInt("IdEmailTemplateGroup"));
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Success Moving Contact to Group" : "Error Moving Contact to Group"
					};
				}

				case GetEmailTemplateListingSection:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = TemplateController.GetEmailTemplateListingSection()
					};
				}

				case GetThemes:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new {themes = await TemplatesBL.GetThemesAsync(ActionParameters.GetString("Section"))}
					};
				}

				case GetFavoriteTemplates:
				{
					var recordsFrom = ActionParameters.GetIntOrNull("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");

					var favoriteTemplates = await TemplatesBL.GetFavoriteTemplatesAsync(
						ActionParameters.GetString("searchTerm"),
						recordsFrom ?? 0,
						recordsTo ?? 50);

					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new
						{
							templates = favoriteTemplates.Item1,
							totalResults = favoriteTemplates.Item2
						}
					};
				}

				case SetFavoriteEmailTemplate:
				{
					var idEmailTemplate = ActionParameters.GetIntOrNull("idEmailTemplate");
					if (idEmailTemplate == null)
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Invalid 'idEmailTemplate' parameter."
						};
					}

					var result = await TemplatesBL.SetFavoriteEmailTemplateAsync(
						ActionParameters.GetInt("IdEmailTemplate"), ActionParameters.GetBool("isFavorite"));
					return new ProcessActionResult
					{
						Status = result > 0,
						Message = result > 0 ? "Success setting favorite template" : "Error setting favorite template"
					};
				}

				case GetEmailSubjectInvalidTerms:
				{
					var result = await TemplatesBL.GetEmailSubjectInvalidTermsAsync();
					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new
						{
							terms = result
						}
					};
				}

				case GetTemplateFooterHtml:
				{
					var result = await TemplatesBL.GetTemplateFooterHtmlAsync();
					return new ProcessActionResult
					{
						Status = true,
						Message = "Success",
						Data = new
						{
							templateFooterHtml = result
						}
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
