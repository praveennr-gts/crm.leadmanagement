using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Listings;

// ── Lookup ─────────────────────────────────────────────────────────────────

public sealed record EnhanceListingCommand(int IdListing, int IdWebsite) : IRequest<Result>;

internal sealed class EnhanceListingHandler(IListingRepository repo) : IRequestHandler<EnhanceListingCommand, Result>
{
    public async Task<Result> Handle(EnhanceListingCommand req, CancellationToken ct)
    {
        await repo.EnhanceListingAsync(req.IdListing, req.IdWebsite, ct);
        return Result.Success();
    }
}

// ── Notes ──────────────────────────────────────────────────────────────────

public sealed record AddListingNoteCommand(int IdListing, string Note, int IdAppUser) : IRequest<Result<int>>;

internal sealed class AddListingNoteHandler(IListingRepository repo) : IRequestHandler<AddListingNoteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddListingNoteCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddNoteAsync(req.IdListing, req.Note, req.IdAppUser, ct));
}

public sealed record UpdateListingNoteCommand(int IdNote, string Note) : IRequest<Result>;

internal sealed class UpdateListingNoteHandler(IListingRepository repo) : IRequestHandler<UpdateListingNoteCommand, Result>
{
    public async Task<Result> Handle(UpdateListingNoteCommand req, CancellationToken ct)
    {
        await repo.UpdateNoteAsync(req.IdNote, req.Note, ct);
        return Result.Success();
    }
}

public sealed record DeleteListingNoteCommand(int IdNote) : IRequest<Result>;

internal sealed class DeleteListingNoteHandler(IListingRepository repo) : IRequestHandler<DeleteListingNoteCommand, Result>
{
    public async Task<Result> Handle(DeleteListingNoteCommand req, CancellationToken ct)
    {
        await repo.DeleteNoteAsync(req.IdNote, ct);
        return Result.Success();
    }
}

// ── Expenses ───────────────────────────────────────────────────────────────

public sealed record AddListingExpenseCommand(int IdListing, int IdCategory, string Description, decimal Amount, DateOnly Date) : IRequest<Result<int>>;

internal sealed class AddListingExpenseHandler(IListingRepository repo) : IRequestHandler<AddListingExpenseCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddListingExpenseCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddExpenseAsync(req.IdListing, req.IdCategory, req.Description, req.Amount, req.Date, ct));
}

public sealed record DeleteListingExpenseCommand(int IdExpense) : IRequest<Result>;

internal sealed class DeleteListingExpenseHandler(IListingRepository repo) : IRequestHandler<DeleteListingExpenseCommand, Result>
{
    public async Task<Result> Handle(DeleteListingExpenseCommand req, CancellationToken ct)
    {
        await repo.DeleteExpenseAsync(req.IdExpense, ct);
        return Result.Success();
    }
}

// ── Showings ───────────────────────────────────────────────────────────────

public sealed record AddShowingCommand(int IdListing, int? IdContact, string? ContactName, string? ContactEmail, string? ContactPhone, DateTimeOffset ShowingTime, string? Notes, int IdAppUser) : IRequest<Result<int>>;

internal sealed class AddShowingHandler(IListingRepository repo) : IRequestHandler<AddShowingCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddShowingCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddShowingAsync(req.IdListing, req.IdContact, req.ContactName, req.ContactEmail, req.ContactPhone, req.ShowingTime, req.Notes, req.IdAppUser, ct));
}

public sealed record UpdateShowingCommand(int IdShowing, int? IdContact, string? ContactName, string? ContactEmail, string? ContactPhone, DateTimeOffset ShowingTime, string? Notes) : IRequest<Result>;

internal sealed class UpdateShowingHandler(IListingRepository repo) : IRequestHandler<UpdateShowingCommand, Result>
{
    public async Task<Result> Handle(UpdateShowingCommand req, CancellationToken ct)
    {
        await repo.UpdateShowingAsync(req.IdShowing, req.IdContact, req.ContactName, req.ContactEmail, req.ContactPhone, req.ShowingTime, req.Notes, ct);
        return Result.Success();
    }
}

public sealed record DeleteShowingCommand(int IdShowing) : IRequest<Result>;

internal sealed class DeleteShowingHandler(IListingRepository repo) : IRequestHandler<DeleteShowingCommand, Result>
{
    public async Task<Result> Handle(DeleteShowingCommand req, CancellationToken ct)
    {
        await repo.DeleteShowingAsync(req.IdShowing, ct);
        return Result.Success();
    }
}

public sealed record AppendRecordLookupCommand(int IdShowing, JsonElement RecordLookup) : IRequest<Result>;

internal sealed class AppendRecordLookupHandler(IListingRepository repo) : IRequestHandler<AppendRecordLookupCommand, Result>
{
    public async Task<Result> Handle(AppendRecordLookupCommand req, CancellationToken ct)
    {
        await repo.AppendRecordLookupAsync(req.IdShowing, req.RecordLookup.GetRawText(), ct);
        return Result.Success();
    }
}

