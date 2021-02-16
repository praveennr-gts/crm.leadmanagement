using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Lead
{
	public class LeadRouting : IBusinessEntity
	{
		public List<string> RoutingAgentList { get; set; }
		public bool Active { get; set; }
		public int RoutingMode { get; set; }
	}
}
