namespace Gabriels.CRM.Domain.Entities.Account;

public class Testimonial
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DateCreated { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
}
