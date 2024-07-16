using System;

namespace Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite
{
	public class TrialPeriod
	{
		public int IdWebsite { get; set; }

		public DateTime TrialStartDate { get; set; }

		public DateTime TrialEndDate { get; set; }

		public bool IsClientInTrialPeriod { get; set; }

		public bool IsPaymentCompleted { get; set; }
	}
}
