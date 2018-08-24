using System;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.EnviromentVariables
{
	[Intercept(InterceptorService.Security)]
	public interface IEnviromentVariablesBL
	{
		Task<String> GetEnvironmentVariableAsync(String variableName);
	}
}
