using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.DataAccessLayerContracts.Configuration
{
	[Intercept(InterceptorService.Security)]
	public interface IConfigurationDAL
	{
		Task<IEnumerable<PropertyTypeInfo>> GetPropertyTypesAsync();
		
		Task<IEnumerable<LifeStyleInfo>> GetLifeStylesAsync();
		
		Task<IEnumerable<ChannelInfo>> GetChannelsAsync();
		
		Task<IEnumerable<ClientCustomerTypeInfo>> GetClientCustomerTypesAsync(int? idWebsite = null);
		
		Task<IEnumerable<PropertyDescriptionTypeInfo>> GetPropertyDescriptionTypesAsync();

		Task<IEnumerable<ContactPurchaseTypeInfo>> GetPurchaseTypesAsync();

		Task<IEnumerable<LeadStatusInfo>> GetLeadStatusesAsync(int? idAccountGroup = null, int? idAccount = null);

		Task<IEnumerable<LeadTypeInfo>> GetLeadTypesAsync(int? idAccountGroup = null, int? idAccount = null);

		ElasticSearchConfigurationInfo GetElasticSearchConfigurationInfoByIdWebsite(int idWebsite);

		Task<IEnumerable<ContactSecondaryOwnerConfigurationInfo>> GetContactSecondaryOwnerConfigurationInfoByIdWebsiteAsync(int idWebsite);

		Task<FollowUpLeadConfigurationInfo> GetFollowUpLeadConfigurationInfoByIdWebsiteAsync(int idWebsite);

		Task<IEnumerable<PropertyPurposeInfo>> GetPropertyPurposesAsync(int idWebsite);

		Task<WidgetsStatsConfigurationInfo> GetWidgetsStatsConfigurationAsyncByIdWebsiteAsync(int idWebsite);

		Task<DashboardWidgetsConfigurationInfo> GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(int idWebsite);

		Task<LeadSummaryWidgetConfigurationInfo> GetLeadSummaryWidgetConfigurationAsync(int idWebsite); 
	}
}
