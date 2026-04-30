using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

// ── Add tag ────────────────────────────────────────────────────────────────

public sealed record AddContactTagCommand(string Name, string? Color, int? IdTagType)
    : IRequest<Result<ContactTag>>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contact-tags"];
}

public sealed class AddContactTagCommandHandler(IContactRepository repository)
    : IRequestHandler<AddContactTagCommand, Result<ContactTag>>
{
    public async Task<Result<ContactTag>> Handle(AddContactTagCommand cmd, CancellationToken ct)
    {
        var tag = new ContactTag { Name = cmd.Name, Color = cmd.Color, IdTagType = cmd.IdTagType };
        var created = await repository.AddTagAsync(tag, ct);
        return Result.Success(created);
    }
}

// ── Update tag ─────────────────────────────────────────────────────────────

public sealed record UpdateContactTagCommand(int IdTag, string Name, string? Color, int? IdTagType)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contact-tags"];
}

public sealed class UpdateContactTagCommandHandler(IContactRepository repository)
    : IRequestHandler<UpdateContactTagCommand, Result>
{
    public async Task<Result> Handle(UpdateContactTagCommand cmd, CancellationToken ct)
    {
        var tag = new ContactTag { IdTag = cmd.IdTag, Name = cmd.Name, Color = cmd.Color, IdTagType = cmd.IdTagType };
        await repository.UpdateTagAsync(tag, ct);
        return Result.Success();
    }
}

// ── Tag contacts ───────────────────────────────────────────────────────────

public sealed record TagContactsCommand(int[] IdTags, int[] IdContacts)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contacts"];
}

public sealed class TagContactsCommandHandler(IContactRepository repository)
    : IRequestHandler<TagContactsCommand, Result>
{
    public async Task<Result> Handle(TagContactsCommand cmd, CancellationToken ct)
    {
        await repository.TagContactsAsync(cmd.IdTags, cmd.IdContacts, ct);
        return Result.Success();
    }
}

// ── Flag contacts ──────────────────────────────────────────────────────────

public sealed record FlagContactsCommand(int[] IdContacts, string[] Flags)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contacts"];
}

public sealed class FlagContactsCommandHandler(IContactRepository repository)
    : IRequestHandler<FlagContactsCommand, Result>
{
    public async Task<Result> Handle(FlagContactsCommand cmd, CancellationToken ct)
    {
        await repository.FlagContactsAsync(cmd.Flags, cmd.IdContacts, ct);
        return Result.Success();
    }
}

// ── Remove tags (from contacts) ────────────────────────────────────────────

public sealed record RemoveTagsCommand(int[] IdTags)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contact-tags", "contacts"];
}

public sealed class RemoveTagsCommandHandler(IContactRepository repository)
    : IRequestHandler<RemoveTagsCommand, Result>
{
    public async Task<Result> Handle(RemoveTagsCommand cmd, CancellationToken ct)
    {
        await repository.RemoveTagsAsync(cmd.IdTags, ct);
        return Result.Success();
    }
}

// ── Remove tag from all contacts ───────────────────────────────────────────

public sealed record RemoveTagFromAllContactsCommand(int IdTag)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contact-tags", "contacts"];
}

public sealed class RemoveTagFromAllContactsCommandHandler(IContactRepository repository)
    : IRequestHandler<RemoveTagFromAllContactsCommand, Result>
{
    public async Task<Result> Handle(RemoveTagFromAllContactsCommand cmd, CancellationToken ct)
    {
        await repository.RemoveTagFromAllContactsAsync(cmd.IdTag, ct);
        return Result.Success();
    }
}
