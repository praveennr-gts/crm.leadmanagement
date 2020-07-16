using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	public class RegionInfo : IEntity
	{
		public decimal IdRegion { get; set; }
		public string RegionName { get; set; }
	}
}