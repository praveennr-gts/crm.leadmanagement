namespace Gabriels.CRM.Domain.Entities.Contacts;

public sealed class Contact
{
    public int IdContact { get; init; }
    public int IdWebsite { get; init; }
    public int IdContext { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? MobilePhone { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? Zip { get; init; }
    public string? Country { get; init; }
    public int? IdAgent { get; init; }
    public string? Source { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Notes { get; init; }
    public bool IsDeleted { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public IReadOnlyList<ContactEmail> Emails { get; init; } = [];
    public IReadOnlyList<ContactPhone> Phones { get; init; } = [];
    public IReadOnlyDictionary<string, string> CustomFields { get; init; } =
        new Dictionary<string, string>();
}

public class ContactEmail
{
    public string Action { get; set; } = string.Empty;
    public int IdContactEmail { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool Verified { get; set; }
    public bool Primary { get; set; }
}

public class ContactPhone
{
    public string Action { get; set; } = string.Empty;
    public int IdContactPhone { get; set; }
    public int IdPhoneType { get; set; }
    public string Phone { get; set; } = string.Empty;
    public bool Verified { get; set; }
    public bool Primary { get; set; }
}
