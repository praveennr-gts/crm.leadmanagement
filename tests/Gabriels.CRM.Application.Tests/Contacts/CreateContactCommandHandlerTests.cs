using Gabriels.CRM.Application.Commands.Contacts;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;

namespace Gabriels.CRM.Application.Tests.Contacts;

public sealed class CreateContactCommandHandlerTests
{
    private readonly IContactRepository _repo = Substitute.For<IContactRepository>();
    private readonly CreateContactCommandHandler _handler;

    public CreateContactCommandHandlerTests()
    {
        _handler = new CreateContactCommandHandler(_repo);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSuccessWithId()
    {
        var command = new CreateContactCommand
        {
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "John",
            LastName = "Smith",
            Email = "john.smith@test.com",
            Source = "Web"
        };

        _repo.CreateAsync(Arg.Any<Contact>(), Arg.Any<CancellationToken>())
            .Returns(42);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public async Task Handle_MapsCommandFieldsToEntity()
    {
        var command = new CreateContactCommand
        {
            IdWebsite = 5,
            IdContext = 20,
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@test.com",
            Phone = "555-1234",
            IdAgent = 7,
            Source = "Referral",
            Status = "Active",
            Type = "Buyer"
        };

        Contact? capturedContact = null;
        _repo.CreateAsync(Arg.Do<Contact>(c => capturedContact = c), Arg.Any<CancellationToken>())
            .Returns(1);

        await _handler.Handle(command, CancellationToken.None);

        capturedContact.Should().NotBeNull();
        capturedContact!.IdWebsite.Should().Be(5);
        capturedContact.IdContext.Should().Be(20);
        capturedContact.FirstName.Should().Be("Jane");
        capturedContact.LastName.Should().Be("Doe");
        capturedContact.Email.Should().Be("jane.doe@test.com");
        capturedContact.Phone.Should().Be("555-1234");
        capturedContact.IdAgent.Should().Be(7);
        capturedContact.Source.Should().Be("Referral");
        capturedContact.Status.Should().Be("Active");
        capturedContact.Type.Should().Be("Buyer");
        capturedContact.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
}
