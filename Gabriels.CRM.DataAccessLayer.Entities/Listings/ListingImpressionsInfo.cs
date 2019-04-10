using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class ListingImpressionsInfo
	{
		public WebsiteInfo Website { get; set; }
		public string ReportDate { get; set; }
		public int ResultPageViews { get; set; }
		public int DetailsPageViews { get; set; }
		public int ClickThroughs { get; set; }
	}
}
