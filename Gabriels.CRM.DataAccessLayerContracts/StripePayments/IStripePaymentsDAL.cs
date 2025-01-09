using Gabriels.CRM.DataAccessLayer.Entities.StripePayments;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.StripePayments
{
    public interface IStripePaymentsDAL
    {
        Task<int> AddPaymentLogEntryAsync(int idAppUser, int idPaymentType, string idListing, string subscriptionId);

        Task<PaymentLogInfo> GetPaymentLogEntryAsync(string stripeSessionId);

        Task<PaymentLogInfo> GetSubscriptionByIdAsync(string subscriptionId);

        Task<int> UpdatePaymentLogEntryAsync(string invoiceId, string invoiceStatus,
            string subscriptionId, string paymentStatus, string paymentIntentStatus, DateTime? subscriptionEndDate);

        Task<int> UpdateSubscriptionEndDateAsync(string subscriptionId, string paymentStatus, DateTime subscriptionEndDate);

        Task<int> CancelSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate);

        Task<int> MarkUncollectibleSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate);        

        Task<StripePaymentInfo> GetConfigurationPaymentTypeAsync(string paymentType);

        Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing);

        Task<bool> CheckSubscriptionPlanAsUpgradeAsync(int subscriptionPlanType, int idAppUser, string idListing);

        Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing);

        Task<IEnumerable<PaymentLogInfo>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId);

        Task<IEnumerable<ProductSubscriptionInfo>> GetAllActiveSubscriptionsAsync(int idAppUser);
    }
}
