using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Reports
{
	[Intercept(InterceptorService.Security)]
	public interface ITemplateEventDAL
	{
		Task LogTemplateEventAsync(int idAppUserContext, int idEventType, int idTemplate);
	}
}
