namespace Gabriels.CRM.Domain.Entities.Campaigns;

public class CampaignEmail
{
    public int IdCampaignEmail { get; set; }
    public string? IdRecord { get; set; }
    public string DateCreated { get; set; } = string.Empty;
    public string? ValidationGuid { get; set; }
    public string? ValidationStatus { get; set; }
    public string? DateValidated { get; set; }
    public string? PropertyThumbnail { get; set; }
    public string? Title { get; set; }
}
