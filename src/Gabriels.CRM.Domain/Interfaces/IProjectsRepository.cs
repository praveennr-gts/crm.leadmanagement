using Gabriels.CRM.Domain.Entities.Projects;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IProjectsRepository
{
    // ── Overview ───────────────────────────────────────────────────────────────
    Task<IReadOnlyList<ProjectTask>> GetProjectsAsync(string? type, string? status, int? idListing, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<ProjectTaskDetail?> GetTaskDetailAsync(int idTask, int idWebsite, CancellationToken ct = default);
    Task<string?> GetProjectStatusAsync(int? idTask, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectTransition>> GetTaskTransitionsAsync(int idTask, int idWebsite, CancellationToken ct = default);

    // ── Task CRUD ──────────────────────────────────────────────────────────────
    Task<int> AddProjectTaskAsync(string taskJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task AddProjectTasksAsync(string tasksJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task UpdateProjectTaskAsync(int idTask, string taskJson, CancellationToken ct = default);
    Task DeleteProjectTaskAsync(int idTask, CancellationToken ct = default);
    Task<TaskPropertyWebsiteDomain?> GetTaskPropertyWebsiteDomainAsync(int idTask, CancellationToken ct = default);
    Task DeleteAttachmentAsync(int idTask, int idAttachment, CancellationToken ct = default);

    // ── Workflow transitions ───────────────────────────────────────────────────
    Task TransitionTaskAsync(int idTask, string transitionName, string? notes, int idAppUser, CancellationToken ct = default);

    // ── AQ task ────────────────────────────────────────────────────────────────
    Task AssignAqTaskForReviewAsync(int idTask, int idAppUser, CancellationToken ct = default);
    Task CancelAqTaskAsync(int idTask, int idAppUser, CancellationToken ct = default);
    Task ApproveAqTaskAsync(int idTask, int idAppUser, CancellationToken ct = default);
    Task<AqTaskDocument?> GetAqTaskDocumentAsync(int idTask, CancellationToken ct = default);
    Task<string?> GetAeTaskTypeAsync(int idWebsite, CancellationToken ct = default);

    // ── AE project ─────────────────────────────────────────────────────────────
    Task<int> AddAeProjectTaskAsync(string taskJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task CompleteAeProjectAsync(int idTask, int idAppUser, CancellationToken ct = default);
    Task<IReadOnlyList<AssistantUser>> GetAeUsersAsync(int idWebsite, CancellationToken ct = default);

    // ── AOD task ───────────────────────────────────────────────────────────────
    Task<string?> GetAodTaskTypeAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetAodStatusAsync(int idWebsite, CancellationToken ct = default);
    Task<string?> GetAodCalendarAsync(int idWebsite, CancellationToken ct = default);
    Task CompleteAodTaskAsync(int idTask, int idAppUser, CancellationToken ct = default);
    Task RejectAodTaskAsync(int idTask, string reason, int idAppUser, CancellationToken ct = default);

    // ── Submissions ────────────────────────────────────────────────────────────
    Task<int> AddSubmissionAsync(int idTask, string submissionJson, int idAppUser, CancellationToken ct = default);
    Task UpdateSubmissionAsync(int idTask, int idSubmission, string submissionJson, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectTask>> GetSubTasksAsync(int idTask, CancellationToken ct = default);
    Task<IReadOnlyList<AqTaskDocument>> GetPackageUploadPdfsAsync(int idTask, CancellationToken ct = default);

    // ── PM workflow ────────────────────────────────────────────────────────────
    Task AcceptPmRequestAsync(int idTask, int idAppUser, CancellationToken ct = default);
    Task RejectPmRequestAsync(int idTask, string reason, int idAppUser, CancellationToken ct = default);
    Task CancelPmAsync(int idTask, int idAppUser, CancellationToken ct = default);
    Task ClosePmAsync(int idTask, int idAppUser, CancellationToken ct = default);
    Task ReassignPmAsync(int idTask, int idAssignee, string? notes, int idAppUser, CancellationToken ct = default);
    Task<int> AddPmSubmissionAsync(int idTask, string submissionJson, int idAppUser, CancellationToken ct = default);
    Task CompleteWithTimePmAsync(int idTask, decimal hoursSpent, string? notes, int idAppUser, CancellationToken ct = default);
    Task ImportListingDocumentsPmAsync(int idTask, int idAppUser, CancellationToken ct = default);

    // ── PMP ────────────────────────────────────────────────────────────────────
    Task<IReadOnlyList<PmpPackage>> GetPmpPackagesAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<PmpExtraOption>> GetPmpExtraOptionsAsync(int idWebsite, CancellationToken ct = default);
    Task<bool> GetListingHasPackageRequestAsync(int idListing, int idWebsite, CancellationToken ct = default);
    Task<bool> CheckListingAcceptedPackageRequestAsync(int idListing, int idWebsite, CancellationToken ct = default);
    Task<int> CreateALaCarteRequestAsync(string requestJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<int> CreatePmpPackageRequestAsync(string requestJson, int idAppUser, int idWebsite, CancellationToken ct = default);

    // ── Designers & assistants ─────────────────────────────────────────────────
    Task<IReadOnlyList<PmpDesigner>> GetPmpDesignersAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<PmpAvailabilityStatus>> GetPmpAvailabilityStatusesAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<PmpService>> GetPmpServicesAsync(int idWebsite, CancellationToken ct = default);
    Task<PmpDesigner?> GetDesignerAvailabilityAsync(int idDesigner, int idWebsite, CancellationToken ct = default);
    Task SetDesignerAvailabilityAsync(int idDesigner, int status, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<AssistantUser>> GetAllAssistantsAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<AssistantUser>> GetAvailableAssistantsAsync(string? filterJson, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<AssistantAvailabilitySlot>> GetAdminCalendarAsync(int idWebsite, CancellationToken ct = default);
    Task<int> AddAssistantAvailabilityAsync(DateTimeOffset startTime, DateTimeOffset endTime, string? notes, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task UpdateAssistantAvailabilityAsync(int idAvailability, DateTimeOffset startTime, DateTimeOffset endTime, string? notes, CancellationToken ct = default);
    Task DeleteAssistantAvailabilityAsync(int idAvailability, CancellationToken ct = default);
}
