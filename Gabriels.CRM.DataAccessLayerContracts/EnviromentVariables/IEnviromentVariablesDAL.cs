using System;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.EnviromentVariables
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IEnviromentVariablesDAL
	{
		Task<String> GetEnvironmentVariableAsync(String variableName);
	}
}
