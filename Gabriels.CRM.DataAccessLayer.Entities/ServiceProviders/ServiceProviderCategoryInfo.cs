using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.ServiceProviders
{
	public class ServiceProviderCategoryInfo : IEntity
	{
		public int IdServiceProviderCategory { get; set; }

		public string Description { get; set; }
	}
}
