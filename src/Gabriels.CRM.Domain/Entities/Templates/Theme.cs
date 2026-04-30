namespace Gabriels.CRM.Domain.Entities.Templates;

public class Theme
{
    public string id { get; set; } = string.Empty;
    public string title { get; set; } = string.Empty;
    public string? description { get; set; }
    public string? themeGroup { get; set; }
    public string? img { get; set; }
    public string? font { get; set; }
    public string? ThemeFlag { get; set; }
}
