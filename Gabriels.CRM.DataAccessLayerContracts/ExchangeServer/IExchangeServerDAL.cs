using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.ExchangeServer
{
	[Intercept(InterceptorService.Security)]
	public interface IExchangeServerDAL
	{
		Task<bool> ExistsInboxFolder(string server, string login, string password, string ewsDefaultUrl);
	}
}