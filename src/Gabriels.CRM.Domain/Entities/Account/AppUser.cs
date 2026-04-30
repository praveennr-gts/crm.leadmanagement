namespace Gabriels.CRM.Domain.Entities.Account;

public sealed class AppUser
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public int IdAppUser { get; init; }
    public string Email { get; init; } = string.Empty;
    public string? IdRecord { get; init; }
    public string? ContactMobile { get; init; }
    public string? ContactEmail { get; init; }
    public string? ContactWebsite { get; init; }
    public string? AgentPhoto { get; init; }
    public int? IdWebsite { get; init; }
    public string? ContextName { get; init; }
    public int RecordType { get; init; }
    public string? RecordTypeDisplay { get; init; }
    public bool Active { get; init; }
    public bool LeadRoutingEnabled { get; init; }
    public bool AllowLoginUserFullControl { get; init; }
    public string? TemplateHeaderLogo { get; init; }
    public string? ReplyToEmail { get; init; }
}
