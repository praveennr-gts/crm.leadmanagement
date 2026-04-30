using FluentValidation;
using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Shared.Exceptions;
using MediatR;

namespace Gabriels.CRM.Application.Tests.Behaviors;

public sealed class ValidationBehaviorTests
{
    private sealed record TestRequest(string Name) : IRequest<string>;

    private sealed class TestValidator : AbstractValidator<TestRequest>
    {
        public TestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.Name).MinimumLength(2).WithMessage("Name must be at least 2 characters.");
        }
    }

    [Fact]
    public async Task Handle_ValidRequest_CallsNext()
    {
        var validators = new IValidator<TestRequest>[] { new TestValidator() };
        var behavior = new ValidationBehavior<TestRequest, string>(validators);

        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        };

        var result = await behavior.Handle(new TestRequest("ValidName"), next, CancellationToken.None);

        nextCalled.Should().BeTrue();
        result.Should().Be("ok");
    }

    [Fact]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var validators = new IValidator<TestRequest>[] { new TestValidator() };
        var behavior = new ValidationBehavior<TestRequest, string>(validators);

        RequestHandlerDelegate<string> next = _ => Task.FromResult("ok");

        var act = async () => await behavior.Handle(new TestRequest(""), next, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<Shared.Exceptions.ValidationException>();
        ex.Which.Errors.Should().ContainKey("Name");
    }

    [Fact]
    public async Task Handle_NoValidators_CallsNext()
    {
        var behavior = new ValidationBehavior<TestRequest, string>([]);

        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("ok");
        };

        await behavior.Handle(new TestRequest("anything"), next, CancellationToken.None);

        nextCalled.Should().BeTrue();
    }
}
