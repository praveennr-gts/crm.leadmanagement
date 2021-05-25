using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Subscriptions
{
	public class Subscription : IBusinessEntity
	{
		public int IdSubscription { get; set; }
		public int IdSubscriptionType { get; set; }
	}
}
