using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Slapper;
using System.Collections.Generic;

namespace Gabriels.CRM.DataAccessLayer.Entities.Deals
{
	public class DealSideInfo : IEntity
	{
		[AutoMapper.Id]
		public int IdDealSide { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
	}
}