using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Interceptors.Setup;
using Newtonsoft.Json.Linq;

namespace Gabriels.CRM.BusinessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IConfigurationBL
	{
		string GetJsonConfiguration(Configuration configuration);

		Configuration GetConfiguration(string configuration = "{}",
			JToken leadType = null,
			JToken leadFlag = null,
			JToken leadStatus = null,
			JToken templates = null,
			int idAccountGroup = -1, int idAccount = -1);

		bool IsConfigurationFeatureEnabled(Configuration configuration, string key);

		bool ExistsKeyInConfiguration(Configuration configuration, string key);
	}
}