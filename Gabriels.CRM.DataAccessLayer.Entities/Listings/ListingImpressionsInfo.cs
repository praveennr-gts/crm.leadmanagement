using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class ListingImpressionsInfo
	{
		public int IdWebsite { get; set; }
		public string WebsiteUrl { get; set; }
		public string WebsiteName { get; set; }
		public string ReportDate { get; set; }
		public int ResultPageViews { get; set; }
		public int DetailsPageViews { get; set; }
		public int ClickThroughs { get; set; }
	}
}
