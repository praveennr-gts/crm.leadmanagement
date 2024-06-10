using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.EnvironmentVariables
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IEnvironmentVariablesDAL
	{
		Task<string> GetEnvironmentVariableAsync(string variableName);
	}
}
