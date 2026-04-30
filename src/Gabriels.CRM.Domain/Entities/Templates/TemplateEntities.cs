namespace Gabriels.CRM.Domain.Entities.Templates;

public class EmailTemplate
{
    public int IdTemplate { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string HtmlBody { get; set; } = string.Empty;
    public int? IdGroup { get; set; }
    public string? GroupName { get; set; }
    public string? Tag { get; set; }
    public bool IsFavorite { get; set; }
    public bool IsShared { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
}

public class EmailTemplateGroup
{
    public int IdGroup { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TemplateCount { get; set; }
}

public class Template
{
    public int IdTemplate { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Type { get; set; }
    public string? Content { get; set; }
    public string? Tag { get; set; }
    public string? Theme { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
}

public class TemplateTag
{
    public int IdTag { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ThemeItem
{
    public int IdTheme { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
}

public class TemplateDraft
{
    public int IdDraft { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Content { get; set; }
    public DateTime DateSaved { get; set; }
}

public class TemplateShareOption
{
    public int IdTemplate { get; set; }
    public int ShareOption { get; set; }
    public int[]? IdTargets { get; set; }
}

public class CrossMarketingTemplate
{
    public int IdTemplate { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public int IdWebsite { get; set; }
    public string? WebsiteName { get; set; }
}
