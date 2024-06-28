namespace Gabriels.CRM.DataAccessLayer.Entities.StripePayments
{
    public class StripePaymentInfo
    {
        public int IdPaymentType { get; set; }

        public string PaymentType { get; set; }

        public string DisplayName { get; set; }

        public int IdRole { get; set; }

        public double Cost { get; set; }

        public bool IsRecurring { get; set; }

        public string StripePriceId { get; set; }
    }
}
