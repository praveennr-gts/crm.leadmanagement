using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Interceptors.Attributes;

namespace Gabriels.CRM.BusinessLayer.Configuration
{
	public class ConfigurationBL : BaseBL, IConfigurationBL
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationDAL _configurationDAL;
		private readonly IJSSerializer _jsSerializer;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;
		private readonly IAuthorizationManager _authorizationManager;

		private const string dashboardWidgetsConfigurationCacheKeyFormat = "dashboardWidgetsConfig_idwebsite_{0}";

		public ConfigurationBL(IConfigurationDAL configurationDAL)
		{
			_configurationDAL = configurationDAL;
		}
		public ConfigurationBL(IApplicationUserProvider applicationUserProvider, IConfigurationDAL configurationDAL, IDynamicDataProviderFactory dynamicDataProviderFactory, IJSSerializer jsSerializer, IAuthorizationManager authorizationManager)
		{
			_applicationUserProvider = applicationUserProvider;
			_configurationDAL = configurationDAL;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
			_jsSerializer = jsSerializer;
			_authorizationManager = authorizationManager;
		}

		public ConfigurationBL(IApplicationUserProvider applicationUserProvider, IConfigurationDAL configurationDAL)
			: this(configurationDAL)
		{
			_applicationUserProvider = applicationUserProvider;
		}

		[BypassCacheAttribute]
		public string GetJsonConfiguration(Entities.Configuration.Configuration configuration)
		{
			return configuration != null ? JsonConvert.SerializeObject(configuration.Current) : "null";
		}

		[BypassCacheAttribute]
		public Entities.Configuration.Configuration GetConfiguration(string configuration = "{}",
			JToken leadType = null,
			JToken leadFlag = null,
			JToken leadStatus = null,
			JToken templates = null,
			JToken views = null,
			int idAccountGroup = -1, int idAccount = -1)
		{
			// parse the seed configuration
			var configurationJson = JObject.Parse(configuration);

			// if account and account group are specified
			if (idAccount > -1 && idAccountGroup > -1)
			{
				configurationJson.Add("leadType", leadType);
				configurationJson.Add("leadFlag", leadFlag);
				configurationJson.Add("leadStatus", leadStatus);
			}

			// add website custom templates if they exist
			if (templates != null)
			{
				configurationJson.Add("templates", templates);
			}

			// add website custom views if they exist
			if (views != null)
			{
				configurationJson.Add("views", views);
			}

			// get the default configuration JSON
			var defaultConfigurationJson = JObject.FromObject(Entities.Configuration.Configuration.DefaultConfiguration);

			// merge account features with user features
			defaultConfigurationJson.Merge(configurationJson, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Union });

