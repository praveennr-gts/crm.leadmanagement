using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Configuration;

public sealed record UpdateConfigurationCommand(string Key, string Value) : IRequest<Result>;

public sealed class UpdateConfigurationCommandHandler(IConfigurationRepository repository)
    : IRequestHandler<UpdateConfigurationCommand, Result>
{
    public async Task<Result> Handle(UpdateConfigurationCommand cmd, CancellationToken ct)
    {
        await repository.UpdateConfigurationAsync(cmd.Key, cmd.Value, ct);
        return Result.Success();
    }
}
