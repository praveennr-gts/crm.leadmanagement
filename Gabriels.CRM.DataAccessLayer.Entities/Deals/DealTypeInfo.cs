using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Slapper;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Deals
{
	public class DealTypeInfo : IEntity
	{
		[AutoMapper.Id]
		public int IdDealType { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public IEnumerable<DealStatusInfo> Statuses { get; set; }
	}
}
