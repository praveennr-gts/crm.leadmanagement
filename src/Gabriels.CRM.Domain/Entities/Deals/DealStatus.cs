namespace Gabriels.CRM.Domain.Entities.Deals;

public class DealStatus
{
    public int IdDealStatus { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
