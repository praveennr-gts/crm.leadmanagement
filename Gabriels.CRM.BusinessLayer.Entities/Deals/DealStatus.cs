using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Deals
{
	public class DealStatus : IBusinessEntity
	{
		public int IdDealStatus { get; set; }
		
		public string Name { get; set; }
		
		public string Description { get; set; }
	}
}
