namespace Gabriels.CRM.Domain.Entities.Deals;

public class DealType
{
    public int IdDealType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IEnumerable<DealStatus> Statuses { get; set; } = [];
}
