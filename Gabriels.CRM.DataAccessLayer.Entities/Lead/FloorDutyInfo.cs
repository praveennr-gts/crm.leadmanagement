using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Lead
{
	public class FloorDutyInfo : IEntity
	{
		public string FloorDutyName { get; set; }
		public string StartDate { get; set; }
		public string EndDate { get; set; }
		public string RoutingIdAgents { get; set; }
		public string RoutingAgentNames { get; set; }
	}
}
