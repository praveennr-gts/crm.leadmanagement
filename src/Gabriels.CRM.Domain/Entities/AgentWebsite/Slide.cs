namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class Slide
{
    public int IdSlide { get; set; }
    public string? IdListing { get; set; }
    public string? Title { get; set; }
    public string Active { get; set; } = string.Empty;
    public string? ClickThroughLink { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public string? Type { get; set; }
    public int OrderNo { get; set; }
    public string? Location { get; set; }
}
