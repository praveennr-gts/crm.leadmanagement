namespace Gabriels.CRM.Domain.Entities.Account.AdminTool;

public class PremiumAgentWebsite
{
    public bool IsLive { get; set; }
    public bool IsSimplified { get; set; } = true;
    public string? DomainName { get; set; }
    public bool UseSecure { get; set; }
    public bool UseMediaInRandomOrder { get; set; }
    public bool AutoUpdateListings { get; set; }
    public HPImageCarouselSlides[]? slides { get; set; }
    public CustomPages[]? pages { get; set; }
    public Testimonials[]? testimonials { get; set; }
    public PressReleases[]? pressReleases { get; set; }
    public ContentFormat[]? ContentFormat { get; set; }
    public NavigationLinks[]? links { get; set; }
    public PropertyWidgets[]? propertyWidgets { get; set; }
    public CustomContent[]? htmlContainers { get; set; }
    public CustomTiles[]? tiles { get; set; }
    public Fonts? fonts { get; set; }
    public Agent? agentProfile { get; set; }
    public Dictionary<string, string> dynamicStyles { get; set; } = [];
}

public class HPImageCarousels
{
    public bool UseMediaInRandomOrder { get; set; }
    public bool AutoUpdateListings { get; set; }
    public HPImageCarouselSlides[]? slides { get; set; }
}

public class HPImageCarouselSlides
{
    public string? Title { get; set; }
    public string? ImageUrl { get; set; }
    public string? ClickThroughLink { get; set; }
    public string? VideoUrl { get; set; }
    public bool Active { get; set; } = true;
    public string? IdListing { get; set; }
    public bool IsNeighborhood { get; set; }
    public Guid uuid { get; set; }
}

public class CustomPages
{
    public string? PageTitle { get; set; }
    public string? Url { get; set; }
    public string? HtmlContent { get; set; }
    public Guid uuid { get; set; }
    public bool Active { get; set; } = true;
}

public class Testimonials
{
    public string Name { get; set; } = string.Empty;
    public DateTime DatePublished { get; set; }
    public string Content { get; set; } = string.Empty;
}

public class PressReleases
{
    public string? Name { get; set; }
    public string? Title { get; set; }
    public string? ImageThumbnail { get; set; }
    public string? Source { get; set; }
    public DateTime DatePublished { get; set; }
    public string? ArticleUrl { get; set; }
    public string? Content { get; set; }
}

public class ContentFormat
{
    public string ContentType { get; set; } = string.Empty;
    public bool Active { get; set; }
}

public class NavigationLinks
{
    public string name { get; set; } = string.Empty;
    public string url { get; set; } = string.Empty;
    public string? seopath { get; set; }
    public string? type { get; set; }
    public Guid uuid { get; set; }
    public bool openInNewWindow { get; set; }
    public bool editable { get; set; }
    public Guid pageuuid { get; set; }
    public bool IsCustomPage { get; set; }
    public bool isSortable { get; set; }
    public SubMenuLinks[] childs { get; set; } = [];
    public string? locationName { get; set; }
    public string? location { get; set; }
    public decimal IdRegion { get; set; }
    public bool IsServiceArea { get; set; }
    public int ServiceAreaNumber { get; set; }
    public int pageId { get; set; }
}

public class SubMenuLinks
{
    public string name { get; set; } = string.Empty;
    public string url { get; set; } = string.Empty;
    public string? seopath { get; set; }
    public string? type { get; set; }
    public Guid uuid { get; set; }
    public bool editable { get; set; }
    public Guid pageuuid { get; set; }
    public bool IsCustomPage { get; set; }
    public bool isSortable { get; set; }
    public SubMenuLinks[] childs { get; set; } = [];
    public string? locationName { get; set; }
    public string? location { get; set; }
    public decimal IdRegion { get; set; }
    public bool IsServiceArea { get; set; }
    public int ServiceAreaNumber { get; set; }
    public bool openInNewWindow { get; set; }
    public int pageId { get; set; }
}

public class PropertyWidgets
{
    public string? Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Rows { get; set; }
    public string? SortOrder { get; set; }
    public string? DisplayListings { get; set; }
}

public class CustomContent
{
    public string Key { get; set; } = string.Empty;
    public string? HtmlContent { get; set; }
}

public class CustomTiles
{
    public string? Name { get; set; }
    public string? ClickThroughLink { get; set; }
    public string? ImageUrl { get; set; }
}

public class Fonts
{
    public string? PrimaryFont { get; set; }
    public string? SecondaryFont { get; set; }
    public string[] FontOptions { get; set; } = [];
}

public class PawResponse
{
    public int IdWebsite { get; set; }
    public string? IdAgentWebsite { get; set; }
    public bool Status { get; set; }
}
