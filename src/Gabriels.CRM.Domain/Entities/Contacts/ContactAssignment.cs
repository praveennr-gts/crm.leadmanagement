namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactAssignment
{
    public int IdContact { get; set; }
    public DateTime DateCreated { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public DateTime DateAssigned { get; set; }
    public string Source { get; set; } = string.Empty;
    public string InquiryInfo { get; set; } = string.Empty;
    public DateTime LastActive { get; set; }
    public string ConsultantName { get; set; } = string.Empty;
    public DateTime ConsultantDateAssigned { get; set; }
}
