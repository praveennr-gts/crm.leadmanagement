namespace Gabriels.CRM.Domain.Interfaces;

/// <summary>
/// Persists Graph/Google delta sync tokens in the SyncTokens table (Option B — provider-agnostic).
/// SyncProviderType: 1=ExchangeOffice365, 2=Google, 3=ExchangeServer
/// SyncType:         10=Calendar, 20=Contacts, 30=SentMail, 40=Inbox
/// </summary>
public interface ISyncTokenRepository
{
    Task<string?> GetTokenAsync(int idAppUser, int syncProviderType, int syncType, CancellationToken ct = default);
    Task SaveTokenAsync(int idAppUser, int syncProviderType, int syncType, string? token, CancellationToken ct = default);
}
