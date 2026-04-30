namespace Gabriels.CRM.Domain.Interfaces;

public interface IEmailRepository
{
    Task SendMassEmailBlastAsync(int idCampaign, int[]? idContacts, DateTimeOffset? scheduledTime, int idAppUser, CancellationToken ct = default);
    Task<int> AddApprovalTaskEmailAsync(int idCampaign, int idProject, string? notes, int idAppUser, CancellationToken ct = default);
    Task UpdateApprovalTaskEmailAsync(int idTask, int idCampaign, int idProject, string? notes, CancellationToken ct = default);
    Task UpdateQueueDripEmailAsync(int idQueueEmail, DateTimeOffset? scheduledTime, bool? cancel, CancellationToken ct = default);
    Task SaveHealthSurveyAsync(int idContact, int idTemplate, string surveyDataJson, CancellationToken ct = default);
}
