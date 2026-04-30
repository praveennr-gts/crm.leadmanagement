using Dapper;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.Authorization;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Gabriels.CRM.Shared.Results;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class BrokerUserRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IBrokerUserRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<PagedResult<AppUser>> GetUsersAsync(BrokerUsersFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(
            "usp_CRM_GetBrokerUsers",
            new
            {
                filter.IdWebsite,
                filter.Search,
                filter.Role,
                filter.IsActive,
                filter.Page,
                filter.PageSize
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));

        var items = (await multi.ReadAsync<AppUser>()).ToList();
        var totalCount = await multi.ReadFirstOrDefaultAsync<int>();
        return new PagedResult<AppUser> { Items = items.AsReadOnly(), TotalCount = totalCount };
    }

    public async Task<AppUser?> GetUserByIdAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AppUser>(new CommandDefinition(
            "usp_CRM_GetBrokerUserById",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> CreateUserAsync(AppUser user, string role, bool sendWelcomeEmail, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateBrokerUser",
            new
            {
                user.FirstName,
                user.LastName,
                user.Email,
                user.IdWebsite,
                Role = role,
                SendWelcomeEmail = sendWelcomeEmail
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateUserAsync(AppUser user, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateBrokerUser",
            new
            {
                user.IdAppUser,
                user.FirstName,
                user.LastName,
                user.Email,
                user.IdWebsite
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ChangeUserRoleAsync(int idUser, string role, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ChangeBrokerUserRole",
            new { IdUser = idUser, Role = role },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SuspendUserAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SuspendBrokerUser",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ReactivateUserAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ReactivateBrokerUser",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteUserAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteBrokerUser",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ResetUserPasswordAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ResetBrokerUserPassword",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Permission>> GetUserPermissionsAsync(int idUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<Permission>(new CommandDefinition(
            "usp_CRM_GetUserPermissions",
            new { IdUser = idUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task UpdateUserPermissionsAsync(int idUser, Dictionary<string, bool> permissions, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateUserPermissions",
            new
            {
                IdUser = idUser,
                PermissionsJson = System.Text.Json.JsonSerializer.Serialize(permissions)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
