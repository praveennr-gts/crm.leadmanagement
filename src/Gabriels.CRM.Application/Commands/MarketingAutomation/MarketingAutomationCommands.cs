using System.Text.Json;
using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.MarketingAutomation;

public sealed record SaveMkAutomationSettingsCommand(int IdAppUser, JsonElement Settings)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"mk-automation:{IdAppUser}"];
}

public sealed class SaveMkAutomationSettingsCommandHandler(IMarketingAutomationRepository repository)
    : IRequestHandler<SaveMkAutomationSettingsCommand, Result>
{
    public async Task<Result> Handle(SaveMkAutomationSettingsCommand cmd, CancellationToken ct)
    {
        await repository.SaveSettingsAsync(cmd.IdAppUser, cmd.Settings.GetRawText(), ct);
        return Result.Success();
    }
}
