namespace Gabriels.CRM.Domain.Entities.Support;

public class SupportTicket
{
    public int IdTicket { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int? IdAssignee { get; set; }
    public string? AssigneeName { get; set; }
    public int IdUser { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public DateTime? DateModified { get; set; }
}

public class SupportMember
{
    public int IdUser { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class RoundRobinUser
{
    public int IdUser { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public class LoginToken
{
    public string Token { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public int IdWebsite { get; set; }
}

public class SslTicketStatus
{
    public int IdTicket { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Domain { get; set; }
    public DateTime? ProvisionedAt { get; set; }
}
