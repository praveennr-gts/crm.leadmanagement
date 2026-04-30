namespace Gabriels.CRM.Domain.Entities.Files;

public class ProtectedFile
{
    public int IdFile { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsVisible { get; set; }
    public DateTime DateCreated { get; set; }
}
