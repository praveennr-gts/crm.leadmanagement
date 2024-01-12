using System;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Interceptors.Setup;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Configuration
{
	[Intercept(InterceptorService.Security)]
	public interface IConfigurationBL
	{
		string GetJsonConfiguration(Entities.Configuration.Configuration configuration);


		Entities.Configuration.Configuration GetConfiguration(string configuration = "{}",
			JToken leadType = null,
			JToken leadFlag = null,
			JToken contactStatus = null,
			JToken templates = null,
			JToken views = null,
			int idAccountGroup = -1, int idAccount = -1);

		bool IsConfigurationFeatureEnabled(string key, Entities.Configuration.Configuration configuration = null);

		bool ExistsKeyInConfiguration(string key, Entities.Configuration.Configuration configuration = null);

		int? GetIntValueByKey(string key, Entities.Configuration.Configuration configuration = null);

		bool AllowBrokerAccessAgentContacts(Entities.Configuration.Configuration configuration = null);

		Task<IEnumerable<PropertyType>> GetPropertyTypesAsync();

		Task<IEnumerable<LifeStyle>> GetLifeStylesAsync();

		Task<IEnumerable<Channel>> GetChannelsAsync();

		Task<IEnumerable<ClientCustomerType>> GetClientCustomerTypesAsync(int? idWebsite = null);

		Task<IEnumerable<PropertyDescriptionType>> GetPropertyDescriptionTypesAsync();

		Task<IEnumerable<ContactPurchaseType>> GetPurchaseTypesAsync();

		Task<IEnumerable<ContactStatus>> GetContactStatusesAsync(int? idAppUserContext = null);

		Task<IEnumerable<LeadType>> GetLeadTypesAsync(int? idAccountGroup = null, int? idAccount = null);

		Task<IEnumerable<ContactSecondaryOwnerConfiguration>> GetContactSecondaryOwnerConfigurationInfoAsync();

		Task<FollowUpLeadConfiguration> GetFollowUpLeadConfigurationInfoAsync();

		Task<IEnumerable<PropertyPurpose>> GetPropertyPurposesAsync();

		Task<DashboardWidgetsConfiguration> GetDashboardWidgetsConfigurationAsync(int? idAppUserContext = null);

		Task<WidgetConfiguration> GetLeadSummaryWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetWidgetsStatsConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetDuplicatedContactsWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetDuplicatedContactsNotificationWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetRecentInquiriesWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetSalesPipelineWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetCalendarEventsWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetNewListingsWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetMarketPulseWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfiguration> GetNewsWidgetConfigurationAsync(int idWebsite);

		Task<ValidatorConfiguration> GetValidatorConfigurationAsync(int idWebsite);

		Task<DocuSignConfiguration> GetDocuSignConfigurationAsync(int idWebsite);

		Task<IEnumerable<string>> GetContactTitlesAsync();

		Task<IEnumerable<UserStatus>> GetUserStatusesAsync();

		Task<IEnumerable<int>> GetBuyerTypesAsync();

		IEnumerable<int> GetIdClientsForListings();

		Task<ContactManagerColumnsConfiguration> GetContactManagerColumnsConfigurationAsync();

		Task<IEnumerable<ListingEntryType>> GetListingEntryTypesAsync();

		Task<IEnumerable<AlertType>> GetAlertTypesAsync();

		Task<IEnumerable<LevelOfInterest>> GetLevelOfInterestAsync();

		Task<IEnumerable<LeadType>> GetLeadTypeByContextAsync(ApplicationUser user);

		Task<string> GetMenuLinksAsync();

		Task<string> GetOffice365SyncConfigurationAsync(int? idWebsite);

		Task<string> GetGoogleSyncConfigurationAsync();

		Task<StripePayment> GetConfigurationPaymentTypeAsync(PaymentType paymentType);

		Task<StripePayment> GetConfigurationPaymentTypeByProductIdAsync(string productId);

		Task<int> AddPaymentLogEntryAsync(int idAppUser, int idPaymentType, string idListing, string subscriptionId);

		Task<PaymentLog> GetPaymentLogEntryAsync(string stripeSessionId);

		Task<PaymentLog> GetSubscriptionByIdAsync(string subscriptionId);

		Task<int> UpdatePaymentLogEntryAsync(string invoiceId, string invoiceStatus,
			string subscriptionId, string paymentStatus, string paymentIntentStatus, DateTime? subscriptionEndDate);

		Task<int> UpdateSubscriptionEndDateAsync(string subscriptionId, string paymentStatus, DateTime subscriptionEndDate);

        Task<int> CancelSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate);

		Task<int> MarkUncollectibleSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate);

		Task<CampaignEmailLimits> GetCampaignEmailLimitsAsync();

		Task<IEnumerable<RegistrationCity>> GetRegisterUserCitiesAsync();

		Task<IEnumerable<ConfigPaymentType>> GetPaymentTypesAsync();

		Task<ListingEnhancementConfiguration> GetListingEnhancementConfigurationAsync();
		
		Task<IEnumerable<int>> GetActiveIdWebsitesAsync();

		Task<bool> CheckConfigurationFeatureByIdWebsiteAsync(int idWebsite, string key);

		Task<IEnumerable<PhoneType>> GetPhoneTypesAsync();

		Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing);

		Task<IEnumerable<KeyValuePair<int, string>>> GetTaskStatusesAsync();

		Task<IEnumerable<KeyValuePair<int, string>>> GetTaskPrioritiesAsync();

		Task<bool> CheckSubscriptionPlanAsUpgradeAsync(int subscriptionPlanType, int idAppUser, string idListing);

        Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing);

		Task<IEnumerable<PaymentLog>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId);
    }
}
