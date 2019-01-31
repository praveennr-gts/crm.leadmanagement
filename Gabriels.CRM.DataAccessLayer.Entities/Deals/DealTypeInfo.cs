using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Deals
{
	public class DealTypeInfo : IEntity
	{
		public int IdDealType { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
	}
}
