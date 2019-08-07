using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	public class DERegionInfo : IEntity
	{
		public int IdRegion { get; set; }
		public string RegionName { get; set; }
	}
}