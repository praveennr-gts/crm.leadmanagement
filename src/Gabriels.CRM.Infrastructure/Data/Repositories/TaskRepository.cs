using Dapper;
using Gabriels.CRM.Domain.Entities.Tasks;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class TaskRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : ITaskRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<IReadOnlyList<CrmTask>> GetTasksAsync(TaskFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<CrmTask>(new CommandDefinition(
            "usp_CRM_GetTasks",
            new { filter.IdAppUser, filter.IdContact, filter.Status },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<CrmTask?> GetTaskByIdAsync(int idTask, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<CrmTask>(new CommandDefinition(
            "usp_CRM_GetTaskById",
            new { IdTask = idTask },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> SaveTaskAsync(CrmTask task, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_SaveTask",
            new
            {
                task.IdTask,
                task.Subject,
                task.Notes,
                task.IdContact,
                task.dueDate,
                task.IdTaskPriority,
                task.IdTaskStatus
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Domain.Entities.Tasks.TaskStatus>> GetTaskStatusesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Domain.Entities.Tasks.TaskStatus>(new CommandDefinition(
            "usp_CRM_GetTaskStatuses",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<TaskPriority>> GetTaskPrioritiesAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<TaskPriority>(new CommandDefinition(
            "usp_CRM_GetTaskPriorities",
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }
}
