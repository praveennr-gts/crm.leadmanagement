using Gabriels.CRM.Domain.Entities.Projects;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Projects;

public sealed record GetProjectsQuery(string? Type, string? Status, int? IdListing, int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<ProjectTask>>>;

internal sealed class GetProjectsHandler(IProjectsRepository repo) : IRequestHandler<GetProjectsQuery, Result<IReadOnlyList<ProjectTask>>>
{
    public async Task<Result<IReadOnlyList<ProjectTask>>> Handle(GetProjectsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ProjectTask>>.Success(await repo.GetProjectsAsync(req.Type, req.Status, req.IdListing, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetProjectTaskDetailQuery(int IdTask, int IdWebsite) : IRequest<Result<ProjectTaskDetail?>>;

internal sealed class GetProjectTaskDetailHandler(IProjectsRepository repo) : IRequestHandler<GetProjectTaskDetailQuery, Result<ProjectTaskDetail?>>
{
    public async Task<Result<ProjectTaskDetail?>> Handle(GetProjectTaskDetailQuery req, CancellationToken ct)
        => Result<ProjectTaskDetail?>.Success(await repo.GetTaskDetailAsync(req.IdTask, req.IdWebsite, ct));
}

public sealed record GetProjectStatusQuery(int? IdTask, int IdAppUser, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetProjectStatusHandler(IProjectsRepository repo) : IRequestHandler<GetProjectStatusQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetProjectStatusQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetProjectStatusAsync(req.IdTask, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetProjectTransitionsQuery(int IdTask, int IdWebsite) : IRequest<Result<IReadOnlyList<ProjectTransition>>>;

internal sealed class GetProjectTransitionsHandler(IProjectsRepository repo) : IRequestHandler<GetProjectTransitionsQuery, Result<IReadOnlyList<ProjectTransition>>>
{
    public async Task<Result<IReadOnlyList<ProjectTransition>>> Handle(GetProjectTransitionsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ProjectTransition>>.Success(await repo.GetTaskTransitionsAsync(req.IdTask, req.IdWebsite, ct));
}

public sealed record GetTaskPropertyWebsiteDomainQuery(int IdTask) : IRequest<Result<TaskPropertyWebsiteDomain?>>;

internal sealed class GetTaskPropertyWebsiteDomainHandler(IProjectsRepository repo) : IRequestHandler<GetTaskPropertyWebsiteDomainQuery, Result<TaskPropertyWebsiteDomain?>>
{
    public async Task<Result<TaskPropertyWebsiteDomain?>> Handle(GetTaskPropertyWebsiteDomainQuery req, CancellationToken ct)
        => Result<TaskPropertyWebsiteDomain?>.Success(await repo.GetTaskPropertyWebsiteDomainAsync(req.IdTask, ct));
}

public sealed record GetAqTaskDocumentQuery(int IdTask) : IRequest<Result<AqTaskDocument?>>;

internal sealed class GetAqTaskDocumentHandler(IProjectsRepository repo) : IRequestHandler<GetAqTaskDocumentQuery, Result<AqTaskDocument?>>
{
    public async Task<Result<AqTaskDocument?>> Handle(GetAqTaskDocumentQuery req, CancellationToken ct)
        => Result<AqTaskDocument?>.Success(await repo.GetAqTaskDocumentAsync(req.IdTask, ct));
}

public sealed record GetAeTaskTypeQuery(int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetAeTaskTypeHandler(IProjectsRepository repo) : IRequestHandler<GetAeTaskTypeQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetAeTaskTypeQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetAeTaskTypeAsync(req.IdWebsite, ct));
}

public sealed record GetAeUsersQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<AssistantUser>>>;

internal sealed class GetAeUsersHandler(IProjectsRepository repo) : IRequestHandler<GetAeUsersQuery, Result<IReadOnlyList<AssistantUser>>>
{
    public async Task<Result<IReadOnlyList<AssistantUser>>> Handle(GetAeUsersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AssistantUser>>.Success(await repo.GetAeUsersAsync(req.IdWebsite, ct));
}

public sealed record GetAodTaskTypeQuery(int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetAodTaskTypeHandler(IProjectsRepository repo) : IRequestHandler<GetAodTaskTypeQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetAodTaskTypeQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetAodTaskTypeAsync(req.IdWebsite, ct));
}

public sealed record GetAodStatusQuery(int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetAodStatusHandler(IProjectsRepository repo) : IRequestHandler<GetAodStatusQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetAodStatusQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetAodStatusAsync(req.IdWebsite, ct));
}

public sealed record GetAodCalendarQuery(int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetAodCalendarHandler(IProjectsRepository repo) : IRequestHandler<GetAodCalendarQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetAodCalendarQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetAodCalendarAsync(req.IdWebsite, ct));
}

public sealed record GetProjectSubTasksQuery(int IdTask) : IRequest<Result<IReadOnlyList<ProjectTask>>>;

internal sealed class GetProjectSubTasksHandler(IProjectsRepository repo) : IRequestHandler<GetProjectSubTasksQuery, Result<IReadOnlyList<ProjectTask>>>
{
    public async Task<Result<IReadOnlyList<ProjectTask>>> Handle(GetProjectSubTasksQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ProjectTask>>.Success(await repo.GetSubTasksAsync(req.IdTask, ct));
}

public sealed record GetPackageUploadPdfsQuery(int IdTask) : IRequest<Result<IReadOnlyList<AqTaskDocument>>>;

internal sealed class GetPackageUploadPdfsHandler(IProjectsRepository repo) : IRequestHandler<GetPackageUploadPdfsQuery, Result<IReadOnlyList<AqTaskDocument>>>
{
    public async Task<Result<IReadOnlyList<AqTaskDocument>>> Handle(GetPackageUploadPdfsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AqTaskDocument>>.Success(await repo.GetPackageUploadPdfsAsync(req.IdTask, ct));
}

public sealed record GetPmpPackagesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<PmpPackage>>>;

internal sealed class GetPmpPackagesHandler(IProjectsRepository repo) : IRequestHandler<GetPmpPackagesQuery, Result<IReadOnlyList<PmpPackage>>>
{
    public async Task<Result<IReadOnlyList<PmpPackage>>> Handle(GetPmpPackagesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PmpPackage>>.Success(await repo.GetPmpPackagesAsync(req.IdWebsite, ct));
}

public sealed record GetPmpExtraOptionsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<PmpExtraOption>>>;

internal sealed class GetPmpExtraOptionsHandler(IProjectsRepository repo) : IRequestHandler<GetPmpExtraOptionsQuery, Result<IReadOnlyList<PmpExtraOption>>>
{
    public async Task<Result<IReadOnlyList<PmpExtraOption>>> Handle(GetPmpExtraOptionsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PmpExtraOption>>.Success(await repo.GetPmpExtraOptionsAsync(req.IdWebsite, ct));
}

public sealed record GetListingHasPackageRequestQuery(int IdListing, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class GetListingHasPackageRequestHandler(IProjectsRepository repo) : IRequestHandler<GetListingHasPackageRequestQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(GetListingHasPackageRequestQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.GetListingHasPackageRequestAsync(req.IdListing, req.IdWebsite, ct));
}

public sealed record CheckListingAcceptedPackageRequestQuery(int IdListing, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class CheckListingAcceptedPackageRequestHandler(IProjectsRepository repo) : IRequestHandler<CheckListingAcceptedPackageRequestQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(CheckListingAcceptedPackageRequestQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.CheckListingAcceptedPackageRequestAsync(req.IdListing, req.IdWebsite, ct));
}

public sealed record GetPmpDesignersQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<PmpDesigner>>>;

internal sealed class GetPmpDesignersHandler(IProjectsRepository repo) : IRequestHandler<GetPmpDesignersQuery, Result<IReadOnlyList<PmpDesigner>>>
{
    public async Task<Result<IReadOnlyList<PmpDesigner>>> Handle(GetPmpDesignersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PmpDesigner>>.Success(await repo.GetPmpDesignersAsync(req.IdWebsite, ct));
}

public sealed record GetPmpAvailabilityStatusesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<PmpAvailabilityStatus>>>;

internal sealed class GetPmpAvailabilityStatusesHandler(IProjectsRepository repo) : IRequestHandler<GetPmpAvailabilityStatusesQuery, Result<IReadOnlyList<PmpAvailabilityStatus>>>
{
    public async Task<Result<IReadOnlyList<PmpAvailabilityStatus>>> Handle(GetPmpAvailabilityStatusesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PmpAvailabilityStatus>>.Success(await repo.GetPmpAvailabilityStatusesAsync(req.IdWebsite, ct));
}

public sealed record GetPmpServicesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<PmpService>>>;

internal sealed class GetPmpServicesHandler(IProjectsRepository repo) : IRequestHandler<GetPmpServicesQuery, Result<IReadOnlyList<PmpService>>>
{
    public async Task<Result<IReadOnlyList<PmpService>>> Handle(GetPmpServicesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PmpService>>.Success(await repo.GetPmpServicesAsync(req.IdWebsite, ct));
}

public sealed record GetDesignerAvailabilityQuery(int IdDesigner, int IdWebsite) : IRequest<Result<PmpDesigner?>>;

internal sealed class GetDesignerAvailabilityHandler(IProjectsRepository repo) : IRequestHandler<GetDesignerAvailabilityQuery, Result<PmpDesigner?>>
{
    public async Task<Result<PmpDesigner?>> Handle(GetDesignerAvailabilityQuery req, CancellationToken ct)
        => Result<PmpDesigner?>.Success(await repo.GetDesignerAvailabilityAsync(req.IdDesigner, req.IdWebsite, ct));
}

public sealed record GetAllAssistantsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<AssistantUser>>>;

internal sealed class GetAllAssistantsHandler(IProjectsRepository repo) : IRequestHandler<GetAllAssistantsQuery, Result<IReadOnlyList<AssistantUser>>>
{
    public async Task<Result<IReadOnlyList<AssistantUser>>> Handle(GetAllAssistantsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AssistantUser>>.Success(await repo.GetAllAssistantsAsync(req.IdWebsite, ct));
}

public sealed record GetAvailableAssistantsQuery(string? FilterJson, int IdWebsite) : IRequest<Result<IReadOnlyList<AssistantUser>>>;

internal sealed class GetAvailableAssistantsHandler(IProjectsRepository repo) : IRequestHandler<GetAvailableAssistantsQuery, Result<IReadOnlyList<AssistantUser>>>
{
    public async Task<Result<IReadOnlyList<AssistantUser>>> Handle(GetAvailableAssistantsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AssistantUser>>.Success(await repo.GetAvailableAssistantsAsync(req.FilterJson, req.IdWebsite, ct));
}

public sealed record GetAssistantAdminCalendarQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<AssistantAvailabilitySlot>>>;

internal sealed class GetAssistantAdminCalendarHandler(IProjectsRepository repo) : IRequestHandler<GetAssistantAdminCalendarQuery, Result<IReadOnlyList<AssistantAvailabilitySlot>>>
{
    public async Task<Result<IReadOnlyList<AssistantAvailabilitySlot>>> Handle(GetAssistantAdminCalendarQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AssistantAvailabilitySlot>>.Success(await repo.GetAdminCalendarAsync(req.IdWebsite, ct));
}
