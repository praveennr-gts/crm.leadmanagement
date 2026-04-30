using Gabriels.CRM.Application.Queries.Leads;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;

namespace Gabriels.CRM.Application.Tests.Leads;

public sealed class GetLeadQueryHandlerTests
{
    private readonly ILeadRepository _repo = Substitute.For<ILeadRepository>();
    private readonly GetLeadQueryHandler _handler;

    public GetLeadQueryHandlerTests()
    {
        _handler = new GetLeadQueryHandler(_repo);
    }

    [Fact]
    public async Task Handle_ExistingLead_ReturnsSuccess()
    {
        var lead = new Lead
        {
            IdLead = 1,
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "Alice",
            LastName = "Walker",
            Source = "Web",
            CreatedAt = DateTime.UtcNow
        };

        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(lead);

        var result = await _handler.Handle(new GetLeadQuery(1), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.IdLead.Should().Be(1);
        result.Value.FirstName.Should().Be("Alice");
    }

    [Fact]
    public async Task Handle_NonExistingLead_ThrowsNotFoundException()
    {
        _repo.GetByIdAsync(999, Arg.Any<CancellationToken>()).Returns((Lead?)null);

        var act = async () => await _handler.Handle(new GetLeadQuery(999), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
