using Gabriels.CRM.Domain.Entities.AgentWebsite;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IContentManagementRepository
{
    Task<IReadOnlyList<ContentSection>> GetSectionsAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetSectionsAsync(string sectionsJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetSectionStatusAsync(int id, bool active, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<CustomTile>> GetCustomTilesAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetCustomTilesAsync(string tilesJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task ReorderTilesAsync(int id, int index, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<PropertyWidget>> GetPropertyWidgetsAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetPropertyWidgetsAsync(string widgetsJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<CustomContent>> GetCustomContentAsync(int? contentId, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetCustomContentAsync(string customContentJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetCustomContentStatusAsync(string customContentJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<AboutUs?> GetAboutUsAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetAboutUsAsync(string? title, string? text, string? backgroundImageUrl, int idAppUser, int idWebsite, CancellationToken ct = default);
}
