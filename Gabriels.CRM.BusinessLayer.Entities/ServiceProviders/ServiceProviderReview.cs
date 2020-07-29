using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.ServiceProviders
{
	public class ServiceProviderReview : IBusinessEntity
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
