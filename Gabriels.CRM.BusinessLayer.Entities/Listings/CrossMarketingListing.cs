using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class CrossMarketingListing : IBusinessEntity
	{
		public int IdListingExpenseCategory { get; set; }
		public int IdWebsite { get; set; }
		public string IdListing { get; set; }
	}
}
