namespace Gabriels.CRM.DataAccessLayer.Entities.Configuration
{
	public class ConfigPaymentTypeInfo
	{
		public int IdPaymentType { get; set; }
		public string PaymentType { get; set; }
		public string DisplayName { get; set; }
		public string Description { get; set; }
		public double Cost { get; set; }
        public long TrialPeriodDays { get; set; }
    }
}
