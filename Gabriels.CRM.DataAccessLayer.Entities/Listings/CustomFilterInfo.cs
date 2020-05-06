using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class CustomFilterInfo : IEntity
	{
		public int IdFilter { get; set; }
		public string Name { get; set; }

	}
}
