using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.EmailTemplates;
using Gabriels.CRM.DataAccessLayerContracts.EmailTemplates;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.EmailTemplates
{
	class EmailTemplatesDAL : BaseDataAccessLayer, IEmailTemplatesDAL
	{
		public EmailTemplatesDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<EmailTemplateDraftInfo>> GetEmailTemplateDraftsAsync(int idAppUser, int? idEmailTemplate, bool includeTemplateContent)
		{
			return await QueryAsync<EmailTemplateDraftInfo>("usp_CRM_GetEmailTemplateDrafts", new { IdAppUser = idAppUser, IdEmailTemplate = idEmailTemplate, IncludeTemplateContent = includeTemplateContent });
		}

		public async Task<int> SaveEmailTemplateDraftAsync(int idAppUser, int? idEmailTemplate, string templateContent)
		{
			return await ExecuteAsync("usp_CRM_SaveEmailTemplateDraft", new { IdAppUser = idAppUser, IdEmailTemplate = idEmailTemplate, TemplateContent = templateContent });
		}

		public async Task<int> DeleteEmailTemplateDraftsAsync(int idAppUser, int? idEmailTemplate)
		{
			return await ExecuteAsync("usp_CRM_DeleteEmailTemplateDrafts", new { IdAppUser = idAppUser, IdEmailTemplate = idEmailTemplate });
		}
	}
}