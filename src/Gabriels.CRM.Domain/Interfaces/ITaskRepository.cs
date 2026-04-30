using Gabriels.CRM.Domain.Entities.Tasks;

namespace Gabriels.CRM.Domain.Interfaces;

public sealed class TaskFilter
{
    public int IdAppUser { get; init; }
    public int? IdContact { get; init; }
    public string? Status { get; init; }
}

public interface ITaskRepository
{
    Task<IReadOnlyList<CrmTask>> GetTasksAsync(TaskFilter filter, CancellationToken ct = default);
    Task<CrmTask?> GetTaskByIdAsync(int idTask, CancellationToken ct = default);
    Task<int> SaveTaskAsync(CrmTask task, CancellationToken ct = default);
    Task<IReadOnlyList<Entities.Tasks.TaskStatus>> GetTaskStatusesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TaskPriority>> GetTaskPrioritiesAsync(CancellationToken ct = default);
}
