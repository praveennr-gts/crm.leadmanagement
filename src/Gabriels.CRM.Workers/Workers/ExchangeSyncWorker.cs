using Gabriels.CRM.Domain.Entities.Sync;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace Gabriels.CRM.Workers.Workers;

/// <summary>
/// Replaces Gabriels.CRM.ExchangeWebServicesSync (Console App + EWS SDK v2.2).
///
/// EWS deprecated by Microsoft — replaced with Microsoft Graph SDK 5.x.
/// Auth model: app-only (ClientSecretCredential) with application permissions
/// Mail.ReadWrite, Calendars.ReadWrite, Contacts.ReadWrite — no per-user token refresh needed.
///
/// Sync types preserved from legacy (SyncType enum values maintained):
///   Calendar    = 10  → bidirectional (Exchange⟷CRM)
///   Contacts    = 20  → bidirectional
///   SentMail    = 30  → inbound only (Exchange→CRM activity log)
///   InboxMail   = 40  → inbound only
///
/// Delta sync: Graph @odata.deltaLink stored per (user, provider, syncType) in SyncTokens table.
/// </summary>
public sealed class ExchangeSyncWorker(
    GraphServiceClient graphClient,
    IServiceScopeFactory scopeFactory,
    IOptions<MicrosoftGraphOptions> graphOpts,
    ILogger<ExchangeSyncWorker> logger) : BackgroundService
{
    private static class SyncProviderType { public const int Office365 = 1; }
    private static class SyncType { public const int Calendar = 10; public const int Contacts = 20; public const int SentMail = 30; public const int Inbox = 40; }

    private readonly MicrosoftGraphOptions _opts = graphOpts.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("ExchangeSyncWorker starting — interval: {Interval}s", _opts.SyncIntervalSeconds);

        var timer = new PeriodicTimer(TimeSpan.FromSeconds(_opts.SyncIntervalSeconds));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunSyncCycleAsync(stoppingToken);
        }
    }

    private async Task RunSyncCycleAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var syncRepo = scope.ServiceProvider.GetRequiredService<ISyncRepository>();

        IReadOnlyList<SyncAppUser> users;
        try
        {
            users = await syncRepo.GetExchangeSyncUsersAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve Exchange sync users");
            return;
        }

        if (users.Count == 0) return;
        logger.LogInformation("Exchange sync: {Count} users to process", users.Count);

        await Parallel.ForEachAsync(users, new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = 4 },
            async (user, userCt) => await SyncUserAsync(user, userCt));
    }

    private async Task SyncUserAsync(SyncAppUser user, CancellationToken ct)
    {
        // All 4 sync types run concurrently per user — same as legacy approach
        // CancellationToken is forwarded via closure capture inside each lambda.
        await Task.WhenAll(
            RunWithErrorLogging(user, SyncType.Calendar, () => SyncCalendarAsync(user, ct)),
            RunWithErrorLogging(user, SyncType.Contacts, () => SyncContactsAsync(user, ct)),
            RunWithErrorLogging(user, SyncType.SentMail,  () => SyncMailAsync(user, "SentItems", SyncType.SentMail, ct)),
            RunWithErrorLogging(user, SyncType.Inbox,     () => SyncMailAsync(user, "Inbox",     SyncType.Inbox,    ct)));
    }

    // ── Calendar ─────────────────────────────────────────────────────────────

    private async Task SyncCalendarAsync(SyncAppUser user, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var syncRepo      = scope.ServiceProvider.GetRequiredService<ISyncRepository>();
        var tokenRepo     = scope.ServiceProvider.GetRequiredService<ISyncTokenRepository>();

        // 1. Inbound: Exchange → CRM (delta)
        var deltaLink = await tokenRepo.GetTokenAsync(user.IdAppUser, SyncProviderType.Office365, SyncType.Calendar, ct);

        var processed = 0;
        string? newDeltaLink = null;

        try
        {
            var page = deltaLink is null
                ? await graphClient.Users[user.Email].Events.Delta.GetAsDeltaGetResponseAsync(cancellationToken: ct)
                : await graphClient.Users[user.Email].Events.Delta.WithUrl(deltaLink).GetAsDeltaGetResponseAsync(cancellationToken: ct);

            while (page?.Value is not null)
            {
                foreach (var evt in page.Value)
                {
                    await ProcessInboundCalendarEventAsync(evt, user, syncRepo, ct);
                    processed++;
                }

                if (page.OdataNextLink is not null)
                    page = await graphClient.Users[user.Email].Events.Delta.WithUrl(page.OdataNextLink).GetAsDeltaGetResponseAsync(cancellationToken: ct);
                else
                {
                    newDeltaLink = page.OdataDeltaLink;
                    break;
                }
            }

            if (newDeltaLink is not null)
                await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Office365, SyncType.Calendar, newDeltaLink, ct);

            logger.LogDebug("Exchange calendar inbound: user={User} processed={Count}", user.Email, processed);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exchange calendar inbound failed for {User}", user.Email);
            await syncRepo.LogSyncFailureAsync(SyncType.Calendar, user.AuthenticationToken, ex.Message, SyncProviderType.Office365, ct);
            return;
        }

        // 2. Outbound: CRM → Exchange
        await SyncOutboundCalendarAsync(user, syncRepo, ct);
    }

    private async Task ProcessInboundCalendarEventAsync(Event evt, SyncAppUser user, ISyncRepository syncRepo, CancellationToken ct)
    {
        if (evt.Id is null) return;

        // Graph delta signals removal via "@removed" in AdditionalData
        if (evt.AdditionalData?.ContainsKey("@removed") == true)
        {
            // Mark deleted by external sync ID — find the CRM event and set IdEventStatus = -10
            await syncRepo.UpdateCalendarEventFromSyncAsync(
                0, evt.Id, idEventStatus: -10,
                title: string.Empty, description: null, isPrivate: false,
                startDate: DateTime.UtcNow, endDate: DateTime.UtcNow, isAllDay: false,
                dateModified: DateTime.UtcNow, idAppUserContext: user.IdAppUserContext,
                syncProviderType: SyncProviderType.Office365, ct: ct);
            return;
        }

        if (evt.Subject is null) return;

        var start = ParseGraphDateTime(evt.Start) ?? DateTime.UtcNow;
        var end   = ParseGraphDateTime(evt.End)   ?? start.AddHours(1);

        // Upsert: SP handles INSERT vs UPDATE based on ExternalSyncId
        await syncRepo.CreateCalendarEventFromSyncAsync(
            idAppUserContext : user.IdAppUserContext,
            idAccountGroup   : user.IdAccountGroup,
            idAccount        : user.IdAccount,
            idAgent          : user.IdAgent,
            title            : evt.Subject,
            description      : evt.Body?.Content,
            isPrivate        : evt.Sensitivity == Sensitivity.Private,
            startDate        : start,
            endDate          : end,
            isAllDay         : evt.IsAllDay ?? false,
            externalSyncId   : evt.Id,
            dateModified     : evt.LastModifiedDateTime?.UtcDateTime ?? DateTime.UtcNow,
            syncProviderType : SyncProviderType.Office365,
            ct               : ct);
    }

    private async Task SyncOutboundCalendarAsync(SyncAppUser user, ISyncRepository syncRepo, CancellationToken ct)
    {
        var events = await syncRepo.GetCalendarEventsForOutboundSyncAsync(user.AuthenticationToken, SyncProviderType.Office365, ct);
        if (events.Count == 0) return;

        foreach (var crmEvent in events)
        {
            try
            {
                if (crmEvent.IdEventStatus < 0)
                {
                    // Deleted in CRM → delete from Exchange
                    if (!string.IsNullOrEmpty(crmEvent.ExternalSyncId))
                        await graphClient.Users[user.Email].Events[crmEvent.ExternalSyncId].DeleteAsync(cancellationToken: ct);
                }
                else if (string.IsNullOrEmpty(crmEvent.ExternalSyncId))
                {
                    // New in CRM → create in Exchange, link back
                    var created = await graphClient.Users[user.Email].Events.PostAsync(MapCrmEventToGraph(crmEvent), cancellationToken: ct);
                    if (created?.Id is not null)
                        await syncRepo.UpdateCalendarExternalSyncIdAsync(crmEvent.IdCalendarEvent, created.Id, user.AuthenticationToken, SyncProviderType.Office365, ct);
                }
                else
                {
                    // Updated in CRM → patch Exchange event
                    await graphClient.Users[user.Email].Events[crmEvent.ExternalSyncId].PatchAsync(MapCrmEventToGraph(crmEvent), cancellationToken: ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Outbound calendar push failed for CRM event {Id} user {User}", crmEvent.IdCalendarEvent, user.Email);
            }
        }
    }

    // ── Contacts ─────────────────────────────────────────────────────────────

    private async Task SyncContactsAsync(SyncAppUser user, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var syncRepo  = scope.ServiceProvider.GetRequiredService<ISyncRepository>();
        var tokenRepo = scope.ServiceProvider.GetRequiredService<ISyncTokenRepository>();

        // 1. Inbound: Exchange → CRM
        var deltaLink = await tokenRepo.GetTokenAsync(user.IdAppUser, SyncProviderType.Office365, SyncType.Contacts, ct);
        var processed = 0;
        string? newDeltaLink = null;

        try
        {
            var page = deltaLink is null
                ? await graphClient.Users[user.Email].Contacts.Delta.GetAsDeltaGetResponseAsync(cancellationToken: ct)
                : await graphClient.Users[user.Email].Contacts.Delta.WithUrl(deltaLink).GetAsDeltaGetResponseAsync(cancellationToken: ct);

            while (page?.Value is not null)
            {
                foreach (var contact in page.Value)
                {
                    await ProcessInboundContactAsync(contact, user, syncRepo, ct);
                    processed++;
                }

                if (page.OdataNextLink is not null)
                    page = await graphClient.Users[user.Email].Contacts.Delta.WithUrl(page.OdataNextLink).GetAsDeltaGetResponseAsync(cancellationToken: ct);
                else
                {
                    newDeltaLink = page.OdataDeltaLink;
                    break;
                }
            }

            if (newDeltaLink is not null)
                await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Office365, SyncType.Contacts, newDeltaLink, ct);

            logger.LogDebug("Exchange contacts inbound: user={User} processed={Count}", user.Email, processed);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exchange contacts inbound failed for {User}", user.Email);
            await syncRepo.LogSyncFailureAsync(SyncType.Contacts, user.AuthenticationToken, ex.Message, SyncProviderType.Office365, ct);
            return;
        }

        // 2. Outbound: deleted CRM contacts → remove from Exchange
        var deletedContacts = await syncRepo.GetDeletedContactsForOutboundSyncAsync(user.IdAppUserContext, SyncProviderType.Office365, ct);
        foreach (var c in deletedContacts.Where(c => !string.IsNullOrEmpty(c.ExternalSyncId)))
        {
            try
            {
                await graphClient.Users[user.Email].Contacts[c.ExternalSyncId].DeleteAsync(cancellationToken: ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Outbound contact delete failed for contact {Id} user {User}", c.IdContact, user.Email);
            }
        }
    }

    private async Task ProcessInboundContactAsync(Contact graphContact, SyncAppUser user, ISyncRepository syncRepo, CancellationToken ct)
    {
        if (graphContact.Id is null) return;

        if (graphContact.AdditionalData?.ContainsKey("@removed") == true)
        {
            await syncRepo.DeleteContactFromSyncAsync(user.IdAppUserContext, 0, DateTime.UtcNow, SyncProviderType.Office365, ct);
            return;
        }

        var name  = $"{graphContact.GivenName} {graphContact.Surname}".Trim();
        var email = graphContact.EmailAddresses?.FirstOrDefault(e => !string.IsNullOrEmpty(e.Address))?.Address;
        var phone = graphContact.BusinessPhones?.FirstOrDefault()
                 ?? graphContact.HomePhones?.FirstOrDefault()
                 ?? graphContact.MobilePhone;

        // Upsert: SP determines INSERT vs UPDATE from ExternalSyncId
        await syncRepo.CreateContactFromSyncAsync(
            idAppUser        : user.IdAppUser,
            name             : name,
            email            : email,
            phone            : phone,
            externalSyncId   : graphContact.Id,
            dateModified     : graphContact.LastModifiedDateTime?.UtcDateTime ?? DateTime.UtcNow,
            syncProviderType : SyncProviderType.Office365,
            ct               : ct);
    }

    // ── Mail ──────────────────────────────────────────────────────────────────

    private async Task SyncMailAsync(SyncAppUser user, string folderName, int syncType, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var syncRepo  = scope.ServiceProvider.GetRequiredService<ISyncRepository>();
        var tokenRepo = scope.ServiceProvider.GetRequiredService<ISyncTokenRepository>();

        var deltaLink = await tokenRepo.GetTokenAsync(user.IdAppUser, SyncProviderType.Office365, syncType, ct);
        var isSentFolder = syncType == SyncType.SentMail;
        var processed = 0;
        string? newDeltaLink = null;

        try
        {
            var page = deltaLink is null
                ? await graphClient.Users[user.Email].MailFolders[folderName].Messages.Delta.GetAsDeltaGetResponseAsync(
                    r => { r.QueryParameters.Select = ["id", "subject", "from", "toRecipients", "receivedDateTime", "bodyPreview", "body", "isRead"]; },
                    ct)
                : await graphClient.Users[user.Email].MailFolders[folderName].Messages.Delta.WithUrl(deltaLink).GetAsDeltaGetResponseAsync(cancellationToken: ct);

            while (page?.Value is not null)
            {
                foreach (var message in page.Value)
                {
                    await ProcessInboundMailMessageAsync(message, user, syncRepo, isSentFolder, ct);
                    processed++;
                }

                if (page.OdataNextLink is not null)
                    page = await graphClient.Users[user.Email].MailFolders[folderName].Messages.Delta.WithUrl(page.OdataNextLink).GetAsDeltaGetResponseAsync(cancellationToken: ct);
                else
                {
                    newDeltaLink = page.OdataDeltaLink;
                    break;
                }
            }

            if (newDeltaLink is not null)
                await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Office365, syncType, newDeltaLink, ct);

            logger.LogDebug("Exchange mail [{Folder}] inbound: user={User} processed={Count}", folderName, user.Email, processed);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exchange mail [{Folder}] inbound failed for {User}", folderName, user.Email);
            await syncRepo.LogSyncFailureAsync(syncType, user.AuthenticationToken, ex.Message, SyncProviderType.Office365, ct);
        }
    }

    private async Task ProcessInboundMailMessageAsync(Message message, SyncAppUser user, ISyncRepository syncRepo, bool isSent, CancellationToken ct)
    {
        if (message.AdditionalData?.ContainsKey("@removed") == true) return;

        // Determine the counterpart address (who we're logging the activity against)
        string? contactEmail = isSent
            ? message.ToRecipients?.FirstOrDefault()?.EmailAddress?.Address
            : message.From?.EmailAddress?.Address;

        if (string.IsNullOrEmpty(contactEmail)) return;

        // Replicate legacy LogMailMessage format: <h6>subject</h6>body
        var body    = message.Body?.Content ?? message.BodyPreview ?? string.Empty;
        var subject = message.Subject ?? string.Empty;
        var formatted = $"<h6>{subject}</h6>{body}";

        await syncRepo.LogMailMessageAsync(
            idAppUserContext        : user.IdAppUserContext,
            contactEmail            : contactEmail,
            message                 : formatted,
            emailSent               : isSent,
            exchangeAutoSyncEnabled : user.ExchangeAutoSyncEnabled,
            ct                      : ct);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private async Task RunWithErrorLogging(SyncAppUser user, int syncType, Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exchange sync type {SyncType} failed for user {User}", syncType, user.Email);
        }
    }

    private static DateTime? ParseGraphDateTime(DateTimeTimeZone? dt) =>
        dt?.DateTime is not null ? DateTime.Parse(dt.DateTime, null, System.Globalization.DateTimeStyles.RoundtripKind) : null;

    private static Event MapCrmEventToGraph(SyncCalendarEvent crmEvent) => new()
    {
        Subject     = crmEvent.Title,
        Body        = new ItemBody { ContentType = BodyType.Html, Content = crmEvent.Description ?? string.Empty },
        Start       = new DateTimeTimeZone { DateTime = crmEvent.StartDate.ToString("o"), TimeZone = "UTC" },
        End         = new DateTimeTimeZone { DateTime = crmEvent.EndDate.ToString("o"),   TimeZone = "UTC" },
        IsAllDay    = crmEvent.IsAllDay,
        Sensitivity = crmEvent.IsPrivate ? Sensitivity.Private : Sensitivity.Normal
    };
}
