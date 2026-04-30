namespace Gabriels.CRM.Domain.Entities.Teams;

public class TeamAgent
{
    public string AgentName { get; set; } = string.Empty;
    public string AgentId { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Token { get; set; }
    public string? IdTeam { get; set; }
    public string? TeamName { get; set; }
    public bool IsTeamLeader { get; set; }
    public string? AgentDecodeSpokenLanguages { get; set; }
    public bool Active { get; set; }
    public int IdAppUser { get; set; }
}
