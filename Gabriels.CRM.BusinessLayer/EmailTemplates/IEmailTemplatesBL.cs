using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.EmailTemplates;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.EmailTemplates
{
	[Intercept(InterceptorService.Security)]
	public interface IEmailTemplatesBL
	{
		Task<IEnumerable<EmailTemplateDraft>> GetEmailTemplateDraftsAsync(int? idEmailTemplate, bool includeTemplateContent);
		Task<int> SaveEmailTemplateDraftAsync(int? idEmailTemplate, string templateContent);
		Task<int> DeleteEmailTemplateDraftsAsync(int? idEmailTemplate);
	}
}