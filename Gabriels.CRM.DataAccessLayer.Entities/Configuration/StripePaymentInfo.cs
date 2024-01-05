namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class StripePaymentInfo
	{
		public int IdPaymentType { get; set; }

		public string PaymentType { get; set; }

		public string DisplayName { get; set; }

		public string Description { get; set; }

		public int IdRole { get; set; }

		public double Cost { get; set; }

		public bool IsRecurring { get; set; }

		public string StripeProductId { get; set; }

        public long TrialPeriodDays { get; set; }

        public string StripePriceId { get; set; }
    }
}