			// return the current configuration
			return new Entities.Configuration.Configuration { Current = defaultConfigurationJson.ToObject<Dictionary<string, object>>() };
		}

		[BypassCacheAttribute]
		public bool IsConfigurationFeatureEnabled(string key, Entities.Configuration.Configuration configuration = null)
		{
			if (configuration == null)
			{
				configuration = _applicationUserProvider.GetApplicationUser().Configuration;
			}

			return ExistsKeyInConfiguration(key, configuration) && Convert.ToBoolean(configuration.Current[key]);
		}

		[BypassCacheAttribute]
		public bool ExistsKeyInConfiguration(string key, Entities.Configuration.Configuration configuration = null)
		{
			if (configuration == null)
			{
				configuration = _applicationUserProvider.GetApplicationUser().Configuration;
			}

			return configuration != null && configuration.Current.ContainsKey(key);
		}

		[BypassCacheAttribute]
		public bool AllowAgentAccessBrokerContacts(Entities.Configuration.Configuration configuration = null)
		{
			if (!ExistsKeyInConfiguration(FeatureFlags.AllowAgentAccessBrokerContacts, configuration))
			{
				return false;
			}

			return IsConfigurationFeatureEnabled(FeatureFlags.AllowAgentAccessBrokerContacts, configuration);
		}

		[BypassCacheAttribute]
		public bool AllowBrokerAccessAgentContacts(Entities.Configuration.Configuration configuration = null)
		{
			if (!ExistsKeyInConfiguration(FeatureFlags.AllowBrokerAccessAgentContacts, configuration))
			{
				return true;
			}

			return IsConfigurationFeatureEnabled(FeatureFlags.AllowBrokerAccessAgentContacts, configuration);
		}

		public async Task<IEnumerable<PropertyType>> GetPropertyTypesAsync()
		{
			var result = await _configurationDAL.GetPropertyTypesAsync();

			return Mapper.Map<IEnumerable<PropertyType>>(result);
		}

		public async Task<IEnumerable<LifeStyle>> GetLifeStylesAsync()
		{
			var result = await _configurationDAL.GetLifeStylesAsync();

			return Mapper.Map<IEnumerable<LifeStyle>>(result);
		}

		public async Task<IEnumerable<Channel>> GetChannelsAsync()
		{
			var result = await _configurationDAL.GetChannelsAsync();

			return Mapper.Map<IEnumerable<Channel>>(result);
		}

		public async Task<IEnumerable<ClientCustomerType>> GetClientCustomerTypesAsync(int? idWebsite = null)
		{
			var result = await _configurationDAL.GetClientCustomerTypesAsync(idWebsite);

			return Mapper.Map<IEnumerable<ClientCustomerType>>(result);
		}

		public async Task<IEnumerable<PropertyDescriptionType>> GetPropertyDescriptionTypesAsync()
		{
			var result = await _configurationDAL.GetPropertyDescriptionTypesAsync();

			return Mapper.Map<IEnumerable<PropertyDescriptionType>>(result);
		}

		public async Task<IEnumerable<ContactPurchaseType>> GetPurchaseTypesAsync()
		{
			var result = await _configurationDAL.GetPurchaseTypesAsync();

			return Mapper.Map<IEnumerable<ContactPurchaseType>>(result);
		}

		public async Task<IEnumerable<LeadStatus>> GetLeadStatusesAsync(int? idAccountGroup = null, int? idAccount = null)
		{
			var result = await _configurationDAL.GetLeadStatusesAsync(idAccountGroup, idAccount);

			return Mapper.Map<IEnumerable<LeadStatus>>(result);
		}

		public async Task<IEnumerable<LeadType>> GetLeadTypesAsync(int? idAccountGroup = null, int? idAccount = null)
		{
			var result = await _configurationDAL.GetLeadTypesAsync(idAccountGroup, idAccount);

			return Mapper.Map<IEnumerable<LeadType>>(result);
		}

		public async Task<IEnumerable<ContactSecondaryOwnerConfiguration>> GetContactSecondaryOwnerConfigurationInfoAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetContactSecondaryOwnerConfigurationInfoByIdWebsiteAsync(idWebsite);

			return Mapper.Map<IEnumerable<ContactSecondaryOwnerConfiguration>>(result);
		}

		public async Task<FollowUpLeadConfiguration> GetFollowUpLeadConfigurationInfoAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetFollowUpLeadConfigurationInfoByIdWebsiteAsync(idWebsite);

			return Mapper.Map<FollowUpLeadConfiguration>(result);
		}

		public async Task<IEnumerable<PropertyPurpose>> GetPropertyPurposesAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetPropertyPurposesAsync(idWebsite);

			return Mapper.Map<IEnumerable<PropertyPurpose>>(result);
		}

		public async Task<DashboardWidgetsConfiguration> GetDashboardWidgetsConfigurationAsync()
		{
			var appUser = _applicationUserProvider.GetApplicationUser();
			var idWebsite = appUser.Website.IdWebsite;


			var dashboardWidgetsConfigurationCacheKey = string.Format(dashboardWidgetsConfigurationCacheKeyFormat, _applicationUserProvider.GetApplicationUser().Website.IdWebsite);

			var dashboardWidgetsConfiguration = (DashboardWidgetsConfiguration)_dynamicDataProviderFactory.CacheDataProvider[dashboardWidgetsConfigurationCacheKey];

			if (dashboardWidgetsConfiguration != null) return dashboardWidgetsConfiguration;

			var dashboardWidgetsConfigurationInfo = await _configurationDAL.GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(idWebsite);

			if (dashboardWidgetsConfigurationInfo == null || string.IsNullOrEmpty(dashboardWidgetsConfigurationInfo.Json)) return null;

			dashboardWidgetsConfiguration = _jsSerializer.Deserialize<DashboardWidgetsConfiguration>(dashboardWidgetsConfigurationInfo.Json);

			if (dashboardWidgetsConfiguration.Widgets != null)
			{
				var widgets = dashboardWidgetsConfiguration.Widgets.ToList();
				widgets.RemoveAll(widget => (widget.Permissions != null && widget.Permissions.Any() && !_authorizationManager.IsUserAuthorized(widget.Permissions)) || (!String.IsNullOrEmpty(widget.FeatureFlag) && !IsConfigurationFeatureEnabled(widget.FeatureFlag)));
				dashboardWidgetsConfiguration.Widgets = widgets;

			}

			_dynamicDataProviderFactory.CacheDataProvider[dashboardWidgetsConfigurationCacheKey] = dashboardWidgetsConfiguration;

			return dashboardWidgetsConfiguration;

		}
		
		public async Task<WidgetConfiguration> GetLeadSummaryWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetLeadSummaryWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetWidgetsStatsConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetWidgetsStatsConfigurationByIdWebsiteAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);
		}

		public async Task<WidgetConfiguration> GetDuplicatedContactsWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetDuplicatedContactsWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetDuplicatedContactsNotificationWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetDuplicatedContactsNotificationWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}
		
		public async Task<WidgetConfiguration> GetRecentInquiriesWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetRecentInquiriesWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetSalesPipelineWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetSalesPipelineWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetCalendarEventsWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetCalendarEventsWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetNewListingsWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetNewListingsWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetMarketPulseWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetMarketPulseWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetNewsWidgetConfigurationAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetNewsWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);
		}


	}

}
