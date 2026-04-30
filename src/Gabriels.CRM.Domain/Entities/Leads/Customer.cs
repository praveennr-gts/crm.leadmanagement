namespace Gabriels.CRM.Domain.Entities.Leads;

public class Customer
{
    public int IdLead { get; set; }
    public string? IdAgentSales { get; set; }
    public string? IdAgentSim { get; set; }
    public string? IdAgentCsm { get; set; }
    public int IdContractTerm { get; set; }
    public int IdWebsite { get; set; }
    public int ImplementationCycle { get; set; }
    public int Powering_Affinity { get; set; }
    public int Powering_Xcelerate { get; set; }
    public int Implementation_Affinity { get; set; }
    public int Implementation_Xcelerate { get; set; }
    public string? BetaSiteUrl { get; set; }
    public string? ProductionLaunchUrl { get; set; }
    public int IdAccountGroup { get; set; }
    public string? AdminSiteUrl { get; set; }
    public string? SiteName { get; set; }
    public int AdminGroupId { get; set; }
    public int BetaSiteStatus { get; set; }
    public int ImplementationType { get; set; }
    public int CustomerTier { get; set; }
    public string? EstimatedLaunchDate { get; set; }
    public int Monthly_AdvanceAgentWebsite { get; set; }
}
