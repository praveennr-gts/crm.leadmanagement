using Gabriels.CRM.Application.Behaviors;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Application.Tests.Behaviors;

public sealed class InvalidationBehaviorTests
{
    private sealed record PlainRequest : IRequest<string>;

    private sealed record InvalidatingRequest : IRequest<string>, ICacheInvalidator
    {
        public IReadOnlyList<string> InvalidationTags => ["contact:1", "contacts"];
    }

    private readonly HybridCache _hybridCache = Substitute.For<HybridCache>();

    [Fact]
    public async Task Handle_NonInvalidatingRequest_CallsNextWithoutInvalidation()
    {
        var logger = Substitute.For<ILogger<InvalidationBehavior<PlainRequest, string>>>();
        var behavior = new InvalidationBehavior<PlainRequest, string>(_hybridCache, logger);

        var result = await behavior.Handle(
            new PlainRequest(),
            _ => Task.FromResult("ok"),
            CancellationToken.None);

        result.Should().Be("ok");
        await _hybridCache.DidNotReceive().RemoveByTagAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InvalidatingCommand_RemovesAllTags()
    {
        var logger = Substitute.For<ILogger<InvalidationBehavior<InvalidatingRequest, string>>>();
        var behavior = new InvalidationBehavior<InvalidatingRequest, string>(_hybridCache, logger);

        await behavior.Handle(
            new InvalidatingRequest(),
            _ => Task.FromResult("ok"),
            CancellationToken.None);

        await _hybridCache.Received(1).RemoveByTagAsync("contact:1", Arg.Any<CancellationToken>());
        await _hybridCache.Received(1).RemoveByTagAsync("contacts", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_InvalidatingCommand_InvalidatesAfterHandlerSucceeds()
    {
        var logger = Substitute.For<ILogger<InvalidationBehavior<InvalidatingRequest, string>>>();
        var behavior = new InvalidationBehavior<InvalidatingRequest, string>(_hybridCache, logger);

        var handlerCompleted = false;
        var invalidatedAfterHandler = false;

        _hybridCache.RemoveByTagAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                invalidatedAfterHandler = handlerCompleted;
                return ValueTask.CompletedTask;
            });

        await behavior.Handle(
            new InvalidatingRequest(),
            _ =>
            {
                handlerCompleted = true;
                return Task.FromResult("ok");
            },
            CancellationToken.None);

        invalidatedAfterHandler.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_InvalidatingCommand_WhenHandlerThrows_DoesNotInvalidate()
    {
        var logger = Substitute.For<ILogger<InvalidationBehavior<InvalidatingRequest, string>>>();
        var behavior = new InvalidationBehavior<InvalidatingRequest, string>(_hybridCache, logger);

        var act = async () => await behavior.Handle(
            new InvalidatingRequest(),
            _ => throw new InvalidOperationException("fail"),
            CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
        await _hybridCache.DidNotReceive().RemoveByTagAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}
