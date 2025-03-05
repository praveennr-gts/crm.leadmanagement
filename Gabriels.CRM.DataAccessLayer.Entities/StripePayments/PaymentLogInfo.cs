using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.StripePayments
{
    public class PaymentLogInfo
    {
        public int IdPayment { get; set; }

        public int IdAppUser { get; set; }

        public int IdPaymentType { get; set; }

        public string InvoiceId { get; set; }

        public string InvoiceStatus { get; set; }

        public string SubscriptionId { get; set; }

        public string PaymentStatus { get; set; }

        public string IdListing { get; set; }

        public string AdditionalInfo { get; set; }

        public DateTime? DateCreated { get; set; }

        public DateTime? DateUpdated { get; set; }

        public DateTime? SubscriptionEndDate { get; set; }

        public string IdAgent { get; set; }

        public string StripePriceId { get; set; }
    }
}
