using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Application.Tests.Behaviors;

public sealed class TransactionBehaviorTests
{
    private sealed record PlainRequest : IRequest<string>;
    private sealed record TransactionalRequest : IRequest<string>, ITransactional;

    private readonly IDbTransactionScope _txScope = Substitute.For<IDbTransactionScope>();
    private readonly ILogger<TransactionBehavior<TransactionalRequest, string>> _logger =
        Substitute.For<ILogger<TransactionBehavior<TransactionalRequest, string>>>();

    public TransactionBehaviorTests()
    {
        // BeginAsync returns itself so the using var scope = await works
        _txScope.BeginAsync(Arg.Any<CancellationToken>()).Returns(_txScope);
    }

    [Fact]
    public async Task Handle_NonTransactionalRequest_SkipsTransaction()
    {
        var plainLogger = Substitute.For<ILogger<TransactionBehavior<PlainRequest, string>>>();
        var behavior = new TransactionBehavior<PlainRequest, string>(_txScope, plainLogger);

        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        };

        var result = await behavior.Handle(new PlainRequest(), next, CancellationToken.None);

        result.Should().Be("ok");
        nextCalled.Should().BeTrue();
        await _txScope.DidNotReceive().BeginAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TransactionalRequest_BeginsAndCommitsTransaction()
    {
        var behavior = new TransactionBehavior<TransactionalRequest, string>(_txScope, _logger);

        var result = await behavior.Handle(
            new TransactionalRequest(),
            _ => Task.FromResult("committed"),
            CancellationToken.None);

        result.Should().Be("committed");
        await _txScope.Received(1).BeginAsync(Arg.Any<CancellationToken>());
        await _txScope.Received(1).CommitAsync(Arg.Any<CancellationToken>());
        await _txScope.DidNotReceive().RollbackAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TransactionalRequest_WhenHandlerThrows_RollsBackAndRethrows()
    {
        var behavior = new TransactionBehavior<TransactionalRequest, string>(_txScope, _logger);
        var expected = new InvalidOperationException("db error");

        var act = async () => await behavior.Handle(
            new TransactionalRequest(),
            _ => throw expected,
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("db error");
        await _txScope.Received(1).RollbackAsync(Arg.Any<CancellationToken>());
        await _txScope.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }
}
