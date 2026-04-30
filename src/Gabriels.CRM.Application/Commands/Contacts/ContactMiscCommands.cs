using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

// ── Convert contact to lead ────────────────────────────────────────────────

public sealed record ConvertContactToLeadCommand(int IdContact, int[] ContactTypeIds)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}", "contacts"];
}

public sealed class ConvertContactToLeadCommandHandler(IContactRepository repository)
    : IRequestHandler<ConvertContactToLeadCommand, Result>
{
    public async Task<Result> Handle(ConvertContactToLeadCommand cmd, CancellationToken ct)
    {
        await repository.ConvertToLeadAsync(cmd.IdContact, cmd.ContactTypeIds, ct);
        return Result.Success();
    }
}

// ── Add activity ───────────────────────────────────────────────────────────

public sealed record AddContactActivityCommand(
    int IdContact,
    int IdLead,
    int IdActivityType,
    string? Comments,
    string? IdRecord,
    string? IdAgent)
    : IRequest<Result>, ITransactional;

public sealed class AddContactActivityCommandHandler(IContactRepository repository)
    : IRequestHandler<AddContactActivityCommand, Result>
{
    public async Task<Result> Handle(AddContactActivityCommand cmd, CancellationToken ct)
    {
        await repository.AddActivityAsync(cmd.IdContact, cmd.IdLead, cmd.IdActivityType, cmd.Comments, cmd.IdRecord, cmd.IdAgent, ct);
        return Result.Success();
    }
}

// ── Upsert listing preference ──────────────────────────────────────────────

public sealed record UpsertContactPreferenceCommand(
    int IdContact,
    string PreferenceType,
    ListingPreference Preference)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}"];
}

public sealed class UpsertContactPreferenceCommandHandler(IContactRepository repository)
    : IRequestHandler<UpsertContactPreferenceCommand, Result>
{
    public async Task<Result> Handle(UpsertContactPreferenceCommand cmd, CancellationToken ct)
    {
        await repository.UpsertPreferenceAsync(cmd.IdContact, cmd.Preference, cmd.PreferenceType, ct);
        return Result.Success();
    }
}

// ── Delete listing preference ──────────────────────────────────────────────

public sealed record DeleteContactPreferenceCommand(int IdListingPreference, int IdContact, string PreferenceType)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"contact:{IdContact}"];
}

public sealed class DeleteContactPreferenceCommandHandler(IContactRepository repository)
    : IRequestHandler<DeleteContactPreferenceCommand, Result>
{
    public async Task<Result> Handle(DeleteContactPreferenceCommand cmd, CancellationToken ct)
    {
        await repository.DeletePreferenceAsync(cmd.IdListingPreference, cmd.PreferenceType, ct);
        return Result.Success();
    }
}

// ── Mark emails as spam ────────────────────────────────────────────────────

public sealed record MarkEmailsAsSpamCommand(string[] Emails, bool IsSpam = true)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["spam-emails", "contacts"];
}

public sealed class MarkEmailsAsSpamCommandHandler(IContactRepository repository)
    : IRequestHandler<MarkEmailsAsSpamCommand, Result>
{
    public async Task<Result> Handle(MarkEmailsAsSpamCommand cmd, CancellationToken ct)
    {
        await repository.MarkEmailsAsSpamAsync(cmd.Emails, cmd.IsSpam, ct);
        return Result.Success();
    }
}
