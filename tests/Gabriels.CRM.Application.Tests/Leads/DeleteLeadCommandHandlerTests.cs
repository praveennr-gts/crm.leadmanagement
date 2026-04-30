using Gabriels.CRM.Application.Commands.Leads;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;

namespace Gabriels.CRM.Application.Tests.Leads;

public sealed class DeleteLeadCommandHandlerTests
{
    private readonly ILeadRepository _repo = Substitute.For<ILeadRepository>();
    private readonly DeleteLeadCommandHandler _handler;

    public DeleteLeadCommandHandlerTests()
    {
        _handler = new DeleteLeadCommandHandler(_repo);
    }

    [Fact]
    public async Task Handle_ExistingLead_DeletesAndReturnsSuccess()
    {
        var lead = new Lead
        {
            IdLead = 3,
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "To",
            LastName = "Delete",
            CreatedAt = DateTime.UtcNow
        };

        _repo.GetByIdAsync(3, Arg.Any<CancellationToken>()).Returns(lead);

        var result = await _handler.Handle(new DeleteLeadCommand(3), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _repo.Received(1).DeleteAsync(3, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NonExistingLead_ThrowsNotFoundException()
    {
        _repo.GetByIdAsync(999, Arg.Any<CancellationToken>()).Returns((Lead?)null);

        var act = async () => await _handler.Handle(new DeleteLeadCommand(999), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        await _repo.DidNotReceive().DeleteAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }
}
