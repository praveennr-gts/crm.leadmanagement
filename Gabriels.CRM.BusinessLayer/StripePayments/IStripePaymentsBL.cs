using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.StripePayments;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.StripePayments
{
    public interface IStripePaymentsBL
    {
        Task<StripePayment> GetConfigurationPaymentTypeAsync(PaymentType paymentType);

        Task<int> AddPaymentLogEntryAsync(int idAppUser, int idPaymentType, string idListing, string subscriptionId, string idAgent, string stripePriceId);

        Task<PaymentLog> GetPaymentLogEntryAsync(string stripeSessionId);

        Task<IEnumerable<PaymentLog>> GetSubscriptionByIdAsync(string subscriptionId);

        Task<int> UpdatePaymentLogEntryAsync(string invoiceId, string invoiceStatus,
            string subscriptionId, string paymentStatus, string paymentIntentStatus, DateTime? subscriptionEndDate, string idAgent, string idListing);

        Task<int> UpdateSubscriptionEndDateAsync(string subscriptionId, string paymentStatus, DateTime subscriptionEndDate);

        Task<int> CancelSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate, string idListing, string idAgent);

        Task<int> MarkUncollectibleSubscriptionAsync(string subscriptionId, DateTime subscriptionEndDate);        

        Task<bool> CheckPaymentAsPaidByPaymentTypeAsync(int idPaymentType, int idAppUser, string idListing, string idAgent);

        Task<bool> CheckSubscriptionPlanAsUpgradeAsync(int subscriptionPlanType, int idAppUser, string idListing);

        Task<string> GetMonthlyPlanSubscriptionIdForCancelAsync(int idAppUser, string idListing, string idAgent);

        Task<IEnumerable<PaymentLog>> GetMultipleSubscriptionsForCancelByIdAsync(string subscriptionId, string idListing, bool isSingleInvoiceSubscription, string idAgent);

        Task<SubscriptionCreateResponse> CreateStripeSubscription(ApplicationUser currentUser, int? subscriptionPlanType, bool addCustomDomain, 
            bool addSSLCertificate, string idListing, string paymentBehavior, string promoCode, ProductType productType, string idAgent);

        Task<Customer> CreateOrRetrieveStripeCustomer(ApplicationUser currentUser);

        Task UpdateStripeCustomerDefaultPaymentMethod(ApplicationUser currentUser, string paymentMethod);        

        Task<string> CheckAndGetPromoCode(ApplicationUser currentUser, string promoCode);

        Task<StripeList<PromotionCode>> GetPromoCodes(string promoCode);

        Task<DateTime?> GetStripeSubscriptionEndDate(bool isSubscription, Session stripeSession);

        string GetResponseMessage(string action, int idPaymentType, bool isPropertyWebsite, string websiteUrl);

        Task HandleStripeSubscriptionCanceled(Subscription stripeSubscription);

        Task<SubscriptionCreateResponse> ActivateAgentWebsiteSubscription(ApplicationUser currentUser, string idAgent, int? subscriptionPlanType, bool addCustomDomain,
            bool addSSLCertificate, string promoCode);

        Task<bool> DeactivateAgentWebsiteSubscription(ApplicationUser currentUser, string idAgent);

        Task<string> GetSingleInvoiceSubscriptionIdAsync(int idAppUser);

        Task<SubscriptionCreateResponse> CreateBrokerWebsiteSubscription(ApplicationUser currentUser);

        Task<SubscriptionCreateResponse> CreatePropertyWebsiteSubscription(ApplicationUser currentUser, int? subscriptionPlanType,
            bool addCustomDomain, bool addSSLCertificate, string idListing, string promoCode);

        Task<string> GetStripeCustomerPaymentMethod(ApplicationUser currentUser);

        Task<IEnumerable<ProductSubscription>> GetAllActiveSubscriptionsAsync(int idAppUser);

        Task<PaymentMethod> GetCustomerDefaultPaymentMethod(ApplicationUser currentUser);

        Task<bool> CancelPropertyWebsiteWithoutStripeAsync(string idListing);

        Task<string> GetSubscriptionIdAsync(int idAppUser, string idAgent);

        Task<Tuple<Dictionary<string, long>, long>> GetCheckoutItems(ApplicationUser currentUser, int productType, int? subscriptionPlanType, bool addCustomDomain, bool addSSLCertificate, string idListing, string idAgent);
    }
}
