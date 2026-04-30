namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class AgentSlide
{
    public int IdSlide { get; set; }
    public string? Title { get; set; }
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public string? ClickThroughLink { get; set; }
    public string? Type { get; set; }
    public bool IsActive { get; set; }
    public int OrderNo { get; set; }
    public string? IdListing { get; set; }
}

public class CarouselDisplayOption
{
    public string? ActiveMedia { get; set; }
    public bool? AutoActivate { get; set; }
    public bool? AutoUpdateListings { get; set; }
    public bool? UseMediaInRandomOrder { get; set; }
    public string? Listing { get; set; }
    public string? Neighborhood { get; set; }
    public string? Custom { get; set; }
}

public class VideoLocation
{
    public int IdRegion { get; set; }
    public string Name { get; set; } = default!;
}

public class CarouselVideo
{
    public int IdVideo { get; set; }
    public int? IdRegion { get; set; }
    public string? Title { get; set; }
    public string? Url { get; set; }
}

public class AutoActivateSetting
{
    public bool AutoActivate { get; set; }
    public bool HasNewListingsBeenAdded { get; set; }
}
