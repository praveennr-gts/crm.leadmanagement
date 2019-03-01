using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Help
{
	[Intercept(InterceptorService.Caching)]

	public interface IConfluenceHelpBL
	{
		Task<string> GetTooltipAsync(string pageTitle, string tooltip);
	}
}