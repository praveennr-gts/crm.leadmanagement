using Gabriels.CRM.Shared.ContextProviders;
using Gabriels.CRM.Shared.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Application.Behaviors;

/// <summary>
/// Replaces AsyncSecurityInterceptor (Castle DynamicProxy) from the legacy Common project.
/// Checks required roles before the handler executes.
/// Throws UnauthorizedException with same semantics as the legacy interceptor.
/// </summary>
public sealed class AuthorizationBehavior<TRequest, TResponse>(
    ICurrentUserProvider currentUser,
    ILogger<AuthorizationBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        if (request is not IRequiresAuthorization authRequest)
            return await next();

        if (!currentUser.IsAuthenticated)
        {
            logger.LogWarning("Unauthenticated access attempt to {RequestName}", typeof(TRequest).Name);
            throw new UnauthorizedException("User is not authenticated.");
        }

        if (authRequest.RequiredRoles.Any() &&
            !authRequest.RequiredRoles.Any(r => currentUser.Roles.Contains(r, StringComparer.OrdinalIgnoreCase)))
        {
            logger.LogWarning(
                "Authorization failed for user {UserId} on {RequestName}. Required: [{Roles}]",
                currentUser.UserId, typeof(TRequest).Name, string.Join(", ", authRequest.RequiredRoles));
            throw new UnauthorizedException("You do not have permission to perform this action.");
        }

        return await next();
    }
}

/// <summary>Marker interface for requests requiring role-based authorization.</summary>
public interface IRequiresAuthorization
{
    IReadOnlyList<string> RequiredRoles { get; }
}
