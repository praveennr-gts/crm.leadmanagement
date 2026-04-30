using Gabriels.CRM.Domain.Entities.AgentWebsite;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IStyleManagementRepository
{
    Task<IReadOnlyList<ColorOption>> GetCustomColorsAsync(int? idCollection, int? idHeaderStyle, bool? isTopPick, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetColorSetAsync(string colorSet, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<FontOption>> GetFontsAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetFontsAsync(string? primaryFont, string? secondaryFont, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ColorCollection>> GetColorCollectionsAsync(int? idCollection, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<HeaderStyle>> GetColorHeaderStylesAsync(int? idCollection, int? idHeaderStyle, int idWebsite, CancellationToken ct = default);
}
