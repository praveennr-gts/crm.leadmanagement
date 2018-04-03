using System.Collections.Generic;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Authorization
{
	public class ViewInfo
	{
		[AutoMapper.Id]
		public int IdView { get; set; }

		public string Name { get; set; }

		public IEnumerable<PermissionInfo> Permissions { get; set; }
	}
}
