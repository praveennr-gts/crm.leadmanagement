using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Authorization
{
	public class Role
	{
		public int IdRole { get; set; }

		public string RoleName { get; set; }

		public IEnumerable<Permission> Permissions { get; set; }
	}
}
