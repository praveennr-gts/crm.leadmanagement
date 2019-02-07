using Gabriels.CRM.DataAccessLayer.Entities.Base;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Deals
{
	public class DealStatusInfo : IEntity
	{
		public int IdDealStatus { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }

		public IEnumerable<DealTypeInfo> Types { get; set; }
	}
}
