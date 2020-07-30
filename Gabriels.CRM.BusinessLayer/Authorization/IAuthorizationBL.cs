using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Authorization
{
	[Intercept(InterceptorService.Security)]
	public interface IAuthorizationBL
	{
		Task<IEnumerable<Context>> GetApplicationUserContextsAsync(int idAppUser);

		Task<IEnumerable<View>> GetViewsAsync();

		Task<IReadOnlyDictionary<string, View>> GetViewsDictionaryAsync();

		HashSet<string> GetPermissionsFromContexts(IEnumerable<Context> contexts);

		HashSet<string> GetPermissionsFromSingleContext(Context context);
	}
}