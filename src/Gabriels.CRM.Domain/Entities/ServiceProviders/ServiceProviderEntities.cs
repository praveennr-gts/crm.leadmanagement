namespace Gabriels.CRM.Domain.Entities.ServiceProviders;

public class ServiceProvider
{
    public int IdProvider { get; set; }
    public string Name { get; set; } = default!;
    public string? Category { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Notes { get; set; }
    public double? Rating { get; set; }
    public int ReviewCount { get; set; }
    public bool IsActive { get; set; }
}

public class ServiceProviderCategory
{
    public int IdCategory { get; set; }
    public string Name { get; set; } = default!;
}

public class ServiceProviderReview
{
    public int IdReview { get; set; }
    public int IdProvider { get; set; }
    public int IdAppUser { get; set; }
    public string ReviewerName { get; set; } = default!;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
}
