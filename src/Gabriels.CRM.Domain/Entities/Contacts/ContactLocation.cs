namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactLocation
{
    public int IdContactLocation { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IdRegion { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
}
