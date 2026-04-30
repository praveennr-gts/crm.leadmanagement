using System.Text.Json;
using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Broker;

// â”€â”€ Publish website â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record PublishBrokerWebsiteCommand(int IdWebsite) : IRequest<Result>;

public sealed class PublishBrokerWebsiteCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<PublishBrokerWebsiteCommand, Result>
{
    public async Task<Result> Handle(PublishBrokerWebsiteCommand cmd, CancellationToken ct)
    {
        await repository.PublishAsync(cmd.IdWebsite, ct);
        return Result.Success();
    }
}

// â”€â”€ Launch website â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record LaunchBrokerWebsiteCommand(int IdWebsite) : IRequest<Result>;

public sealed class LaunchBrokerWebsiteCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<LaunchBrokerWebsiteCommand, Result>
{
    public async Task<Result> Handle(LaunchBrokerWebsiteCommand cmd, CancellationToken ct)
    {
        await repository.LaunchAsync(cmd.IdWebsite, ct);
        return Result.Success();
    }
}

// â”€â”€ Save trial period â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SaveBrokerTrialPeriodCommand(
    int IdWebsite,
    int TrialDays,
    DateOnly? TrialEndDate)
    : IRequest<Result>;

public sealed class SaveBrokerTrialPeriodCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<SaveBrokerTrialPeriodCommand, Result>
{
    public async Task<Result> Handle(SaveBrokerTrialPeriodCommand cmd, CancellationToken ct)
    {
        await repository.SaveTrialPeriodAsync(cmd.IdWebsite, cmd.TrialDays, cmd.TrialEndDate, ct);
        return Result.Success();
    }
}

// â”€â”€ Set footer text â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetBrokerFooterTextCommand(int IdWebsite, string FooterText)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"broker-footer:{IdWebsite}"];
}

public sealed class SetBrokerFooterTextCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<SetBrokerFooterTextCommand, Result>
{
    public async Task<Result> Handle(SetBrokerFooterTextCommand cmd, CancellationToken ct)
    {
        await repository.SetFooterTextAsync(cmd.IdWebsite, cmd.FooterText, ct);
        return Result.Success();
    }
}

// â”€â”€ Save homepage template â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SaveBrokerHomePageTemplateCommand(int IdWebsite, JsonElement Template)
    : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"broker-hptemplates:{IdWebsite}"];
}

public sealed class SaveBrokerHomePageTemplateCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<SaveBrokerHomePageTemplateCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SaveBrokerHomePageTemplateCommand cmd, CancellationToken ct)
    {
        var id = await repository.SaveHomePageTemplateAsync(cmd.IdWebsite, cmd.Template.GetRawText(), ct);
        return Result.Success(id);
    }
}

// â”€â”€ Set active homepage template â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetActiveBrokerHomePageTemplateCommand(int IdWebsite, int IdTemplate)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"broker-hptemplates:{IdWebsite}"];
}

public sealed class SetActiveBrokerHomePageTemplateCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<SetActiveBrokerHomePageTemplateCommand, Result>
{
    public async Task<Result> Handle(SetActiveBrokerHomePageTemplateCommand cmd, CancellationToken ct)
    {
        await repository.SetActiveHomePageTemplateAsync(cmd.IdWebsite, cmd.IdTemplate, ct);
        return Result.Success();
    }
}

// â”€â”€ Remove homepage template â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record RemoveBrokerHomePageTemplateCommand(int IdWebsite, int IdTemplate)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"broker-hptemplates:{IdWebsite}"];
}

public sealed class RemoveBrokerHomePageTemplateCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<RemoveBrokerHomePageTemplateCommand, Result>
{
    public async Task<Result> Handle(RemoveBrokerHomePageTemplateCommand cmd, CancellationToken ct)
    {
        await repository.RemoveHomePageTemplateAsync(cmd.IdWebsite, cmd.IdTemplate, ct);
        return Result.Success();
    }
}

// â”€â”€ Set style guide â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetBrokerStyleGuideCommand(int IdWebsite, JsonElement StyleGuide)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"broker-styleguide:{IdWebsite}"];
}

public sealed class SetBrokerStyleGuideCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<SetBrokerStyleGuideCommand, Result>
{
    public async Task<Result> Handle(SetBrokerStyleGuideCommand cmd, CancellationToken ct)
    {
        await repository.SetStyleGuideAsync(cmd.IdWebsite, cmd.StyleGuide.GetRawText(), ct);
        return Result.Success();
    }
}

// â”€â”€ Set style section â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetBrokerStyleSectionCommand(int IdWebsite, JsonElement StyleSection)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"broker-stylesection:{IdWebsite}"];
}

public sealed class SetBrokerStyleSectionCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<SetBrokerStyleSectionCommand, Result>
{
    public async Task<Result> Handle(SetBrokerStyleSectionCommand cmd, CancellationToken ct)
    {
        await repository.SetStyleSectionAsync(cmd.IdWebsite, cmd.StyleSection.GetRawText(), ct);
        return Result.Success();
    }
}

// â”€â”€ Mark setup completed â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record MarkBrokerSetupCompletedCommand(int IdWebsite) : IRequest<Result>;

public sealed class MarkBrokerSetupCompletedCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<MarkBrokerSetupCompletedCommand, Result>
{
    public async Task<Result> Handle(MarkBrokerSetupCompletedCommand cmd, CancellationToken ct)
    {
        await repository.MarkSetupCompletedAsync(cmd.IdWebsite, ct);
        return Result.Success();
    }
}

// â”€â”€ Save address â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SaveBrokerAddressCommand(
    int IdWebsite,
    string Address,
    string City,
    string State,
    string Zipcode)
    : IRequest<Result>;

public sealed class SaveBrokerAddressCommandHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<SaveBrokerAddressCommand, Result>
{
    public async Task<Result> Handle(SaveBrokerAddressCommand cmd, CancellationToken ct)
    {
        await repository.SaveAddressAsync(cmd.IdWebsite, cmd.Address, cmd.City, cmd.State, cmd.Zipcode, ct);
        return Result.Success();
    }
}

