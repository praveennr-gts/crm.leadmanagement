using System.Collections.Generic;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Authorization
{
	public class RoleInfo
	{
		[AutoMapper.Id]
		public int IdRole { get; set; }

		public string RoleName { get; set; }

		public IEnumerable<PermissionInfo> Permissions { get; set; }
	}
}
