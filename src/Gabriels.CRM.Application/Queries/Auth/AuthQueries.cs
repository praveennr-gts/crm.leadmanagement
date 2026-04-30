using Gabriels.CRM.Domain.Entities.Auth;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Auth;

// ── Authenticate user ─────────────────────────────────────────────────────

public sealed record AuthenticateUserQuery(string Email, string Password)
    : IRequest<Result<AuthResult?>>;

public sealed class AuthenticateUserQueryHandler(IAuthRepository repository)
    : IRequestHandler<AuthenticateUserQuery, Result<AuthResult?>>
{
    public async Task<Result<AuthResult?>> Handle(AuthenticateUserQuery query, CancellationToken ct)
    {
        var result = await repository.AuthenticateAsync(query.Email, query.Password, ct);
        return Result.Success(result);
    }
}

// ── Check email available ─────────────────────────────────────────────────

public sealed record CheckEmailAvailableQuery(string Email)
    : IRequest<Result<bool>>;

public sealed class CheckEmailAvailableQueryHandler(IAuthRepository repository)
    : IRequestHandler<CheckEmailAvailableQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(CheckEmailAvailableQuery query, CancellationToken ct)
    {
        var available = await repository.IsEmailAvailableAsync(query.Email, ct);
        return Result.Success(available);
    }
}

// ── Get user by magic-link email token ────────────────────────────────────

public sealed record GetUserByEmailTokenQuery(string Token)
    : IRequest<Result<AuthResult?>>;

public sealed class GetUserByEmailTokenQueryHandler(IAuthRepository repository)
    : IRequestHandler<GetUserByEmailTokenQuery, Result<AuthResult?>>
{
    public async Task<Result<AuthResult?>> Handle(GetUserByEmailTokenQuery query, CancellationToken ct)
    {
        var result = await repository.GetUserByEmailTokenAsync(query.Token, ct);
        return Result.Success(result);
    }
}

// ── Get user ID from encrypted token (email confirmation flows) ───────────

public sealed record GetUserIdFromEncryptedTokenQuery(string Token)
    : IRequest<Result<int?>>;

public sealed class GetUserIdFromEncryptedTokenQueryHandler(IAuthRepository repository)
    : IRequestHandler<GetUserIdFromEncryptedTokenQuery, Result<int?>>
{
    public async Task<Result<int?>> Handle(GetUserIdFromEncryptedTokenQuery query, CancellationToken ct)
    {
        var id = await repository.GetUserIdFromEncryptedTokenAsync(query.Token, ct);
        return Result.Success(id);
    }
}

// ── Validate password reset token ─────────────────────────────────────────

public sealed record ValidateResetTokenQuery(string Token)
    : IRequest<Result<ResetTokenInfo?>>;

public sealed class ValidateResetTokenQueryHandler(IAuthRepository repository)
    : IRequestHandler<ValidateResetTokenQuery, Result<ResetTokenInfo?>>
{
    public async Task<Result<ResetTokenInfo?>> Handle(ValidateResetTokenQuery query, CancellationToken ct)
    {
        var info = await repository.ValidateResetTokenAsync(query.Token, ct);
        return Result.Success(info);
    }
}

// ── Get user by impersonation token ──────────────────────────────────────

public sealed record GetUserByImpersonateTokenQuery(string Token)
    : IRequest<Result<AuthResult?>>;

public sealed class GetUserByImpersonateTokenQueryHandler(IAuthRepository repository)
    : IRequestHandler<GetUserByImpersonateTokenQuery, Result<AuthResult?>>
{
    public async Task<Result<AuthResult?>> Handle(GetUserByImpersonateTokenQuery query, CancellationToken ct)
    {
        var result = await repository.GetUserByImpersonateTokenAsync(query.Token, ct);
        return Result.Success(result);
    }
}

// ── Get SSO redirect URL ──────────────────────────────────────────────────

public sealed record GetSsoRedirectUrlQuery(int IdAppUser, string Provider)
    : IRequest<Result<string?>>;

public sealed class GetSsoRedirectUrlQueryHandler(IAuthRepository repository)
    : IRequestHandler<GetSsoRedirectUrlQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetSsoRedirectUrlQuery query, CancellationToken ct)
    {
        var url = await repository.GetSsoRedirectUrlAsync(query.IdAppUser, query.Provider, ct);
        return Result.Success(url);
    }
}

// ── Validate context access ───────────────────────────────────────────────

public sealed record ValidateContextAccessQuery(int IdAppUser, int IdContext)
    : IRequest<Result<bool>>;

public sealed class ValidateContextAccessQueryHandler(IAuthRepository repository)
    : IRequestHandler<ValidateContextAccessQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(ValidateContextAccessQuery query, CancellationToken ct)
    {
        var valid = await repository.ValidateContextAccessAsync(query.IdAppUser, query.IdContext, ct);
        return Result.Success(valid);
    }
}
