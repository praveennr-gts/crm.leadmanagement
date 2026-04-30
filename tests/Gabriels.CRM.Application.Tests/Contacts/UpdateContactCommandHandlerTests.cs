using Gabriels.CRM.Application.Commands.Contacts;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;

namespace Gabriels.CRM.Application.Tests.Contacts;

public sealed class UpdateContactCommandHandlerTests
{
    private readonly IContactRepository _repo = Substitute.For<IContactRepository>();
    private readonly UpdateContactCommandHandler _handler;

    public UpdateContactCommandHandlerTests()
    {
        _handler = new UpdateContactCommandHandler(_repo);
    }

    [Fact]
    public async Task Handle_ExistingContact_ReturnsSuccess()
    {
        var existing = BuildContact(id: 10);
        _repo.GetByIdAsync(10, Arg.Any<CancellationToken>()).Returns(existing);

        var result = await _handler.Handle(new UpdateContactCommand
        {
            IdContact = 10,
            FirstName = "Updated",
            LastName = "Name"
        }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _repo.Received(1).UpdateAsync(Arg.Any<Contact>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NonExistingContact_ThrowsNotFoundException()
    {
        _repo.GetByIdAsync(999, Arg.Any<CancellationToken>()).Returns((Contact?)null);

        var act = async () => await _handler.Handle(new UpdateContactCommand
        {
            IdContact = 999,
            FirstName = "X",
            LastName = "Y"
        }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        await _repo.DidNotReceive().UpdateAsync(Arg.Any<Contact>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PreservesImmutableFields()
    {
        var created = DateTime.UtcNow.AddDays(-7);
        var existing = BuildContact(id: 5, idWebsite: 3, idContext: 20, createdAt: created);
        _repo.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(existing);

        Contact? saved = null;
        await _repo.UpdateAsync(Arg.Do<Contact>(c => saved = c), Arg.Any<CancellationToken>());

        await _handler.Handle(new UpdateContactCommand
        {
            IdContact = 5,
            FirstName = "New",
            LastName = "Name",
            Status = "Active"
        }, CancellationToken.None);

        saved.Should().NotBeNull();
        saved!.IdContact.Should().Be(5);
        saved.IdWebsite.Should().Be(3);
        saved.IdContext.Should().Be(20);
        saved.CreatedAt.Should().Be(created);
        saved.FirstName.Should().Be("New");
        saved.Status.Should().Be("Active");
        saved.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    private static Contact BuildContact(
        int id = 1, int idWebsite = 1, int idContext = 10, DateTime? createdAt = null) =>
        new()
        {
            IdContact = id,
            IdWebsite = idWebsite,
            IdContext = idContext,
            FirstName = "Original",
            LastName = "Contact",
            CreatedAt = createdAt ?? DateTime.UtcNow
        };
}
