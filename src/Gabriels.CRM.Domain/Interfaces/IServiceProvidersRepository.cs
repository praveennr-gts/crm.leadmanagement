using Gabriels.CRM.Domain.Entities.ServiceProviders;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IServiceProvidersRepository
{
    Task<IReadOnlyList<ServiceProvider>> GetAllAsync(int idWebsite, string? category, CancellationToken ct = default);
    Task<ServiceProvider?> GetByIdAsync(int idProvider, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ServiceProviderCategory>> GetCategoriesAsync(int idWebsite, CancellationToken ct = default);
    Task<int> AddAsync(string name, string? category, string? phone, string? email, string? website, string? notes, int idWebsite, int idAppUser, CancellationToken ct = default);
    Task UpdateAsync(int idProvider, string name, string? category, string? phone, string? email, string? website, string? notes, CancellationToken ct = default);
    Task DeleteAsync(int idProvider, CancellationToken ct = default);
    Task<IReadOnlyList<ServiceProviderReview>> GetReviewsAsync(int idWebsite, int? idProvider, CancellationToken ct = default);
    Task<int> AddReviewAsync(int idProvider, int rating, string? comment, int idAppUser, int idWebsite, CancellationToken ct = default);
}
