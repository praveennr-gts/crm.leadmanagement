namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class DisplayOption
{
    public string ActiveMedia { get; set; } = "all";
    public string Listing { get; set; } = "all";
    public string Neighborhood { get; set; } = "all";
    public string Custom { get; set; } = "all";
    public bool? UseMediaInRandomOrder { get; set; } = false;
    public bool? AutoUpdateListings { get; set; } = true;
    public bool? AutoActivate { get; set; } = true;
}
