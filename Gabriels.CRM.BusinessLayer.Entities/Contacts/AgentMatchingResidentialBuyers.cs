using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class AgentMatchingResidentialBuyers
	{
		public int IdAppUser { get; set; }
		public String AgentName { get; set; }
		public long NumberOfLeads{ get; set; }
		public long NumberOfNewLeads { get; set; }
	}
}
