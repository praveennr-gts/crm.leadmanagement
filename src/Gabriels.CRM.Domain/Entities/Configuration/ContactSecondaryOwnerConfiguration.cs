using Gabriels.CRM.Domain.Entities.Authorization;

namespace Gabriels.CRM.Domain.Entities.Configuration;

public class ContactSecondaryOwnerConfiguration
{
    public int IdWebsite { get; set; }
    public string AssignmentType { get; set; } = string.Empty;
    public IEnumerable<Permission> Permissions { get; set; } = [];
}
