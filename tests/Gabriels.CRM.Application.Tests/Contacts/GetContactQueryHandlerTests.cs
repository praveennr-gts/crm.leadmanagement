using Gabriels.CRM.Application.Queries.Contacts;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;

namespace Gabriels.CRM.Application.Tests.Contacts;

public sealed class GetContactQueryHandlerTests
{
    private readonly IContactRepository _repo = Substitute.For<IContactRepository>();
    private readonly GetContactQueryHandler _handler;

    public GetContactQueryHandlerTests()
    {
        _handler = new GetContactQueryHandler(_repo);
    }

    [Fact]
    public async Task Handle_ExistingContact_ReturnsSuccess()
    {
        var contact = new Contact
        {
            IdContact = 1,
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "John",
            LastName = "Smith",
            CreatedAt = DateTime.UtcNow
        };

        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(contact);

        var result = await _handler.Handle(new GetContactQuery(1), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.IdContact.Should().Be(1);
        result.Value.FirstName.Should().Be("John");
    }

    [Fact]
    public async Task Handle_NonExistingContact_ThrowsNotFoundException()
    {
        _repo.GetByIdAsync(999, Arg.Any<CancellationToken>()).Returns((Contact?)null);

        var act = async () => await _handler.Handle(new GetContactQuery(999), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
