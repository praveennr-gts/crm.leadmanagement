using Gabriels.CRM.Domain.Entities.Support;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Support;

// ── Configuration ──────────────────────────────────────────────────────────

public sealed record SetTicketsConfigurationCommand(JsonElement Config) : IRequest<Result>;

public sealed class SetTicketsConfigurationCommandHandler(ISupportRepository repository)
    : IRequestHandler<SetTicketsConfigurationCommand, Result>
{
    public async Task<Result> Handle(SetTicketsConfigurationCommand cmd, CancellationToken ct)
    {
        await repository.SetConfigurationAsync(cmd.Config.GetRawText(), ct);
        return Result.Success();
    }
}

// ── Create ticket ──────────────────────────────────────────────────────────

public sealed record CreateSupportTicketCommand(
    string Subject,
    string Description,
    string? Category,
    int IdUser)
    : IRequest<Result<int>>;

public sealed class CreateSupportTicketCommandHandler(ISupportRepository repository)
    : IRequestHandler<CreateSupportTicketCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateSupportTicketCommand cmd, CancellationToken ct)
    {
        var ticket = new SupportTicket
        {
            Subject = cmd.Subject,
            Description = cmd.Description,
            Category = cmd.Category,
            IdUser = cmd.IdUser
        };
        var id = await repository.CreateTicketAsync(ticket, ct);
        return Result.Success(id);
    }
}

// ── Update ticket ──────────────────────────────────────────────────────────

public sealed record UpdateSupportTicketCommand(
    int IdTicket,
    string? Subject,
    string? Description,
    string? Status,
    int? IdAssignee)
    : IRequest<Result>;

public sealed class UpdateSupportTicketCommandHandler(ISupportRepository repository)
    : IRequestHandler<UpdateSupportTicketCommand, Result>
{
    public async Task<Result> Handle(UpdateSupportTicketCommand cmd, CancellationToken ct)
    {
        var ticket = new SupportTicket
        {
            IdTicket = cmd.IdTicket,
            Subject = cmd.Subject ?? string.Empty,
            Description = cmd.Description ?? string.Empty,
            Status = cmd.Status ?? string.Empty,
            IdAssignee = cmd.IdAssignee
        };
        await repository.UpdateTicketAsync(ticket, ct);
        return Result.Success();
    }
}

// ── Confirm service ────────────────────────────────────────────────────────

public sealed record ConfirmServiceCommand(int IdTicket) : IRequest<Result>;

public sealed class ConfirmServiceCommandHandler(ISupportRepository repository)
    : IRequestHandler<ConfirmServiceCommand, Result>
{
    public async Task<Result> Handle(ConfirmServiceCommand cmd, CancellationToken ct)
    {
        await repository.ConfirmServiceAsync(cmd.IdTicket, ct);
        return Result.Success();
    }
}

// ── Add comment ────────────────────────────────────────────────────────────

public sealed record AddTicketCommentCommand(int IdTicket, string Comment) : IRequest<Result<int>>;

public sealed class AddTicketCommentCommandHandler(ISupportRepository repository)
    : IRequestHandler<AddTicketCommentCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddTicketCommentCommand cmd, CancellationToken ct)
    {
        var id = await repository.AddCommentAsync(cmd.IdTicket, cmd.Comment, ct);
        return Result.Success(id);
    }
}

// ── Delete comment ─────────────────────────────────────────────────────────

public sealed record DeleteTicketCommentCommand(int IdTicket, int IdComment) : IRequest<Result>;

public sealed class DeleteTicketCommentCommandHandler(ISupportRepository repository)
    : IRequestHandler<DeleteTicketCommentCommand, Result>
{
    public async Task<Result> Handle(DeleteTicketCommentCommand cmd, CancellationToken ct)
    {
        await repository.DeleteCommentAsync(cmd.IdTicket, cmd.IdComment, ct);
        return Result.Success();
    }
}

// ── Delete attachment ──────────────────────────────────────────────────────

public sealed record DeleteTicketAttachmentCommand(int IdTicket, int IdAttachment) : IRequest<Result>;

public sealed class DeleteTicketAttachmentCommandHandler(ISupportRepository repository)
    : IRequestHandler<DeleteTicketAttachmentCommand, Result>
{
    public async Task<Result> Handle(DeleteTicketAttachmentCommand cmd, CancellationToken ct)
    {
        await repository.DeleteAttachmentAsync(cmd.IdTicket, cmd.IdAttachment, ct);
        return Result.Success();
    }
}

// ── Save round-robin users ─────────────────────────────────────────────────

public sealed record SaveRoundRobinUsersCommand(JsonElement RoundRobinUsers) : IRequest<Result>;

public sealed class SaveRoundRobinUsersCommandHandler(ISupportRepository repository)
    : IRequestHandler<SaveRoundRobinUsersCommand, Result>
{
    public async Task<Result> Handle(SaveRoundRobinUsersCommand cmd, CancellationToken ct)
    {
        await repository.SaveRoundRobinUsersAsync(cmd.RoundRobinUsers.GetRawText(), ct);
        return Result.Success();
    }
}

// ── SSL provisioning ───────────────────────────────────────────────────────

public sealed record RequestSslCommand(string Domain, int IdWebsite) : IRequest<Result>;

public sealed class RequestSslCommandHandler(ISupportRepository repository)
    : IRequestHandler<RequestSslCommand, Result>
{
    public async Task<Result> Handle(RequestSslCommand cmd, CancellationToken ct)
    {
        await repository.RequestSslProvisioningAsync(cmd.Domain, cmd.IdWebsite, ct);
        return Result.Success();
    }
}
