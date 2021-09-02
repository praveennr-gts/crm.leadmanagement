using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Templates
{
	[Intercept(InterceptorService.Security)]
	public interface ITemplatesDAL
	{
		Task<IEnumerable<TemplateDraftInfo>> GetTemplateDraftsAsync(int idAppUserContext, int? idTemplate,
			int idTemplateTag, int? idTemplateDraft, bool isAutoDraft);

		Task<IEnumerable<EmailTemplateDraftInfo>> GetEmailPrintTemplateDraftsAsync(int idAppUserContext,
			int? idEmailTemplate, int templateType, bool includeTemplateContent);

		Task<int> SaveTemplateDraftAsync(int idAppUserContext, int? idTemplate, int idTemplateTag,
			string templateContent, string documentMetaData, int? idTemplateDraft, string templateName,
			bool isAutoDraft);

		Task<int> SaveEmailTemplateDraftAsync(int idAppUserContext, int? idEmailTemplate, int templateType,
			string templateContent, string additionalData);

		Task<int> DeleteTemplateDraftsAsync(int idAppUserContext, int? idTemplate, int templateType);

		Task<int> DeleteEmailTemplateDraftsAsync(int idAppUserContext, int? idEmailTemplate, int templateType);

		Task<int> SaveTemplateShareOptionAsync(int idAppUserContext, int idTemplate, bool isShared,
			IEnumerable<IntValueInfo> sharedIdAppUsers, IEnumerable<SharingRuleInfo> templateShare);

		Task<int> SaveEmailTemplateShareOptionAsync(int idAppUserContext, int idEmailTemplate, bool isShared,
			IEnumerable<IntValueInfo> sharedIdAppUsers, IEnumerable<SharingRuleInfo> emailTemplateShare);

		Task<ShareOptionInfo> GetTemplateShareOptionAsync(int idAppUserContext, int idTemplate);

		Task<ShareOptionInfo> GetEmailTemplateShareOptionAsync(int idAppUserContext, int idEmailTemplate);

		Task<IEnumerable<SharingRuleInfo>> GetTemplateSharingRulesAsync(int idAppUserContext, int idTemplate);

		Task<IEnumerable<SharingRuleInfo>> GetEmailTemplateSharingRulesAsync(int idAppUserContext, int idEmailTemplate);

		Task<TemplateInfo> GetTemplateByIdAsync(int idAppUserContext, int idTemplate);

		Task<EmailTemplateInfo> GetEmailTemplateByIdAsync(int idAppUserContext, int idEmailTemplate,
			IEnumerable<StringValueInfo> idAgentsShared);

		Task<Tuple<IEnumerable<TemplateInfo>, int>> GetTemplatesAsync(int idAppUserContext, bool? forEmail,
			IEnumerable<IntValueInfo> idTemplateTags, string searchTerm, int recordsFrom, int recordsTo);

		Task<Tuple<IEnumerable<EmailTemplateInfo>, int>> GetEmailTemplatesAsync(int idAppUserContext,
			int idEmailTemplateType, string searchTerm, bool? isShared, int? idEmailTemplateGroup, int recordsFrom,
			int recordsTo);

		Task<int> AddTemplateAsync(int idAppUserContext, string name, string content, string documentMetaData,
			bool forPrint, bool forEmail, IEnumerable<IntValueInfo> idTemplateTags);

		Task<int> UpdateTemplateAsync(int idAppUserContext, int idTemplate, string name, string content,
			string documentMetaData, bool forPrint, bool forEmail, IEnumerable<IntValueInfo> idTemplateTags);

		Task<int> DeleteTemplateAsync(int idAppUserContext, int idTemplate);

		Task<IEnumerable<TemplateInfo>> GetCrossMarketingWebsiteTemplatesAsync(int idAppUserContext);

		Task<int> EnableCrossMarketingSettingForTemplatesAsync(int idAppUserContext,
			IEnumerable<IntValueInfo> idTemplates);

		Task<IEnumerable<TemplatesTagsInfo>> GetTemplatesTagsAsync();

		Task<IEnumerable<ThemeInfo>> GetThemesAsync(int idAppUserContext, string section);

		Task<Tuple<IEnumerable<EmailTemplateInfo>, int>> GetFavoriteTemplatesAsync(int idAppUserContext,
			string searchTerm, int recordsFrom, int recordsTo);

		Task<int> SetFavoriteEmailTemplateAsync(int idAppUser, int idEmailTemplate, bool isFavorite);

		Task<IEnumerable<string>> GetEmailSubjectInvalidTermsAsync(int idAppUserContext);

		Task<string> GetTemplateFooterHtmlAsync(int idAppUserContext);

		Task<string> GetIdListingByIdEmailTemplateAsync(int idEmailTemplate);

		Task<int> AddEmailTemplateAsync(int idAccountGroup, int idAccount, int idAppUser, string idAgent, string name,
			int idEmailTemplateGroup, string defaultCC, string defaultBCC, string useTemplateStudio, string subject,
			string body, int idEmailTemplateType, int? noOfPages, string idListing, string additionalData,
			string socialMediaShareImageUrl, string sourceTemplateId);

		Task<int> UpdateEmailTemplateAsync(int idEmailTemplate, string name, int? idEmailTemplateGroup,
			string defaultCC, string defaultBCC, string defaultFrom, string subject, string body,
			string useTemplateStudio, string additionalData, string socialMediaShareImageUrl, int idAppUserContext,
			IEnumerable<StringValueInfo> idAgentsShared);
			
		Task<int> MoveEmailTemplateGroupAsync(string idEmailTemplates, int idEmailTemplateGroup);

		Task<IEnumerable<TemplateListingSectionInfo>> GetEmailTemplateListingSectionAsync();

		Task<List<KeyValuePair<string, int>>> GetEmailTemplateGroupsAsync(int idAccountGroup, int idAccount, string idAgent);

		Task<int> DeleteEmailTemplateAsync(int idEmailTemplate);
	}
}
