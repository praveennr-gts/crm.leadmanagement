using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.ConfigConfiguration
{
	class ConfigurationDAL : BaseDataAccessLayer, IConfigurationDAL
	{
		public ConfigurationDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<PropertyTypeInfo>> GetPropertyTypesAsync()
		{
			return await QueryAsync<PropertyTypeInfo>("usp_Configuration_GetPropertyTypes");
		}

		public async Task<IEnumerable<LifeStyleInfo>> GetLifeStylesAsync()
		{
			return await QueryAsync<LifeStyleInfo>("usp_Configuration_GetLifeStyles");
		}

		public async Task<IEnumerable<ChannelInfo>> GetChannelsAsync()
		{
			return await QueryAsync<ChannelInfo>("usp_Configuration_GetChannels");
		}

		public async Task<IEnumerable<ClientCustomerTypeInfo>> GetClientCustomerTypesAsync(int idWebsite)
		{
			return await QueryAsync<ClientCustomerTypeInfo>("usp_Configuration_GetClientCustomerTypes", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<PropertyDescriptionTypeInfo>> GetPropertyDescriptionTypesAsync()
		{
			return await QueryAsync<PropertyDescriptionTypeInfo>("usp_Configuration_GetPropertyDescriptionTypes");
		}

		public async Task<ElasticSearchConfigurationInfo> GetElasticSearchConfigurationInfoByIdWebsite(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<ElasticSearchConfigurationInfo>("usp_Configuration_GetElasticSearchSettingsByIdWebsite", new { IdWebsite = idWebsite });
		}
	}
}
