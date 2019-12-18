using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class LeadSuggestResult	{
		
		public int IdLead { get; set; }
		
		public int IdContact { get; set; }
		
		public string IdAgent { get; set; }
		
		public string Name { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string Email { get; set; }
		
		public string AgentName { get; set; }
		
	}
}
