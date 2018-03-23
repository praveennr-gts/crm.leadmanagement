using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Authorization
{
	public class PermissionInfo
	{
		[AutoMapper.Id]
		public int IdPermission { get; set; }

		public string Key { get; set; }

		public string PermissionName { get; set; }

		public string Category { get; set; }
	}
}
