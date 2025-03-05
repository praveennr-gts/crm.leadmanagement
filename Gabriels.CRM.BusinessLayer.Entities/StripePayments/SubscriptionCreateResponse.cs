using Stripe;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.StripePayments
{
    public class SubscriptionCreateResponse
    {
        public Subscription Subscription { get; set; }

        public Dictionary<string, long> DisplayItems { get; set; }

        public long Total { get; set; }

        public string PaymentMethod { get; set; }

        public bool Status { get; set; }

        public string Message { get; set; }

        public bool IsSingleInvoiceSubscription { get; set; }
    }
}
