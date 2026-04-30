namespace Gabriels.CRM.Domain.Entities.Account;

public class ProfileVideo
{
    public int? VideoId { get; set; }
    public int IdLanguage { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? PreviewImage { get; set; }
    public string? VideoUrl { get; set; }
}
