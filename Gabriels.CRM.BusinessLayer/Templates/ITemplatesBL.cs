using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Templates;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Templates
{
	[Intercept(InterceptorService.Security)]
	public interface ITemplatesBL
	{
		Task<IEnumerable<TemplateDraft>> GetTemplateDraftsAsync(int? idTemplate, bool includeTemplateContent);
		Task<int> SaveTemplateDraftAsync(int? idTemplate, string templateContent);
		Task<int> DeleteTemplateDraftsAsync(int? idTemplate);
	}
}