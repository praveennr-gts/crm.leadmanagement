using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class AgentMatchingRenters
	{
		public int IdAppUser { get; set; }
		public String AgentName { get; set; }
		public int NumberOfRenters { get; set; }
		public int NumberOfNewRenters { get; set; }
	}
}
