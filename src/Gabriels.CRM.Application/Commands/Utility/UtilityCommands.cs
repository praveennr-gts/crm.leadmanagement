using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Utility;

public sealed record PreviewEmailTemplateCommand(int? IdTemplate, int? IdContact, string? Html, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class PreviewEmailTemplateHandler(IUtilityRepository repo) : IRequestHandler<PreviewEmailTemplateCommand, Result<string?>>
{
    public async Task<Result<string?>> Handle(PreviewEmailTemplateCommand req, CancellationToken ct)
        => Result<string?>.Success(await repo.PreviewEmailTemplateAsync(req.IdTemplate, req.IdContact, req.Html, req.IdWebsite, ct));
}

public sealed record PreviewGeneratedTemplateCommand(int? IdTemplate, int? IdContact, string? Html, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class PreviewGeneratedTemplateHandler(IUtilityRepository repo) : IRequestHandler<PreviewGeneratedTemplateCommand, Result<string?>>
{
    public async Task<Result<string?>> Handle(PreviewGeneratedTemplateCommand req, CancellationToken ct)
        => Result<string?>.Success(await repo.PreviewGeneratedTemplateAsync(req.IdTemplate, req.IdContact, req.Html, req.IdWebsite, ct));
}

public sealed record GenerateTemplateCommand(int IdTemplate, int? IdContact, JsonElement? Data, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GenerateTemplateHandler(IUtilityRepository repo) : IRequestHandler<GenerateTemplateCommand, Result<string?>>
{
    public async Task<Result<string?>> Handle(GenerateTemplateCommand req, CancellationToken ct)
        => Result<string?>.Success(await repo.GenerateTemplateAsync(req.IdTemplate, req.IdContact, req.Data?.GetRawText(), req.IdWebsite, ct));
}

public sealed record ProcessPdfBrochureCommand(int IdListing, string? Options, int IdWebsite) : IRequest<Result>;

internal sealed class ProcessPdfBrochureHandler(IUtilityRepository repo) : IRequestHandler<ProcessPdfBrochureCommand, Result>
{
    public async Task<Result> Handle(ProcessPdfBrochureCommand req, CancellationToken ct)
    {
        await repo.ProcessPdfBrochureAsync(req.IdListing, req.Options, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record EmailPdfBrochureCommand(int IdListing, string? Options, int IdWebsite, int IdAppUser) : IRequest<Result>;

internal sealed class EmailPdfBrochureHandler(IUtilityRepository repo) : IRequestHandler<EmailPdfBrochureCommand, Result>
{
    public async Task<Result> Handle(EmailPdfBrochureCommand req, CancellationToken ct)
    {
        await repo.EmailPdfBrochureAsync(req.IdListing, req.Options, req.IdWebsite, req.IdAppUser, ct);
        return Result.Success();
    }
}

public sealed record SharePdfBrochureCommand(int IdListing, string? Options, int IdWebsite) : IRequest<Result>;

internal sealed class SharePdfBrochureHandler(IUtilityRepository repo) : IRequestHandler<SharePdfBrochureCommand, Result>
{
    public async Task<Result> Handle(SharePdfBrochureCommand req, CancellationToken ct)
    {
        await repo.SharePdfBrochureAsync(req.IdListing, req.Options, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record TempStorePdfBrochureCommand(int IdListing, string? Options, int IdWebsite) : IRequest<Result>;

internal sealed class TempStorePdfBrochureHandler(IUtilityRepository repo) : IRequestHandler<TempStorePdfBrochureCommand, Result>
{
    public async Task<Result> Handle(TempStorePdfBrochureCommand req, CancellationToken ct)
    {
        await repo.TempStorePdfBrochureAsync(req.IdListing, req.Options, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record ConvertToImageCommand(string Html, string? Options, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class ConvertToImageHandler(IUtilityRepository repo) : IRequestHandler<ConvertToImageCommand, Result<string?>>
{
    public async Task<Result<string?>> Handle(ConvertToImageCommand req, CancellationToken ct)
        => Result<string?>.Success(await repo.ConvertToImageAsync(req.Html, req.Options, req.IdWebsite, ct));
}

public sealed record SendTestEmailCommand(string ToEmail, int IdTemplate, int? IdContact, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SendTestEmailHandler(IUtilityRepository repo) : IRequestHandler<SendTestEmailCommand, Result>
{
    public async Task<Result> Handle(SendTestEmailCommand req, CancellationToken ct)
    {
        await repo.SendTestEmailAsync(req.ToEmail, req.IdTemplate, req.IdContact, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record CheckDomainNamesCommand(string[] DomainNames, int IdWebsite) : IRequest<Result<IReadOnlyList<Gabriels.CRM.Domain.Entities.Utility.DomainCheckResult>>>;

internal sealed class CheckDomainNamesHandler(IUtilityRepository repo) : IRequestHandler<CheckDomainNamesCommand, Result<IReadOnlyList<Gabriels.CRM.Domain.Entities.Utility.DomainCheckResult>>>
{
    public async Task<Result<IReadOnlyList<Gabriels.CRM.Domain.Entities.Utility.DomainCheckResult>>> Handle(CheckDomainNamesCommand req, CancellationToken ct)
        => Result<IReadOnlyList<Gabriels.CRM.Domain.Entities.Utility.DomainCheckResult>>.Success(await repo.CheckDomainNamesAsync(req.DomainNames, req.IdWebsite, ct));
}

public sealed record PreviewListingAlertResultsCommand(JsonElement Filters, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class PreviewListingAlertResultsHandler(IUtilityRepository repo) : IRequestHandler<PreviewListingAlertResultsCommand, Result<string?>>
{
    public async Task<Result<string?>> Handle(PreviewListingAlertResultsCommand req, CancellationToken ct)
        => Result<string?>.Success(await repo.PreviewListingAlertResultsAsync(req.Filters.GetRawText(), req.IdWebsite, ct));
}

public sealed record SubmitMarketingRequestCommand(JsonElement Request, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SubmitMarketingRequestHandler(IUtilityRepository repo) : IRequestHandler<SubmitMarketingRequestCommand, Result>
{
    public async Task<Result> Handle(SubmitMarketingRequestCommand req, CancellationToken ct)
    {
        await repo.SubmitMarketingRequestAsync(req.Request.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record CompleteBetaSiteCmsSetupCommand(int IdWebsite, JsonElement? Options) : IRequest<Result>;

internal sealed class CompleteBetaSiteCmsSetupHandler(IUtilityRepository repo) : IRequestHandler<CompleteBetaSiteCmsSetupCommand, Result>
{
    public async Task<Result> Handle(CompleteBetaSiteCmsSetupCommand req, CancellationToken ct)
    {
        await repo.CompleteBetaSiteCmsSetupAsync(req.IdWebsite, req.Options?.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record CompleteBetaSiteSetupCommand(int IdWebsite, JsonElement? Options) : IRequest<Result>;

internal sealed class CompleteBetaSiteSetupHandler(IUtilityRepository repo) : IRequestHandler<CompleteBetaSiteSetupCommand, Result>
{
    public async Task<Result> Handle(CompleteBetaSiteSetupCommand req, CancellationToken ct)
    {
        await repo.CompleteBetaSiteSetupAsync(req.IdWebsite, req.Options?.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record ConfigureAdminSetupCommand(int IdWebsite, JsonElement? Options) : IRequest<Result>;

internal sealed class ConfigureAdminSetupHandler(IUtilityRepository repo) : IRequestHandler<ConfigureAdminSetupCommand, Result>
{
    public async Task<Result> Handle(ConfigureAdminSetupCommand req, CancellationToken ct)
    {
        await repo.ConfigureAdminSetupAsync(req.IdWebsite, req.Options?.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record GenerateIdWebsiteCommand(int IdWebsite, JsonElement? Options) : IRequest<Result<int>>;

internal sealed class GenerateIdWebsiteHandler(IUtilityRepository repo) : IRequestHandler<GenerateIdWebsiteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(GenerateIdWebsiteCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.GenerateIdWebsiteAsync(req.IdWebsite, req.Options?.GetRawText(), ct));
}
