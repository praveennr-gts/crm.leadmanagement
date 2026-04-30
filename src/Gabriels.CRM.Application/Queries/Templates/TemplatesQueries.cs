using Gabriels.CRM.Domain.Entities.Templates;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Templates;

public sealed record GetEmailTemplatesQuery(string? Tag, int IdWebsite) : IRequest<Result<IReadOnlyList<EmailTemplate>>>;

public sealed class GetEmailTemplatesQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetEmailTemplatesQuery, Result<IReadOnlyList<EmailTemplate>>>
{
    public async Task<Result<IReadOnlyList<EmailTemplate>>> Handle(GetEmailTemplatesQuery query, CancellationToken ct)
        => Result.Success(await repository.GetEmailTemplatesAsync(query.Tag, query.IdWebsite, ct));
}

public sealed record GetEmailTemplateByIdQuery(int IdTemplate) : IRequest<Result<EmailTemplate?>>;

public sealed class GetEmailTemplateByIdQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetEmailTemplateByIdQuery, Result<EmailTemplate?>>
{
    public async Task<Result<EmailTemplate?>> Handle(GetEmailTemplateByIdQuery query, CancellationToken ct)
        => Result.Success(await repository.GetEmailTemplateByIdAsync(query.IdTemplate, ct));
}

public sealed record GetEmailTemplateGroupsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<EmailTemplateGroup>>>;

public sealed class GetEmailTemplateGroupsQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetEmailTemplateGroupsQuery, Result<IReadOnlyList<EmailTemplateGroup>>>
{
    public async Task<Result<IReadOnlyList<EmailTemplateGroup>>> Handle(GetEmailTemplateGroupsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetEmailTemplateGroupsAsync(query.IdWebsite, ct));
}

public sealed record GetEmailTemplateListingSectionQuery(int IdWebsite) : IRequest<Result<string?>>;

public sealed class GetEmailTemplateListingSectionQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetEmailTemplateListingSectionQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetEmailTemplateListingSectionQuery query, CancellationToken ct)
        => Result.Success(await repository.GetEmailTemplateListingSectionAsync(query.IdWebsite, ct));
}

public sealed record GetEmailSubjectInvalidTermsQuery : IRequest<Result<IReadOnlyList<string>>>;

public sealed class GetEmailSubjectInvalidTermsQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetEmailSubjectInvalidTermsQuery, Result<IReadOnlyList<string>>>
{
    public async Task<Result<IReadOnlyList<string>>> Handle(GetEmailSubjectInvalidTermsQuery _, CancellationToken ct)
        => Result.Success(await repository.GetEmailSubjectInvalidTermsAsync(ct));
}

public sealed record GetTemplateFooterHtmlQuery(int IdWebsite) : IRequest<Result<string?>>;

public sealed class GetTemplateFooterHtmlQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetTemplateFooterHtmlQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetTemplateFooterHtmlQuery query, CancellationToken ct)
        => Result.Success(await repository.GetTemplateFooterHtmlAsync(query.IdWebsite, ct));
}

public sealed record GetFavoriteTemplatesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<EmailTemplate>>>;

public sealed class GetFavoriteTemplatesQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetFavoriteTemplatesQuery, Result<IReadOnlyList<EmailTemplate>>>
{
    public async Task<Result<IReadOnlyList<EmailTemplate>>> Handle(GetFavoriteTemplatesQuery query, CancellationToken ct)
        => Result.Success(await repository.GetFavoriteTemplatesAsync(query.IdWebsite, ct));
}

public sealed record GetTemplatesQuery(string? Type, int IdWebsite) : IRequest<Result<IReadOnlyList<Template>>>;

public sealed class GetTemplatesQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetTemplatesQuery, Result<IReadOnlyList<Template>>>
{
    public async Task<Result<IReadOnlyList<Template>>> Handle(GetTemplatesQuery query, CancellationToken ct)
        => Result.Success(await repository.GetTemplatesAsync(query.Type, query.IdWebsite, ct));
}

public sealed record GetTemplateByIdQuery(int IdTemplate) : IRequest<Result<Template?>>;

public sealed class GetTemplateByIdQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetTemplateByIdQuery, Result<Template?>>
{
    public async Task<Result<Template?>> Handle(GetTemplateByIdQuery query, CancellationToken ct)
        => Result.Success(await repository.GetTemplateByIdAsync(query.IdTemplate, ct));
}

public sealed record GetTemplatesTagsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<TemplateTag>>>;

public sealed class GetTemplatesTagsQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetTemplatesTagsQuery, Result<IReadOnlyList<TemplateTag>>>
{
    public async Task<Result<IReadOnlyList<TemplateTag>>> Handle(GetTemplatesTagsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetTemplatesTagsAsync(query.IdWebsite, ct));
}

public sealed record GetThemesQuery : IRequest<Result<IReadOnlyList<ThemeItem>>>;

public sealed class GetThemesQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetThemesQuery, Result<IReadOnlyList<ThemeItem>>>
{
    public async Task<Result<IReadOnlyList<ThemeItem>>> Handle(GetThemesQuery _, CancellationToken ct)
        => Result.Success(await repository.GetThemesAsync(ct));
}

public sealed record GetTemplateDraftsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<TemplateDraft>>>;

public sealed class GetTemplateDraftsQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetTemplateDraftsQuery, Result<IReadOnlyList<TemplateDraft>>>
{
    public async Task<Result<IReadOnlyList<TemplateDraft>>> Handle(GetTemplateDraftsQuery query, CancellationToken ct)
        => Result.Success(await repository.GetDraftsAsync(query.IdWebsite, ct));
}

public sealed record GetTemplateShareOptionQuery(int IdTemplate) : IRequest<Result<TemplateShareOption?>>;

public sealed class GetTemplateShareOptionQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetTemplateShareOptionQuery, Result<TemplateShareOption?>>
{
    public async Task<Result<TemplateShareOption?>> Handle(GetTemplateShareOptionQuery query, CancellationToken ct)
        => Result.Success(await repository.GetShareOptionAsync(query.IdTemplate, ct));
}

public sealed record GetCrossMarketingWebsiteTemplatesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<CrossMarketingTemplate>>>;

public sealed class GetCrossMarketingWebsiteTemplatesQueryHandler(ITemplatesRepository repository)
    : IRequestHandler<GetCrossMarketingWebsiteTemplatesQuery, Result<IReadOnlyList<CrossMarketingTemplate>>>
{
    public async Task<Result<IReadOnlyList<CrossMarketingTemplate>>> Handle(GetCrossMarketingWebsiteTemplatesQuery query, CancellationToken ct)
        => Result.Success(await repository.GetCrossMarketingWebsiteTemplatesAsync(query.IdWebsite, ct));
}