// ── Instructions ───────────────────────────────────────────────────────────

public sealed record UpdateListingInstructionsCommand(int IdListing, JsonElement Instructions) : IRequest<Result>;

internal sealed class UpdateListingInstructionsHandler(IListingRepository repo) : IRequestHandler<UpdateListingInstructionsCommand, Result>
{
    public async Task<Result> Handle(UpdateListingInstructionsCommand req, CancellationToken ct)
    {
        await repo.UpdateInstructionsAsync(req.IdListing, req.Instructions.GetRawText(), ct);
        return Result.Success();
    }
}

// ── Pocket listings ────────────────────────────────────────────────────────

public sealed record AddPocketListingCommand(JsonElement PocketListing, int IdWebsite) : IRequest<Result<int>>;

internal sealed class AddPocketListingHandler(IListingRepository repo) : IRequestHandler<AddPocketListingCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddPocketListingCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddPocketListingAsync(req.PocketListing.GetRawText(), req.IdWebsite, ct));
}

public sealed record UpdatePocketListingCommand(int IdListing, JsonElement PocketListing) : IRequest<Result>;

internal sealed class UpdatePocketListingHandler(IListingRepository repo) : IRequestHandler<UpdatePocketListingCommand, Result>
{
    public async Task<Result> Handle(UpdatePocketListingCommand req, CancellationToken ct)
    {
        await repo.UpdatePocketListingAsync(req.IdListing, req.PocketListing.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record DeletePocketListingCommand(int IdListing) : IRequest<Result>;

internal sealed class DeletePocketListingHandler(IListingRepository repo) : IRequestHandler<DeletePocketListingCommand, Result>
{
    public async Task<Result> Handle(DeletePocketListingCommand req, CancellationToken ct)
    {
        await repo.DeletePocketListingAsync(req.IdListing, ct);
        return Result.Success();
    }
}

// ── Cross-marketing ────────────────────────────────────────────────────────

public sealed record ToggleCrossMarketingCommand(int IdListing, int IdWebsite) : IRequest<Result>;

internal sealed class ToggleCrossMarketingHandler(IListingRepository repo) : IRequestHandler<ToggleCrossMarketingCommand, Result>
{
    public async Task<Result> Handle(ToggleCrossMarketingCommand req, CancellationToken ct)
    {
        await repo.ToggleCrossMarketingAsync(req.IdListing, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record UpdateCrossMarketingEBlastDateCommand(int IdListing, DateOnly EBlastDate) : IRequest<Result>;

internal sealed class UpdateCrossMarketingEBlastDateHandler(IListingRepository repo) : IRequestHandler<UpdateCrossMarketingEBlastDateCommand, Result>
{
    public async Task<Result> Handle(UpdateCrossMarketingEBlastDateCommand req, CancellationToken ct)
    {
        await repo.UpdateCrossMarketingEBlastDateAsync(req.IdListing, req.EBlastDate, ct);
        return Result.Success();
    }
}

// ── Daily quick look ───────────────────────────────────────────────────────

public sealed record ToggleDailyQuickLookCommand(int IdListing, int IdWebsite) : IRequest<Result>;

internal sealed class ToggleDailyQuickLookHandler(IListingRepository repo) : IRequestHandler<ToggleDailyQuickLookCommand, Result>
{
    public async Task<Result> Handle(ToggleDailyQuickLookCommand req, CancellationToken ct)
    {
        await repo.ToggleDailyQuickLookAsync(req.IdListing, req.IdWebsite, ct);
        return Result.Success();
    }
}

// ── Marketing packages ─────────────────────────────────────────────────────

public sealed record RequestMarketingPackageCommand(int IdListing, JsonElement MarketingRequest, int IdAppUser) : IRequest<Result<int>>;

internal sealed class RequestMarketingPackageHandler(IListingRepository repo) : IRequestHandler<RequestMarketingPackageCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RequestMarketingPackageCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.RequestMarketingPackageAsync(req.IdListing, req.MarketingRequest.GetRawText(), req.IdAppUser, ct));
}

// ── Property websites ──────────────────────────────────────────────────────

public sealed record CreatePropertyWebsiteRequestCommand(int IdListing, JsonElement Request, int IdWebsite) : IRequest<Result<int>>;

internal sealed class CreatePropertyWebsiteRequestHandler(IListingRepository repo) : IRequestHandler<CreatePropertyWebsiteRequestCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreatePropertyWebsiteRequestCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.CreatePropertyWebsiteAsync(req.IdListing, req.Request.GetRawText(), req.IdWebsite, ct));
}

public sealed record ExtendPropertyWebsiteCommand(int IdListing) : IRequest<Result>;

internal sealed class ExtendPropertyWebsiteHandler(IListingRepository repo) : IRequestHandler<ExtendPropertyWebsiteCommand, Result>
{
    public async Task<Result> Handle(ExtendPropertyWebsiteCommand req, CancellationToken ct)
    {
        await repo.ExtendPropertyWebsiteAsync(req.IdListing, ct);
        return Result.Success();
    }
}

// ── Coming soon ────────────────────────────────────────────────────────────

public sealed record CreateComingSoonPropertyWebsiteRequestCommand(int IdListing, JsonElement Request, int IdWebsite) : IRequest<Result<int>>;

internal sealed class CreateComingSoonPropertyWebsiteRequestHandler(IListingRepository repo) : IRequestHandler<CreateComingSoonPropertyWebsiteRequestCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateComingSoonPropertyWebsiteRequestCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.CreateComingSoonPropertyWebsiteAsync(req.IdListing, req.Request.GetRawText(), req.IdWebsite, ct));
}

