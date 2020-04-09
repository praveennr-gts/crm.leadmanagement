using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Authorization
{
	public class Context
	{
		public int IdAppUserContext { get; set; }

		public int IdAppUser { get; set; }

		public virtual int IdAccountGroup { get; set; }

		public virtual int IdAccount { get; set; }

		public virtual string IdAgent { get; set; }

		public string Name { get; set; }

		public bool IsDefault{ get; set; }

		public IEnumerable<Role> Roles { get; set; }

		public HashSet<string> Permissions { get; set; }

		public string Dashboard { get; set; }
	}
}
