using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Configuration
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

		public async Task<IEnumerable<ClientCustomerTypeInfo>> GetClientCustomerTypesAsync(int? idWebsite = null)
		{
			return await QueryAsync<ClientCustomerTypeInfo>("usp_Configuration_GetClientCustomerTypes", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<PropertyDescriptionTypeInfo>> GetPropertyDescriptionTypesAsync()
		{
			return await QueryAsync<PropertyDescriptionTypeInfo>("usp_Configuration_GetPropertyDescriptionTypes");
		}

		public async Task<IEnumerable<ContactPurchaseTypeInfo>> GetPurchaseTypesAsync()
		{
			return await QueryAsync<ContactPurchaseTypeInfo>("usp_Configuration_GetPurchaseTypes");
		}

		public async Task<IEnumerable<LeadStatusInfo>> GetLeadStatusesAsync(int? idAccountGroup = null, int? idAccount = null)
		{
			return await QueryAsync<LeadStatusInfo>("usp_Configuration_LeadStatus", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount });
		}

		public async Task<IEnumerable<LeadTypeInfo>> GetLeadTypesAsync(int? idAccountGroup = null, int? idAccount = null)
		{
			return await QueryAsync<LeadTypeInfo>("usp_Configuration_LeadType", new { IdAccountGroup = idAccountGroup, IdAccount = idAccount });
		}

		public ElasticSearchConfigurationInfo GetElasticSearchConfigurationInfoByIdWebsite(int idWebsite)
		{
			return QueryFirstOrDefault<ElasticSearchConfigurationInfo>("usp_Configuration_GetElasticSearchSettingsByIdWebsite", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<ContactSecondaryOwnerConfigurationInfo>> GetContactSecondaryOwnerConfigurationInfoByIdWebsiteAsync(int idWebsite)
		{

			var result = await QueryAsync<dynamic>("usp_Configuration_GetContactSecondaryOwners", new { IdWebsite = idWebsite });
			
			return Slapper.AutoMapper.MapDynamic<ContactSecondaryOwnerConfigurationInfo>(result);
		}

		public async Task<FollowUpLeadConfigurationInfo> GetFollowUpLeadConfigurationInfoByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<FollowUpLeadConfigurationInfo>("usp_Configuration_GetFollowUpLead", new { IdWebsite = idWebsite });
		}

		public async Task<IEnumerable<PropertyPurposeInfo>> GetPropertyPurposesAsync(int idWebsite)
		{
			return await QueryAsync<PropertyPurposeInfo>("usp_Configuration_GetPropertyPurposes", new { IdWebsite = idWebsite });
		}

		public async Task<WidgetsStatsConfigurationInfo> GetWidgetsStatsConfigurationAsyncByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetsStatsConfigurationInfo>("usp_Configuration_GetWidgetsStats", new { IdWebsite = idWebsite });
		}

		public async Task<DashboardWidgetsConfigurationInfo> GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<DashboardWidgetsConfigurationInfo>("usp_Configuration_GetDashboardWidgets", new { IdWebsite = idWebsite });
		}

		public async Task<LeadSummaryWidgetConfigurationInfo> GetLeadSummaryWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<LeadSummaryWidgetConfigurationInfo>("usp_Configuration_GetLeadSummary", new { IdWebsite = idWebsite });
		}


	}
}
