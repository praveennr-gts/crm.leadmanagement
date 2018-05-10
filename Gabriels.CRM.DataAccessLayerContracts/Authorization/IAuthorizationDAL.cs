using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;

namespace Gabriels.CRM.DataAccessLayerContracts.Authorization
{
	[Intercept(InterceptorService.Security)]
	public interface IAuthorizationDAL
	{
		Task<IEnumerable<ContextInfo>> GetApplicationUserContextsAsync(int idAppUser);

		Task<IEnumerable<ViewInfo>> GetViewsAsync();
	}
}
