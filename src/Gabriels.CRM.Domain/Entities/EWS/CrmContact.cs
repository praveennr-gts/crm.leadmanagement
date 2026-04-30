namespace Gabriels.CRM.Domain.Entities.EWS;

public class CrmContact
{
    public int IdContact { get; set; }
    public int IdParentContact { get; set; }
    public int IdAccount { get; set; }
    public int IdAccountGroup { get; set; }
    public string IdAgent { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
    public bool Active { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ExternalSyncId { get; set; } = string.Empty;
    public DateTime DateModified { get; set; }
}
