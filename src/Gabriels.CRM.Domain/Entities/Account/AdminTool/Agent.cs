namespace Gabriels.CRM.Domain.Entities.Account.AdminTool;

public class Agent
{
    public int IdAppUser { get; set; }
    public string IdAgent { get; set; } = string.Empty;
    public int IdAccountGroup { get; set; }
    public int IdAccount { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? AgentTitle { get; set; }
    public string? AgentProfile { get; set; }
    public string? ProfilePhoto { get; set; }
    public string? AgentLogo { get; set; }
    public ContactInfo? ContactInfo { get; set; }
    public SocialMedia? SocialMedia { get; set; }
    public Address? Address { get; set; }
    public Video[]? Videos { get; set; }
    public SupercedeFlags? SupercedeFlags { get; set; }
}
