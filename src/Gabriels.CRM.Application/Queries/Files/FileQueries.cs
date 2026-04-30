using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Files;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Files;

// ── Get files ─────────────────────────────────────────────────────────────

public sealed record GetFilesQuery(int IdAppUser, string? Tag)
    : IRequest<Result<IReadOnlyList<CrmFile>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"files:{IdAppUser}"];
}

public sealed class GetFilesQueryHandler(IFilesRepository repository)
    : IRequestHandler<GetFilesQuery, Result<IReadOnlyList<CrmFile>>>
{
    public async Task<Result<IReadOnlyList<CrmFile>>> Handle(GetFilesQuery query, CancellationToken ct)
    {
        var files = await repository.GetFilesAsync(query.IdAppUser, query.Tag, ct);
        return Result.Success(files);
    }
}

// ── Get file tags ─────────────────────────────────────────────────────────

public sealed record GetFileTagsQuery(int IdAppUser)
    : IRequest<Result<IReadOnlyList<FileTag>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"files:{IdAppUser}:tags"];
}

public sealed class GetFileTagsQueryHandler(IFilesRepository repository)
    : IRequestHandler<GetFileTagsQuery, Result<IReadOnlyList<FileTag>>>
{
    public async Task<Result<IReadOnlyList<FileTag>>> Handle(GetFileTagsQuery query, CancellationToken ct)
    {
        var tags = await repository.GetFileTagsAsync(query.IdAppUser, ct);
        return Result.Success(tags);
    }
}

// ── Get protected files ───────────────────────────────────────────────────

public sealed record GetProtectedFilesQuery(int IdAppUser)
    : IRequest<Result<IReadOnlyList<ProtectedFile>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"files:{IdAppUser}:protected"];
}

public sealed class GetProtectedFilesQueryHandler(IFilesRepository repository)
    : IRequestHandler<GetProtectedFilesQuery, Result<IReadOnlyList<ProtectedFile>>>
{
    public async Task<Result<IReadOnlyList<ProtectedFile>>> Handle(GetProtectedFilesQuery query, CancellationToken ct)
    {
        var files = await repository.GetProtectedFilesAsync(query.IdAppUser, ct);
        return Result.Success(files);
    }
}

// ── Get file share option ─────────────────────────────────────────────────

public sealed record GetFileShareOptionQuery(int IdFile)
    : IRequest<Result<FileShareOption?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"file:{IdFile}:share"];
}

public sealed class GetFileShareOptionQueryHandler(IFilesRepository repository)
    : IRequestHandler<GetFileShareOptionQuery, Result<FileShareOption?>>
{
    public async Task<Result<FileShareOption?>> Handle(GetFileShareOptionQuery query, CancellationToken ct)
    {
        var option = await repository.GetFileShareOptionAsync(query.IdFile, ct);
        return Result.Success(option);
    }
}
