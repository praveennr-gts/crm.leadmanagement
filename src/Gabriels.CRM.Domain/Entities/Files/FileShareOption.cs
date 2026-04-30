namespace Gabriels.CRM.Domain.Entities.Files;

public class FileShareOption
{
    public int ShareOption { get; set; }
    public IReadOnlyList<int> IdTargets { get; set; } = [];
}
