using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.EWS
{
	[Intercept(InterceptorService.Security)]
	public interface IEWSDAL
	{
		bool ExistsInboxFolder(string server, string login, string password, string ewsDefaultUrl);
		
	}
}