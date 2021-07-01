using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Users
{
	public class PaymentInfo : IEntity
	{
		public int IdPayment { get; set; }
		public int IdPaymentType { get; set; }
	}
}
