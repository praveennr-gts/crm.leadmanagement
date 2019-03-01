using Gabriels.CRM.DataAccessLayer.Entities.Base;
namespace Gabriels.CRM.DataAccessLayer.Entities.Deals
{
	public class DealStatusInfo : IEntity
	{
		public int IdDealStatus { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }

	}
}
