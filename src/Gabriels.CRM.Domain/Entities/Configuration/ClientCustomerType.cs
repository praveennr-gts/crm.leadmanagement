namespace Gabriels.CRM.Domain.Entities.Configuration;

public class ClientCustomerType
{
    public int IdClientCustomerType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
}
