using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Authorization
{
	public class Context
	{
		public int IdAppUserContext { get; set; }

		public int IdAppUser { get; set; }
		
		public int IdAccountGroup { get; set; }
		
		public int IdAccount { get; set; }
		
		public string IdAgent { get; set; }

		public string Name { get; set; }

		public bool IsDefault{ get; set; }

		public IEnumerable<Role> Roles { get; set; }

		public HashSet<string> Permissions { get; set; }
	}
}
