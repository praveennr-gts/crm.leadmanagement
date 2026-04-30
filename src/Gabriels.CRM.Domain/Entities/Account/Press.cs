namespace Gabriels.CRM.Domain.Entities.Account;

public class Press
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DateCreated { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string? Image { get; set; }
}
