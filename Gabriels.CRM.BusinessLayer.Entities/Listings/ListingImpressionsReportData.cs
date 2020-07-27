using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class ListingImpressionsReportData
	{
		public IEnumerable<string> ReportDates { get; set; }
		public IEnumerable<string> Sites { get; set; }
		public IEnumerable<ListingLead> LeadData { get; set; }
		public IEnumerable<Impressions> Impressions { get; set; }
		public Impressions OverAllCounts { get; set; }
		public IEnumerable<KeyValuePair<string, Impressions>> WebsiteLevelCounts { get; set; }	

	}
}
