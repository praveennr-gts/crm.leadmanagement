using Dapper;
using Gabriels.CRM.Domain.Entities.Auth;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class AuthRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IAuthRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<AuthResult?> AuthenticateAsync(string email, string password, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AuthResult>(new CommandDefinition(
            "usp_CRM_AuthenticateUser",
            new { Email = email, Password = password },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> RegisterUserAsync(
        string firstName, string lastName, string email, string password, string? inviteToken,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_RegisterAppUser",
            new { FirstName = firstName, LastName = lastName, Email = email, Password = password, InviteToken = inviteToken },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<bool> IsEmailAvailableAsync(string email, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var count = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CheckEmailAvailable",
            new { Email = email },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return count == 0;
    }

    public async Task<AuthResult?> GetUserByEmailTokenAsync(string token, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AuthResult>(new CommandDefinition(
            "usp_CRM_GetAuthTokenFromEmailToken",
            new { Token = token },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int?> GetUserIdFromEncryptedTokenAsync(string token, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int?>(new CommandDefinition(
            "usp_CRM_GetIdAppUserFromEncryptedToken",
            new { Token = token },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ConfirmEmailAsync(int idAppUser, string packageType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ConfirmEmail",
            new { IdAppUser = idAppUser, PackageType = packageType },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ConfirmNewEmailAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_MarkPrimaryEmailAsVerified",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task CloseDataLinkAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_CloseDataLinkModal",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<ResetTokenInfo?> ValidateResetTokenAsync(string token, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ResetTokenInfo>(new CommandDefinition(
            "usp_CRM_ValidatePasswordResetToken",
            new { Token = token },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SendPasswordResetEmailAsync(string email, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SendForgotPasswordNotification",
            new { Email = email },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ResetPasswordAsync(string token, string email, string newPassword, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ResetPassword",
            new { Token = token, Email = email, NewPassword = newPassword },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SendLoginEmailAsync(string email, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SendLoginEmail",
            new { Email = email },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<AuthResult?> GetUserByImpersonateTokenAsync(string token, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<AuthResult>(new CommandDefinition(
            "usp_CRM_GetUserByImpersonateToken",
            new { Token = token },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<string?> GetSsoRedirectUrlAsync(int idAppUser, string provider, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<string>(new CommandDefinition(
            "usp_CRM_GetSSORedirectUrl",
            new { IdAppUser = idAppUser, Provider = provider },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<bool> ValidateContextAccessAsync(int idAppUser, int idContext, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var count = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_ValidateContextAccess",
            new { IdAppUser = idAppUser, IdContext = idContext },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return count > 0;
    }
}
