using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Sharing
{
	public class SharingRuleInfo : IEntity
	{
		public int Id { get; set; }

		public int IdRegion { get; set; }
		public string RegionName { get; set; }

		public int IdAccount { get; set; }
		public string AccountName { get; set; }

		public int IdRole { get; set; }
		public string RoleName { get; set; }
	}
}