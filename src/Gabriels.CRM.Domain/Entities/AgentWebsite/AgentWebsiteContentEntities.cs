namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class ContentSection
{
    public int IdSection { get; set; }
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; }
    public int OrderNo { get; set; }
    public string? SectionType { get; set; }
}

public class CustomTile
{
    public int IdTile { get; set; }
    public string Title { get; set; } = default!;
    public string? ImageUrl { get; set; }
    public string? Link { get; set; }
    public int OrderNo { get; set; }
    public bool IsActive { get; set; }
}

public class PropertyWidget
{
    public int IdWidget { get; set; }
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; }
    public int OrderNo { get; set; }
}

public class CustomContent
{
    public int IdContent { get; set; }
    public string Title { get; set; } = default!;
    public string? Html { get; set; }
    public bool IsActive { get; set; }
    public int OrderNo { get; set; }
}

public class AboutUs
{
    public string? Title { get; set; }
    public string? Text { get; set; }
    public string? BackgroundImageUrl { get; set; }
}
