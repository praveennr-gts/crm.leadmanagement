using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;
using Newtonsoft.Json.Linq;

namespace Gabriels.CRM.BusinessLayer.Configuration
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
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

		bool IsConfigurationFeatureEnabled(string key, Entities.Configuration.Configuration configuration = null);

		bool ExistsKeyInConfiguration(string key, Entities.Configuration.Configuration configuration = null);

		bool AllowAgentAccessBrokerContacts(Entities.Configuration.Configuration configuration = null);

		bool AllowBrokerAccessAgentContacts(Entities.Configuration.Configuration configuration = null);

		Task<IEnumerable<PropertyType>> GetPropertyTypesAsync();
		
		Task<IEnumerable<LifeStyle>> GetLifeStylesAsync();
		
		Task<IEnumerable<Channel>> GetChannelsAsync();
		
		Task<IEnumerable<ClientCustomerType>> GetClientCustomerTypesAsync(int? idWebsite = null);
		
		Task<IEnumerable<PropertyDescriptionType>> GetPropertyDescriptionTypesAsync();
		
		Task<IEnumerable<ContactPurchaseType>> GetPurchaseTypesAsync();
		
		Task<IEnumerable<LeadStatus>> GetLeadStatusesAsync(int? idAccountGroup = null, int? idAccount = null);
		
		Task<IEnumerable<LeadType>> GetLeadTypesAsync(int? idAccountGroup = null, int? idAccount = null);

		Task<IEnumerable<ContactSecondaryOwnerConfiguration>> GetContactSecondaryOwnerConfigurationInfoAsync();

		Task<FollowUpLeadConfiguration> GetFollowUpLeadConfigurationInfoAsync();

		Task<IEnumerable<PropertyPurpose>> GetPropertyPurposesAsync();

		Task<DashboardWidgetsConfiguration> GetDashboardWidgetsConfigurationAsync();

		Task<WidgetConfiguration> GetLeadSummaryWidgetConfigurationAsync();

		Task<WidgetConfiguration> GetWidgetsStatsConfigurationAsync();

		Task<WidgetConfiguration> GetDuplicatedContactsWidgetConfigurationAsync();

		Task<WidgetConfiguration> GetDuplicatedContactsNotificationWidgetConfigurationAsync();

		Task<WidgetConfiguration> GetRecentInquiriesWidgetConfigurationAsync();
		
		Task<WidgetConfiguration> GetSalesPipelineWidgetConfigurationAsync();

		Task<WidgetConfiguration> GetCalendarEventsWidgetConfigurationAsync();

		Task<WidgetConfiguration> GetNewListingsWidgetConfigurationAsync();

		Task<WidgetConfiguration> GetMarketPulseWidgetConfigurationAsync();

		Task<WidgetConfiguration> GetNewsWidgetConfigurationAsync();



	}
}
