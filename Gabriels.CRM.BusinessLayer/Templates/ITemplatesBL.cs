using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Templates
{
	[Intercept(InterceptorService.Security)]
	public interface ITemplatesBL
	{
		Task<IEnumerable<TemplateDraft>> GetTemplateDraftsAsync(int? idTemplate, TemplateType templateType, bool includeTemplateContent);

		Task<int> SaveTemplateDraftAsync(int? idTemplate, TemplateType templateType, string templateContent, string additionalData);

		Task<int> DeleteTemplateDraftsAsync(int? idTemplate, TemplateType templateType);

		Task<int> SaveTemplateShareOptionAsync(int idTemplate, bool isShared,
			IEnumerable<IntValue> sharedIdAppUsers, IEnumerable<SharingRule> sharingRules);

		Task<ShareOption> GetTemplateShareOptionAsync(int idAppUser, int idTemplate);

		Task<IEnumerable<SharingRule>> GetTemplateSharingRulesAsync(int idTemplate);

		Task<Template> GetTemplateByIdAsync(int idTemplate);

		Task<Tuple<IEnumerable<Template>, int>> GetTemplatesAsync(bool? forEmail, IEnumerable<IntValue> idTemplateTags, string searchTerm, int recordsFrom, int recordsTo);

		Task<int> AddTemplateAsync(string name, string content, string documentMetaData, bool forPrint, bool forEmail, IEnumerable<IntValue> idTemplateTags);

		Task<int> UpdateTemplateAsync(int idTemplate, string name, string content, string documentMetaData, bool forPrint, bool forEmail, IEnumerable<IntValue> idTemplateTags);

		Task<int> DeleteTemplateAsync(int idTemplate);

		Task<IEnumerable<Template>> GetCrossMarketingWebsiteTemplatesAsync();

		Task<int> EnableCrossMarketingSettingForTemplatesAsync(IEnumerable<IntValue> idTemplates);

		Task<IEnumerable<TemplatesTags>> GetTemplatesTagsAsync();

		Task<Tuple<IEnumerable<EmailTemplate>, int>> GetEmailTemplatesAsync(int idEmailTemplateType = 20, string searchTerm = null, bool? isShared = null, int? idEmailTemplateGroup = null, int recordsFrom = 0, int recordsTo = 50);

		Task<IEnumerable<Theme>> GetThemesAsync(string section);

		Task<EmailTemplate> GetEmailTemplateByIdAsync(int idEmailTemplate);

		Task<Tuple<IEnumerable<EmailTemplate>, int>> GetFavoriteTemplatesAsync(string searchTerm = null, int recordsFrom = 0, int recordsTo = 50);

		Task<int> SetFavoriteEmailTemplateAsync(int idEmailTemplate, bool isFavorite);

		Task<IEnumerable<string>> GetEmailSubjectInvalidTermsAsync();

		Task<bool> UpdateEmailTemplateAsync(int idEmailTemplate, string name, int? idEmailTemplateGroup, string defaultCC, string defaultBCC, string defaultFrom, string subject, string body, string useTemplateStudio, string additionalData = null, string socialMediaShareImageUrl = null);

		Task<string> GetTemplateFooterHtmlAsync();

		Task<int> AddEmailTemplateAsync(
			string name,
			int idEmailTemplateGroup,
			string defaultCC,
			string defaultBCC,
			string useTemplateStudio,
			string subject,
			string body,
			int idEmailTemplateType,
			int? noOfPages,
			string idListing,
			string additionalData,
			string socialMediaShareImageUrl,
			string sourceTemplateId);

		Task<bool> MoveEmailTemplateGroupAsync(string idEmailTemplates, int idEmailTemplateGroup);

		Task<IEnumerable<TemplateListingSection>> GetEmailTemplateListingSectionAsync();

		Task<IEnumerable<KeyValuePair<string, int>>> GetEmailTemplateGroupsAsync();

		Task<bool> AddEventTemplateAssociationAsync(int idEventType, int idEmailTemplate);

		Task<IEnumerable<EventTemplateAssociation>> GetEventTemplateAssociationsAsync();

		Task<int> DeleteEmailTemplateAsync(int idEmailTemplate);

	}
}