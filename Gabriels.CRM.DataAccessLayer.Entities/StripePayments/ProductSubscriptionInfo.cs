using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.StripePayments
{
    public class ProductSubscriptionInfo
    {
        public string ProductType { get; set; }

        public string Plan { get; set; }

        public string SubscriptionId { get; set; }

        public string Url { get; set; }

        public DateTime? SubscriptionEndDate { get; set; }

        public string IdListing { get; set; }

        public string IdAgent { get; set; }
    }
}
