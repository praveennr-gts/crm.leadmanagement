namespace Gabriels.CRM.Domain.Entities.Leads;

public class LeadRouting
{
    public List<string> RoutingAgentList { get; set; } = [];
    public bool Active { get; set; }
    public int RoutingMode { get; set; }
}
