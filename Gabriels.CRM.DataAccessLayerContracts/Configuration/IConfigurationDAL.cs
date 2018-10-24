using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;

namespace Gabriels.CRM.DataAccessLayerContracts.Configuration
{
	[Intercept(InterceptorService.Security)]
	public interface IConfigurationDAL
	{
		Task<IEnumerable<PropertyTypeInfo>> GetPropertyTypesAsync();
		
		Task<IEnumerable<LifeStyleInfo>> GetLifeStylesAsync();
		
		Task<IEnumerable<ChannelInfo>> GetChannelsAsync();
		
		Task<IEnumerable<ClientCustomerTypeInfo>> GetClientCustomerTypesAsync(int idWebsite);
		
		Task<IEnumerable<PropertyDescriptionTypeInfo>> GetPropertyDescriptionTypesAsync();

		Task<ElasticSearchConfigurationInfo> GetElasticSearchConfigurationInfoByIdWebsite(int idWebsite);
	}
}
