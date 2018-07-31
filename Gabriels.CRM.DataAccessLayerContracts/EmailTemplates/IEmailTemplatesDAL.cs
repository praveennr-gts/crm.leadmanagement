using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.EmailTemplates;

namespace Gabriels.CRM.DataAccessLayerContracts.EmailTemplates
{
	[Intercept(InterceptorService.Security)]
	public interface IEmailTemplatesDAL
	{
		Task<IEnumerable<EmailTemplateDraftInfo>> GetEmailTemplateDraftsAsync(int idAppUser, int? idEmailTemplate, bool includeTemplateContent);

		Task<int> SaveEmailTemplateDraftAsync(int idAppUser, int? idEmailTemplate, string templateContent);

		Task<int> DeleteEmailTemplateDraftsAsync(int idAppUser, int? idEmailTemplate);
	}
}