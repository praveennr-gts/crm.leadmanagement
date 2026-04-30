using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Files;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Files;

// ── Create file ───────────────────────────────────────────────────────────

public sealed record CreateFileCommand(
    string FileName,
    string? Description,
    string[]? Tags,
    string? Url,
    int IdAppUser)
    : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"files:{IdAppUser}"];
}

public sealed class CreateFileCommandHandler(IFilesRepository repository)
    : IRequestHandler<CreateFileCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateFileCommand cmd, CancellationToken ct)
    {
        var file = new CrmFile
        {
            FileName = cmd.FileName,
            Description = cmd.Description,
            Tags = cmd.Tags is { Length: > 0 } ? string.Join(",", cmd.Tags) : null,
            Url = cmd.Url,
            IdAppUser = cmd.IdAppUser
        };
        var id = await repository.CreateFileAsync(file, ct);
        return Result.Success(id);
    }
}

// ── Update file ───────────────────────────────────────────────────────────

public sealed record UpdateFileCommand(
    int IdFile,
    string FileName,
    string? Description,
    string[]? Tags,
    string? Url,
    int IdAppUser)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"files:{IdAppUser}", $"file:{IdFile}"];
}

public sealed class UpdateFileCommandHandler(IFilesRepository repository)
    : IRequestHandler<UpdateFileCommand, Result>
{
    public async Task<Result> Handle(UpdateFileCommand cmd, CancellationToken ct)
    {
        var file = new CrmFile
        {
            IdFile = cmd.IdFile,
            FileName = cmd.FileName,
            Description = cmd.Description,
            Tags = cmd.Tags is { Length: > 0 } ? string.Join(",", cmd.Tags) : null,
            Url = cmd.Url,
            IdAppUser = cmd.IdAppUser
        };
        await repository.UpdateFileAsync(file, ct);
        return Result.Success();
    }
}

// ── Delete file ───────────────────────────────────────────────────────────

public sealed record DeleteFileCommand(int IdFile, int IdAppUser)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"files:{IdAppUser}", $"file:{IdFile}"];
}

public sealed class DeleteFileCommandHandler(IFilesRepository repository)
    : IRequestHandler<DeleteFileCommand, Result>
{
    public async Task<Result> Handle(DeleteFileCommand cmd, CancellationToken ct)
    {
        await repository.DeleteFileAsync(cmd.IdFile, ct);
        return Result.Success();
    }
}

// ── Protected files ───────────────────────────────────────────────────────

public sealed record UpdateProtectedFileCommand(int IdFile, string? Description, bool IsVisible, int IdAppUser)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"files:{IdAppUser}:protected"];
}

public sealed class UpdateProtectedFileCommandHandler(IFilesRepository repository)
    : IRequestHandler<UpdateProtectedFileCommand, Result>
{
    public async Task<Result> Handle(UpdateProtectedFileCommand cmd, CancellationToken ct)
    {
        await repository.UpdateProtectedFileAsync(cmd.IdFile, cmd.Description, cmd.IsVisible, ct);
        return Result.Success();
    }
}

public sealed record DeleteProtectedFileCommand(int IdFile, int IdAppUser)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"files:{IdAppUser}:protected"];
}

public sealed class DeleteProtectedFileCommandHandler(IFilesRepository repository)
    : IRequestHandler<DeleteProtectedFileCommand, Result>
{
    public async Task<Result> Handle(DeleteProtectedFileCommand cmd, CancellationToken ct)
    {
        await repository.DeleteProtectedFileAsync(cmd.IdFile, ct);
        return Result.Success();
    }
}

// ── Share option ──────────────────────────────────────────────────────────

public sealed record SetFileShareOptionCommand(int IdFile, int ShareOption, int[]? IdTargets)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"file:{IdFile}:share"];
}

public sealed class SetFileShareOptionCommandHandler(IFilesRepository repository)
    : IRequestHandler<SetFileShareOptionCommand, Result>
{
    public async Task<Result> Handle(SetFileShareOptionCommand cmd, CancellationToken ct)
    {
        await repository.SetFileShareOptionAsync(cmd.IdFile, cmd.ShareOption, cmd.IdTargets, ct);
        return Result.Success();
    }
}
