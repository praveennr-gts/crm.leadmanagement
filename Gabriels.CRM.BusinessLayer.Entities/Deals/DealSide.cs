using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Deals
{
	public class DealSide : IBusinessEntity
	{
		public int IdDealSide { get; set; }

		public string Name { get; set; }

		public string Description { get; set; }
	}
}