public sealed record MatchActiveListingCommand(int IdListing, JsonElement MatchRequest) : IRequest<Result>;

internal sealed class MatchActiveListingHandler(IListingRepository repo) : IRequestHandler<MatchActiveListingCommand, Result>
{
    public async Task<Result> Handle(MatchActiveListingCommand req, CancellationToken ct)
    {
        await repo.MatchActiveListingAsync(req.IdListing, req.MatchRequest.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record DeactivateComingSoonCommand(int IdListing) : IRequest<Result>;

internal sealed class DeactivateComingSoonHandler(IListingRepository repo) : IRequestHandler<DeactivateComingSoonCommand, Result>
{
    public async Task<Result> Handle(DeactivateComingSoonCommand req, CancellationToken ct)
    {
        await repo.DeactivateComingSoonAsync(req.IdListing, ct);
        return Result.Success();
    }
}

// ── Enter-listing wizard ───────────────────────────────────────────────────

public sealed record SaveEnterListingCommand(JsonElement EnterListing, int IdWebsite, int IdAppUser) : IRequest<Result<int>>;

internal sealed class SaveEnterListingHandler(IListingRepository repo) : IRequestHandler<SaveEnterListingCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SaveEnterListingCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.SaveEnterListingAsync(req.EnterListing.GetRawText(), req.IdWebsite, req.IdAppUser, ct));
}

public sealed record DeleteInactiveListingCommand(int IdListing) : IRequest<Result>;

internal sealed class DeleteInactiveListingHandler(IListingRepository repo) : IRequestHandler<DeleteInactiveListingCommand, Result>
{
    public async Task<Result> Handle(DeleteInactiveListingCommand req, CancellationToken ct)
    {
        await repo.DeleteInactiveListingAsync(req.IdListing, ct);
        return Result.Success();
    }
}

// ── Draft wizard steps ─────────────────────────────────────────────────────

public sealed record StartListingDraftCommand(string StreetAddress, string? MlsNumber, int IdWebsite, int IdAppUser) : IRequest<Result<int>>;

internal sealed class StartListingDraftHandler(IListingRepository repo) : IRequestHandler<StartListingDraftCommand, Result<int>>
{
    public async Task<Result<int>> Handle(StartListingDraftCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.StartDraftAsync(req.StreetAddress, req.MlsNumber, req.IdWebsite, req.IdAppUser, ct));
}

public sealed record SaveListingAddressCommand(int IdListing, JsonElement Address) : IRequest<Result>;

internal sealed class SaveListingAddressHandler(IListingRepository repo) : IRequestHandler<SaveListingAddressCommand, Result>
{
    public async Task<Result> Handle(SaveListingAddressCommand req, CancellationToken ct)
    {
        await repo.SaveAddressAsync(req.IdListing, req.Address.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record SaveListingDetailsCommand(int IdListing, JsonElement Details) : IRequest<Result>;

internal sealed class SaveListingDetailsHandler(IListingRepository repo) : IRequestHandler<SaveListingDetailsCommand, Result>
{
    public async Task<Result> Handle(SaveListingDetailsCommand req, CancellationToken ct)
    {
        await repo.SaveDetailsAsync(req.IdListing, req.Details.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record SaveListingPricingCommand(int IdListing, JsonElement Pricing) : IRequest<Result>;

internal sealed class SaveListingPricingHandler(IListingRepository repo) : IRequestHandler<SaveListingPricingCommand, Result>
{
    public async Task<Result> Handle(SaveListingPricingCommand req, CancellationToken ct)
    {
        await repo.SavePricingAsync(req.IdListing, req.Pricing.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record SaveListingMediaCommand(int IdListing, JsonElement Media) : IRequest<Result>;

internal sealed class SaveListingMediaHandler(IListingRepository repo) : IRequestHandler<SaveListingMediaCommand, Result>
{
    public async Task<Result> Handle(SaveListingMediaCommand req, CancellationToken ct)
    {
        await repo.SaveMediaAsync(req.IdListing, req.Media.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record SubmitListingCommand(int IdListing, int IdAppUser) : IRequest<Result<int>>;

internal sealed class SubmitListingHandler(IListingRepository repo) : IRequestHandler<SubmitListingCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SubmitListingCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.SubmitListingAsync(req.IdListing, req.IdAppUser, ct));
}
