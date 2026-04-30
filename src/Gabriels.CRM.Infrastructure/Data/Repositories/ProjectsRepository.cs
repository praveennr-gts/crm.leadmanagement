using Dapper;
using Gabriels.CRM.Domain.Entities.Projects;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class ProjectsRepository(IDbConnectionFactory db) : IProjectsRepository
{
    // ── Overview ───────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ProjectTask>> GetProjectsAsync(string? type, string? status, int? idListing, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ProjectTask>(new CommandDefinition("usp_CRM_GetProjectTasks",
            new { Type = type, Status = status, IdListing = idListing, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<ProjectTaskDetail?> GetTaskDetailAsync(int idTask, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ProjectTaskDetail>(new CommandDefinition("usp_CRM_GetProjectTaskDetail",
            new { IdTask = idTask, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetProjectStatusAsync(int? idTask, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetProjectStatus",
            new { IdTask = idTask, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ProjectTransition>> GetTaskTransitionsAsync(int idTask, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ProjectTransition>(new CommandDefinition("usp_CRM_GetTaskTransitions",
            new { IdTask = idTask, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    // ── Task CRUD ──────────────────────────────────────────────────────────────

    public async Task<int> AddProjectTaskAsync(string taskJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_AddProjectTask",
            new { TaskJson = taskJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task AddProjectTasksAsync(string tasksJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_AddProjectTasks",
            new { TasksJson = tasksJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task UpdateProjectTaskAsync(int idTask, string taskJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_UpdateProjectTask",
            new { IdTask = idTask, TaskJson = taskJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeleteProjectTaskAsync(int idTask, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeleteProjectTask",
            new { IdTask = idTask }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<TaskPropertyWebsiteDomain?> GetTaskPropertyWebsiteDomainAsync(int idTask, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<TaskPropertyWebsiteDomain>(new CommandDefinition("usp_CRM_GetTaskPropertyWebsiteDomain",
            new { IdTask = idTask }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeleteAttachmentAsync(int idTask, int idAttachment, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeleteProjectAttachment",
            new { IdTask = idTask, IdAttachment = idAttachment }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    // ── Workflow transitions ───────────────────────────────────────────────────

    public async Task TransitionTaskAsync(int idTask, string transitionName, string? notes, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_TransitionTask",
            new { IdTask = idTask, TransitionName = transitionName, Notes = notes, IdAppUser = idAppUser },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    // ── AQ task ────────────────────────────────────────────────────────────────

    public async Task AssignAqTaskForReviewAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_AssignAQTaskForReview",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CancelAqTaskAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CancelAQTask",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ApproveAqTaskAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ApproveAQTask",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<AqTaskDocument?> GetAqTaskDocumentAsync(int idTask, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AqTaskDocument>(new CommandDefinition("usp_CRM_GetAQTaskDocument",
            new { IdTask = idTask }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetAeTaskTypeAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetAETaskType",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    // ── AE project ─────────────────────────────────────────────────────────────

    public async Task<int> AddAeProjectTaskAsync(string taskJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_AddAEProjectTask",
            new { TaskJson = taskJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CompleteAeProjectAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CompleteAEProject",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<AssistantUser>> GetAeUsersAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<AssistantUser>(new CommandDefinition("usp_CRM_GetAEAppUsers",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    // ── AOD task ───────────────────────────────────────────────────────────────

    public async Task<string?> GetAodTaskTypeAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetAODTaskType",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetAodStatusAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_GetAODTaskStatus",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> GetAodCalendarAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_AODAssistantAvailabilityCalendar",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CompleteAodTaskAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CompleteAODTask",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task RejectAodTaskAsync(int idTask, string reason, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_RejectAODTask",
            new { IdTask = idTask, Reason = reason, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    // ── Submissions ────────────────────────────────────────────────────────────

    public async Task<int> AddSubmissionAsync(int idTask, string submissionJson, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_AddProjectSubmission",
            new { IdTask = idTask, SubmissionJson = submissionJson, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task UpdateSubmissionAsync(int idTask, int idSubmission, string submissionJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_UpdateProjectSubmission",
            new { IdTask = idTask, IdSubmission = idSubmission, SubmissionJson = submissionJson }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ProjectTask>> GetSubTasksAsync(int idTask, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ProjectTask>(new CommandDefinition("usp_CRM_GetProjectSubTasks",
            new { IdTask = idTask }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<AqTaskDocument>> GetPackageUploadPdfsAsync(int idTask, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<AqTaskDocument>(new CommandDefinition("usp_CRM_GetPackageUploadPdfs",
            new { IdTask = idTask }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    // ── PM workflow ────────────────────────────────────────────────────────────

    public async Task AcceptPmRequestAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_AcceptRequestPM",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task RejectPmRequestAsync(int idTask, string reason, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_RejectRequestPM",
            new { IdTask = idTask, Reason = reason, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CancelPmAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CancelRequestPM",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ClosePmAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CloseRequestPM",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ReassignPmAsync(int idTask, int idAssignee, string? notes, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ReAssignTaskPM",
            new { IdTask = idTask, IdAssignee = idAssignee, Notes = notes, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<int> AddPmSubmissionAsync(int idTask, string submissionJson, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_AddProjectSubmissionPM",
            new { IdTask = idTask, SubmissionJson = submissionJson, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CompleteWithTimePmAsync(int idTask, decimal hoursSpent, string? notes, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CompleteWithTimePM",
            new { IdTask = idTask, HoursSpent = hoursSpent, Notes = notes, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task ImportListingDocumentsPmAsync(int idTask, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_ImportToListingDocumentsPM",
            new { IdTask = idTask, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    // ── PMP ────────────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<PmpPackage>> GetPmpPackagesAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<PmpPackage>(new CommandDefinition("usp_CRM_PMP_GetPackages",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<PmpExtraOption>> GetPmpExtraOptionsAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<PmpExtraOption>(new CommandDefinition("usp_CRM_PMP_ExtraOptions",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<bool> GetListingHasPackageRequestAsync(int idListing, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<bool>(new CommandDefinition("usp_CRM_PMP_GetListingHasPackageRequest",
            new { IdListing = idListing, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<bool> CheckListingAcceptedPackageRequestAsync(int idListing, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<bool>(new CommandDefinition("usp_CRM_PMP_CheckListingAcceptedPackageRequest",
            new { IdListing = idListing, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<int> CreateALaCarteRequestAsync(string requestJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_PMP_CreateALaCarteRequest",
            new { RequestJson = requestJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<int> CreatePmpPackageRequestAsync(string requestJson, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_PMP_AddPackageRequest",
            new { RequestJson = requestJson, IdAppUser = idAppUser, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    // ── Designers & assistants ─────────────────────────────────────────────────

    public async Task<IReadOnlyList<PmpDesigner>> GetPmpDesignersAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<PmpDesigner>(new CommandDefinition("usp_CRM_PMPGetDesigners",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<PmpAvailabilityStatus>> GetPmpAvailabilityStatusesAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<PmpAvailabilityStatus>(new CommandDefinition("usp_CRM_PMPGetAvailabilityStatuses",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<PmpService>> GetPmpServicesAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<PmpService>(new CommandDefinition("usp_CRM_PMPGetServices",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<PmpDesigner?> GetDesignerAvailabilityAsync(int idDesigner, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<PmpDesigner>(new CommandDefinition("usp_CRM_PMPGetDesignerAvailabilityStatus",
            new { IdDesigner = idDesigner, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task SetDesignerAvailabilityAsync(int idDesigner, int status, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_PMPSetDesignerAvailabilityStatus",
            new { IdDesigner = idDesigner, Status = status, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<AssistantUser>> GetAllAssistantsAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<AssistantUser>(new CommandDefinition("usp_CRM_GetAllAssistants",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<AssistantUser>> GetAvailableAssistantsAsync(string? filterJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<AssistantUser>(new CommandDefinition("usp_CRM_GetAvailableAssistants",
            new { FilterJson = filterJson, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<AssistantAvailabilitySlot>> GetAdminCalendarAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<AssistantAvailabilitySlot>(new CommandDefinition("usp_CRM_GetAssistantAvailabilityCalendarAdminView",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<int> AddAssistantAvailabilityAsync(DateTimeOffset startTime, DateTimeOffset endTime, string? notes, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_AddAssistantAvailability",
            new { StartTime = startTime, EndTime = endTime, Notes = notes, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task UpdateAssistantAvailabilityAsync(int idAvailability, DateTimeOffset startTime, DateTimeOffset endTime, string? notes, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_UpdateAssistantAvailability",
            new { IdAvailability = idAvailability, StartTime = startTime, EndTime = endTime, Notes = notes },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeleteAssistantAvailabilityAsync(int idAvailability, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeleteAssistantAvailability",
            new { IdAvailability = idAvailability }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
}
