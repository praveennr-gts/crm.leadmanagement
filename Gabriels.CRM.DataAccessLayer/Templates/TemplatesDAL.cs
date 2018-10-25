using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Templates;

namespace Gabriels.CRM.DataAccessLayer.Templates
{
	class TemplatesDAL : BaseDataAccessLayer, ITemplatesDAL
	{
		public TemplatesDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<TemplateDraftInfo>> GetTemplateDraftsAsync(int idAppUser, int? idTemplate, int templateType, bool includeTemplateContent)
		{
			return await QueryAsync<TemplateDraftInfo>("usp_CRM_GetTemplateDrafts", new { IdAppUser = idAppUser, IdTemplate = idTemplate, TemplateType = templateType, IncludeTemplateContent = includeTemplateContent });
		}

		public async Task<int> SaveTemplateDraftAsync(int idAppUser, int? idTemplate, int templateType, string templateContent, string additionalData)
		{
			return await ExecuteAsync("usp_CRM_SaveTemplateDraft", new { IdAppUser = idAppUser, IdTemplate = idTemplate, TemplateType = templateType, TemplateContent = templateContent, AdditionalData = additionalData });
		}

		public async Task<int> DeleteTemplateDraftsAsync(int idAppUser, int? idTemplate, int templateType)
		{
			return await ExecuteAsync("usp_CRM_DeleteTemplateDrafts", new { IdAppUser = idAppUser, IdTemplate = idTemplate, TemplateType = templateType });
		}
	}
}