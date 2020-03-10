using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class AgentMatchingRenters
	{
		public int IdAppUser { get; set; }
		public String AgentName { get; set; }
		public long NumberOfRenters { get; set; }
		public long NumberOfNewRenters { get; set; }
	}
}
