using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Templates;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Templates;

namespace Gabriels.CRM.DataAccessLayer.Templates
{
	class TemplatesDAL : BaseDataAccessLayer, ITemplatesDAL
	{
		public TemplatesDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<TemplateDraftInfo>> GetTemplateDraftsAsync(int idAppUser, int? idTemplate, bool includeTemplateContent)
		{
			return await QueryAsync<TemplateDraftInfo>("usp_CRM_GetTemplateDrafts", new { IdAppUser = idAppUser, IdTemplate = idTemplate, IncludeTemplateContent = includeTemplateContent });
		}

		public async Task<int> SaveTemplateDraftAsync(int idAppUser, int? idTemplate, string templateContent)
		{
			return await ExecuteAsync("usp_CRM_SaveTemplateDraft", new { IdAppUser = idAppUser, IdTemplate = idTemplate, TemplateContent = templateContent });
		}

		public async Task<int> DeleteTemplateDraftsAsync(int idAppUser, int? idTemplate)
		{
			return await ExecuteAsync("usp_CRM_DeleteTemplateDrafts", new { IdAppUser = idAppUser, IdTemplate = idTemplate });
		}
	}
}