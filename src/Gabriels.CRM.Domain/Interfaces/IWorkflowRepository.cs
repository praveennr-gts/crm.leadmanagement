using Gabriels.CRM.Domain.Entities.Workflows;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IWorkflowRepository
{
    Task<IReadOnlyList<Workflow>> GetWorkflowsAsync(int idAppUser, CancellationToken ct = default);
    Task<Workflow?> GetWorkflowByIdAsync(int idWorkflow, CancellationToken ct = default);
    Task<int> CreateWorkflowAsync(Workflow workflow, CancellationToken ct = default);
    Task UpdateWorkflowAsync(Workflow workflow, CancellationToken ct = default);
    Task RemoveWorkflowAsync(int idWorkflow, CancellationToken ct = default);
    Task<IReadOnlyList<WorkflowTask>> GetWorkflowTasksAsync(int idWorkflow, CancellationToken ct = default);
    Task<int> CreateWorkflowTaskAsync(WorkflowTask task, CancellationToken ct = default);
    Task UpdateWorkflowTaskAsync(WorkflowTask task, CancellationToken ct = default);
    Task RemoveWorkflowTaskAsync(int idWorkflow, int idTask, CancellationToken ct = default);
    Task<WorkflowShareOption?> GetWorkflowShareOptionAsync(int idWorkflow, CancellationToken ct = default);
    Task SetWorkflowShareOptionAsync(int idWorkflow, int shareOption, int[]? idTargets, CancellationToken ct = default);
}
