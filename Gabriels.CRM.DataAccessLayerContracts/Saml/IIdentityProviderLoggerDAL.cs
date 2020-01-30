using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Saml
{
	public interface IIdentityProviderLoggerDAL 
	{
		Task LogLoginRequest(int idAppUser, int identityProviderId);
	}
}