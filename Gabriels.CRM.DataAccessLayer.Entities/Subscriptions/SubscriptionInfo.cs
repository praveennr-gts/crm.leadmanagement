using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Subscriptions
{
	public class SubscriptionInfo : IEntity
	{
		public int IdSubscription { get; set; }
		public int IdSubscriptionType { get; set; }
	}
}
