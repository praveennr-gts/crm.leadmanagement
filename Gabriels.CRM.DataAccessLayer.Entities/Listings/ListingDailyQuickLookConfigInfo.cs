using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class ListingDailyQuickLookConfigInfo : IEntity
	{
		public string IdListing { get; set; }
		public bool DailyQuickLookIsEnabled { get; set; }
	}
}
