namespace Gabriels.CRM.Domain.Entities.Sync;

/// <summary>
/// Lightweight contact projection used by sync workers.
/// Returned by usp_Utility_ProcessExchangeContact_Deleted and similar sync SPs.
/// </summary>
public sealed class SyncContactInfo
{
    public int IdContact { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? ExternalSyncId { get; init; }
    public DateTime DateModified { get; init; }
}
