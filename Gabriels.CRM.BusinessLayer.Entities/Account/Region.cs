using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{
	public class Region : IBusinessEntity
	{
		public decimal IdRegion { get; set; }		
		public string RegionName { get; set; }		
	}
}