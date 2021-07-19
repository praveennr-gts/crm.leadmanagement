using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Users
{
	public class Payment : IBusinessEntity
	{
		public int IdPayment { get; set; }
		public int IdPaymentType { get; set; }
	}
}
