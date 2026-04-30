namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class ColorOption
{
    public int IdOption { get; set; }
    public string? ColorSet { get; set; }
    public bool IsTopPick { get; set; }
    public int? IdCollection { get; set; }
    public int? IdHeaderStyle { get; set; }
}

public class FontOption
{
    public int IdFont { get; set; }
    public string Name { get; set; } = default!;
    public string? Category { get; set; }
    public bool IsPrimary { get; set; }
}

public class ColorCollection
{
    public int IdCollection { get; set; }
    public string Name { get; set; } = default!;
    public string? PreviewUrl { get; set; }
}

public class HeaderStyle
{
    public int IdHeaderStyle { get; set; }
    public string Name { get; set; } = default!;
    public string? PreviewUrl { get; set; }
    public int? IdCollection { get; set; }
}
