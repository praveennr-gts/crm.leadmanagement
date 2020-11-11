using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Logging)]
	public interface IAdminToolSSODAL
	{
		Task<AdminToolTokenInfo> GetTokenInfo(string url);
	}
}
