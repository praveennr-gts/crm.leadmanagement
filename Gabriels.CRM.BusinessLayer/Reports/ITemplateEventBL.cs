using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Reports
{
	[Intercept(InterceptorService.Security)]
	public interface ITemplateEventBL
	{
		Task LogTemplateEventAsync(int idEventType, int idTemplate);

	}
}