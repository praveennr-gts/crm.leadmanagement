using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Sharing;
using Gabriels.CRM.DataAccessLayerContracts.Templates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Templates
{
	class TemplatesDAL : BaseDataAccessLayer, ITemplatesDAL
	{
		private readonly ISharingDAL _sharingDAL;

		public TemplatesDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public TemplatesDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider, ISharingDAL sharingDAL)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
			_sharingDAL = sharingDAL;
		}

		public async Task<IEnumerable<TemplateDraftInfo>> GetTemplateDraftsAsync(int idAppUserContext, int? idTemplate,
			int idTemplateTag, int? idTemplateDraft, bool isAutoDraft)
		{
			return await QueryAsync<TemplateDraftInfo>("usp_CRM_GetTemplateDrafts", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idTemplate,
				IdTemplateTag = idTemplateTag,
				IdTemplateDraft = idTemplateDraft,
				IsAutoDraft = isAutoDraft
			});
		}

		public async Task<IEnumerable<EmailTemplateDraftInfo>> GetEmailPrintTemplateDraftsAsync(int idAppUserContext,
			int? idEmailTemplate, int templateType, bool includeTemplateContent)
		{
			return await QueryAsync<EmailTemplateDraftInfo>("usp_CRM_GetEmailPrintTemplateDrafts", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idEmailTemplate,
				TemplateType = templateType,
				IncludeTemplateContent = includeTemplateContent
			});
		}

		public async Task<int> SaveTemplateDraftAsync(int idAppUserContext, int? idTemplate, int idTemplateTag,
			string templateContent, string documentMetaData, int? idTemplateDraft, string templateName,
			bool isAutoDraft)
		{
			return await ExecuteAsync("usp_CRM_SaveTemplateDraft", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idTemplate,
				IdTemplateTag = idTemplateTag,
				TemplateContent = templateContent,
				DocumentMetaData = documentMetaData,
				IdTemplateDraft = idTemplateDraft,
				TemplateName = templateName,
				IsAutoDraft = isAutoDraft
			});
		}
		
		public async Task<int> SaveEmailTemplateDraftAsync(int idAppUserContext, int? idEmailTemplate, int templateType,
			string templateContent, string additionalData)
		{
			return await ExecuteAsync("usp_CRM_SaveEmailPrintTemplateDraft", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idEmailTemplate,
				TemplateType = templateType,
				TemplateContent = templateContent,
				AdditionalData = additionalData
			});
		}

		public async Task<int> DeleteTemplateDraftsAsync(int idAppUserContext, int? idTemplate, int templateType)
		{
			return await ExecuteAsync("usp_CRM_DeleteTemplateDrafts", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idTemplate,
				TemplateType = templateType
			});
		}

		public async Task<int> DeleteEmailTemplateDraftsAsync(int idAppUserContext, int? idEmailTemplate,
			int templateType)
		{
			return await ExecuteAsync("usp_CRM_DeleteEmailPrintTemplateDrafts", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idEmailTemplate,
				TemplateType = templateType
			});
		}

		public async Task<int> SaveTemplateShareOptionAsync(int idAppUserContext, int idTemplate, bool isShared,
			IEnumerable<IntValueInfo> sharedIdAppUsers, IEnumerable<SharingRuleInfo> templateShare)
		{
			return await ExecuteAsync("usp_CRM_SaveTemplateShareOption", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idTemplate,
				IsShared = isShared ? 1 : 0,
				IdAppUsers = sharedIdAppUsers.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				TemplateShare = templateShare.AsTableValuedParameter(TVPType.SharingRules,
					TVPColumnDefinition.SharingRules)
			});
		}

		public async Task<int> SaveEmailTemplateShareOptionAsync(int idAppUserContext, int idEmailTemplate,
			bool isShared, IEnumerable<IntValueInfo> sharedIdAppUsers, IEnumerable<SharingRuleInfo> emailTemplateShare)
		{
			return await ExecuteAsync("usp_CRM_SaveEmailTemplateShareOption", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idEmailTemplate,
				IsShared = isShared ? 1 : 0,
				IdAppUsers = sharedIdAppUsers.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				EmailTemplateShare = emailTemplateShare.AsTableValuedParameter(TVPType.SharingRules,
					TVPColumnDefinition.SharingRules)
			});
		}

		public async Task<ShareOptionInfo> GetTemplateShareOptionAsync(int idAppUserContext, int idTemplate)
		{
			return await _sharingDAL.GetShareOptionResultAsync("usp_CRM_GetTemplateShareOption", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idTemplate
			});
		}

		public async Task<ShareOptionInfo> GetEmailTemplateShareOptionAsync(int idAppUserContext, int idEmailTemplate)
		{
			return await _sharingDAL.GetShareOptionResultAsync("usp_CRM_GetEmailTemplateShareOption", new
			{
				IdAppUserContext = idAppUserContext,
				IdEmailTemplate = idEmailTemplate
			});
		}

		public async Task<IEnumerable<SharingRuleInfo>> GetTemplateSharingRulesAsync(int idAppUserContext,
			int idTemplate)
		{
			return await QueryAsync<SharingRuleInfo>("usp_CRM_GetTemplateShare", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idTemplate
			});
		}

		public async Task<IEnumerable<SharingRuleInfo>> GetEmailTemplateSharingRulesAsync(int idAppUserContext,
			int idEmailTemplate)
		{
			return await QueryAsync<SharingRuleInfo>("usp_CRM_GetEmailTemplateShare", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idEmailTemplate
			});
		}

		public async Task<TemplateInfo> GetTemplateByIdAsync(int idAppUserContext, int idTemplate)
		{
			return await QueryFirstOrDefaultAsync<TemplateInfo>("usp_CRM_GetTemplateById", new
			{
				IdTemplate = idTemplate,
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<EmailTemplateInfo> GetEmailTemplateByIdAsync(int idAppUserContext, int idEmailTemplate,
			IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await QueryFirstOrDefaultAsync<EmailTemplateInfo>("usp_CRM_GetEmailTemplateById", new
			{
				IdEmailTemplate = idEmailTemplate,
				IdAppUserContext = idAppUserContext,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}

		public async Task<Tuple<IEnumerable<TemplateInfo>, int>> GetTemplatesAsync(int idAppUserContext, bool? forEmail,
			IEnumerable<IntValueInfo> idTemplateTags, string searchTerm = null, int recordsFrom = 0, int recordsTo = 50)
		{
			var (templateInfos, totalRecords) = await QueryMultipleAsync<TemplateInfo, int>("usp_CRM_GetTemplates", new
			{
				IdAppUserContext = idAppUserContext,
				ForEmail = forEmail,
				IdTemplateTags = idTemplateTags.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				SearchTerm = searchTerm,
				RecordsFrom = recordsFrom + 1,
				RecordsTo = recordsTo
			});

			return new Tuple<IEnumerable<TemplateInfo>, int>(templateInfos, totalRecords.FirstOrDefault());
		}

		public async Task<Tuple<IEnumerable<EmailTemplateInfo>, int>> GetEmailTemplatesAsync(int idAppUserContext,
			int idEmailTemplateType, string searchTerm, bool? isShared, int? idEmailTemplateGroup, int recordsFrom,
			int recordsTo)
		{
			var (emailTemplateInfos, totalRecords) = await QueryMultipleAsync<dynamic, int>("usp_CRM_GetEmailTemplates",
				new
				{
					IdAppUserContext = idAppUserContext,
					SearchTerm = searchTerm,
					IsShared = isShared,
					IdEmailTemplateGroup = idEmailTemplateGroup,
					IdEmailTemplateType = idEmailTemplateType,
					RecordsFrom = recordsFrom + 1,
					RecordsTo = recordsTo
				});

			var templates = Slapper.AutoMapper.MapDynamic<EmailTemplateInfo>(emailTemplateInfos);
			return new Tuple<IEnumerable<EmailTemplateInfo>, int>(templates, totalRecords.FirstOrDefault());
		}

		public async Task<int> AddTemplateAsync(int idAppUserContext, string name, string content,
			string documentMetaData, bool forPrint, bool forEmail, IEnumerable<IntValueInfo> idTemplateTags)
		{
			return await ExecuteAsync("usp_CRM_AddTemplate", new
			{
				IdAppUserContext = idAppUserContext,
				Name = name,
				Content = content,
				DocumentMetaData = documentMetaData,
				ForPrint = forPrint,
				ForEmail = forEmail,
				IdTemplateTags = idTemplateTags.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType)
			});
		}

		public async Task<int> UpdateTemplateAsync(int idAppUserContext, int idTemplate, string name, string content,
			string documentMetaData, bool forPrint, bool forEmail, IEnumerable<IntValueInfo> idTemplateTags)
		{
			return await ExecuteAsync("usp_CRM_UpdateTemplate", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idTemplate,
				Name = name,
				Content = content,
				DocumentMetaData = documentMetaData,
				ForPrint = forPrint,
				ForEmail = forEmail,
				IdTemplateTags = idTemplateTags.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType)
			});
		}

		public async Task<int> DeleteTemplateAsync(int idAppUserContext, int idTemplate)
		{
			return await ExecuteAsync("usp_CRM_DeleteTemplate", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplate = idTemplate
			});
		}

		public async Task<IEnumerable<TemplateInfo>> GetCrossMarketingWebsiteTemplatesAsync(int idAppUserContext)
		{
			return await QueryAsync<TemplateInfo>("usp_CRM_GetCrossMarketingWebsiteTemplates", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<int> EnableCrossMarketingSettingForTemplatesAsync(int idAppUserContext,
			IEnumerable<IntValueInfo> idTemplates)
		{
			return await ExecuteAsync("usp_CRM_EnableCrossMarketingSettingForTemplates", new
			{
				IdAppUserContext = idAppUserContext,
				IdTemplates = idTemplates.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType)
			});
		}

		public async Task<IEnumerable<TemplatesTagsInfo>> GetTemplatesTagsAsync()
		{
			return await QueryAsync<TemplatesTagsInfo>("usp_CRM_GetTemplatesTags");
		}

		public async Task<IEnumerable<ThemeInfo>> GetThemesAsync(int idAppUserContext, string section)
		{
			return await QueryAsync<ThemeInfo>("usp_CRM_GetTemplateStudioTheme", new
			{
				IdAppUserContext = idAppUserContext,
				Section = section
			});
		}

		public async Task<Tuple<IEnumerable<EmailTemplateInfo>, int>> GetFavoriteTemplatesAsync(int idAppUserContext,
			string searchTerm, int recordsFrom, int recordsTo)
		{
			var (emailTemplateInfos, totalRecords) = await QueryMultipleAsync<dynamic, int>(
				"usp_CRM_GetFavoriteTemplates", new
				{
					IdAppUserContext = idAppUserContext,
					SearchTerm = searchTerm,
					RecordsFrom = recordsFrom + 1,
					RecordsTo = recordsTo
				});

			var templates = Slapper.AutoMapper.MapDynamic<EmailTemplateInfo>(emailTemplateInfos);
			return new Tuple<IEnumerable<EmailTemplateInfo>, int>(templates, totalRecords.FirstOrDefault());
		}

		public async Task<int> SetFavoriteEmailTemplateAsync(int idAppUser, int idEmailTemplate, bool isFavorite)
		{
			return await ExecuteAsync("usp_CRM_SetFavoriteEmailTemplate", new
			{
				IdAppUser = idAppUser,
				IdEmailTemplate = idEmailTemplate,
				IsFavorite = isFavorite
			});
		}

		public async Task<IEnumerable<string>> GetEmailSubjectInvalidTermsAsync(int idAppUserContext)
		{
			return await QueryAsync<string>("usp_GetEmailSubjectInvalidTerms", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<string> GetTemplateFooterHtmlAsync(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetTemplateFooterHtml", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<string> GetIdListingByIdEmailTemplateAsync(int idEmailTemplate)
		{
			
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetIdListingByIdEmailTemplate", new
			{
				IdEmailTemplate = idEmailTemplate
			});
		}

		public async Task<int> AddEmailTemplateAsync(int idAccountGroup, int idAccount, int idAppUser, string idAgent,
			string name, int idEmailTemplateGroup, string defaultCC, string defaultBCC, string useTemplateStudio,
			string subject, string body, int idEmailTemplateType, int? noOfPages, string idListing,
			string additionalData, string socialMediaShareImageUrl, string sourceTemplateId)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_CreateEmailTemplates", new
			{
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount,
				IdAppUser = idAppUser,
				IdAgent = idAgent,
				Name = name,
				IdEmailTemplateGroup = idEmailTemplateGroup,
				IdEmailTemplateType = idEmailTemplateType,
				DefaultCC = defaultCC,
				DefaultBCC = defaultBCC,
				UseTemplateStudio = useTemplateStudio,
				Subject = subject,
				Body = body,
				NoOfPages = noOfPages,
				IdListing = idListing,
				AdditionalData = additionalData,
				SocialMediaShareImageUrl = socialMediaShareImageUrl,
				SourceTemplateId = sourceTemplateId
			});
		}

		public async Task<int> UpdateEmailTemplateAsync(int idEmailTemplate, string name, int? idEmailTemplateGroup,
			string defaultCC, string defaultBCC, string defaultFrom, string subject, string body,
			string useTemplateStudio, string additionalData, string socialMediaShareImageUrl, int idAppUserContext,
			IEnumerable<StringValueInfo> idAgentsShared)
		{

			return await ExecuteAsync("usp_CRM_UpdateEmailTemplates", new
			{
				IdEmailTemplate = idEmailTemplate,
				Name = name,
				IdEmailTemplateGroup = idEmailTemplateGroup,
				DefaultCC = defaultCC,
				DefaultBCC = defaultBCC,
				DefaultFrom = defaultFrom,
				Subject = subject,
				Body = body,
				UseTemplateStudio = useTemplateStudio,
				AdditionalData = additionalData,
				SocialMediaShareImageUrl = socialMediaShareImageUrl,
				IdAppUserContext = idAppUserContext,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)

			});
		}

		public async Task<int> MoveEmailTemplateGroupAsync(string idEmailTemplates, int idEmailTemplateGroup)
		{
			return await ExecuteAsync("usp_CRM_MoveEmailTemplateGroup", new { IdEmailTemplates = idEmailTemplates, IdEmailTemplateGroup = idEmailTemplateGroup });
		}

		public async Task<IEnumerable<TemplateListingSectionInfo>> GetEmailTemplateListingSectionAsync()
		{
			return await QueryAsync<TemplateListingSectionInfo>("usp_Listing_GetEmailTemplateListingSection");
		}

		public async Task<List<KeyValuePair<string, int>>> GetEmailTemplateGroupsAsync(int idAccountGroup, int idAccount, string idAgent)
		{
			List<KeyValuePair<string, int>> templateGroups = new List<KeyValuePair<string, int>>();
			var result = await QueryAsync<EmailTemplateGroupInfo>("usp_CRM_GetEmailTemplateGroup", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount, IdAgent = idAgent });
			var returnValue = result
					.Select(item => new KeyValuePair<string, int>(item.Name, item.IdEmailTemplateGroup))
					.ToList();
			return returnValue;
		}
		
		public async Task<int> DeleteEmailTemplateAsync(int idEmailTemplate)
		{
			return await ExecuteAsync("usp_CRM_DeleteEmailTemplate", new { IdEmailTemplate = idEmailTemplate });
		}
	}
}
