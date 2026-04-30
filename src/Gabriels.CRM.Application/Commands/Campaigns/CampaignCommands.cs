using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Campaigns;

// ── Listing search campaigns ───────────────────────────────────────────────

public sealed record AddLeadCampaignCommand(
    int IdContact, JsonElement SearchFilters, string? CampaignName, int IdWebsite)
    : IRequest<Result<int>>;

public sealed class AddLeadCampaignCommandHandler(ICampaignRepository repository)
    : IRequestHandler<AddLeadCampaignCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddLeadCampaignCommand cmd, CancellationToken ct)
        => Result.Success(await repository.AddLeadCampaignAsync(cmd.IdContact, cmd.SearchFilters.GetRawText(), cmd.CampaignName, cmd.IdWebsite, ct));
}

public sealed record UpdateListingSearchCampaignCommand(int IdCampaign, JsonElement Request) : IRequest<Result>;

public sealed class UpdateListingSearchCampaignCommandHandler(ICampaignRepository repository)
    : IRequestHandler<UpdateListingSearchCampaignCommand, Result>
{
    public async Task<Result> Handle(UpdateListingSearchCampaignCommand cmd, CancellationToken ct)
    {
        await repository.UpdateListingSearchCampaignAsync(cmd.IdCampaign, cmd.Request.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record UpdateListingSearchStatusCommand(int IdCampaign, int Status) : IRequest<Result>;

public sealed class UpdateListingSearchStatusCommandHandler(ICampaignRepository repository)
    : IRequestHandler<UpdateListingSearchStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateListingSearchStatusCommand cmd, CancellationToken ct)
    {
        await repository.UpdateListingSearchStatusAsync(cmd.IdCampaign, cmd.Status, ct);
        return Result.Success();
    }
}

public sealed record UpdateListingSearchFiltersCommand(int IdCampaign, JsonElement Filters) : IRequest<Result>;

public sealed class UpdateListingSearchFiltersCommandHandler(ICampaignRepository repository)
    : IRequestHandler<UpdateListingSearchFiltersCommand, Result>
{
    public async Task<Result> Handle(UpdateListingSearchFiltersCommand cmd, CancellationToken ct)
    {
        await repository.UpdateListingSearchFiltersAsync(cmd.IdCampaign, cmd.Filters.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record ResetListingSearchCommand(int IdCampaign) : IRequest<Result>;

public sealed class ResetListingSearchCommandHandler(ICampaignRepository repository)
    : IRequestHandler<ResetListingSearchCommand, Result>
{
    public async Task<Result> Handle(ResetListingSearchCommand cmd, CancellationToken ct)
    {
        await repository.ResetListingSearchAsync(cmd.IdCampaign, ct);
        return Result.Success();
    }
}

public sealed record DeleteListingSearchCampaignCommand(int IdCampaign) : IRequest<Result>;

public sealed class DeleteListingSearchCampaignCommandHandler(ICampaignRepository repository)
    : IRequestHandler<DeleteListingSearchCampaignCommand, Result>
{
    public async Task<Result> Handle(DeleteListingSearchCampaignCommand cmd, CancellationToken ct)
    {
        await repository.DeleteListingSearchCampaignAsync(cmd.IdCampaign, ct);
        return Result.Success();
    }
}

// ── Drip campaigns ─────────────────────────────────────────────────────────

public sealed record AddDripCampaignCommand(JsonElement Campaign, int IdWebsite) : IRequest<Result<int>>;

public sealed class AddDripCampaignCommandHandler(ICampaignRepository repository)
    : IRequestHandler<AddDripCampaignCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddDripCampaignCommand cmd, CancellationToken ct)
        => Result.Success(await repository.AddDripCampaignAsync(cmd.Campaign.GetRawText(), cmd.IdWebsite, ct));
}

public sealed record UpdateDripCampaignCommand(int IdCampaign, JsonElement Campaign) : IRequest<Result>;

public sealed class UpdateDripCampaignCommandHandler(ICampaignRepository repository)
    : IRequestHandler<UpdateDripCampaignCommand, Result>
{
    public async Task<Result> Handle(UpdateDripCampaignCommand cmd, CancellationToken ct)
    {
        await repository.UpdateDripCampaignAsync(cmd.IdCampaign, cmd.Campaign.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record AddDripCampaignRecipientsCommand(int IdCampaign, JsonElement Recipients) : IRequest<Result>;

public sealed class AddDripCampaignRecipientsCommandHandler(ICampaignRepository repository)
    : IRequestHandler<AddDripCampaignRecipientsCommand, Result>
{
    public async Task<Result> Handle(AddDripCampaignRecipientsCommand cmd, CancellationToken ct)
    {
        await repository.AddDripCampaignRecipientsAsync(cmd.IdCampaign, cmd.Recipients.GetRawText(), ct);
        return Result.Success();
    }
}

// ── Status updates ─────────────────────────────────────────────────────────

public sealed record UpdateCampaignStatusCommand(int IdCampaign, int Status) : IRequest<Result>;

public sealed class UpdateCampaignStatusCommandHandler(ICampaignRepository repository)
    : IRequestHandler<UpdateCampaignStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateCampaignStatusCommand cmd, CancellationToken ct)
    {
        await repository.UpdateCampaignStatusAsync(cmd.IdCampaign, cmd.Status, ct);
        return Result.Success();
    }
}

public sealed record UpdateCampaignScheduledTimeCommand(int IdCampaign, DateTimeOffset ScheduledDateTime) : IRequest<Result>;

public sealed class UpdateCampaignScheduledTimeCommandHandler(ICampaignRepository repository)
    : IRequestHandler<UpdateCampaignScheduledTimeCommand, Result>
{
    public async Task<Result> Handle(UpdateCampaignScheduledTimeCommand cmd, CancellationToken ct)
    {
        await repository.UpdateCampaignScheduledTimeAsync(cmd.IdCampaign, cmd.ScheduledDateTime, ct);
        return Result.Success();
    }
}

public sealed record UpdateDripEmailStatusCommand(int IdCampaign, int Status) : IRequest<Result>;

public sealed class UpdateDripEmailStatusCommandHandler(ICampaignRepository repository)
    : IRequestHandler<UpdateDripEmailStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateDripEmailStatusCommand cmd, CancellationToken ct)
    {
        await repository.UpdateDripEmailStatusAsync(cmd.IdCampaign, cmd.Status, ct);
        return Result.Success();
    }
}
