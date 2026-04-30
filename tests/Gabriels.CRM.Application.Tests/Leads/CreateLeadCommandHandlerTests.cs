using Gabriels.CRM.Application.Commands.Leads;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;

namespace Gabriels.CRM.Application.Tests.Leads;

public sealed class CreateLeadCommandHandlerTests
{
    private readonly ILeadRepository _repo = Substitute.For<ILeadRepository>();
    private readonly CreateLeadCommandHandler _handler;

    public CreateLeadCommandHandlerTests()
    {
        _handler = new CreateLeadCommandHandler(_repo);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSuccessWithId()
    {
        var command = new CreateLeadCommand
        {
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "Alice",
            LastName = "Walker",
            Email = "alice@test.com",
            Source = "Google",
            Budget = 500_000m,
            PropertyType = "SingleFamily"
        };

        _repo.CreateAsync(Arg.Any<Lead>(), Arg.Any<CancellationToken>()).Returns(77);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(77);
    }

    [Fact]
    public async Task Handle_MapsCommandFieldsToEntity()
    {
        var command = new CreateLeadCommand
        {
            IdWebsite = 3,
            IdContext = 15,
            IdContact = 100,
            IdAgent = 5,
            FirstName = "Bob",
            LastName = "Jones",
            Budget = 750_000m,
            PropertyType = "Condo",
            SearchArea = "Downtown",
            Status = "New",
            Type = "Buyer"
        };

        Lead? captured = null;
        _repo.CreateAsync(Arg.Do<Lead>(l => captured = l), Arg.Any<CancellationToken>()).Returns(1);

        await _handler.Handle(command, CancellationToken.None);

        captured.Should().NotBeNull();
        captured!.IdWebsite.Should().Be(3);
        captured.IdContext.Should().Be(15);
        captured.IdContact.Should().Be(100);
        captured.IdAgent.Should().Be(5);
        captured.Budget.Should().Be(750_000m);
        captured.PropertyType.Should().Be("Condo");
        captured.SearchArea.Should().Be("Downtown");
        captured.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
}
