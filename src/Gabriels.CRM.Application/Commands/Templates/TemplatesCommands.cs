using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Templates;

// ── Email templates ────────────────────────────────────────────────────────

public sealed record AddEmailTemplateCommand(JsonElement Template, int IdWebsite) : IRequest<Result<int>>;

public sealed class AddEmailTemplateCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<AddEmailTemplateCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddEmailTemplateCommand cmd, CancellationToken ct)
        => Result.Success(await repository.AddEmailTemplateAsync(cmd.Template.GetRawText(), cmd.IdWebsite, ct));
}

public sealed record UpdateEmailTemplateCommand(int IdTemplate, JsonElement Template) : IRequest<Result>;

public sealed class UpdateEmailTemplateCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<UpdateEmailTemplateCommand, Result>
{
    public async Task<Result> Handle(UpdateEmailTemplateCommand cmd, CancellationToken ct)
    {
        await repository.UpdateEmailTemplateAsync(cmd.IdTemplate, cmd.Template.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record DeleteEmailTemplateCommand(int IdTemplate) : IRequest<Result>;

public sealed class DeleteEmailTemplateCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<DeleteEmailTemplateCommand, Result>
{
    public async Task<Result> Handle(DeleteEmailTemplateCommand cmd, CancellationToken ct)
    {
        await repository.DeleteEmailTemplateAsync(cmd.IdTemplate, ct);
        return Result.Success();
    }
}

public sealed record MoveEmailTemplateGroupCommand(int IdTemplate, int IdGroup) : IRequest<Result>;

public sealed class MoveEmailTemplateGroupCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<MoveEmailTemplateGroupCommand, Result>
{
    public async Task<Result> Handle(MoveEmailTemplateGroupCommand cmd, CancellationToken ct)
    {
        await repository.MoveEmailTemplateGroupAsync(cmd.IdTemplate, cmd.IdGroup, ct);
        return Result.Success();
    }
}

public sealed record SetFavoriteEmailTemplateCommand(int IdTemplate, bool IsFavorite, int IdWebsite) : IRequest<Result>;

public sealed class SetFavoriteEmailTemplateCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<SetFavoriteEmailTemplateCommand, Result>
{
    public async Task<Result> Handle(SetFavoriteEmailTemplateCommand cmd, CancellationToken ct)
    {
        await repository.SetFavoriteEmailTemplateAsync(cmd.IdTemplate, cmd.IsFavorite, cmd.IdWebsite, ct);
        return Result.Success();
    }
}

// ── Website templates ──────────────────────────────────────────────────────

public sealed record AddTemplateCommand(JsonElement Template, int IdWebsite) : IRequest<Result<int>>;

public sealed class AddTemplateCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<AddTemplateCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddTemplateCommand cmd, CancellationToken ct)
        => Result.Success(await repository.AddTemplateAsync(cmd.Template.GetRawText(), cmd.IdWebsite, ct));
}

public sealed record UpdateTemplateCommand(int IdTemplate, JsonElement Template) : IRequest<Result>;

public sealed class UpdateTemplateCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<UpdateTemplateCommand, Result>
{
    public async Task<Result> Handle(UpdateTemplateCommand cmd, CancellationToken ct)
    {
        await repository.UpdateTemplateAsync(cmd.IdTemplate, cmd.Template.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record DeleteTemplateCommand(int IdTemplate) : IRequest<Result>;

public sealed class DeleteTemplateCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<DeleteTemplateCommand, Result>
{
    public async Task<Result> Handle(DeleteTemplateCommand cmd, CancellationToken ct)
    {
        await repository.DeleteTemplateAsync(cmd.IdTemplate, ct);
        return Result.Success();
    }
}

// ── Drafts ─────────────────────────────────────────────────────────────────

public sealed record SaveTemplateDraftCommand(JsonElement Draft, int IdWebsite) : IRequest<Result<int>>;

public sealed class SaveTemplateDraftCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<SaveTemplateDraftCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SaveTemplateDraftCommand cmd, CancellationToken ct)
        => Result.Success(await repository.SaveDraftAsync(cmd.Draft.GetRawText(), cmd.IdWebsite, ct));
}

public sealed record DeleteTemplateDraftsCommand(int[] IdDrafts) : IRequest<Result>;

public sealed class DeleteTemplateDraftsCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<DeleteTemplateDraftsCommand, Result>
{
    public async Task<Result> Handle(DeleteTemplateDraftsCommand cmd, CancellationToken ct)
    {
        await repository.DeleteDraftsAsync(cmd.IdDrafts, ct);
        return Result.Success();
    }
}

// ── Sharing ────────────────────────────────────────────────────────────────

public sealed record SetTemplateShareOptionCommand(int IdTemplate, int ShareOption, int[]? IdTargets) : IRequest<Result>;

public sealed class SetTemplateShareOptionCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<SetTemplateShareOptionCommand, Result>
{
    public async Task<Result> Handle(SetTemplateShareOptionCommand cmd, CancellationToken ct)
    {
        await repository.SetShareOptionAsync(cmd.IdTemplate, cmd.ShareOption, cmd.IdTargets, ct);
        return Result.Success();
    }
}

// ── Cross-marketing ────────────────────────────────────────────────────────

public sealed record EnableCrossMarketingTemplatesCommand(int[] IdTemplates, bool Enabled, int IdWebsite) : IRequest<Result>;

public sealed class EnableCrossMarketingTemplatesCommandHandler(ITemplatesRepository repository)
    : IRequestHandler<EnableCrossMarketingTemplatesCommand, Result>
{
    public async Task<Result> Handle(EnableCrossMarketingTemplatesCommand cmd, CancellationToken ct)
    {
        await repository.EnableCrossMarketingTemplatesAsync(cmd.IdTemplates, cmd.Enabled, cmd.IdWebsite, ct);
        return Result.Success();
    }
}
