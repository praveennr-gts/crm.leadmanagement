namespace Gabriels.CRM.Domain.Entities.Configuration;

public class Lookup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Key { get; set; }
}

public class ConfigurationItem
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class ContactManagerColumn
{
    public string ColumnKey { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool IsVisible { get; set; }
    public int SortOrder { get; set; }
}
