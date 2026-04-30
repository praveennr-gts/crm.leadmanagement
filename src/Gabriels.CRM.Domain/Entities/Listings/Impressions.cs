using Gabriels.CRM.Domain.Entities.Account;

namespace Gabriels.CRM.Domain.Entities.Listings;

public class Impressions
{
    public string ResultPageImpressionsTotal { get; set; } = string.Empty;
    public string DetailPageImpressionsTotal { get; set; } = string.Empty;
    public string ClickThroughsImpressionsTotal { get; set; } = string.Empty;
    public double ClickThroughsTotal { get; set; }
    public double ResultPageImpTotalRate { get; set; }
    public double DetailPageImpTotalRate { get; set; }
    public double ClickThroughsTotalRate { get; set; }
    public IEnumerable<KeyValuePair<Website, int>> SitesResultPageImpressions { get; set; } = [];
    public IEnumerable<KeyValuePair<Website, int>> SitesDetailPageImpressions { get; set; } = [];
    public IEnumerable<KeyValuePair<Website, double>> SitesClickTroughs { get; set; } = [];
    public string Date { get; set; } = string.Empty;
}
