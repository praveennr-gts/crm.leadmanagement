namespace Gabriels.CRM.Domain.Entities.Tasks;

public class CrmTask
{
    public int IdTask { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public int IdContact { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string? dueDate { get; set; }
    public string? TaskCompletedDate { get; set; }
    public int IdTaskPriority { get; set; }
    public int IdTaskStatus { get; set; }
}
