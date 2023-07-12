using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Billing
{
	public class InvoiceHeaderDetailInfo
	{
		public int InvoiceId { get; set; }

		public DateTime InvoiceDate { get; set; }

		public int InvoiceNo { get; set; }
		
		public string Terms { get; set; }

		public string BillToAddress { get; set; }

		public int AgentCount { get; set; }

		public string Notes { get; set; }
	}
}