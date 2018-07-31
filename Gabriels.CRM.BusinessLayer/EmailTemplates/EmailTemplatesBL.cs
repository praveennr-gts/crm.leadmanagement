using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.EmailTemplates;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.EmailTemplates;

namespace Gabriels.CRM.BusinessLayer.EmailTemplates
{
	public class EmailTemplatesBL : BaseBL, IEmailTemplatesBL
	{
		private readonly IEmailTemplatesDAL _emailTemplatesDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public EmailTemplatesBL(IEmailTemplatesDAL emailTemplatesDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_emailTemplatesDAL = emailTemplatesDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<IEnumerable<EmailTemplateDraft>> GetEmailTemplateDraftsAsync(int? idEmailTemplate, bool includeTemplateContent)
		{
			var emailTemplateDrafts = Mapper.Map<IEnumerable<EmailTemplateDraft>>(await _emailTemplatesDAL.GetEmailTemplateDraftsAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idEmailTemplate, includeTemplateContent));
			
			foreach (var emailTemplateDraft in emailTemplateDrafts)
			{
				emailTemplateDraft.LastSavedDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(emailTemplateDraft.LastSavedDate), 
																						_applicationUserProvider.GetApplicationUser().UTCOffsetMinutes).ToString();
			}

			return emailTemplateDrafts;
		}

		public async Task<int> SaveEmailTemplateDraftAsync(int? idEmailTemplate, string templateContent)
		{
			return await _emailTemplatesDAL.SaveEmailTemplateDraftAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idEmailTemplate, templateContent);
		}

		public async Task<int> DeleteEmailTemplateDraftsAsync(int? idEmailTemplate)
		{
			return await _emailTemplatesDAL.DeleteEmailTemplateDraftsAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idEmailTemplate);
		}
	}
}