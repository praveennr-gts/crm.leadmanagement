
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Lead
{
	public class FloorDuty: IBusinessEntity
	{
		public string FloorDutyName { get; set; }
		public string StartDate { get; set; }
		public string EndDate { get; set; }
		public string RoutingIdAgents { get; set; }
		public string RoutingAgentNames { get; set; }
	}
}
