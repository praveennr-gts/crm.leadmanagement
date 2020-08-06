using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.ServiceProviders
{
	public class ServiceProviderCategory : IBusinessEntity
	{
		public int IdServiceProviderCategory { get; set; }

		public string Description { get; set; }
	}
}
