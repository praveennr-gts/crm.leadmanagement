using Gabriels.CRM.Domain.Entities.Sync;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using CalendarEvent = Google.Apis.Calendar.v3.Data.Event;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.PeopleService.v1;
using Google.Apis.PeopleService.v1.Data;
using Google.Apis.Services;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Workers.Workers;

/// <summary>
/// Replaces H:\CRM\GoogleSync (Node.js microservice, googleapis v39 + abandoned google-calendar library).
///
/// Sync types â€” bidirectional (CRM â†” Google) matching Node.js behaviour exactly:
///   Calendar  = 10 â€” CRM calendar events â†” dedicated "CRM" Google Calendar per agent
///   Contacts  = 20 â€” CRM contacts â†” "CRM Contacts" Google contact group per agent
///   SentMail  = 30 â€” Gmail SENT folder â†’ CRM contact activity log (inbound only)
///                    Note: Node.js only logs SENT (agentâ†’contact), NOT inbox.
///
/// Initial setup: agents need a dedicated Google Calendar and contact group created once
/// (Node.js ran separate CreateCalendars / CreateContactGroups jobs for this).
/// Setup is now integrated into the sync cycle â€” handled before first sync per user.
///
/// Incremental sync tokens stored in SyncTokens table (Option B) â€” replaces per-column
/// approach in Node.js (GoogleSyncCalendarLastModifiedToken, etc. on AppUser table).
/// </summary>
public sealed class GoogleSyncWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<GoogleOptions> googleOpts,
    ILogger<GoogleSyncWorker> logger) : BackgroundService
{
    private static class SyncProviderType { public const int Google = 2; }
    private static class SyncType { public const int Calendar = 10; public const int Contacts = 20; public const int SentMail = 30; }

    private const string CrmCalendarName     = "CRM";
    private const string CrmContactGroupName = "CRM Contacts";

    private readonly GoogleOptions _opts = googleOpts.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("GoogleSyncWorker starting â€” interval: {Interval}s", _opts.SyncIntervalSeconds);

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

        // â”€â”€ Phase 1: one-time setup for new users â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        // Mirrors Node.js CreateCalendars + CreateContactGroups scheduled jobs
        await RunSetupPhaseAsync(syncRepo, ct);

        // â”€â”€ Phase 2: incremental sync for enabled users â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        IReadOnlyList<SyncAppUser> users;
        try
        {
            users = await syncRepo.GetGoogleSyncUsersAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve Google sync users");
            return;
        }

        if (users.Count == 0) return;
        logger.LogInformation("Google sync: {Count} users to process", users.Count);

        await Parallel.ForEachAsync(users,
            new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = 5 },
            async (user, userCt) =>
            {
                if (string.IsNullOrEmpty(user.GoogleSyncRefreshToken)) return;
                try
                {
                    var credential = BuildCredential(user);
                    await credential.RefreshTokenAsync(userCt);
                    await PersistRefreshedTokenAsync(user, credential, syncRepo, userCt);

                    var init = new BaseClientService.Initializer
                    {
                        HttpClientInitializer = credential,
                        ApplicationName       = "Gabriels CRM"
                    };
                    await SyncUserAsync(user, init, userCt);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Google sync failed for {User}", user.Email);
                }
            });
    }

    // â”€â”€ Setup phase â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    /// <summary>
    /// Handles initial Google resource creation for new users.
    /// Runs before each sync cycle; typically a no-op once users are set up.
    /// </summary>
    private async Task RunSetupPhaseAsync(ISyncRepository syncRepo, CancellationToken ct)
    {
        // Calendar setup
        IReadOnlyList<SyncAppUser> calendarUsers;
        try { calendarUsers = await syncRepo.GetUsersNeedingGoogleCalendarSetupAsync(ct); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve users needing Google calendar setup");
            return;
        }

        foreach (var user in calendarUsers)
        {
            if (string.IsNullOrEmpty(user.GoogleSyncRefreshToken)) continue;
            try
            {
                var credential = BuildCredential(user);
                await credential.RefreshTokenAsync(ct);
                var calService = new CalendarService(new BaseClientService.Initializer { HttpClientInitializer = credential, ApplicationName = "Gabriels CRM" });

                var created = await calService.Calendars.Insert(new Calendar { Summary = CrmCalendarName }).ExecuteAsync(ct);
                await syncRepo.UpdateGoogleSyncSetupAsync(user.IdAppUser, created.Id, null, ct);
                logger.LogInformation("Created CRM calendar for {User}: {CalendarId}", user.Email, created.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Calendar setup failed for {User}", user.Email);
            }
        }

        // Contact group setup
        IReadOnlyList<SyncAppUser> contactUsers;
        try { contactUsers = await syncRepo.GetUsersNeedingGoogleContactGroupSetupAsync(ct); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve users needing Google contact group setup");
            return;
        }

        foreach (var user in contactUsers)
        {
            if (string.IsNullOrEmpty(user.GoogleSyncRefreshToken)) continue;
            try
            {
                var credential = BuildCredential(user);
                await credential.RefreshTokenAsync(ct);
                var peopleService = new PeopleServiceService(new BaseClientService.Initializer { HttpClientInitializer = credential, ApplicationName = "Gabriels CRM" });

                var group = await peopleService.ContactGroups.Create(
                    new CreateContactGroupRequest { ContactGroup = new ContactGroup { Name = CrmContactGroupName } }).ExecuteAsync(ct);
                await syncRepo.UpdateGoogleSyncSetupAsync(user.IdAppUser, null, group.ResourceName, ct);
                logger.LogInformation("Created CRM contact group for {User}: {ResourceName}", user.Email, group.ResourceName);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Contact group setup failed for {User}", user.Email);
            }
        }
    }

    // â”€â”€ Per-user sync â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    private async Task SyncUserAsync(SyncAppUser user, BaseClientService.Initializer init, CancellationToken ct)
    {
        // Skip users whose setup is incomplete â€” setup phase will fix them next cycle
        if (string.IsNullOrEmpty(user.GoogleSyncIdCalendar) || string.IsNullOrEmpty(user.GoogleSyncIdContactFolder))
        {
            logger.LogDebug("Google sync skipped for {User} â€” calendar/contact group not yet set up", user.Email);
            return;
        }

        await Task.WhenAll(
            RunWithErrorLogging(user, SyncType.Calendar, () => SyncCalendarAsync(user, init, ct), ct),
            RunWithErrorLogging(user, SyncType.Contacts, () => SyncContactsAsync(user, init, ct), ct),
            RunWithErrorLogging(user, SyncType.SentMail,  () => SyncGmailSentAsync(user, init, ct), ct));
    }

    // â”€â”€ Calendar â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    private async Task SyncCalendarAsync(SyncAppUser user, BaseClientService.Initializer init, CancellationToken ct)
    {
        using var scope     = scopeFactory.CreateScope();
        var syncRepo        = scope.ServiceProvider.GetRequiredService<ISyncRepository>();
        var tokenRepo       = scope.ServiceProvider.GetRequiredService<ISyncTokenRepository>();
        var calendarService = new CalendarService(init);

        var calendarId = user.GoogleSyncIdCalendar!; // guaranteed non-null by SyncUserAsync guard

        // 1. Inbound: Google â†’ CRM (syncToken delta)
        var savedToken = await tokenRepo.GetTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.Calendar, ct);
        var processed  = 0;

        try
        {
            var listRequest = calendarService.Events.List(calendarId);
            listRequest.SingleEvents = true;
            listRequest.ShowDeleted  = true;
            if (savedToken is not null)
                listRequest.SyncToken = savedToken;
            else
                listRequest.TimeMinDateTimeOffset = DateTimeOffset.UtcNow.AddMonths(-3);

            string? newSyncToken = null;
            Events? page = null;

            do
            {
                if (page?.NextPageToken is not null)
                    listRequest.PageToken = page.NextPageToken;

                page = await listRequest.ExecuteAsync(ct);

                foreach (var evt in page.Items ?? [])
                {
                    await ProcessInboundGoogleCalendarEventAsync(evt, user, syncRepo, ct);
                    processed++;
                }

                newSyncToken = page.NextSyncToken;
            }
            while (page.NextPageToken is not null);

            if (newSyncToken is not null)
                await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.Calendar, newSyncToken, ct);

            logger.LogDebug("Google calendar inbound: user={User} processed={Count}", user.Email, processed);
        }
        catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.Gone)
        {
            // Sync token expired (HTTP 410) â€” clear token to trigger full resync next cycle
            logger.LogWarning("Google calendar sync token expired for {User} â€” queuing full resync", user.Email);
            await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.Calendar, null, ct);
            return;
        }

        // 2. Outbound: CRM â†’ Google
        await SyncOutboundCalendarAsync(user, calendarId, calendarService, syncRepo, ct);
    }

    private async Task ProcessInboundGoogleCalendarEventAsync(CalendarEvent evt, SyncAppUser user, ISyncRepository syncRepo, CancellationToken ct)
    {
        if (evt.Id is null) return;

        if (evt.Status == "cancelled")
        {
            await syncRepo.UpdateCalendarEventFromSyncAsync(
                0, evt.Id, idEventStatus: -10,
                title: string.Empty, description: null, isPrivate: false,
                startDate: DateTime.UtcNow, endDate: DateTime.UtcNow, isAllDay: false,
                dateModified: DateTime.UtcNow, idAppUserContext: user.IdAppUserContext,
                syncProviderType: SyncProviderType.Google, ct: ct);
            return;
        }

        // Google all-day events use Date (not DateTime); check which field is populated
        var isAllDay = evt.Start?.Date is not null;
        var start    = isAllDay
            ? DateTime.Parse(evt.Start!.Date)
            : evt.Start?.DateTimeDateTimeOffset?.UtcDateTime ?? DateTime.UtcNow;
        var end = isAllDay
            ? DateTime.Parse(evt.End!.Date)
            : evt.End?.DateTimeDateTimeOffset?.UtcDateTime ?? start.AddHours(1);

        await syncRepo.CreateCalendarEventFromSyncAsync(
            idAppUserContext : user.IdAppUserContext,
            idAccountGroup   : user.IdAccountGroup,
            idAccount        : user.IdAccount,
            idAgent          : user.IdAgent,
            title            : evt.Summary ?? "(no title)",
            description      : evt.Description,
            isPrivate        : evt.Visibility == "private",
            startDate        : start,
            endDate          : end,
            isAllDay         : isAllDay,
            externalSyncId   : evt.Id,
            dateModified     : evt.UpdatedDateTimeOffset?.UtcDateTime ?? DateTime.UtcNow,
            syncProviderType : SyncProviderType.Google,
            ct               : ct);
    }

    private async Task SyncOutboundCalendarAsync(
        SyncAppUser user, string calendarId, CalendarService calendarService,
        ISyncRepository syncRepo, CancellationToken ct)
    {
        var events = await syncRepo.GetCalendarEventsForOutboundSyncAsync(user.AuthenticationToken, SyncProviderType.Google, ct);
        if (events.Count == 0) return;

        foreach (var crmEvent in events)
        {
            try
            {
                if (crmEvent.IdEventStatus < 0)
                {
                    if (!string.IsNullOrEmpty(crmEvent.ExternalSyncId))
                        await calendarService.Events.Delete(calendarId, crmEvent.ExternalSyncId).ExecuteAsync(ct);
                }
                else if (string.IsNullOrEmpty(crmEvent.ExternalSyncId))
                {
                    var created = await calendarService.Events.Insert(MapCrmEventToGoogle(crmEvent), calendarId).ExecuteAsync(ct);
                    if (created.Id is not null)
                        await syncRepo.UpdateCalendarExternalSyncIdAsync(crmEvent.IdCalendarEvent, created.Id, user.AuthenticationToken, SyncProviderType.Google, ct);
                }
                else
                {
                    await calendarService.Events.Update(MapCrmEventToGoogle(crmEvent), calendarId, crmEvent.ExternalSyncId).ExecuteAsync(ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Google calendar outbound push failed for CRM event {Id} user {User}", crmEvent.IdCalendarEvent, user.Email);
            }
        }
    }

    // â”€â”€ Contacts (People API) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    private async Task SyncContactsAsync(SyncAppUser user, BaseClientService.Initializer init, CancellationToken ct)
    {
        using var scope   = scopeFactory.CreateScope();
        var syncRepo      = scope.ServiceProvider.GetRequiredService<ISyncRepository>();
        var tokenRepo     = scope.ServiceProvider.GetRequiredService<ISyncTokenRepository>();
        var peopleService = new PeopleServiceService(init);

        var contactGroupResourceName = user.GoogleSyncIdContactFolder!;

        // 1. Inbound: Google â†’ CRM (syncToken delta)
        var savedToken = await tokenRepo.GetTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.Contacts, ct);
        var processed  = 0;

        try
        {
            var listRequest = peopleService.People.Connections.List("people/me");
            listRequest.PersonFields     = "names,emailAddresses,phoneNumbers,memberships,metadata";
            listRequest.RequestSyncToken = true;
            if (savedToken is not null)
                listRequest.SyncToken = savedToken;

            string? newSyncToken = null;
            ListConnectionsResponse? page = null;

            do
            {
                if (page?.NextPageToken is not null)
                    listRequest.PageToken = page.NextPageToken;

                page = await listRequest.ExecuteAsync(ct);

                // Only process contacts that are members of the CRM contact group
                foreach (var person in (page.Connections ?? []).Where(p => IsInContactGroup(p, contactGroupResourceName)))
                {
                    await ProcessInboundGoogleContactAsync(person, user, syncRepo, ct);
                    processed++;
                }

                newSyncToken = page.NextSyncToken;
            }
            while (page.NextPageToken is not null);

            if (newSyncToken is not null)
                await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.Contacts, newSyncToken, ct);

            logger.LogDebug("Google contacts inbound: user={User} processed={Count}", user.Email, processed);
        }
        catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.Gone)
        {
            logger.LogWarning("Google contacts sync token expired for {User} â€” queuing full resync", user.Email);
            await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.Contacts, null, ct);
            return;
        }

        // 2. Outbound: deleted CRM contacts â†’ remove from Google contact group
        var deletedContacts = await syncRepo.GetDeletedContactsForOutboundSyncAsync(user.IdAppUserContext, SyncProviderType.Google, ct);
        foreach (var c in deletedContacts.Where(c => !string.IsNullOrEmpty(c.ExternalSyncId)))
        {
            try
            {
                await peopleService.People.DeleteContact(c.ExternalSyncId).ExecuteAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Google contact delete failed for {ExternalSyncId} user {User}", c.ExternalSyncId, user.Email);
            }
        }
    }

    private async Task ProcessInboundGoogleContactAsync(Person person, SyncAppUser user, ISyncRepository syncRepo, CancellationToken ct)
    {
        if (person.ResourceName is null) return;

        if (person.Metadata?.Deleted == true)
        {
            await syncRepo.DeleteContactFromSyncAsync(user.IdAppUserContext, 0, DateTime.UtcNow, SyncProviderType.Google, ct);
            return;
        }

        var name  = person.Names?.FirstOrDefault()?.DisplayName ?? string.Empty;
        var email = person.EmailAddresses?.FirstOrDefault()?.Value;
        var phone = person.PhoneNumbers?.FirstOrDefault()?.Value;

        await syncRepo.CreateContactFromSyncAsync(
            idAppUser        : user.IdAppUser,
            name             : name,
            email            : email,
            phone            : phone,
            externalSyncId   : person.ResourceName,
            dateModified     : DateTime.UtcNow,
            syncProviderType : SyncProviderType.Google,
            ct               : ct);
    }

    // â”€â”€ Gmail â€” SENT only â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    /// <summary>
    /// Mirrors Node.js behaviour: only SENT messages logged as contact activities.
    /// Uses Gmail History API (historyId delta) â€” most efficient incremental approach.
    /// First run anchors the historyId; subsequent runs process only new history.
    /// </summary>
    private async Task SyncGmailSentAsync(SyncAppUser user, BaseClientService.Initializer init, CancellationToken ct)
    {
        using var scope  = scopeFactory.CreateScope();
        var syncRepo     = scope.ServiceProvider.GetRequiredService<ISyncRepository>();
        var tokenRepo    = scope.ServiceProvider.GetRequiredService<ISyncTokenRepository>();
        var gmailService = new GmailService(init);

        var savedToken = await tokenRepo.GetTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.SentMail, ct);

        try
        {
            if (savedToken is null)
            {
                // First run â€” anchor to current historyId, nothing to process yet
                var profile = await gmailService.Users.GetProfile("me").ExecuteAsync(ct);
                if (profile.HistoryId is not null)
                    await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.SentMail, profile.HistoryId.ToString(), ct);
                return;
            }

            if (!ulong.TryParse(savedToken, out var startHistoryId)) return;

            var processed  = 0;
            var histRequest = gmailService.Users.History.List("me");
            histRequest.StartHistoryId = startHistoryId;
            histRequest.LabelId        = "SENT";
            histRequest.HistoryTypes   = UsersResource.HistoryResource.ListRequest.HistoryTypesEnum.MessageAdded;

            ListHistoryResponse? histPage = null;
            ulong? newHistoryId = null;

            do
            {
                if (histPage?.NextPageToken is not null)
                    histRequest.PageToken = histPage.NextPageToken;

                histPage     = await histRequest.ExecuteAsync(ct);
                newHistoryId = histPage.HistoryId;

                foreach (var history in histPage.History ?? [])
                {
                    // Mirror Node.js filter: only messages with SENT label
                    var sentMessages = (history.MessagesAdded ?? [])
                        .Where(m => m.Message?.LabelIds?.Contains("SENT") == true);

                    foreach (var added in sentMessages)
                    {
                        await ProcessGmailSentMessageAsync(added.Message, gmailService, user, syncRepo, ct);
                        processed++;
                    }
                }
            }
            while (histPage.NextPageToken is not null);

            if (newHistoryId is not null)
                await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.SentMail, newHistoryId.ToString(), ct);

            logger.LogDebug("Gmail SENT inbound: user={User} processed={Count}", user.Email, processed);
        }
        catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.Gone)
        {
            // historyId too old â€” re-anchor to current historyId
            logger.LogWarning("Gmail historyId expired for {User} â€” re-anchoring", user.Email);
            await tokenRepo.SaveTokenAsync(user.IdAppUser, SyncProviderType.Google, SyncType.SentMail, null, ct);
        }
    }

    private async Task ProcessGmailSentMessageAsync(
        Message? stub, GmailService gmailService, SyncAppUser user, ISyncRepository syncRepo, CancellationToken ct)
    {
        if (stub?.Id is null) return;

        Message msg;
        try
        {
            var req = gmailService.Users.Messages.Get("me", stub.Id);
            req.Format = UsersResource.MessagesResource.GetRequest.FormatEnum.Full;
            msg = await req.ExecuteAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Gmail: failed to fetch sent message {Id} for {User}", stub.Id, user.Email);
            return;
        }

        var headers = msg.Payload?.Headers ?? [];
        var subject = headers.FirstOrDefault(h => h.Name == "Subject")?.Value ?? string.Empty;
        var to      = headers.FirstOrDefault(h => h.Name == "To")?.Value ?? string.Empty;

        var contactEmail = ExtractFirstAddress(to);
        if (string.IsNullOrEmpty(contactEmail)) return;

        // Match legacy format: <h6>subject</h6>body
        var body      = ExtractBodyText(msg.Payload);
        var formatted = $"<h6>{subject}</h6>{body}";

        await syncRepo.LogMailMessageAsync(
            idAppUserContext        : user.IdAppUserContext,
            contactEmail            : contactEmail,
            message                 : formatted,
            emailSent               : true,
            exchangeAutoSyncEnabled : false,
            ct                      : ct);
    }

    // â”€â”€ Helpers â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    private UserCredential BuildCredential(SyncAppUser user) =>
        new(new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets { ClientId = _opts.ClientId, ClientSecret = _opts.ClientSecret },
            Scopes        = _opts.Scopes
        }),
        user.Email,
        new TokenResponse { RefreshToken = user.GoogleSyncRefreshToken, AccessToken = user.GoogleSyncAccessToken, TokenType = "Bearer" });

    private async Task PersistRefreshedTokenAsync(SyncAppUser user, UserCredential credential, ISyncRepository syncRepo, CancellationToken ct)
    {
        if (credential.Token.AccessToken is null) return;
        var expiry = credential.Token.IssuedUtc
            .AddSeconds(credential.Token.ExpiresInSeconds ?? 3600)
            .ToString("O");
        await syncRepo.UpdateGoogleTokensAsync(user.IdAppUser, credential.Token.AccessToken, expiry, ct);
    }

    private static bool IsInContactGroup(Person person, string contactGroupResourceName) =>
        person.Memberships?.Any(m => m.ContactGroupMembership?.ContactGroupResourceName == contactGroupResourceName) == true;

    private static CalendarEvent MapCrmEventToGoogle(SyncCalendarEvent e) => new()
    {
        Summary     = e.Title,
        Description = e.Description,
        Start       = e.IsAllDay
            ? new EventDateTime { Date = e.StartDate.ToString("yyyy-MM-dd") }
            : new EventDateTime { DateTimeDateTimeOffset = e.StartDate.ToUniversalTime(), TimeZone = "UTC" },
        End         = e.IsAllDay
            ? new EventDateTime { Date = e.EndDate.ToString("yyyy-MM-dd") }
            : new EventDateTime { DateTimeDateTimeOffset = e.EndDate.ToUniversalTime(), TimeZone = "UTC" },
        Visibility  = e.IsPrivate ? "private" : "public"
    };

    private static string? ExtractFirstAddress(string? headerValue)
    {
        if (string.IsNullOrEmpty(headerValue)) return null;
        var start = headerValue.IndexOf('<');
        var end   = headerValue.IndexOf('>');
        if (start >= 0 && end > start)
            return headerValue[(start + 1)..end].Trim();
        return headerValue.Split(',')[0].Trim();
    }

    private static string ExtractBodyText(MessagePart? part)
    {
        if (part is null) return string.Empty;
        if (part.MimeType is "text/html" or "text/plain" && part.Body?.Data is not null)
            return System.Text.Encoding.UTF8.GetString(
                Convert.FromBase64String(part.Body.Data.Replace('-', '+').Replace('_', '/')));
        if (part.Parts is null) return string.Empty;
        return part.Parts.FirstOrDefault(p => p.MimeType == "text/html") is { } html
            ? ExtractBodyText(html)
            : ExtractBodyText(part.Parts.FirstOrDefault(p => p.MimeType == "text/plain"));
    }

    private async Task RunWithErrorLogging(SyncAppUser user, int syncType, Func<Task> action, CancellationToken ct)
    {
        try { await action(); }
        catch (Exception ex) { logger.LogError(ex, "Google sync type {SyncType} failed for {User}", syncType, user.Email); }
    }
}

