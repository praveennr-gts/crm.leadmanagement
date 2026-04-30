using Dapper;
using Gabriels.CRM.Domain.Entities.Files;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class FilesRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IFilesRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<IReadOnlyList<CrmFile>> GetFilesAsync(int idAppUser, string? tag, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<CrmFile>(new CommandDefinition(
            "usp_CRM_GetFiles",
            new { IdAppUser = idAppUser, Tag = tag },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<FileTag>> GetFileTagsAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<FileTag>(new CommandDefinition(
            "usp_CRM_GetFileTags",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> CreateFileAsync(CrmFile file, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateFile",
            new
            {
                file.FileName,
                file.Description,
                file.Tags,
                file.Url,
                file.IdAppUser
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateFileAsync(CrmFile file, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateFile",
            new
            {
                file.IdFile,
                file.FileName,
                file.Description,
                file.Tags,
                file.Url
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteFileAsync(int idFile, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteFile",
            new { IdFile = idFile },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ProtectedFile>> GetProtectedFilesAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<ProtectedFile>(new CommandDefinition(
            "usp_CRM_GetProtectedFiles",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task UpdateProtectedFileAsync(int idFile, string? description, bool isVisible, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateProtectedFile",
            new { IdFile = idFile, Description = description, IsVisible = isVisible },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteProtectedFileAsync(int idFile, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteProtectedFile",
            new { IdFile = idFile },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<FileShareOption?> GetFileShareOptionAsync(int idFile, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<FileShareOption>(new CommandDefinition(
            "usp_CRM_GetFileShareOption",
            new { IdFile = idFile },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SetFileShareOptionAsync(int idFile, int shareOption, int[]? idTargets, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetFileShareOption",
            new
            {
                IdFile = idFile,
                ShareOption = shareOption,
                IdTargets = idTargets is null ? null : string.Join(",", idTargets)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
