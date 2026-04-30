namespace Gabriels.CRM.Domain.Entities.PrintOrders;

public class PrintOrder
{
    public int IdOrder { get; set; }
    public int IdListing { get; set; }
    public string ListingAddress { get; set; } = default!;
    public string ProductName { get; set; } = default!;
    public int Quantity { get; set; }
    public int Status { get; set; }
    public string StatusName { get; set; } = default!;
    public decimal Price { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? CompletedDate { get; set; }
}
