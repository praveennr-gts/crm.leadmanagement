using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Billing
{
	public class InvoiceDetailInfo
	{
		public int InvoiceId { get; set; }

		public int InvoiceDetailsId { get; set; }

		public int InvoiceDetailsType { get; set; }

		public string EntryType { get; set; }
		
		public string BillingType { get; set; }

		public string Count { get; set; }

		public decimal Cost { get; set; }

		public string Notes { get; set; }
	}
}