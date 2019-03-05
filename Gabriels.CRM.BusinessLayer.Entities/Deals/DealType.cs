using Gabriels.CRM.BusinessLayer.Entities.Base;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Deals
{
	public class DealType : IBusinessEntity
	{
		public int IdDealType { get; set; }
		
		public string Name { get; set; }
		
		public string Description { get; set; }

		public IEnumerable<DealStatus> Statuses { get; set; }
	}
}
