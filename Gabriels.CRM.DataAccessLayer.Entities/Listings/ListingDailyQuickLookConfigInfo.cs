using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class ListingDailyQuickLookConfigInfo : IEntity
	{
		public int IdListing { get; set; }
		public bool DailyQuickLookIsEnabled { get; set; }
	}
}
