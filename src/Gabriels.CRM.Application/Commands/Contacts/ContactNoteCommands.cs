using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

// ── Add note ───────────────────────────────────────────────────────────────

public sealed record AddContactNoteCommand(int IdContact, string Note)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}:notes"];
}

public sealed class AddContactNoteCommandHandler(IContactRepository repository)
    : IRequestHandler<AddContactNoteCommand, Result>
{
    public async Task<Result> Handle(AddContactNoteCommand cmd, CancellationToken ct)
    {
        var note = new ContactNote { IdContact = cmd.IdContact, Note = cmd.Note, CreatedAt = DateTime.UtcNow };
        await repository.AddNoteAsync(note, ct);
        return Result.Success();
    }
}

// ── Update note ────────────────────────────────────────────────────────────

public sealed record UpdateContactNoteCommand(int IdContactNote, int IdContact, string Note)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}:notes"];
}

public sealed class UpdateContactNoteCommandHandler(IContactRepository repository)
    : IRequestHandler<UpdateContactNoteCommand, Result>
{
    public async Task<Result> Handle(UpdateContactNoteCommand cmd, CancellationToken ct)
    {
        var note = new ContactNote { IdContactNote = cmd.IdContactNote, IdContact = cmd.IdContact, Note = cmd.Note };
        await repository.UpdateNoteAsync(note, ct);
        return Result.Success();
    }
}

// ── Delete note ────────────────────────────────────────────────────────────

public sealed record DeleteContactNoteCommand(int IdContactNote, int IdContact)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}:notes"];
}

public sealed class DeleteContactNoteCommandHandler(IContactRepository repository)
    : IRequestHandler<DeleteContactNoteCommand, Result>
{
    public async Task<Result> Handle(DeleteContactNoteCommand cmd, CancellationToken ct)
    {
        await repository.DeleteNoteAsync(cmd.IdContactNote, ct);
        return Result.Success();
    }
}
