using Gabriels.CRM.Application.Commands.Contacts;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;

namespace Gabriels.CRM.Application.Tests.Contacts;

public sealed class DeleteContactCommandHandlerTests
{
    private readonly IContactRepository _repo = Substitute.For<IContactRepository>();
    private readonly DeleteContactCommandHandler _handler;

    public DeleteContactCommandHandlerTests()
    {
        _handler = new DeleteContactCommandHandler(_repo);
    }

    [Fact]
    public async Task Handle_ExistingContact_DeletesAndReturnsSuccess()
    {
        var contact = new Contact
        {
            IdContact = 5,
            IdWebsite = 1,
            IdContext = 10,
            FirstName = "To",
            LastName = "Delete",
            CreatedAt = DateTime.UtcNow
        };

        _repo.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(contact);

        var result = await _handler.Handle(new DeleteContactCommand(5), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _repo.Received(1).DeleteAsync(5, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NonExistingContact_ThrowsNotFoundException()
    {
        _repo.GetByIdAsync(999, Arg.Any<CancellationToken>()).Returns((Contact?)null);

        var act = async () => await _handler.Handle(new DeleteContactCommand(999), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        await _repo.DidNotReceive().DeleteAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }
}
