using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.EmailTemplates;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.EmailTemplates;

namespace Gabriels.CRM.BusinessLayer.EmailTemplates
{
	public class EmailTemplatesBL : BaseBL, IEmailTemplatesBL
	{
		private readonly IEmailTemplatesDAL _emailTemplatesDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public EmailTemplatesBL(IEmailTemplatesDAL emailTemplatesDAL, IApplicationUserProvider applicationUserProvider)
		{
			_emailTemplatesDAL = emailTemplatesDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<IEnumerable<EmailTemplateDraft>> GetEmailTemplateDraftsAsync(int? idEmailTemplate, bool includeTemplateContent)
		{
			return Mapper.Map<IEnumerable<EmailTemplateDraft>>(await _emailTemplatesDAL.GetEmailTemplateDraftsAsync(_applicationUserProvider.GetApplicationUser().IdAppUser, idEmailTemplate, includeTemplateContent));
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