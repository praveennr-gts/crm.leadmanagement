using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;

namespace Gabriels.CRM.DataAccessLayerContracts.Templates
{
	[Intercept(InterceptorService.Security)]
	public interface ITemplatesDAL
	{
		Task<IEnumerable<TemplateDraftInfo>> GetTemplateDraftsAsync(int idAppUser, int? idTemplate, int templateType, bool includeTemplateContent);

		Task<int> SaveTemplateDraftAsync(int idAppUser, int? idTemplate, int templateType, string templateContent, string additionalData);

		Task<int> DeleteTemplateDraftsAsync(int idAppUser, int? idTemplate, int templateType);

		Task<int> SaveTemplateShareOptionAsync(int idAppUserContext, int idTemplate, bool isShared,
			IEnumerable<IntValueInfo> sharedIdAppUsers, IEnumerable<SharingRuleInfo> sharingRules);

		Task<ShareOptionInfo> GetTemplateShareOptionAsync(int idAppUserContext, int idTemplate);

		Task<TemplateInfo> GetTemplateByIdAsync(int idTemplate, int idAppUserContext);

		Task<Tuple<IEnumerable<TemplateInfo>, int>> GetTemplatesAsync(int idAppUserContext, bool? forEmail, IEnumerable<IntValueInfo> idTemplateTags,
			string searchTerm, int recordsFrom, int recordsTo);

		Task<int> AddTemplateAsync(int idAppUserContext, string name, string content, string documentMetaData, bool forPrint, bool forEmail, IEnumerable<IntValueInfo> idTemplateTags);

		Task<int> UpdateTemplateAsync(int idAppUserContext, int idTemplate, string name, string content, string documentMetaData, bool forPrint, bool forEmail, IEnumerable<IntValueInfo> idTemplateTags);

		Task<int> DeleteTemplateAsync(int idAppUserContext, int idTemplate);

		Task<IEnumerable<TemplateInfo>> GetCrossMarketingWebsiteTemplatesAsync(int idAppUserContext);

		Task<int> EnableCrossMarketingSettingForTemplatesAsync(int idAppUserContext, IEnumerable<IntValueInfo> idTemplates);

		Task<IEnumerable<TemplatesTagsInfo>> GetTemplatesTagsAsync();

		Task<Tuple<IEnumerable<EmailTemplateInfo>, int>> GetEmailTemplatesAsync(int idAppUserContext, int idEmailTemplateType, string searchTerm, bool? isShared, int? idEmailTemplateGroup, int recordsFrom, int recordsTo);

		Task<IEnumerable<ThemeInfo>> GetThemesAsync(int idAppUserContext, string section);

		Task<EmailTemplateInfo> GetEmailTemplateByIdAsync(int idEmailTemplate, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared);

		Task<Tuple<IEnumerable<EmailTemplateInfo>, int>> GetFavoriteTemplatesAsync(int idAppUserContext, string searchTerm, int recordsFrom, int recordsTo);

		Task<int> SetFavoriteEmailTemplateAsync(int idAppUser, int idEmailTemplate, bool isFavorite);

		Task<IEnumerable<string>> GetEmailSubjectInvalidTermsAsync(int idAppUserContext);

		Task<String> GetIdListingByIdEmailTemplateAsync(int idEmailTemplate);

		Task<int> UpdateEmailTemplateAsync(int idEmailTemplate, string name, int? idEmailTemplateGroup, string defaultCC, string defaultBCC, string defaultFrom, string subject, string body, string useTemplateStudio, string additionalData, string socialMediaShareImageUrl, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared);
		Task<IEnumerable<SharingRuleInfo>> GetTemplateSharingRulesAsync(int idAppUserContext, int idTemplate);
		Task<string> GetTemplateFooterHtmlAsync(int idAppUserContext);

		Task<int> AddEmailTemplateAsync(int idAccountGroup,
		   int idAccount,
		   int idAppUser,
		   string idAgent,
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

		Task<int> MoveEmailTemplateGroupAsync(string idEmailTemplates, int idEmailTemplateGroup);

		Task<IEnumerable<TemplateListingSectionInfo>> GetEmailTemplateListingSectionAsync();

		Task<List<KeyValuePair<string, int>>> GetEmailTemplateGroupsAsync(int idAccountGroup, int idAccount, string idAgent);

		Task<int> AddEventTemplateAssociationAsync(int idAccountGroup, int idAccount, int idEventType, int idEmailTemplate);

		Task<IEnumerable<EventTemplateAssociationInfo>> GetEventTemplateAssociationsAsync(int idAccountGroup, int idAccount);

		Task<int> DeleteEmailTemplateAsync(int idEmailTemplate);
	}
}