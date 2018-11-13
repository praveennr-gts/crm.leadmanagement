using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Templates;

namespace Gabriels.CRM.BusinessLayer.Templates
{
	public class TemplatesBL : BaseBL, ITemplatesBL
	{
		private readonly ITemplatesDAL _templatesDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public TemplatesBL(ITemplatesDAL templatesDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_templatesDAL = templatesDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<IEnumerable<TemplateDraft>> GetTemplateDraftsAsync(int? idTemplate, TemplateType templateType, bool includeTemplateContent)
		{
			var templateDrafts = Mapper.Map<IEnumerable<TemplateDraft>>(await _templatesDAL.GetTemplateDraftsAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idTemplate, (int)templateType, includeTemplateContent));
			
			foreach (var templateDraft in templateDrafts)
			{
				templateDraft.LastSavedDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(templateDraft.LastSavedDate), 
																						_applicationUserProvider.GetApplicationUser().UTCOffsetMinutes).ToString();
			}

			return templateDrafts;
		}

		public async Task<int> SaveTemplateDraftAsync(int? idTemplate, TemplateType templateType, string templateContent, string additionalData)
		{
			return await _templatesDAL.SaveTemplateDraftAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idTemplate, (int)templateType, templateContent, additionalData);
		}

		public async Task<int> DeleteTemplateDraftsAsync(int? idTemplate, TemplateType templateType)
		{
			return await _templatesDAL.DeleteTemplateDraftsAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idTemplate, (int)templateType);
		}

		public async Task<int> SaveTemplateShareOptionAsync(int idAppUser, int idTemplate, bool isShared, IEnumerable<IntValue> sharedIdAppUsers)
		{
			return await _templatesDAL.SaveTemplateShareOptionAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idTemplate, isShared, Mapper.Map<IEnumerable<IntValueInfo>>(sharedIdAppUsers));
		}

		public async Task<TemplateShareOption> GetTemplateShareOptionAsync(int idAppUser, int idTemplate)
		{
			var result = await _templatesDAL.GetTemplateShareOptionAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idTemplate);

			return Mapper.Map<TemplateShareOption>(result);
		}
	}
}