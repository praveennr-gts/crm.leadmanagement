using Gabriels.CRM.Domain.Entities.AgentWebsite;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IMediaCarouselRepository
{
    Task<IReadOnlyList<AgentSlide>> GetAgentSlidesAsync(string? type, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task ActivateSlidesAsync(string activationJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task DeactivateSlidesAsync(string activationJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task ReorderSlidesAsync(int id, int index, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task DeleteSlideAsync(int id, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<string?> GetSlideSettingsAsync(int id, string? idListing, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetSlideSettingsAsync(int id, string settingsJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetImageSlideSettingsAsync(int id, string settingsJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetVideoSlideSettingsAsync(int id, string settingsJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<AgentSlide>> GetBrokerSlidesAsync(string? type, int idWebsite, CancellationToken ct = default);
    Task ActivateBrokerSlidesAsync(string activationJson, int idWebsite, CancellationToken ct = default);
    Task DeactivateBrokerSlidesAsync(string activationJson, int idWebsite, CancellationToken ct = default);
    Task<CarouselDisplayOption?> GetDisplayOptionAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetDisplayOptionAsync(string displayJson, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<AutoActivateSetting?> GetAutoActivateAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetAutoActivateAsync(bool autoActivate, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task EnableAutoActivateAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task DisableAutoActivateAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<bool> GetHasNewListingsAddedAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task SetHasNewListingsAddedAsync(bool hasNewListings, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task CheckNewFeedListingsAsync(int idAppUser, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<VideoLocation>> GetVideoLocationsAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<CarouselVideo>> GetVideosByLocationAsync(int? idRegion, int idWebsite, CancellationToken ct = default);
}
