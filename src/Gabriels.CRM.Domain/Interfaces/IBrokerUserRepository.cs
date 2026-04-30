using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.Authorization;
using Gabriels.CRM.Shared.Results;

namespace Gabriels.CRM.Domain.Interfaces;

public sealed class BrokerUsersFilter
{
    public int IdWebsite { get; init; }
    public string? Search { get; init; }
    public string? Role { get; init; }
    public bool? IsActive { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}

public interface IBrokerUserRepository
{
    Task<PagedResult<AppUser>> GetUsersAsync(BrokerUsersFilter filter, CancellationToken ct = default);
    Task<AppUser?> GetUserByIdAsync(int idUser, CancellationToken ct = default);
    Task<int> CreateUserAsync(AppUser user, string role, bool sendWelcomeEmail, CancellationToken ct = default);
    Task UpdateUserAsync(AppUser user, CancellationToken ct = default);
    Task ChangeUserRoleAsync(int idUser, string role, CancellationToken ct = default);
    Task SuspendUserAsync(int idUser, CancellationToken ct = default);
    Task ReactivateUserAsync(int idUser, CancellationToken ct = default);
    Task DeleteUserAsync(int idUser, CancellationToken ct = default);
    Task ResetUserPasswordAsync(int idUser, CancellationToken ct = default);
    Task<IReadOnlyList<Permission>> GetUserPermissionsAsync(int idUser, CancellationToken ct = default);
    Task UpdateUserPermissionsAsync(int idUser, Dictionary<string, bool> permissions, CancellationToken ct = default);
}
