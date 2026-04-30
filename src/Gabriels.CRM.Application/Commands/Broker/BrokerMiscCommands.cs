using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Broker;

// ── Add office ────────────────────────────────────────────────────────────

public sealed record AddBrokerOfficeCommand(
    int IdWebsite,
    string Name,
    string Address,
    string City,
    string State,
    string Zip,
    string? Phone,
    decimal? Latitude,
    decimal? Longitude)
    : IRequest<Result<int>>;

public sealed class AddBrokerOfficeCommandHandler(IBrokerMiscRepository repository)
    : IRequestHandler<AddBrokerOfficeCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddBrokerOfficeCommand cmd, CancellationToken ct)
    {
        var office = new BrokerOffice
        {
            Name = cmd.Name,
            Address = cmd.Address,
            City = cmd.City,
            State = cmd.State,
            Zip = cmd.Zip,
            Phone = cmd.Phone,
            Latitude = cmd.Latitude,
            Longitude = cmd.Longitude
        };
        var id = await repository.AddOfficeAsync(office, cmd.IdWebsite, ct);
        return Result.Success(id);
    }
}

// ── Update office ─────────────────────────────────────────────────────────

public sealed record UpdateBrokerOfficeCommand(
    int IdOffice,
    string Name,
    string Address,
    string City,
    string State,
    string Zip,
    string? Phone,
    decimal? Latitude,
    decimal? Longitude)
    : IRequest<Result>;

public sealed class UpdateBrokerOfficeCommandHandler(IBrokerMiscRepository repository)
    : IRequestHandler<UpdateBrokerOfficeCommand, Result>
{
    public async Task<Result> Handle(UpdateBrokerOfficeCommand cmd, CancellationToken ct)
    {
        var office = new BrokerOffice
        {
            IdOffice = cmd.IdOffice,
            Name = cmd.Name,
            Address = cmd.Address,
            City = cmd.City,
            State = cmd.State,
            Zip = cmd.Zip,
            Phone = cmd.Phone,
            Latitude = cmd.Latitude,
            Longitude = cmd.Longitude
        };
        await repository.UpdateOfficeAsync(office, ct);
        return Result.Success();
    }
}

// ── Delete office ─────────────────────────────────────────────────────────

public sealed record DeleteBrokerOfficeCommand(int IdOffice) : IRequest<Result>;

public sealed class DeleteBrokerOfficeCommandHandler(IBrokerMiscRepository repository)
    : IRequestHandler<DeleteBrokerOfficeCommand, Result>
{
    public async Task<Result> Handle(DeleteBrokerOfficeCommand cmd, CancellationToken ct)
    {
        await repository.DeleteOfficeAsync(cmd.IdOffice, ct);
        return Result.Success();
    }
}

// ── Create announcement ───────────────────────────────────────────────────

public sealed record CreateBrokerAnnouncementCommand(
    int IdWebsite,
    string Title,
    string Body,
    DateOnly? ExpiresOn)
    : IRequest<Result<int>>;

public sealed class CreateBrokerAnnouncementCommandHandler(IBrokerMiscRepository repository)
    : IRequestHandler<CreateBrokerAnnouncementCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateBrokerAnnouncementCommand cmd, CancellationToken ct)
    {
        var announcement = new BrokerAnnouncement
        {
            Title = cmd.Title,
            Body = cmd.Body,
            ExpiresOn = cmd.ExpiresOn
        };
        var id = await repository.CreateAnnouncementAsync(announcement, cmd.IdWebsite, ct);
        return Result.Success(id);
    }
}

// ── Delete announcement ───────────────────────────────────────────────────

public sealed record DeleteBrokerAnnouncementCommand(int IdAnnouncement) : IRequest<Result>;

public sealed class DeleteBrokerAnnouncementCommandHandler(IBrokerMiscRepository repository)
    : IRequestHandler<DeleteBrokerAnnouncementCommand, Result>
{
    public async Task<Result> Handle(DeleteBrokerAnnouncementCommand cmd, CancellationToken ct)
    {
        await repository.DeleteAnnouncementAsync(cmd.IdAnnouncement, ct);
        return Result.Success();
    }
}

// ── Upload document ───────────────────────────────────────────────────────

public sealed record UploadBrokerDocumentCommand(
    int IdWebsite,
    string Title,
    string Category,
    string FileUrl)
    : IRequest<Result<int>>;

public sealed class UploadBrokerDocumentCommandHandler(IBrokerMiscRepository repository)
    : IRequestHandler<UploadBrokerDocumentCommand, Result<int>>
{
    public async Task<Result<int>> Handle(UploadBrokerDocumentCommand cmd, CancellationToken ct)
    {
        var document = new BrokerDocument
        {
            Title = cmd.Title,
            Category = cmd.Category,
            FileUrl = cmd.FileUrl
        };
        var id = await repository.UploadDocumentAsync(document, cmd.IdWebsite, ct);
        return Result.Success(id);
    }
}

// ── Delete document ───────────────────────────────────────────────────────

public sealed record DeleteBrokerDocumentCommand(int IdDocument) : IRequest<Result>;

public sealed class DeleteBrokerDocumentCommandHandler(IBrokerMiscRepository repository)
    : IRequestHandler<DeleteBrokerDocumentCommand, Result>
{
    public async Task<Result> Handle(DeleteBrokerDocumentCommand cmd, CancellationToken ct)
    {
        await repository.DeleteDocumentAsync(cmd.IdDocument, ct);
        return Result.Success();
    }
}

// ── Send bulk email ───────────────────────────────────────────────────────

public sealed record SendBrokerBulkEmailCommand(
    int IdWebsite,
    string Subject,
    string HtmlBody,
    string[]? ToRoles)
    : IRequest<Result>;

public sealed class SendBrokerBulkEmailCommandHandler(IBrokerMiscRepository repository)
    : IRequestHandler<SendBrokerBulkEmailCommand, Result>
{
    public async Task<Result> Handle(SendBrokerBulkEmailCommand cmd, CancellationToken ct)
    {
        await repository.SendBulkEmailAsync(cmd.Subject, cmd.HtmlBody, cmd.ToRoles, cmd.IdWebsite, ct);
        return Result.Success();
    }
}
