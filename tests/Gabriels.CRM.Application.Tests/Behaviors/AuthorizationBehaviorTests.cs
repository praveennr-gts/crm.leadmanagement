using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Shared.ContextProviders;
using Gabriels.CRM.Shared.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Application.Tests.Behaviors;

public sealed class AuthorizationBehaviorTests
{
    private sealed record OpenRequest(string Value) : IRequest<string>;

    private sealed record SecuredRequest(IReadOnlyList<string> RequiredRoles)
        : IRequest<string>, IRequiresAuthorization;

    private readonly ICurrentUserProvider _currentUser = Substitute.For<ICurrentUserProvider>();
    private readonly ILogger<AuthorizationBehavior<SecuredRequest, string>> _logger =
        Substitute.For<ILogger<AuthorizationBehavior<SecuredRequest, string>>>();

    private AuthorizationBehavior<SecuredRequest, string> BuildBehavior() =>
        new(_currentUser, _logger);

    [Fact]
    public async Task Handle_NonAuthorizedRequest_SkipsCheckAndCallsNext()
    {
        var openLogger = Substitute.For<ILogger<AuthorizationBehavior<OpenRequest, string>>>();
        var behavior = new AuthorizationBehavior<OpenRequest, string>(_currentUser, openLogger);

        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        };

        var result = await behavior.Handle(new OpenRequest("x"), next, CancellationToken.None);

        result.Should().Be("ok");
        nextCalled.Should().BeTrue();
        _ = _currentUser.DidNotReceive().IsAuthenticated;
    }

    [Fact]
    public async Task Handle_UnauthenticatedUser_ThrowsUnauthorizedException()
    {
        _currentUser.IsAuthenticated.Returns(false);
        var behavior = BuildBehavior();

        var act = async () => await behavior.Handle(
            new SecuredRequest([]),
            _ => Task.FromResult("ok"),
            CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*not authenticated*");
    }

    [Fact]
    public async Task Handle_AuthenticatedUserNoRoleRequired_CallsNext()
    {
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.Roles.Returns([]);
        var behavior = BuildBehavior();

        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        };

        var result = await behavior.Handle(
            new SecuredRequest([]),  // empty RequiredRoles — any authenticated user passes
            next,
            CancellationToken.None);

        result.Should().Be("ok");
        nextCalled.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_AuthenticatedUserWithRequiredRole_CallsNext()
    {
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.Roles.Returns(["Admin", "Manager"]);
        var behavior = BuildBehavior();

        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        };

        var result = await behavior.Handle(
            new SecuredRequest(["Admin"]),
            next,
            CancellationToken.None);

        result.Should().Be("ok");
        nextCalled.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_AuthenticatedUserWithoutRequiredRole_ThrowsUnauthorizedException()
    {
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.Roles.Returns(["Agent"]);
        var behavior = BuildBehavior();

        var act = async () => await behavior.Handle(
            new SecuredRequest(["Admin"]),
            _ => Task.FromResult("ok"),
            CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("*permission*");
    }

    [Fact]
    public async Task Handle_RoleCheckIsCaseInsensitive()
    {
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.Roles.Returns(["admin"]);
        var behavior = BuildBehavior();

        var result = await behavior.Handle(
            new SecuredRequest(["ADMIN"]),
            _ => Task.FromResult("ok"),
            CancellationToken.None);

        result.Should().Be("ok");
    }
}
