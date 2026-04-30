using Gabriels.CRM.Application.Commands.Leads;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;

namespace Gabriels.CRM.Application.Tests.Leads;

public sealed class UpdateLeadCommandHandlerTests
{
    private readonly ILeadRepository _repo = Substitute.For<ILeadRepository>();
    private readonly UpdateLeadCommandHandler _handler;

    public UpdateLeadCommandHandlerTests()
    {
        _handler = new UpdateLeadCommandHandler(_repo);
    }

    [Fact]
    public async Task Handle_ExistingLead_ReturnsSuccess()
    {
        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(BuildLead(1));

        var result = await _handler.Handle(new UpdateLeadCommand { IdLead = 1, Status = "Active" }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _repo.Received(1).UpdateAsync(Arg.Any<Lead>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NonExistingLead_ThrowsNotFoundException()
    {
        _repo.GetByIdAsync(999, Arg.Any<CancellationToken>()).Returns((Lead?)null);

        var act = async () => await _handler.Handle(new UpdateLeadCommand { IdLead = 999 }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        await _repo.DidNotReceive().UpdateAsync(Arg.Any<Lead>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PreservesImmutableFields()
    {
        var created = DateTime.UtcNow.AddDays(-3);
        var existing = BuildLead(id: 7, idWebsite: 2, idContext: 15, createdAt: created);
        _repo.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(existing);

        Lead? saved = null;
        await _repo.UpdateAsync(Arg.Do<Lead>(l => saved = l), Arg.Any<CancellationToken>());

        await _handler.Handle(new UpdateLeadCommand
        {
            IdLead = 7,
            Budget = 900_000m,
            PropertyType = "Townhouse",
            Status = "Qualified"
        }, CancellationToken.None);

        saved.Should().NotBeNull();
        saved!.IdLead.Should().Be(7);
        saved.IdWebsite.Should().Be(2);
        saved.IdContext.Should().Be(15);
        saved.FirstName.Should().Be(existing.FirstName);
        saved.CreatedAt.Should().Be(created);
        saved.Budget.Should().Be(900_000m);
        saved.PropertyType.Should().Be("Townhouse");
        saved.Status.Should().Be("Qualified");
        saved.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    private static Lead BuildLead(
        int id = 1, int idWebsite = 1, int idContext = 10, DateTime? createdAt = null) =>
        new()
        {
            IdLead = id,
            IdWebsite = idWebsite,
            IdContext = idContext,
            FirstName = "Bob",
            LastName = "Jones",
            Source = "Web",
            CreatedAt = createdAt ?? DateTime.UtcNow
        };
}
