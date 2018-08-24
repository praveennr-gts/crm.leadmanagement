using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.DataMiddleware;

namespace Gabriels.CRM.DataAccessLayerContracts.DataMiddleware
{
	[Intercept(InterceptorService.Security)]
	public interface IConnectionProviderDAL
	{
		Task<IEnumerable<ConnectionDetailsInfo>> GetAllConnectionDetailsAsync();
	}
}
