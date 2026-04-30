namespace Gabriels.CRM.Domain.Entities.Account;

public class Agent
{
    public int IdAppUser { get; set; }
    public int IdAccountGroup { get; set; }
    public int IdAccount { get; set; }
    public string IdAgent { get; set; } = string.Empty;
    public string AccountHierarchy { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string? AgentPhonePrimary { get; set; }
    public string? AgentPhoneOffice { get; set; }
    public string? AgentPhoneBroker { get; set; }
    public string? AgentPhoto { get; set; }
    public string? AgentDecodeSpokenLanguages { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? ProfileRoundelImageUrl { get; set; }
    public string? AgentEmail { get; set; }
    public string? AuthenticationToken { get; set; }
    public string? IdTeam { get; set; }
    public string? TeamName { get; set; }
    public bool IsTeamLeader { get; set; }
    public bool Active { get; set; }
    public string? AdminGroup { get; set; }
    public string? AgentDesignation { get; set; }
    public string? AgentFax { get; set; }
    public string? AgentNameFirst { get; set; }
    public string? AgentNameLast { get; set; }
    public string? AgentPhoneMobile { get; set; }
    public string? AgentProfile { get; set; }
    public string? AgentTitle { get; set; }
    public string? AgentUrl { get; set; }
    public string? AgentOfficeAccountWebsiteUrlDomain { get; set; }
    public string? AgentAddress { get; set; }
    public string? AgentAddressHTML { get; set; }
    public string? AgentAddress1 { get; set; }
    public string? AgentAddress2 { get; set; }
    public string? AgentAddressCity { get; set; }
    public string? AgentAddressCountry { get; set; }
    public string? AgentAddressState { get; set; }
    public string? AgentAddressZip { get; set; }
    public string? BrokerEmail { get; set; }
    public string? BrokerName { get; set; }
    public string? BrokerOfficeName { get; set; }
    public string? BrokerPhone { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? MobileAppCode { get; set; }
    public string? TwitterUrl { get; set; }
    public int IdNotificationPreference { get; set; }
    public int IdWebsite { get; set; }
    public int Year { get; set; }

    // Broker-management fields (used by IBrokerAgentRepository operations)
    public int IdBrokerAgent { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? LicenseNumber { get; set; }
    public string? Bio { get; set; }
    public int? IdOffice { get; set; }
}
