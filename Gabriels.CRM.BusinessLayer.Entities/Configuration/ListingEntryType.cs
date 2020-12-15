using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class ListingEntryType : IBusinessEntity
	{
		public int IdEntryType { get; set; } 	
		public string Name { get; set; }

	}
}
