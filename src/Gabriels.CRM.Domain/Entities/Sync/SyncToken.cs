namespace Gabriels.CRM.Domain.Entities.Sync;

public sealed class SyncToken
{
    public int IdAppUser { get; init; }
    public int SyncProviderType { get; init; }
    public int SyncType { get; init; }
    public string? Token { get; init; }
    public DateTime LastSyncAt { get; init; }
}
