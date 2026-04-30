using Gabriels.CRM.Domain.Entities.AgentWebsite;

namespace Gabriels.CRM.Domain.Interfaces;

public interface INavigationRepository
{
    Task<IReadOnlyList<NavigationPage>> GetNavigationAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SaveNavigationAsync(string currentPages, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<Testimonial>> GetTestimonialsAsync(int? testimonialId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<int> SaveTestimonialAsync(string testimonialJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task RemoveTestimonialAsync(int testimonialId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<PressItem>> GetPressAsync(int? pressId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<int> SavePressAsync(string pressJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task RemovePressAsync(int pressId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<CustomPage>> GetCustomPagesAsync(int? pageId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<LibrarySource>> GetLibrarySourcesAsync(int idWebsite, CancellationToken ct = default);
    Task<int> SaveCustomPageAsync(string customPageJson, bool withResponse, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SaveAllCustomPagesAsync(string customPagesJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task RemoveCustomPageAsync(int pageId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task ActivateCustomPageAsync(int pageId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task DeactivateCustomPageAsync(int pageId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<PageMeta?> GetCustomPageMetaAsync(int pageId, int idWebsite, CancellationToken ct = default);
    Task SetCustomPageMetaAsync(int pageId, string meta, int idAppUser, int idWebsite, CancellationToken ct = default);
}
