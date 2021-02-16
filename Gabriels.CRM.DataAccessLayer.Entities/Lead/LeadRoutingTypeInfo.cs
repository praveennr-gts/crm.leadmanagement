using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class LeadRoutingTypeInfo : IEntity
	{
		public int RoutingMode { get; set; }
		public string Name { get; set; }
	}
}
