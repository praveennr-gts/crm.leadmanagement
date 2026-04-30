namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class Tile
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string? Image { get; set; }
    public int OrderNo { get; set; }
}
