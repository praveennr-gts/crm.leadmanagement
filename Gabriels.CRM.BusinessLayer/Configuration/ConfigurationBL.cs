using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Interceptors.Attributes;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Configuration
{
	public class ConfigurationBL : BaseBL, IConfigurationBL
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationDAL _configurationDAL;
		private readonly IJSSerializer _jsSerializer;
		private readonly IAuthorizationManager _authorizationManager;

		public ConfigurationBL(IConfigurationDAL configurationDAL)
		{
			_configurationDAL = configurationDAL;
		}

		public ConfigurationBL(IApplicationUserProvider applicationUserProvider, IConfigurationDAL configurationDAL, IJSSerializer jsSerializer, IAuthorizationManager authorizationManager)
			: this(configurationDAL)
		{
			_applicationUserProvider = applicationUserProvider;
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
			JToken contactStatus = null,
			JToken templates = null,
			JToken views = null,
			int idAccountGroup = -1, int idAccount = -1)
		{
			// parse the seed configuration
			var configurationJson = JObject.Parse(string.IsNullOrEmpty(configuration) ? "{}" : configuration);

			// if account and account group are specified
			if (idAccount > -1 && idAccountGroup > -1)
			{
				configurationJson.Add("leadType", leadType);
				configurationJson.Add("leadFlag", leadFlag);
				configurationJson.Add("contactStatus", contactStatus);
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
		public int? GetIntValueByKey(string key, Entities.Configuration.Configuration configuration = null)
		{
			if (configuration == null)
			{
				configuration = _applicationUserProvider.GetApplicationUser().Configuration;
			}

			if (!ExistsKeyInConfiguration(key, configuration))
			{
				return null;
			}

			try
			{
				return Convert.ToInt32(configuration.Current[key]);
			}
			// ReSharper disable once EmptyGeneralCatchClause
			catch { }

			return null;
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
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetPropertyTypesAsync(idWebsite);

			return Mapper.Map<IEnumerable<PropertyType>>(result);
		}

		public async Task<IEnumerable<LifeStyle>> GetLifeStylesAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetLifeStylesAsync(idWebsite);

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

		public async Task<IEnumerable<ContactStatus>> GetContactStatusesAsync(int? idAppUserContext = null)
		{
			var result = await _configurationDAL.GetContactStatusesAsync(idAppUserContext);

			return Mapper.Map<IEnumerable<ContactStatus>>(result);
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
			var idAppUserContext = _applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext;

			var result = await _configurationDAL.GetFollowUpLeadConfigurationInfoByIdAppUserContextAsync(idAppUserContext);

			return Mapper.Map<FollowUpLeadConfiguration>(result);
		}

		public async Task<IEnumerable<PropertyPurpose>> GetPropertyPurposesAsync()
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var result = await _configurationDAL.GetPropertyPurposesAsync(idWebsite);

			return Mapper.Map<IEnumerable<PropertyPurpose>>(result);
		}

		public async Task<DashboardWidgetsConfiguration> GetDashboardWidgetsConfigurationAsync(int? idAppUserContext = null)
		{
			var idWebsite = _applicationUserProvider.GetApplicationUser().Website.IdWebsite;

			var dashboardWidgetsConfigurationInfo = await _configurationDAL.GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(idWebsite);

			if (dashboardWidgetsConfigurationInfo == null || string.IsNullOrEmpty(dashboardWidgetsConfigurationInfo.Configuration)) return null;

			var dashboardWidgetsConfiguration = _jsSerializer.Deserialize<DashboardWidgetsConfiguration>(dashboardWidgetsConfigurationInfo.Configuration);

			if (dashboardWidgetsConfiguration.Widgets != null)
			{
				var widgets = dashboardWidgetsConfiguration.Widgets.ToList();
				widgets.RemoveAll(widget => (widget.Permissions != null && widget.Permissions.Any() && !_authorizationManager.IsUserAuthorized(widget.Permissions, idAppUserContext)) || (!String.IsNullOrEmpty(widget.FeatureFlag) && !IsConfigurationFeatureEnabled(widget.FeatureFlag)));
				dashboardWidgetsConfiguration.Widgets = widgets;

			}
			return dashboardWidgetsConfiguration;

		}

		public async Task<WidgetConfiguration> GetLeadSummaryWidgetConfigurationAsync(int idWebsite)
		{

			var result = await _configurationDAL.GetLeadSummaryWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetWidgetsStatsConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetWidgetsStatsConfigurationByIdWebsiteAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);
		}

		public async Task<WidgetConfiguration> GetDuplicatedContactsWidgetConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetDuplicatedContactsWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetDuplicatedContactsNotificationWidgetConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetDuplicatedContactsNotificationWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetRecentInquiriesWidgetConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetRecentInquiriesWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetSalesPipelineWidgetConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetSalesPipelineWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetCalendarEventsWidgetConfigurationAsync(int idWebsite)
		{

			var result = await _configurationDAL.GetCalendarEventsWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetNewListingsWidgetConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetNewListingsWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetMarketPulseWidgetConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetMarketPulseWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);

		}

		public async Task<WidgetConfiguration> GetNewsWidgetConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetNewsWidgetConfigurationAsync(idWebsite);

			return Mapper.Map<WidgetConfiguration>(result);
		}

		public async Task<ValidatorConfiguration> GetValidatorConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetValidatorConfigurationAsync(idWebsite);

			return Mapper.Map<ValidatorConfiguration>(result);
		}

		public async Task<DocuSignConfiguration> GetDocuSignConfigurationAsync(int idWebsite)
		{
			var result = await _configurationDAL.GetDocuSignConfigurationAsync(idWebsite);

			return Mapper.Map<DocuSignConfiguration>(result);
		}

		public async Task<IEnumerable<string>> GetContactTitlesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _configurationDAL.GetContactTitlesAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<string>>(result);
		}

		public async Task<IEnumerable<UserStatus>> GetUserStatusesAsync()
		{
			var result = await _configurationDAL.GetUserStatusesAsync();

			return Mapper.Map<IEnumerable<UserStatus>>(result);
		}

		public async Task<IEnumerable<int>> GetBuyerTypesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _configurationDAL.GetBuyerTypesAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<int>>(result);
		}

		public IEnumerable<int> GetIdClientsForListings()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return user.RegionalIdClientsForListings != null && user.RegionalIdClientsForListings.Any()
				? user.RegionalIdClientsForListings
				: new[] { user.Website.ClientIdWebsite };
		}

		public async Task<ContactManagerColumnsConfiguration> GetContactManagerColumnsConfigurationAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _configurationDAL.GetContactManagerColumnsConfigurationAsync(user.Website.IdWebsite);

			return Mapper.Map<ContactManagerColumnsConfiguration>(result);
		}

		public async Task<IEnumerable<ListingEntryType>> GetListingEntryTypesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _configurationDAL.GetListingEntryTypesAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<ListingEntryType>>(result);
		}
		
		public async Task<IEnumerable<AlertType>> GetAlertTypesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _configurationDAL.GetAlertTypesAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<AlertType>>(result);
		}
		
		public async Task<IEnumerable<LevelOfInterest>> GetLevelOfInterestAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _configurationDAL.GetLevelOfInterestAsync(user.Website.IdWebsite);

			return Mapper.Map<IEnumerable<LevelOfInterest>>(result);
		}

		public async Task<IEnumerable<LeadType>> GetLeadTypeByContextAsync(ApplicationUser user)
		{
			var websiteName = user.Website.WebsiteUrl?.Replace("www.", string.Empty).Split('?')[0];

			var idAccountGroup = user.CurrentContext.IdAccountGroup;
			var result = await _configurationDAL.GetLeadTypeByContextAsync(user.CurrentContext.IdAppUserContext);

			var leadTypes = Mapper.Map<IEnumerable<LeadType>>(result).ToList();
			if (!leadTypes.Any())
			{
				return leadTypes;
			}

			var useWebsiteNameForWebLeadType = !string.IsNullOrEmpty(websiteName) &&
			                                   idAccountGroup != 10 &&
			                                   idAccountGroup != 170;
			foreach (var lt in leadTypes)
			{
				lt.Name = useWebsiteNameForWebLeadType && lt.IdLeadType == 10
					? websiteName
					: lt.Name;					
			}

			return leadTypes;
		}

		public async Task<string> GetMenuLinksAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _configurationDAL.GetMenuLinksAsync(user.CurrentContext.AccountHierarchy);
		}

		public async Task<string> GetOffice365SyncConfigurationAsync(int? idWebsite)
		{
			if (idWebsite == null)
			{
				var user = _applicationUserProvider.GetApplicationUser();
				idWebsite = user.Website.IdWebsite;
			}
			return await _configurationDAL.GetOffice365SyncConfigurationAsync((int) idWebsite);
		}

		public async Task<string> GetGoogleSyncConfigurationAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _configurationDAL.GetGoogleSyncConfigurationAsync(user.Website.IdWebsite);
		}

		public async Task<StripePayment> GetConfigurationPaymentTypeAsync(PaymentType paymentType)
		{
			var paymentTypeName = Enum.GetName(typeof(PaymentType), paymentType);
			var result = await _configurationDAL.GetConfigurationPaymentTypeAsync(paymentTypeName);

			return Mapper.Map<StripePayment>(result);
		}

		public async Task<StripePayment> GetConfigurationPaymentTypeByProductIdAsync(string productId)
		{
			var result = await _configurationDAL.GetConfigurationPaymentTypeByProductIdAsync(productId);

			return Mapper.Map<StripePayment>(result);
		}
		
		public async Task<int> AddPaymentLogEntryAsync(int idAppUser, int idPaymentType, string idListing, string subscriptionId)
		{
			return await _configurationDAL.AddPaymentLogEntryAsync(idAppUser, idPaymentType, idListing, subscriptionId);
		}

		public async Task<PaymentLog> GetPaymentLogEntryAsync(string stripeSessionId)
		{
			var result = await _configurationDAL.GetPaymentLogEntryAsync(stripeSessionId);
			return Mapper.Map<PaymentLog>(result);
		}

		public async Task<PaymentLog> GetSubscriptionByIdAsync(string subscriptionId)
		{
			var result = await _configurationDAL.GetSubscriptionByIdAsync(subscriptionId);
			return Mapper.Map<PaymentLog>(result);
		}

		public async Task<int> UpdatePaymentLogEntryAsync(string invoiceId,
			string invoiceStatus, string subscriptionId, string paymentStatus, string paymentIntentStatus,
			DateTime? subscriptionEndDate)
		{
			return await _configurationDAL.UpdatePaymentLogEntryAsync(invoiceId, invoiceStatus,
				subscriptionId, paymentStatus, paymentIntentStatus, subscriptionEndDate);
		}

        public async Task<int> UpdateSubscriptionEndDateAsync(string subscriptionId, string paymentStatus, DateTime subscriptionEndDate)
        {
            return await _configurationDAL.UpdateSubscriptionEndDateAsync(subscriptionId, paymentStatus, subscriptionEndDate);
        }

        public async Task<int> CancelSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate)
		{
			return await _configurationDAL.CancelSubscriptionAsync(subscriptionId, subscriptionEndDate);
		}

		public async Task<int> MarkUncollectibleSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate)
		{
			return await _configurationDAL.MarkUncollectibleSubscriptionAsync(subscriptionId, subscriptionEndDate);
		}

		public async Task<CampaignEmailLimits> GetCampaignEmailLimitsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _configurationDAL.GetCampaignEmailLimitsAsync(user.CurrentContext.IdAppUserContext);
			return Mapper.Map<CampaignEmailLimits>(result);
		}
		
		public async Task<IEnumerable<RegistrationCity>> GetRegisterUserCitiesAsync()
		{
			var result = await _configurationDAL.GetRegisterUserCitiesAsync();
			return Mapper.Map<IEnumerable<RegistrationCity>>(result);
		}

		public async Task<IEnumerable<ConfigPaymentType>> GetPaymentTypesAsync()
		{
			var result = await _configurationDAL.GetPaymentTypesAsync();
			return Mapper.Map<IEnumerable<ConfigPaymentType>>(result);
		}

		public async Task<ListingEnhancementConfiguration> GetListingEnhancementConfigurationAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _configurationDAL.GetListingEnhancementConfigurationAsync(user.Website.IdWebsite);

			return Mapper.Map<ListingEnhancementConfiguration>(result);
		}
		
		public async Task<IEnumerable<int>> GetActiveIdWebsitesAsync()
		{

			return await _configurationDAL.GetActiveIdWebsitesAsync();
		}

		public async Task<bool> CheckConfigurationFeatureByIdWebsiteAsync(int idWebsite, string key)
		{
			return await _configurationDAL.CheckConfigurationFeatureByIdWebsiteAsync(idWebsite, key);
		}

		public async Task<IEnumerable<PhoneType>> GetPhoneTypesAsync()
		{
			var result = await _configurationDAL.GetPhoneTypesAsync();
			return Mapper.Map<IEnumerable<PhoneType>>(result);
		}

        public async Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing)
        {
            return await _configurationDAL.CheckPaymentAsPaidByPaymentTypeAsync(idPaymentType, idAppUser, idListing);
        }		

		public async Task<IEnumerable<KeyValuePair<int, string>>> GetTaskStatusesAsync()
		{
			return await _configurationDAL.GetTaskStatusesAsync();
		}

		public async Task<IEnumerable<KeyValuePair<int, string>>> GetTaskPrioritiesAsync()
		{
			return await _configurationDAL.GetTaskPrioritiesAsync();
		}

        public async Task<bool> CheckSubscriptionPlanAsUpgradeAsync(int subscriptionPlanType, int idAppUser, string idListing)
        {
            return await _configurationDAL.CheckSubscriptionPlanAsUpgradeAsync(subscriptionPlanType, idAppUser, idListing);
        }

        public async Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing)
        {
            return await _configurationDAL.GetMonthlyPlanSubscriptionIdForCancelAsync(idAppUser, idListing);
        }

        public async Task<IEnumerable<PaymentLog>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId)
        {
            var result = await _configurationDAL.GetMultipleSubscriptionsForCancelByIdAsync(subscriptionId);
            return Mapper.Map<IEnumerable<PaymentLog>>(result);
        }
    }
}
