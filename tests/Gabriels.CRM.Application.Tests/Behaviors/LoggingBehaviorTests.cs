using Gabriels.CRM.Application.Behaviors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Application.Tests.Behaviors;

public sealed class LoggingBehaviorTests
{
    private sealed record TestRequest(string Value) : IRequest<string>;

    private readonly ILogger<LoggingBehavior<TestRequest, string>> _logger =
        Substitute.For<ILogger<LoggingBehavior<TestRequest, string>>>();

    [Fact]
    public async Task Handle_SuccessfulRequest_LogsAndReturnsResult()
    {
        var behavior = new LoggingBehavior<TestRequest, string>(_logger);
        RequestHandlerDelegate<string> next = _ => Task.FromResult("success");

        var result = await behavior.Handle(new TestRequest("data"), next, CancellationToken.None);

        result.Should().Be("success");
        _logger.Received().Log(
            LogLevel.Information,
            Arg.Any<EventId>(),
            Arg.Any<object>(),
            Arg.Any<Exception?>(),
            Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task Handle_FailingRequest_LogsErrorAndRethrows()
    {
        var behavior = new LoggingBehavior<TestRequest, string>(_logger);
        var expectedException = new InvalidOperationException("handler failed");
        RequestHandlerDelegate<string> next = _ => throw expectedException;

        var act = async () => await behavior.Handle(new TestRequest("data"), next, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<InvalidOperationException>();
        ex.WithMessage("handler failed");

        _logger.Received().Log(
            LogLevel.Error,
            Arg.Any<EventId>(),
            Arg.Any<object>(),
            expectedException,
            Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task Handle_AlwaysCallsNext()
    {
        var behavior = new LoggingBehavior<TestRequest, string>(_logger);
        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        };

        await behavior.Handle(new TestRequest("x"), next, CancellationToken.None);

        nextCalled.Should().BeTrue();
    }
}
