using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class ConfigPaymentType : IBusinessEntity
	{
		public int IdPaymentType { get; set; }
		public string PackageType { get; set; }
		public string DisplayName { get; set; }
		public string Description { get; set; }
		public double Cost { get; set; }
        public long TrialPeriodDays { get; set; }
    }
}
