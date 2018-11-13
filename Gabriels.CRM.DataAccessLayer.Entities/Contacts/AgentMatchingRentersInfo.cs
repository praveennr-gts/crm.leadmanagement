using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class AgentMatchingRentersInfo
	{
		public int IdAppUser { get; set; }
		public String AgentName { get; set; }
		public int NumberOfRenters { get; set; }
		public int NumberOfNewRenters { get; set; }
	}
}
