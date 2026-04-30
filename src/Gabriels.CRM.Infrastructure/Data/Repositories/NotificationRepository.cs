using Dapper;
using Gabriels.CRM.Domain.Entities.Notifications;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class NotificationRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : INotificationRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<IReadOnlyList<LeadRoutingNotification>> GetLeadRoutingNotificationsAsync(
        int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<LeadRoutingNotification>(new CommandDefinition(
            "usp_CRM_GetLeadRoutingNotifications",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task AcknowledgeLeadRoutingAsync(int idRouting, int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AcknowledgeLeadRouting",
            new { IdRouting = idRouting, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task AddEmailNotificationAsync(int idContact, string idAgent, string? message, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddEmailNotification",
            new { IdContact = idContact, IdAgent = idAgent, Message = message },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
