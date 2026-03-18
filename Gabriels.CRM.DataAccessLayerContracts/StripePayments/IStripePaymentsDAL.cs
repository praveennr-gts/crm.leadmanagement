using Gabriels.CRM.DataAccessLayer.Entities.StripePayments;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.StripePayments
{
    public interface IStripePaymentsDAL
    {
        Task<int> AddPaymentLogEntryAsync(int idAppUser, int idPaymentType, string idListing, string subscriptionId, string idAgent, string stripePriceId);

        Task<PaymentLogInfo> GetPaymentLogEntryAsync(string stripeSessionId);

        Task<IEnumerable<PaymentLogInfo>> GetSubscriptionByIdAsync(string subscriptionId);

        Task<int> UpdatePaymentLogEntryAsync(string invoiceId, string invoiceStatus,
            string subscriptionId, string paymentStatus, string paymentIntentStatus, DateTime? subscriptionEndDate, string idAgent, string idListing);

        Task<int> UpdateSubscriptionEndDateAsync(string subscriptionId, string paymentStatus, DateTime subscriptionEndDate);

        Task<int> CancelSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate, string idListing, string idAgent);

        Task<int> MarkUncollectibleSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate);        

        Task<StripePaymentInfo> GetConfigurationPaymentTypeAsync(string paymentType);

        Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing, string idAgent);

        Task<bool> CheckSubscriptionPlanAsUpgradeAsync(int subscriptionPlanType, int idAppUser, string idListing);

        Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing, string idAgent);

        Task<IEnumerable<PaymentLogInfo>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId, string idListing, bool isSingleInvoiceSubscription, string idAgent);

        Task<string> GetSingleInvoiceSubscriptionIdAsync(int idAppUser);

        Task<IEnumerable<ProductSubscriptionInfo>> GetAllActiveSubscriptionsAsync(int idAppUser);

        Task<int> CancelPropertyWebsiteWithoutStripeAsync(string idListing);

        Task<string> GetSubscriptionIdAsync(int idAppUser, string idAgent);
    }
}
