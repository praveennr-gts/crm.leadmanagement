using Stripe.Checkout;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Stripe
{
    public interface IStripeBL
    {
        Task<DateTime?> GetSubscriptionEndDateAsync(bool isSubscription, Session stripeSession);
        Task<DateTime?> EndSubscriptionAfterOneYearAsync(bool isSubscription, Session stripeSession);
    }
}
