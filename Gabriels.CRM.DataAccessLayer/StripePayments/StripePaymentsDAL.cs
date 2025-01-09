using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.StripePayments;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.StripePayments;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.StripePayments
{
    public class StripePaymentsDAL : BaseDataAccessLayer, IStripePaymentsDAL
    {
        public StripePaymentsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
            IQueryStatsMessageProvider queryStatsMessageProvider)
            : base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<StripePaymentInfo> GetConfigurationPaymentTypeAsync(string paymentType)
        {
            return await QueryFirstOrDefaultAsync<StripePaymentInfo>("usp_CRM_GetPaymentTypeByPaymentType", new
            {
                PaymentType = paymentType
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
        

        public async Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing)
        {
            return await QueryFirstOrDefaultAsync<bool>("usp_CRM_CheckPaymentAsPaidByPaymentType", new
            {
                IdPaymentType = idPaymentType,
                IdAppUser = idAppUser,
                IdListing = idListing
            });
        }
        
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
        
        public async Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing)
        {
            return await QueryFirstOrDefaultAsync<string>("usp_CRM_GetMonthlyPlanSubscriptionIdForCancel", new
            {
                IdAppUser = idAppUser,
                IdListing = idListing
            });
        }
        
        public async Task<IEnumerable<PaymentLogInfo>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId)
        {
            return await QueryAsync<PaymentLogInfo>("usp_CRM_GetMultiplePaymentLogsForCancelBySubscriptionId ", new
            {
                SubscriptionId = subscriptionId
            });
        }

        public async Task<IEnumerable<ProductSubscriptionInfo>> GetAllActiveSubscriptionsAsync(int idAppUser)
        {
            return await QueryAsync<ProductSubscriptionInfo>("usp_CRM_GetAllActiveSubscriptions ", new
            {
                IdAppuser = idAppUser
            });
        }
    }
}
