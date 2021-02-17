using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Lead
{
	public class LeadRoutingType : IBusinessEntity
	{
		public int RoutingMode { get; set; }
		public string Name { get; set; }
	}
}
