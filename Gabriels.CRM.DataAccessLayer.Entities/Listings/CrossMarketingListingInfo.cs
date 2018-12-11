using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class CrossMarketingListingInfo : IEntity
	{
		public int IdCrossMarketingListing { get; set; }
		public int IdWebsite { get; set; }
		public string IdListing { get; set; }
	}
}
