namespace Gabriels.CRM.Domain.Entities.Contacts;

public class SecondaryOwner
{
    public int IdAppUser { get; set; }
    public string IdAgent { get; set; } = string.Empty;
    public int IdAccount { get; set; }
    public int IdAccountGroup { get; set; }
    public string AccountHierarchy { get; set; } = string.Empty;
    public string AssignmentType { get; set; } = string.Empty;
    public DateTime DateAssigned { get; set; } = DateTime.UtcNow;
}
