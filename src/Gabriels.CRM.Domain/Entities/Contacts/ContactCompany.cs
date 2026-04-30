namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactCompany
{
    public string Action { get; set; } = string.Empty;
    public int? IdCompany { get; set; }
    public string Name { get; set; } = string.Empty;
    public string EmployeeCount { get; set; } = string.Empty;
}
