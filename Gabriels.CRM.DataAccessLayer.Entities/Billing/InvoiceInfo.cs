using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Billing
{
	public class InvoiceInfo
	{
		public int InvoiceId { get; set; }

		public DateTime InvoiceDate { get; set; }

		public int InvoiceNo { get; set; }

		public decimal InvoiceTotal { get; set; }

		public DateTime InvoiceSentDate { get; set; }

		/// <summary>
		/// 0-Not Sent, 1-Sent, 2-Resent
		/// </summary>
		public int InvoiceEmailSentStatus { get; set; }
	}
}
