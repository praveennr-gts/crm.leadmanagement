using Azure.Identity;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace Gabriels.CRM.Infrastructure.Services;

public interface IGraphService
{
    Task<IReadOnlyList<Event>> GetCalendarEventsAsync(string userUpn, CancellationToken ct = default);
    Task<Event?> CreateCalendarEventAsync(string userUpn, Event calendarEvent, CancellationToken ct = default);
    Task UpdateCalendarEventAsync(string userUpn, string eventId, Event calendarEvent, CancellationToken ct = default);
    Task DeleteCalendarEventAsync(string userUpn, string eventId, CancellationToken ct = default);

    Task<IReadOnlyList<Contact>> GetContactsAsync(string userUpn, CancellationToken ct = default);
    Task<Contact?> CreateContactAsync(string userUpn, Contact contact, CancellationToken ct = default);
    Task UpdateContactAsync(string userUpn, string contactId, Contact contact, CancellationToken ct = default);
    Task DeleteContactAsync(string userUpn, string contactId, CancellationToken ct = default);

    Task<IReadOnlyList<Message>> GetMailMessagesAsync(string userUpn, string folderName, CancellationToken ct = default);
}

public sealed class GraphService(IOptions<MicrosoftGraphOptions> opts) : IGraphService
{
    private GraphServiceClient BuildClient() =>
        new(new ClientSecretCredential(opts.Value.TenantId, opts.Value.ClientId, opts.Value.ClientSecret));

    public async Task<IReadOnlyList<Event>> GetCalendarEventsAsync(string userUpn, CancellationToken ct = default)
    {
        var client = BuildClient();
        var result = await client.Users[userUpn].Events.GetAsync(cancellationToken: ct);
        return result?.Value?.AsReadOnly() ?? [];
    }

    public async Task<Event?> CreateCalendarEventAsync(string userUpn, Event calendarEvent, CancellationToken ct = default)
    {
        var client = BuildClient();
        return await client.Users[userUpn].Events.PostAsync(calendarEvent, cancellationToken: ct);
    }

    public async Task UpdateCalendarEventAsync(string userUpn, string eventId, Event calendarEvent, CancellationToken ct = default)
    {
        var client = BuildClient();
        await client.Users[userUpn].Events[eventId].PatchAsync(calendarEvent, cancellationToken: ct);
    }

    public async Task DeleteCalendarEventAsync(string userUpn, string eventId, CancellationToken ct = default)
    {
        var client = BuildClient();
        await client.Users[userUpn].Events[eventId].DeleteAsync(cancellationToken: ct);
    }

    public async Task<IReadOnlyList<Contact>> GetContactsAsync(string userUpn, CancellationToken ct = default)
    {
        var client = BuildClient();
        var result = await client.Users[userUpn].Contacts.GetAsync(cancellationToken: ct);
        return result?.Value?.AsReadOnly() ?? [];
    }

    public async Task<Contact?> CreateContactAsync(string userUpn, Contact contact, CancellationToken ct = default)
    {
        var client = BuildClient();
        return await client.Users[userUpn].Contacts.PostAsync(contact, cancellationToken: ct);
    }

    public async Task UpdateContactAsync(string userUpn, string contactId, Contact contact, CancellationToken ct = default)
    {
        var client = BuildClient();
        await client.Users[userUpn].Contacts[contactId].PatchAsync(contact, cancellationToken: ct);
    }

    public async Task DeleteContactAsync(string userUpn, string contactId, CancellationToken ct = default)
    {
        var client = BuildClient();
        await client.Users[userUpn].Contacts[contactId].DeleteAsync(cancellationToken: ct);
    }

    public async Task<IReadOnlyList<Message>> GetMailMessagesAsync(string userUpn, string folderName, CancellationToken ct = default)
    {
        var client = BuildClient();
        var result = await client.Users[userUpn].MailFolders[folderName].Messages.GetAsync(cancellationToken: ct);
        return result?.Value?.AsReadOnly() ?? [];
    }
}
