using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class AgentMatchingResidentialBuyersInfo
	{
		public int IdAppUser { get; set; }
		public String AgentName { get; set; }
		public int NumberOfLeads{ get; set; }
		public int NumberOfNewLeads { get; set; }
	}
}
