namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactFamilyMember
{
    public string Action { get; set; } = string.Empty;
    public int? IdContactConverted { get; set; }
    public int IdContactFamilyMember { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int IdContactRelationshipType { get; set; }
    public IEnumerable<int> ContactTypeIds { get; set; } = [];
    public string? Birthday { get; set; }
    public string? Notes { get; set; }
    public string? Email { get; set; }
}
