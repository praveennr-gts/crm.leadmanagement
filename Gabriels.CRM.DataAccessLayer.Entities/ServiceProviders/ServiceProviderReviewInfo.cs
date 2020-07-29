using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.ServiceProviders
{
	public class ServiceProviderReviewInfo : IEntity
	{
		public int IdServiceProviderReview { get; set; }

		public int IdServiceProvider { get; set; }

		public string IdAgent { get; set; }

		public string AgentName { get; set; }

		public int Rating { get; set; }

		public string Comments { get; set; }

		public string DateCreated { get; set; }
	}
}
