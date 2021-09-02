using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayerContracts.Templates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Templates
{
	public class TemplatesBL : BaseBL, ITemplatesBL
	{
		private readonly ITemplatesDAL _templatesDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IListingsBL _listingsBL;
		private readonly IConfigurationBL _configurationBL;

		public TemplatesBL(ITemplatesDAL templatesDAL, IApplicationUserProvider applicationUserProvider)
		{
			_templatesDAL = templatesDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public TemplatesBL(ITemplatesDAL templatesDAL, IApplicationUserProvider applicationUserProvider,
			ITimeZoneBL timeZoneBL)
		{
			_templatesDAL = templatesDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public TemplatesBL(ITemplatesDAL templatesDAL, IApplicationUserProvider applicationUserProvider,
			ITimeZoneBL timeZoneBL, IListingsBL listingsBL, IConfigurationBL configurationBL)
		{
			_templatesDAL = templatesDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_listingsBL = listingsBL;
			_configurationBL = configurationBL;
		}

		public async Task<IEnumerable<TemplateDraft>> GetTemplateDraftsAsync(int? idTemplate,
			int idTemplateTag, int? idTemplateDraft, bool isAutoDraft)
		{
			var templateDrafts = Mapper.Map<IEnumerable<TemplateDraft>>(await _templatesDAL.GetTemplateDraftsAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idTemplate, idTemplateTag, idTemplateTag, isAutoDraft)).ToList();

			foreach (var templateDraft in templateDrafts)
			{
				templateDraft.LastSavedDate = _timeZoneBL.ConvertToServerTimeZone(
					_timeZoneBL.ConvertStringToDateTime(templateDraft.LastSavedDate),
					_applicationUserProvider.GetApplicationUser().UTCOffsetMinutes).ToString();
			}

			return templateDrafts;
		}

		public async Task<IEnumerable<EmailTemplateDraft>> GetEmailTemplateDraftsAsync(int? idEmailTemplate,
			TemplateType templateType, bool includeTemplateContent)
		{
			var templateDrafts = Mapper.Map<IEnumerable<EmailTemplateDraft>>(
				await _templatesDAL.GetEmailPrintTemplateDraftsAsync(
					_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
					idEmailTemplate, (int) templateType, includeTemplateContent)).ToList();

			foreach (var templateDraft in templateDrafts)
			{
				templateDraft.LastSavedDate = _timeZoneBL.ConvertToServerTimeZone(
					_timeZoneBL.ConvertStringToDateTime(templateDraft.LastSavedDate),
					_applicationUserProvider.GetApplicationUser().UTCOffsetMinutes).ToString();
			}

			return templateDrafts;
		}

		public async Task<int> SaveTemplateDraftAsync(int? idTemplate, int idTemplateTag, string templateContent,
			string documentMetaData, int? idTemplateDraft, string templateName, bool isAutoDraft)
		{
			return await _templatesDAL.SaveTemplateDraftAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idTemplate, idTemplateTag, templateContent, documentMetaData, idTemplateDraft, templateName,
				isAutoDraft);
		}

		public async Task<int> SaveEmailTemplateDraftAsync(int? idEmailTemplate, TemplateType templateType,
			string templateContent, string additionalData)
		{
			return await _templatesDAL.SaveEmailTemplateDraftAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idEmailTemplate, (int) templateType, templateContent, additionalData);
		}

		public async Task<int> DeleteTemplateDraftsAsync(int? idTemplate, TemplateType templateType)
		{
			return await _templatesDAL.DeleteTemplateDraftsAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, idTemplate,
				(int) templateType);
		}

		public async Task<int> DeleteEmailTemplateDraftsAsync(int? idEmailTemplate, TemplateType templateType)
		{
			return await _templatesDAL.DeleteEmailTemplateDraftsAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, idEmailTemplate,
				(int) templateType);
		}

		public async Task<int> SaveTemplateShareOptionAsync(int idTemplate, bool isShared,
			IEnumerable<IntValue> sharedIdAppUsers, IEnumerable<SharingRule> sharingRules)
		{
			return await _templatesDAL.SaveTemplateShareOptionAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, 
				idTemplate, isShared,
				Mapper.Map<IEnumerable<IntValueInfo>>(sharedIdAppUsers),
				Mapper.Map<IEnumerable<SharingRuleInfo>>(sharingRules));
		}

		public async Task<int> SaveEmailTemplateShareOptionAsync(int idEmailTemplate, bool isShared,
			IEnumerable<IntValue> sharedIdAppUsers, IEnumerable<SharingRule> sharingRules)
		{
			return await _templatesDAL.SaveEmailTemplateShareOptionAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, 
				idEmailTemplate, isShared,
				Mapper.Map<IEnumerable<IntValueInfo>>(sharedIdAppUsers),
				Mapper.Map<IEnumerable<SharingRuleInfo>>(sharingRules));
		}

		public async Task<ShareOption> GetTemplateShareOptionAsync(int idAppUser, int idTemplate)
		{
			var result = await _templatesDAL.GetTemplateShareOptionAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, idTemplate);

			return Mapper.Map<ShareOption>(result);
		}

		public async Task<ShareOption> GetEmailTemplateShareOptionAsync(int idAppUser, int idEmailTemplate)
		{
			var result = await _templatesDAL.GetEmailTemplateShareOptionAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, idEmailTemplate);

			return Mapper.Map<ShareOption>(result);
		}

		public async Task<IEnumerable<SharingRule>> GetTemplateSharingRulesAsync(int idTemplate)
		{
			var result = await _templatesDAL.GetTemplateSharingRulesAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, idTemplate);

			return Mapper.Map<IEnumerable<SharingRule>>(result);
		}

		public async Task<IEnumerable<SharingRule>> GetEmailTemplateSharingRulesAsync(int idEmailTemplate)
		{
			var result = await _templatesDAL.GetEmailTemplateSharingRulesAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, idEmailTemplate);

			return Mapper.Map<IEnumerable<SharingRule>>(result);
		}

		public async Task<Template> GetTemplateByIdAsync(int idTemplate)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var template = Mapper.Map<Template>(await _templatesDAL.GetTemplateByIdAsync(
				user.CurrentContext.IdAppUserContext, idTemplate));
			if (template != null)
			{
				template.DateUpdated = _timeZoneBL.ConvertToLocalDateTime(template.DateUpdated,
					user.UTCOffsetMinutes) ?? template.DateUpdated;
			}

			return template;
		}

		public async Task<EmailTemplate> GetEmailTemplateByIdAsync(int idEmailTemplate)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingDocumentsSharing))
			{
				var idListing = await _templatesDAL.GetIdListingByIdEmailTemplateAsync(idEmailTemplate);
				if (!string.IsNullOrEmpty(idListing))
				{
					var idAgentsShared = (await _listingsBL.GetListingIdAgentsSharedAsync(idListing)).ToList();
					idAgents = (idAgentsShared.Any()
							? idAgentsShared
							: new List<string>())
						.Select(id => new StringValueInfo { Value = id }).ToList();
				}
			}

			var emailTemplate = Mapper.Map<EmailTemplate>(await _templatesDAL.GetEmailTemplateByIdAsync(
				user.CurrentContext.IdAppUserContext, idEmailTemplate, idAgents));

			if (emailTemplate != null)
			{
				emailTemplate.DateModified = _timeZoneBL.ConvertDateTimeToString(
					_timeZoneBL.ConvertToLocalDateTime(emailTemplate.DateModified, user.UTCOffsetMinutes),
					DateFormat) ?? string.Empty;
			}

			return emailTemplate;
		}

		public async Task<Tuple<IEnumerable<Template>, int>> GetTemplatesAsync(bool? forEmail,
			IEnumerable<IntValue> idTemplateTags, string searchTerm = null, int recordsFrom = 0, int recordsTo = 50)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var res = await _templatesDAL.GetTemplatesAsync(user.CurrentContext.IdAppUserContext, forEmail,
				Mapper.Map<IEnumerable<IntValueInfo>>(idTemplateTags), searchTerm, recordsFrom, recordsTo);

			var templates = Mapper.Map<IEnumerable<Template>>(res.Item1).ToList();
			templates.ForEach(item =>
			{
				item.DateUpdated = _timeZoneBL.ConvertToLocalDateTime(item.DateUpdated, user.UTCOffsetMinutes) ??
				                   item.DateUpdated;
			});

			return new Tuple<IEnumerable<Template>, int>(templates, res.Item2);
		}

		public async Task<Tuple<IEnumerable<EmailTemplate>, int>> GetEmailTemplatesAsync(int idEmailTemplateType = 20,
			string searchTerm = null, bool? isShared = null, int? idEmailTemplateGroup = null, int recordsFrom = 0,
			int recordsTo = 50)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _templatesDAL.GetEmailTemplatesAsync(user.CurrentContext.IdAppUserContext,
				idEmailTemplateType, searchTerm, isShared, idEmailTemplateGroup, recordsFrom, recordsTo);

			var emailTemplates = Mapper.Map<IEnumerable<EmailTemplate>>(result.Item1).ToList();
			emailTemplates.ForEach(emailTemplate =>
			{
				emailTemplate.DateModified = _timeZoneBL.ConvertDateTimeToString(
					_timeZoneBL.ConvertToLocalDateTime(emailTemplate.DateModified, user.UTCOffsetMinutes),
					DateFormat) ?? string.Empty;
			});

			return new Tuple<IEnumerable<EmailTemplate>, int>(emailTemplates, result.Item2);
		}

		public async Task<int> AddTemplateAsync(string name, string content, string documentMetaData, bool forPrint,
			bool forEmail, IEnumerable<IntValue> idTemplateTags)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _templatesDAL.AddTemplateAsync(user.CurrentContext.IdAppUserContext, name, content,
				documentMetaData, forPrint, forEmail, Mapper.Map<IEnumerable<IntValueInfo>>(idTemplateTags));
		}

		public async Task<int> UpdateTemplateAsync(int idTemplate, string name, string content, string documentMetaData,
			bool forPrint, bool forEmail, IEnumerable<IntValue> idTemplateTags)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _templatesDAL.UpdateTemplateAsync(user.CurrentContext.IdAppUserContext, idTemplate, name,
				content, documentMetaData, forPrint, forEmail, Mapper.Map<IEnumerable<IntValueInfo>>(idTemplateTags));
		}

		public async Task<int> DeleteTemplateAsync(int idTemplate)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _templatesDAL.DeleteTemplateAsync(user.CurrentContext.IdAppUserContext, idTemplate);
		}

		public async Task<IEnumerable<Template>> GetCrossMarketingWebsiteTemplatesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return Mapper.Map<IEnumerable<Template>>(
				await _templatesDAL.GetCrossMarketingWebsiteTemplatesAsync(user.CurrentContext.IdAppUserContext));
		}

		public async Task<int> EnableCrossMarketingSettingForTemplatesAsync(IEnumerable<IntValue> idTemplates)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _templatesDAL.EnableCrossMarketingSettingForTemplatesAsync(
				user.CurrentContext.IdAppUserContext, Mapper.Map<IEnumerable<IntValueInfo>>(idTemplates));
		}

		public async Task<IEnumerable<TemplatesTags>> GetTemplatesTagsAsync()
		{
			return Mapper.Map<IEnumerable<TemplatesTags>>(await _templatesDAL.GetTemplatesTagsAsync());
		}

		public async Task<IEnumerable<Theme>> GetThemesAsync(string section)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return Mapper.Map<IEnumerable<Theme>>(await _templatesDAL.GetThemesAsync(
				user.CurrentContext.IdAppUserContext, section));
		}

		public async Task<Tuple<IEnumerable<EmailTemplate>, int>> GetFavoriteTemplatesAsync(string searchTerm = null,
			int recordsFrom = 0, int recordsTo = 50)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _templatesDAL.GetFavoriteTemplatesAsync(user.CurrentContext.IdAppUserContext, searchTerm,
				recordsFrom, recordsTo);

			var emailTemplates = Mapper.Map<IEnumerable<EmailTemplate>>(result.Item1).ToList();
			emailTemplates.ForEach(emailTemplate =>
			{
				emailTemplate.DateModified = _timeZoneBL.ConvertDateTimeToString(
					_timeZoneBL.ConvertToLocalDateTime(emailTemplate.DateModified, user.UTCOffsetMinutes),
					DateFormat) ?? string.Empty;
			});

			return new Tuple<IEnumerable<EmailTemplate>, int>(emailTemplates, result.Item2);
		}

		public async Task<int> SetFavoriteEmailTemplateAsync(int idEmailTemplate, bool isFavorite)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _templatesDAL.SetFavoriteEmailTemplateAsync(user.IdAppUser, idEmailTemplate, isFavorite);
		}

		public async Task<IEnumerable<string>> GetEmailSubjectInvalidTermsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return Mapper.Map<IEnumerable<string>>(await _templatesDAL.GetEmailSubjectInvalidTermsAsync(
				user.CurrentContext.IdAppUserContext));
		}

		public async Task<string> GetTemplateFooterHtmlAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _templatesDAL.GetTemplateFooterHtmlAsync(user.CurrentContext.IdAppUserContext);
		}

		public async Task<int> AddEmailTemplateAsync(string name, int idEmailTemplateGroup, string defaultCC,
			string defaultBCC, string useTemplateStudio, string subject, string body, int idEmailTemplateType,
			int? noOfPages, string idListing, string additionalData, string socialMediaShareImageUrl,
			string sourceTemplateId)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _templatesDAL.AddEmailTemplateAsync(user.CurrentContext.IdAccountGroup,
				user.CurrentContext.IdAccount,
				user.IdAppUser,
				user.CurrentContext.IdAgent,
				name,
				idEmailTemplateGroup,
				defaultCC,
				defaultBCC,
				useTemplateStudio,
				subject,
				body,
				idEmailTemplateType,
				noOfPages,
				idListing,
				additionalData,
				socialMediaShareImageUrl,
				sourceTemplateId);
		}

		public async Task<bool> UpdateEmailTemplateAsync(int idEmailTemplate, string name, int? idEmailTemplateGroup,
			string defaultCC, string defaultBCC, string defaultFrom, string subject, string body,
			string useTemplateStudio, string additionalData = null, string socialMediaShareImageUrl = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingDocumentsSharing))
			{
				var idListing = await _templatesDAL.GetIdListingByIdEmailTemplateAsync(idEmailTemplate);
				if (!string.IsNullOrEmpty(idListing))
				{
					var idAgentsShared = (await _listingsBL.GetListingIdAgentsSharedAsync(idListing)).ToList();
					idAgents = (idAgentsShared.Any()
							? idAgentsShared
							: new List<string>())
						.Select(id => new StringValueInfo { Value = id }).ToList();
				}
			}

			return await _templatesDAL.UpdateEmailTemplateAsync(idEmailTemplate, name, idEmailTemplateGroup, defaultCC,
				defaultBCC, defaultFrom, subject, body, useTemplateStudio, additionalData, socialMediaShareImageUrl,
				user.CurrentContext.IdAppUserContext, idAgents) > 0;
		}

		public async Task<bool> MoveEmailTemplateGroupAsync(string idEmailTemplates, int idEmailTemplateGroup)
		{
			var result = await _templatesDAL.MoveEmailTemplateGroupAsync(idEmailTemplates, idEmailTemplateGroup);
			return result > 0;
		}

		public async Task<IEnumerable<TemplateListingSection>> GetEmailTemplateListingSectionAsync()
		{
			return Mapper.Map<IEnumerable<TemplateListingSection>>(await _templatesDAL.GetEmailTemplateListingSectionAsync());
		}

		public async Task<IEnumerable<KeyValuePair<string, int>>> GetEmailTemplateGroupsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _templatesDAL.GetEmailTemplateGroupsAsync(user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount, user.CurrentContext.IdAgent);
			return result;
		}

		public async Task<int> DeleteEmailTemplateAsync(int idEmailTemplate)
		{
			return await _templatesDAL.DeleteEmailTemplateAsync(idEmailTemplate);
		}
	}
}
