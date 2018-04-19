using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Saml
{
	[Intercept(InterceptorService.Security)]
	public interface IServiceProviderDAL
	{
		Task<int> GetIdAppUserByEmailAsync(string email, int idWebsite);
	}
}
