using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class LeadRoutingInfo : IEntity
	{
		public string RoutingAgentList { get; set; }
		public string Active { get; set; }
		public int RoutingMode { get; set; }
	}
}
