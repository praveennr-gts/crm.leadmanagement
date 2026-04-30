namespace Gabriels.CRM.Domain.Entities.Campaigns;

public class CampaignEmailImpression
{
    public string? IdCampaignEmailImpression { get; set; }
    public int IdCampaignEmail { get; set; }
    public string? IdCampaign { get; set; }
    public string? IdContact { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? LeadName { get; set; }
    public string? ClickThroughURL { get; set; }
    public string? ValidationStatus { get; set; }
    public string DateLogged { get; set; } = string.Empty;
}
