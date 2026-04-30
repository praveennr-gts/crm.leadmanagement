namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class MediaCarousel
{
    public DisplayOption DisplayOption { get; set; } = new();
    public List<Slide> Slides { get; set; } = [];
}
