namespace Gabriels.CRM.Domain.Entities.Workflows;

public class WorkflowShareOption
{
    public int ShareOption { get; set; }
    public IReadOnlyList<int> IdTargets { get; set; } = [];
}
