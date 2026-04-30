using Dapper;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class EmailRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IEmailRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task SendMassEmailBlastAsync(
        int idCampaign, int[]? idContacts, DateTimeOffset? scheduledTime, int idAppUser,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SendMassEmailBlast",
            new
            {
                IdCampaign = idCampaign,
                IdContacts = idContacts is null ? null : string.Join(",", idContacts),
                ScheduledTime = scheduledTime?.UtcDateTime,
                IdAppUser = idAppUser
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> AddApprovalTaskEmailAsync(
        int idCampaign, int idProject, string? notes, int idAppUser,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddApprovalTaskEmail",
            new { IdCampaign = idCampaign, IdProject = idProject, Notes = notes, IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateApprovalTaskEmailAsync(
        int idTask, int idCampaign, int idProject, string? notes,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateApprovalTaskEmail",
            new { IdTask = idTask, IdCampaign = idCampaign, IdProject = idProject, Notes = notes },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateQueueDripEmailAsync(
        int idQueueEmail, DateTimeOffset? scheduledTime, bool? cancel,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateQueueDripEmail",
            new
            {
                IdQueueEmail = idQueueEmail,
                ScheduledTime = scheduledTime?.UtcDateTime,
                Cancel = cancel
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SaveHealthSurveyAsync(
        int idContact, int idTemplate, string surveyDataJson,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveHealthSurvey",
            new { IdContact = idContact, IdTemplate = idTemplate, SurveyData = surveyDataJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
