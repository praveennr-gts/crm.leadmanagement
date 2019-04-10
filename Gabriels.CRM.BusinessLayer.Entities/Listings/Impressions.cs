using System;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Account;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class Impressions
	{
		public string ResultPageImpressionsTotal { get; set; }
		public string DetailPageImpressionsTotal { get; set; }
		public string ClickThroughsImpressionsTotal { get; set; }
		public double ClickThroughsTotal { get; set; }
		public double ResultPageImpTotalRate { get; set; }
		public double DetailPageImpTotalRate { get; set; }
		public double ClickThroughsTotalRate { get; set; }
		public IEnumerable<KeyValuePair<Website, int>> SitesResultPageImpressions { get; set; }
		public IEnumerable<KeyValuePair<Website, int>> SitesDetailPageImpressions { get; set; }
		public IEnumerable<KeyValuePair<Website, double>> SitesClickTroughs { get; set; }
		public string Date { get; set; }
	}
}
