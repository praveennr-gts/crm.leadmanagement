using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Authorization
{
	public class View
	{
		public int IdView { get; set; }

		public string Name { get; set; }

		public IEnumerable<Permission> Permissions { get; set; }
		
		public IEnumerable<string> PermissionKeys { get; set; }
	}
}
