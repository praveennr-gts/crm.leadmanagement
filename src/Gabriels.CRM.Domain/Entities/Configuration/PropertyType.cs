namespace Gabriels.CRM.Domain.Entities.Configuration;

public class PropertyType
{
    public int IdPropertyType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
}
