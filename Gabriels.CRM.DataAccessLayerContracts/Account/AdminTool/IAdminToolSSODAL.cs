using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Account.AdminTool;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Account.AdminTool
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Logging)]
	public interface IAdminToolSSODAL
	{
		Task<AdminToolTokenInfo> GetTokenInfo(string url);
	}
}
