namespace Gabriels.CRM.Domain.Entities.Campaigns;

public class DripCampaign
{
    public int IdCampaign { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Status { get; set; }
    public int TotalRecipients { get; set; }
    public DateTime DateCreated { get; set; }
}

public class ListingSearchTemplate
{
    public int IdTemplate { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? FiltersJson { get; set; }
}
