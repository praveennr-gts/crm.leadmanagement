using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite
{
	public class TrialPeriodInfo
	{
		public int IdAppUser { get; set; }

		public DateTime TrialStartDate { get; set; }
		
		public DateTime TrialEndDate { get; set; }

		public bool IsClientInTrialPeriod { get; set; }

		public bool IsPaymentCompleted { get; set; }
	}
}
