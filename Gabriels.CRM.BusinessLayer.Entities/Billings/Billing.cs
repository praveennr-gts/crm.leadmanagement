using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Billings
{
	public class Billing : IBusinessEntity
	{
		public int IdLead { get; set; }
		public string FieldName { get; set; }
		public string FieldLabel { get; set; }
		public string FieldValue { get; set; }
		public string FeeSetup { get; set; }
		public string FeeMonthly { get; set; }
		public string Note { get; set; }
	}
}
