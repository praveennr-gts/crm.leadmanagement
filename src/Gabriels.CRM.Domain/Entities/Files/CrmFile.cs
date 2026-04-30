namespace Gabriels.CRM.Domain.Entities.Files;

public class CrmFile
{
    public int IdFile { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Tags { get; set; }
    public string? Url { get; set; }
    public int IdAppUser { get; set; }
    public DateTime DateCreated { get; set; }
}
