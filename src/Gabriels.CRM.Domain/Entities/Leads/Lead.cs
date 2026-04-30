namespace Gabriels.CRM.Domain.Entities.Leads;

public sealed class Lead
{
    public int IdLead { get; init; }
    public int IdWebsite { get; init; }
    public int IdContext { get; init; }
    public int? IdContact { get; init; }
    public int? IdAgent { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Source { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Notes { get; init; }
    public decimal? Budget { get; init; }
    public string? PropertyType { get; init; }
    public string? SearchArea { get; init; }
    public bool IsDeleted { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public IReadOnlyDictionary<string, string> CustomFields { get; init; } =
        new Dictionary<string, string>();
}
