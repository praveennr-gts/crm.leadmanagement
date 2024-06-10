using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.EnvironmentVariables
{
	[Intercept(InterceptorService.Security)]
	public interface IEnvironmentVariablesBL
	{
		Task<string> GetEnvironmentVariableAsync(string variableName);
	}
}
