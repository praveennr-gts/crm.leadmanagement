using Gabriels.CRM.BusinessLayer.Base;
using Stripe;
using Stripe.Checkout;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Stripe
{
    public class StripeBL : BaseBL, IStripeBL
    {        

        public async Task<DateTime?> GetSubscriptionEndDateAsync(bool isSubscription, Session stripeSession)
        {
            if (!isSubscription || string.IsNullOrWhiteSpace(stripeSession.SubscriptionId))
            {
                return null;
            }

            var subscriptionService = new SubscriptionService();
            var subscription = await subscriptionService.GetAsync(stripeSession.SubscriptionId);

            return subscription?.CurrentPeriodEnd;
        }

        public async Task<DateTime?> EndSubscriptionAfterOneYearAsync(bool isSubscription, Session stripeSession)
        {
            if (!isSubscription || string.IsNullOrWhiteSpace(stripeSession.SubscriptionId))
            {
                return null;
            }

            var subscriptionService = new SubscriptionService();
            var subscription = await subscriptionService.GetAsync(stripeSession.SubscriptionId);

            var subscriptionCancelOption = new SubscriptionUpdateOptions
            {
                CancelAt = subscription?.CurrentPeriodEnd.AddYears(1)
            };

            subscription = await subscriptionService.UpdateAsync(stripeSession.SubscriptionId,
                subscriptionCancelOption);
            return subscription?.CurrentPeriodEnd;
        }
    }
}
