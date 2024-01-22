using Gabriels.CRM.Common.Interceptors.Attributes;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Configuration
{
	class ConfigurationDAL : BaseDataAccessLayer, IConfigurationDAL
	{
		public ConfigurationDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<PropertyTypeInfo>> GetPropertyTypesAsync(int idWebsite)
		{
			return await QueryAsync<PropertyTypeInfo>("usp_Configuration_GetPropertyTypes", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<IEnumerable<LifeStyleInfo>> GetLifeStylesAsync(int idWebsite)
		{
			return await QueryAsync<LifeStyleInfo>("usp_Configuration_GetLifeStyles", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<IEnumerable<ChannelInfo>> GetChannelsAsync()
		{
			return await QueryAsync<ChannelInfo>("usp_Configuration_GetChannels");
		}

		public async Task<IEnumerable<ClientCustomerTypeInfo>> GetClientCustomerTypesAsync(int? idWebsite = null)
		{
			return await QueryAsync<ClientCustomerTypeInfo>("usp_Configuration_GetClientCustomerTypes", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<IEnumerable<PropertyDescriptionTypeInfo>> GetPropertyDescriptionTypesAsync()
		{
			return await QueryAsync<PropertyDescriptionTypeInfo>("usp_Configuration_GetPropertyDescriptionTypes");
		}

		public async Task<IEnumerable<ContactPurchaseTypeInfo>> GetPurchaseTypesAsync()
		{
			return await QueryAsync<ContactPurchaseTypeInfo>("usp_Configuration_GetPurchaseTypes");
		}

		[BypassCache]
		public async Task<IEnumerable<ContactStatusInfo>> GetContactStatusesAsync(int? idAppUserContext = null)
		{
			return await QueryAsync<ContactStatusInfo>("usp_Configuration_GetContactStatus", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<IEnumerable<LeadTypeInfo>> GetLeadTypesAsync(int? idAccountGroup = null,
			int? idAccount = null)
		{
			return await QueryAsync<LeadTypeInfo>("usp_Configuration_LeadType", new
			{
				IdAccountGroup = idAccountGroup, IdAccount = idAccount
			});
		}

		public ElasticSearchConfigurationInfo GetElasticSearchConfigurationInfoByIdWebsite(int idWebsite)
		{
			return QueryFirstOrDefault<ElasticSearchConfigurationInfo>(
				"usp_Configuration_GetElasticSearchSettingsByIdWebsite", new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<IEnumerable<ContactSecondaryOwnerConfigurationInfo>>
			GetContactSecondaryOwnerConfigurationInfoByIdWebsiteAsync(int idWebsite)
		{

			var result = await QueryAsync<dynamic>("usp_Configuration_GetContactSecondaryOwners", new
			{
				IdWebsite = idWebsite
			});

			return Slapper.AutoMapper.MapDynamic<ContactSecondaryOwnerConfigurationInfo>(result);
		}

		public async Task<FollowUpLeadConfigurationInfo> GetFollowUpLeadConfigurationInfoByIdAppUserContextAsync(
			int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<FollowUpLeadConfigurationInfo>("usp_Configuration_GetFollowUpLead",
				new
				{
					IdAppUserContext = idAppUserContext
				});
		}

		public async Task<IEnumerable<PropertyPurposeInfo>> GetPropertyPurposesAsync(int idWebsite)
		{
			return await QueryAsync<PropertyPurposeInfo>("usp_Configuration_GetPropertyPurposes", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<DashboardWidgetsConfigurationInfo> GetDashboardWidgetsConfigurationAsyncByIdWebsiteAsync(
			int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<DashboardWidgetsConfigurationInfo>(
				"usp_Configuration_GetDashboardWidgets", new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<WidgetConfigurationInfo> GetLeadSummaryWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>("usp_Configuration_GetLeadSummary", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<WidgetConfigurationInfo> GetWidgetsStatsConfigurationByIdWebsiteAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>("usp_Configuration_GetWidgetsStats", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<WidgetConfigurationInfo> GetDuplicatedContactsWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>(
				"usp_Configuration_GetDuplicatedContactsWidget", new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<WidgetConfigurationInfo> GetDuplicatedContactsNotificationWidgetConfigurationAsync(
			int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>(
				"usp_Configuration_GetDuplicatedContactsNotificationWidget", new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<WidgetConfigurationInfo> GetRecentInquiriesWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>("usp_Configuration_GetRecentInquiriesWidget",
				new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<WidgetConfigurationInfo> GetSalesPipelineWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>("usp_Configuration_GetSalesPipelineWidget",
				new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<WidgetConfigurationInfo> GetCalendarEventsWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>("usp_Configuration_GetCalendarEventsWidget",
				new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<WidgetConfigurationInfo> GetNewListingsWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>("usp_Configuration_GetNewListingsWidget", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<WidgetConfigurationInfo> GetMarketPulseWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>("usp_Configuration_GetMarketPulseWidget", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<WidgetConfigurationInfo> GetNewsWidgetConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigurationInfo>("usp_Configuration_GetNewsWidget", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<ValidatorConfigurationInfo> GetValidatorConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<ValidatorConfigurationInfo>("usp_Configuration_GetModelValidators",
				new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<DocuSignConfigurationInfo> GetDocuSignConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<DocuSignConfigurationInfo>("usp_Configuration_GetDocuSignInfo", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<IEnumerable<string>> GetContactTitlesAsync(int idWebsite)
		{
			return await QueryAsync<string>("usp_Configuration_GetContactTitles", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<IEnumerable<UserStatusInfo>> GetUserStatusesAsync()
		{
			return await QueryAsync<UserStatusInfo>("usp_Configuration_GetUserStatuses");
		}

		public async Task<IEnumerable<int>> GetBuyerTypesAsync(int idWebsite)
		{
			return await QueryAsync<int>("usp_Configuration_GetBuyerTypes", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<GetCustomSiteVariablesInfo> GetCustomSiteVariablesAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<GetCustomSiteVariablesInfo>(
				"usp_Configuration_GetCustomSiteVariables", new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<ContactManagerColumnsConfigurationInfo> GetContactManagerColumnsConfigurationAsync(
			int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<ContactManagerColumnsConfigurationInfo>(
				"usp_Configuration_GetContactManagerColumns", new
				{
					IdWebsite = idWebsite
				});
		}


		public async Task<IEnumerable<ListingEntryTypeInfo>> GetListingEntryTypesAsync(int idWebsite)
		{
			return await QueryAsync<ListingEntryTypeInfo>("usp_Configuration_GetListingEntryTypes", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<IEnumerable<AlertTypeInfo>> GetAlertTypesAsync(int idWebsite)
		{
			return await QueryAsync<AlertTypeInfo>("usp_Configuration_GetAlertTypes", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<IEnumerable<LevelOfInterestInfo>> GetLevelOfInterestAsync(int idWebsite)
		{
			return await QueryAsync<LevelOfInterestInfo>("usp_Configuration_GetLevelOfInterest ", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<IEnumerable<LeadTypeInfo>> GetLeadTypeByContextAsync(int idAppUserContext)
		{
			return await QueryAsync<LeadTypeInfo>("usp_Configuration_GetLeadTypeByContext", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<string> GetMenuLinksAsync(string accountHierarchy)
		{
			var menuLinks = await QueryFirstOrDefaultAsync<string>("usp_Configuration_GetMenuLinks", new
			{
				AccountHierarchy = accountHierarchy
			});
			return !string.IsNullOrEmpty(menuLinks) ? menuLinks : string.Empty;
		}

		public async Task<string> GetOffice365SyncConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_Configuration_GetOffice365SyncByIdWebsite", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<string> GetGoogleSyncConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_Configuration_GetGoogleSyncByIdWebsite", new
			{
				IdWebsite = idWebsite
			});
		}

		public async Task<StripePaymentInfo> GetConfigurationPaymentTypeAsync(string paymentType)
		{
			return await QueryFirstOrDefaultAsync<StripePaymentInfo>("usp_CRM_GetPaymentTypeByPaymentType", new
			{
				PaymentType = paymentType
			});
		}

		public async Task<StripePaymentInfo> GetConfigurationPaymentTypeByProductIdAsync(string productId)
		{
			return await QueryFirstOrDefaultAsync<StripePaymentInfo>("usp_CRM_GetPaymentTypeByProductId", new
			{
				StripeProductId = productId
			});
		}

		public async Task<int> AddPaymentLogEntryAsync(int idAppUser, int idPaymentType, string idListing,
			string subscriptionId)
		{
			return await ExecuteAsync("usp_CRM_AddPaymentLog", new
			{
				IdAppUser = idAppUser,
				IdPaymentType = idPaymentType,				
				IdListing = idListing,
                SubscriptionId = subscriptionId
            });
		}

		public async Task<PaymentLogInfo> GetPaymentLogEntryAsync(string stripeSessionId)
		{
			return await QueryFirstOrDefaultAsync<PaymentLogInfo>("usp_CRM_GetPaymentLogByStripeSessionId ", new
			{
                StripeSessionId = stripeSessionId
            });
		}

		public async Task<PaymentLogInfo> GetSubscriptionByIdAsync(string subscriptionId)
		{
			return await QueryFirstOrDefaultAsync<PaymentLogInfo>("usp_CRM_GetPaymentLogBySubscriptionId ", new
			{
				SubscriptionId = subscriptionId
			});
		}

		public async Task<int> UpdatePaymentLogEntryAsync(string invoiceId,
			string invoiceStatus, string subscriptionId, string paymentStatus, string paymentIntentStatus,
			DateTime? subscriptionEndDate)
		{
			return await ExecuteAsync("usp_CRM_UpdatePaymentLog", new
			{				
				InvoiceId = invoiceId,
				InvoiceStatus = invoiceStatus,
				SubscriptionId = subscriptionId,
				PaymentStatus = paymentStatus,
				AdditionalInfo = paymentIntentStatus,
				SubscriptionEndDate = subscriptionEndDate
			});
		}

		public async Task<int> UpdateSubscriptionEndDateAsync(string subscriptionId, string paymentStatus,
			DateTime subscriptionEndDate)
		{
			return await ExecuteAsync("usp_CRM_UpdateSubscriptionEndDate", new
			{
				SubscriptionId = subscriptionId,
				PaymentStatus = paymentStatus,
				SubscriptionEndDate = subscriptionEndDate
			});
		}

		public async Task<int> CancelSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate)
		{
			return await ExecuteAsync("usp_CRM_CancelSubscription", new
			{
				SubscriptionId = subscriptionId,
				PaymentStatus = "canceled",
				SubscriptionEndDate = subscriptionEndDate
			});
		}

		public async Task<int> MarkUncollectibleSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate)
		{
			return await ExecuteAsync("usp_CRM_CancelSubscription", new
			{
				SubscriptionId = subscriptionId,
				PaymentStatus = "uncollectible",
				SubscriptionEndDate = subscriptionEndDate
			});
		}

		public async Task<CampaignEmailLimitsInfo> GetCampaignEmailLimitsAsync(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<CampaignEmailLimitsInfo>(
				"usp_Configuration_GetEmailSendingCountLimit", new
				{
					IdAppUserContext = idAppUserContext
				});
		}

		public async Task<IEnumerable<RegistrationCityInfo>> GetRegisterUserCitiesAsync()
		{
			return await QueryAsync<RegistrationCityInfo>("usp_Configuration_GetRegisterUserCities");
		}

		public async Task<IEnumerable<ConfigPaymentTypeInfo>> GetPaymentTypesAsync()
		{
			return await QueryAsync<ConfigPaymentTypeInfo>("usp_Configuration_GetPaymentTypes");
		}

		public async Task<ListingEnhancementConfigurationInfo> GetListingEnhancementConfigurationAsync(int idWebsite)
		{
			return await QueryFirstOrDefaultAsync<ListingEnhancementConfigurationInfo>(
				"usp_Configuration_GetListingEnhancement", new
				{
					IdWebsite = idWebsite
				});
		}

		public async Task<IEnumerable<int>> GetActiveIdWebsitesAsync()
		{
			return await QueryAsync<int>("usp_CRM_GetActiveIdWebsite");
		}

		public async Task<bool> CheckConfigurationFeatureByIdWebsiteAsync(int idWebsite, string key)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckConfigurationFeatureByIdWebsite", new
			{
				IdWebsite = idWebsite,
				Key = key
			});
		}

		public async Task<IEnumerable<PhoneTypeInfo>> GetPhoneTypesAsync()
		{
			return await QueryAsync<PhoneTypeInfo>("usp_Configuration_GetPhoneTypes");
		}

		[BypassCache]
		public async Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckPaymentAsPaidByPaymentType", new
			{
				IdPaymentType = idPaymentType,
				IdAppUser = idAppUser,
				IdListing = idListing
			});
		}

		public Task<IEnumerable<KeyValuePair<int, string>>> GetTaskStatusesAsync()
		{
			return QueryAsync<KeyValuePair<int, string>>("usp_Configuration_GetTaskStatus");
		}

		public Task<IEnumerable<KeyValuePair<int, string>>> GetTaskPrioritiesAsync()
		{
			return QueryAsync<KeyValuePair<int, string>>("usp_Configuration_GetTaskPriority");
		}

		[BypassCache]
		public async Task<bool> CheckSubscriptionPlanAsUpgradeAsync(int subscriptionPlanType, int idAppUser,
			string idListing)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckSubscriptionPlanAsUpgrade", new
			{
				SubscriptionPlanType = subscriptionPlanType,
				IdAppUser = idAppUser,
				IdListing = idListing
			});
		}

		[BypassCache]
		public async Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetMonthlyPlanSubscriptionIdForCancel", new
			{
				IdAppUser = idAppUser,
				IdListing = idListing
			});
		}

		[BypassCache]
        public async Task<IEnumerable<PaymentLogInfo>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId)
        {
            return await QueryAsync<PaymentLogInfo>("usp_CRM_GetMultiplePaymentLogsForCancelBySubscriptionId ", new
            {
                SubscriptionId = subscriptionId
            });
        }
    }
}
