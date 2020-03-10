using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class ListingDailyQuickLookConfig : IBusinessEntity
	{
		public string IdListing { get; set; }
		public bool DailyQuickLookIsEnabled { get; set; }		
	}
}