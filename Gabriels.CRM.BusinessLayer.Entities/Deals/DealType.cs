using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Deals
{
	public class DealType : IBusinessEntity
	{
		public int IdDealType { get; set; }
		
		public string Name { get; set; }
		
		public string Description { get; set; }
	}
}
