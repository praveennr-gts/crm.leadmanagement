using Gabriels.CRM.BusinessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Users
{
	public class Payment : IBusinessEntity
	{
		public int IdPayment { get; set; }

		public int IdPaymentType { get; set; }

		public string SubscriptionName { get; set; }

		public string SubscriptionId { get; set; }

		public string PaymentStatus { get; set; }

		public DateTime? SubscriptionEndDate { get; set; }
	}
}
