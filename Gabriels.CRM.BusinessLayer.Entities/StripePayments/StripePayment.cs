namespace Gabriels.CRM.BusinessLayer.Entities.StripePayments
{
    public class StripePayment
    {
        public int IdPaymentType { get; set; }

        public string PackageType { get; set; }

        public string DisplayName { get; set; }

        public int IdRole { get; set; }

        public long Cost { get; set; }

        public bool IsRecurring { get; set; }

        public string StripePriceId { get; set; }
    }
}
