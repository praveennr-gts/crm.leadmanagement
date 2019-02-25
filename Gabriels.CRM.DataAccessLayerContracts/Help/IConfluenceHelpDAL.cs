using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Help
{
	[Intercept(InterceptorService.Caching)]
	public interface IConfluenceHelpDAL
	{
		Task<string> GetHelpPageAsync(string pageTitle);
	}
}
