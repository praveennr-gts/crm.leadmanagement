using Gabriels.CRM.Domain.Entities.Auth;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IAuthRepository
{
    Task<AuthResult?> AuthenticateAsync(string email, string password, CancellationToken ct = default);
    Task<int> RegisterUserAsync(string firstName, string lastName, string email, string password, string? inviteToken, CancellationToken ct = default);
    Task<bool> IsEmailAvailableAsync(string email, CancellationToken ct = default);
    Task<AuthResult?> GetUserByEmailTokenAsync(string token, CancellationToken ct = default);
    Task<int?> GetUserIdFromEncryptedTokenAsync(string token, CancellationToken ct = default);
    Task ConfirmEmailAsync(int idAppUser, string packageType, CancellationToken ct = default);
    Task ConfirmNewEmailAsync(int idAppUser, CancellationToken ct = default);
    Task CloseDataLinkAsync(int idAppUser, CancellationToken ct = default);
    Task<ResetTokenInfo?> ValidateResetTokenAsync(string token, CancellationToken ct = default);
    Task SendPasswordResetEmailAsync(string email, CancellationToken ct = default);
    Task ResetPasswordAsync(string token, string email, string newPassword, CancellationToken ct = default);
    Task SendLoginEmailAsync(string email, CancellationToken ct = default);
    Task<AuthResult?> GetUserByImpersonateTokenAsync(string token, CancellationToken ct = default);
    Task<string?> GetSsoRedirectUrlAsync(int idAppUser, string provider, CancellationToken ct = default);
    Task<bool> ValidateContextAccessAsync(int idAppUser, int idContext, CancellationToken ct = default);
}
