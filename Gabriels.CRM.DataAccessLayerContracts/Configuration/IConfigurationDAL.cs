using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Configuration
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IConfigurationDAL
	{
		Task<IEnumerable<PropertyTypeInfo>> GetPropertyTypesAsync(int idWebsite);

		Task<IEnumerable<LifeStyleInfo>> GetLifeStylesAsync(int idWebsite);

		Task<IEnumerable<ChannelInfo>> GetChannelsAsync();

		Task<IEnumerable<ClientCustomerTypeInfo>> GetClientCustomerTypesAsync(int? idWebsite = null);

		Task<IEnumerable<PropertyDescriptionTypeInfo>> GetPropertyDescriptionTypesAsync();

		Task<IEnumerable<ContactPurchaseTypeInfo>> GetPurchaseTypesAsync();

		Task<IEnumerable<ContactStatusInfo>> GetContactStatusesAsync(int? idAppUserContext = null);

		Task<IEnumerable<LeadTypeInfo>> GetLeadTypesAsync(int? idAccountGroup = null, int? idAccount = null);

		ElasticSearchConfigurationInfo GetElasticSearchConfigurationInfoByIdWebsite(int idWebsite);

		Task<IEnumerable<ContactSecondaryOwnerConfigurationInfo>>
			GetContactSecondaryOwnerConfigurationInfoByIdWebsiteAsync(int idWebsite);

		Task<FollowUpLeadConfigurationInfo> GetFollowUpLeadConfigurationInfoByIdAppUserContextAsync(
			int idAppUserContext);

		Task<IEnumerable<PropertyPurposeInfo>> GetPropertyPurposesAsync(int idWebsite);


		Task<DashboardWidgetsConfigurationInfo> GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetLeadSummaryWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetWidgetsStatsConfigurationByIdWebsiteAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetDuplicatedContactsWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetDuplicatedContactsNotificationWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetRecentInquiriesWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetSalesPipelineWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetCalendarEventsWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetNewListingsWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetMarketPulseWidgetConfigurationAsync(int idWebsite);

		Task<WidgetConfigurationInfo> GetNewsWidgetConfigurationAsync(int idWebsite);

		Task<ValidatorConfigurationInfo> GetValidatorConfigurationAsync(int idWebsite);

		Task<DocuSignConfigurationInfo> GetDocuSignConfigurationAsync(int idWebsite);

		Task<IEnumerable<string>> GetContactTitlesAsync(int idWebsite);

		Task<IEnumerable<UserStatusInfo>> GetUserStatusesAsync();

		Task<IEnumerable<int>> GetBuyerTypesAsync(int idWebsite);

		Task<GetCustomSiteVariablesInfo> GetCustomSiteVariablesAsync(int idWebsite);

		Task<ContactManagerColumnsConfigurationInfo> GetContactManagerColumnsConfigurationAsync(int idWebsite);

		Task<IEnumerable<ListingEntryTypeInfo>> GetListingEntryTypesAsync(int idWebsite);

		Task<IEnumerable<AlertTypeInfo>> GetAlertTypesAsync(int idWebsite);

		Task<IEnumerable<LevelOfInterestInfo>> GetLevelOfInterestAsync(int idWebsite);

		Task<IEnumerable<LeadTypeInfo>> GetLeadTypeByContextAsync(int idAppUserContext);

		Task<string> GetMenuLinksAsync(string accountHierarchy);

		Task<string> GetOffice365SyncConfigurationAsync(int idWebsite);

		Task<string> GetGoogleSyncConfigurationAsync(int idWebsite);

		Task<StripePaymentInfo> GetConfigurationPaymentTypeAsync(string paymentType);

		Task<StripePaymentInfo> GetConfigurationPaymentTypeByProductIdAsync(string productId);

		Task<int> AddPaymentLogEntryAsync(int idAppUser, int idPaymentType, string idListing, string subscriptionId);

		Task<PaymentLogInfo> GetPaymentLogEntryAsync(string stripeSessionId);

		Task<PaymentLogInfo> GetSubscriptionByIdAsync(string subscriptionId);

		Task<int> UpdatePaymentLogEntryAsync(string invoiceId, string invoiceStatus,
			string subscriptionId, string paymentStatus, string paymentIntentStatus, DateTime? subscriptionEndDate);

		Task<int> UpdateSubscriptionEndDateAsync(string subscriptionId, string paymentStatus, DateTime subscriptionEndDate);

        Task<int> CancelSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate);

		Task<int> MarkUncollectibleSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate);

		Task<CampaignEmailLimitsInfo> GetCampaignEmailLimitsAsync(int idAppUserContext);

		Task<IEnumerable<RegistrationCityInfo>> GetRegisterUserCitiesAsync();

		Task<IEnumerable<ConfigPaymentTypeInfo>> GetPaymentTypesAsync();

		Task<ListingEnhancementConfigurationInfo> GetListingEnhancementConfigurationAsync(int idWebsite);

		Task<IEnumerable<int>> GetActiveIdWebsitesAsync();

		Task<bool> CheckConfigurationFeatureByIdWebsiteAsync(int idWebsite, string key);

		Task<IEnumerable<PhoneTypeInfo>> GetPhoneTypesAsync();

		Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing);

		Task<IEnumerable<KeyValuePair<int, string>>> GetTaskStatusesAsync();

		Task<IEnumerable<KeyValuePair<int, string>>> GetTaskPrioritiesAsync();

		Task<bool> CheckSubscriptionPlanAsUpgradeAsync(int subscriptionPlanType, int idAppUser, string idListing);

        Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing);

		Task<IEnumerable<PaymentLogInfo>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId);
    }
}
