using Gabriels.CRM.DataAccessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Users
{
	public class PaymentInfo : IEntity
	{
		public int IdPayment { get; set; }

		public int IdPaymentType { get; set; }

		public string SubscriptionName { get; set; }

		public string SubscriptionId { get; set; }

		public string PaymentStatus { get; set; }

		public DateTime? SubscriptionEndDate { get; set; }

	}
}
