namespace Gabriels.CRM.Domain.Entities.Account;

public sealed class User
{
    public int IdAppUser { get; init; }
    public int IdWebsite { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? ReplyToEmail { get; init; }
    public string? ContextName { get; init; }
    public string? IdRecord { get; init; }
    public int RecordType { get; init; }
    public int IdUserStatus { get; init; }
    public string? Company { get; init; }
    public string? Office { get; init; }
}
