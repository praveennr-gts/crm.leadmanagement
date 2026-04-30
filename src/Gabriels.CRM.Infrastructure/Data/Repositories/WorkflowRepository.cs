using Dapper;
using Gabriels.CRM.Domain.Entities.Workflows;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class WorkflowRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IWorkflowRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<IReadOnlyList<Workflow>> GetWorkflowsAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Workflow>(new CommandDefinition(
            "usp_CRM_GetWorkflows",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<Workflow?> GetWorkflowByIdAsync(int idWorkflow, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Workflow>(new CommandDefinition(
            "usp_CRM_GetWorkflowById",
            new { IdDripMarketingWorkflow = idWorkflow },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> CreateWorkflowAsync(Workflow workflow, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateWorkflow",
            new { workflow.Name, workflow.Description, workflow.Status },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateWorkflowAsync(Workflow workflow, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateWorkflow",
            new
            {
                IdDripMarketingWorkflow = workflow.IdDripMarketingWorkflow,
                workflow.Name,
                workflow.Description,
                workflow.Status
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task RemoveWorkflowAsync(int idWorkflow, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RemoveWorkflow",
            new { IdDripMarketingWorkflow = idWorkflow },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<WorkflowTask>> GetWorkflowTasksAsync(int idWorkflow, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<WorkflowTask>(new CommandDefinition(
            "usp_CRM_GetWorkflowTasks",
            new { IdDripMarketingWorkflow = idWorkflow },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> CreateWorkflowTaskAsync(WorkflowTask task, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateWorkflowTask",
            new
            {
                task.IdDripMarketingWorkflow,
                task.TaskType,
                task.DelayValue,
                task.DelayInDays,
                task.WorkflowTaskDescription
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateWorkflowTaskAsync(WorkflowTask task, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateWorkflowTask",
            new
            {
                task.IdDripMarketingWorkflowTask,
                task.IdDripMarketingWorkflow,
                task.TaskType,
                task.DelayValue,
                task.DelayInDays,
                task.WorkflowTaskDescription
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task RemoveWorkflowTaskAsync(int idWorkflow, int idTask, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RemoveWorkflowTask",
            new { IdDripMarketingWorkflow = idWorkflow, IdDripMarketingWorkflowTask = idTask },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<WorkflowShareOption?> GetWorkflowShareOptionAsync(int idWorkflow, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<WorkflowShareOption>(new CommandDefinition(
            "usp_CRM_GetWorkflowShareOption",
            new { IdDripMarketingWorkflow = idWorkflow },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SetWorkflowShareOptionAsync(
        int idWorkflow, int shareOption, int[]? idTargets, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetWorkflowShareOption",
            new
            {
                IdDripMarketingWorkflow = idWorkflow,
                ShareOption = shareOption,
                IdTargets = idTargets is null ? null : string.Join(",", idTargets)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
