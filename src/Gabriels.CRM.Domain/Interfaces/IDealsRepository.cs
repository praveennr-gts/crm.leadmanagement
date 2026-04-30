using Gabriels.CRM.Domain.Entities.Deals;

namespace Gabriels.CRM.Domain.Interfaces;

public sealed class DealFilter
{
    public int IdAppUser { get; init; }
    public int? IdContact { get; init; }
    public string? Status { get; init; }
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
}

public interface IDealsRepository
{
    Task<IReadOnlyList<Deal>> GetDealsAsync(DealFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<Deal>> GetDealsByLeadAsync(int idLead, CancellationToken ct = default);
    Task<Deal?> GetDealByIdAsync(int idDeal, CancellationToken ct = default);
    Task<int> AddDealAsync(Deal deal, CancellationToken ct = default);
    Task UpdateDealAsync(Deal deal, CancellationToken ct = default);
    Task DeleteDealAsync(int idDeal, CancellationToken ct = default);
    Task<IReadOnlyList<DealType>> GetDealTypesStatusesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DealSide>> GetDealSidesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Deal>> GetTestimonialsAsync(int idDeal, CancellationToken ct = default);
    Task RequestTestimonialAsync(int idDeal, CancellationToken ct = default);
    Task ResendTestimonialAsync(int idDeal, CancellationToken ct = default);
}
