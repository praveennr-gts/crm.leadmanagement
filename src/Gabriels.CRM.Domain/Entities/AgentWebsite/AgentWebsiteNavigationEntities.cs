namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class NavigationPage
{
    public int IdPage { get; set; }
    public string Name { get; set; } = default!;
    public string? Url { get; set; }
    public bool IsActive { get; set; }
    public int OrderNo { get; set; }
    public string? PageType { get; set; }
}

public class Testimonial
{
    public int IdTestimonial { get; set; }
    public string Name { get; set; } = default!;
    public string Content { get; set; } = default!;
    public string? Date { get; set; }
    public bool IsActive { get; set; }
}

public class PressItem
{
    public int IdPress { get; set; }
    public string Title { get; set; } = default!;
    public string? Url { get; set; }
    public string? Source { get; set; }
    public string? Date { get; set; }
}

public class CustomPage
{
    public int IdPage { get; set; }
    public string Title { get; set; } = default!;
    public string? Slug { get; set; }
    public string? Content { get; set; }
    public bool IsActive { get; set; }
    public int OrderNo { get; set; }
    public string? PageType { get; set; }
}

public class LibrarySource
{
    public int IdSource { get; set; }
    public string Name { get; set; } = default!;
    public string? Url { get; set; }
}

public class PageMeta
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Keywords { get; set; }
}
