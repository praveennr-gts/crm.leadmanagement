namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class Press
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DatePosted { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? Url { get; set; }
    public string? Image { get; set; }
}
