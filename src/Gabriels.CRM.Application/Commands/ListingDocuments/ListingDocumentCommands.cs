using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.ListingDocuments;

public sealed record AddListingDocumentCommand(int IdListing, int IdDocumentType, string? Name, string? Url, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class AddListingDocumentHandler(IListingDocumentsRepository repo) : IRequestHandler<AddListingDocumentCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddListingDocumentCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddDocumentAsync(req.IdListing, req.IdDocumentType, req.Name, req.Url, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record UpdateListingDocumentCommand(int IdDocument, int IdDocumentType, string? Name, string? Url) : IRequest<Result>;

internal sealed class UpdateListingDocumentHandler(IListingDocumentsRepository repo) : IRequestHandler<UpdateListingDocumentCommand, Result>
{
    public async Task<Result> Handle(UpdateListingDocumentCommand req, CancellationToken ct)
    {
        await repo.UpdateDocumentAsync(req.IdDocument, req.IdDocumentType, req.Name, req.Url, ct);
        return Result.Success();
    }
}

public sealed record DeleteListingDocumentCommand(int IdDocument) : IRequest<Result>;

internal sealed class DeleteListingDocumentHandler(IListingDocumentsRepository repo) : IRequestHandler<DeleteListingDocumentCommand, Result>
{
    public async Task<Result> Handle(DeleteListingDocumentCommand req, CancellationToken ct)
    {
        await repo.DeleteDocumentAsync(req.IdDocument, ct);
        return Result.Success();
    }
}

public sealed record DeleteListingEmailTemplateCommand(int IdListing, int IdEmailTemplate) : IRequest<Result>;

internal sealed class DeleteListingEmailTemplateHandler(IListingDocumentsRepository repo) : IRequestHandler<DeleteListingEmailTemplateCommand, Result>
{
    public async Task<Result> Handle(DeleteListingEmailTemplateCommand req, CancellationToken ct)
    {
        await repo.DeleteEmailTemplateAsync(req.IdListing, req.IdEmailTemplate, ct);
        return Result.Success();
    }
}

public sealed record DeleteMkAutomationListingDocumentsCommand(int IdListing) : IRequest<Result>;

internal sealed class DeleteMkAutomationListingDocumentsHandler(IListingDocumentsRepository repo) : IRequestHandler<DeleteMkAutomationListingDocumentsCommand, Result>
{
    public async Task<Result> Handle(DeleteMkAutomationListingDocumentsCommand req, CancellationToken ct)
    {
        await repo.DeleteMkAutomationDocumentsAsync(req.IdListing, ct);
        return Result.Success();
    }
}

public sealed record CloneAqTaskCommand(int IdDocument, int IdAppUser) : IRequest<Result>;

internal sealed class CloneAqTaskHandler(IListingDocumentsRepository repo) : IRequestHandler<CloneAqTaskCommand, Result>
{
    public async Task<Result> Handle(CloneAqTaskCommand req, CancellationToken ct)
    {
        await repo.CloneAqTaskAsync(req.IdDocument, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record AddApprovalTaskPrintCommand(int IdDocument, JsonElement Request, int IdAppUser) : IRequest<Result>;

internal sealed class AddApprovalTaskPrintHandler(IListingDocumentsRepository repo) : IRequestHandler<AddApprovalTaskPrintCommand, Result>
{
    public async Task<Result> Handle(AddApprovalTaskPrintCommand req, CancellationToken ct)
    {
        await repo.AddApprovalTaskPrintAsync(req.IdDocument, req.Request.GetRawText(), req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record InitiateXpressDocsPrintOrderCommand(int IdListing, int IdDocument, string? Options, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class InitiateXpressDocsPrintOrderHandler(IListingDocumentsRepository repo) : IRequestHandler<InitiateXpressDocsPrintOrderCommand, Result<string?>>
{
    public async Task<Result<string?>> Handle(InitiateXpressDocsPrintOrderCommand req, CancellationToken ct)
    {
        var session = await repo.InitiateXpressDocsPrintOrderAsync(req.IdListing, req.IdDocument, req.Options, req.IdWebsite, ct);
        return Result<string?>.Success(session?.RedirectUrl);
    }
}

public sealed record ConnectToMyMarketingMattersCommand(int IdWebsite, int IdAppUser) : IRequest<Result<string?>>;

internal sealed class ConnectToMyMarketingMattersHandler(IListingDocumentsRepository repo) : IRequestHandler<ConnectToMyMarketingMattersCommand, Result<string?>>
{
    public async Task<Result<string?>> Handle(ConnectToMyMarketingMattersCommand req, CancellationToken ct)
        => Result<string?>.Success(await repo.ConnectToMyMarketingMattersAsync(req.IdWebsite, req.IdAppUser, ct));
}
