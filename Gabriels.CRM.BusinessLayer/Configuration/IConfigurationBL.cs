using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.Common.Interceptors.Setup;
using Newtonsoft.Json.Linq;

namespace Gabriels.CRM.BusinessLayer.Configuration
{
	[Intercept(InterceptorService.Security)]
	public interface IConfigurationBL
	{
		string GetJsonConfiguration(Entities.Configuration.Configuration configuration);

		Entities.Configuration.Configuration GetConfiguration(string configuration = "{}",
			JToken leadType = null,
			JToken leadFlag = null,
			JToken leadStatus = null,
			JToken templates = null,
			JToken views = null,
			int idAccountGroup = -1, int idAccount = -1);

		bool IsConfigurationFeatureEnabled(Entities.Configuration.Configuration configuration, string key);

		bool ExistsKeyInConfiguration(Entities.Configuration.Configuration configuration, string key);

		Task<IEnumerable<PropertyType>> GetPropertyTypesAsync();
		Task<IEnumerable<LifeStyle>> GetLifeStylesAsync();
		Task<IEnumerable<Channel>> GetChannelsAsync();
		Task<IEnumerable<ClientCustomerType>> GetClientCustomerTypesAsync(int idWebsite);
		Task<IEnumerable<PropertyDescriptionType>> GetPropertyDescriptionTypesAsync();
	}
}
