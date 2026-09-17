using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	/// <summary>
	/// The broker website studio's Media Carousel: the usp_CRM_BrokerWebsiteMediaCarousel_*
	/// procedures. Every studio operation, plus the feed-check flags that only the brokerage carousel
	/// has.
	/// </summary>
	public interface IBrokerWebsiteMediaCarouselDAL : IWebsiteMediaCarouselDAL
	{

		// ---- auto-activate and feed check - the brokerage carousel only ----

		Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser);

		Task<int> SetAutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate);

		Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser);

		Task<int> SetHasNewListingsBeenAddedAsync(int idAppUser, bool status);

		Task<DateTime?> GetLastFeedListingIdsCheckUtcAsync(int idAppUser);

		Task<int> SetLastFeedListingIdsCheckUtcAsync(int idAppUser, DateTime utcNow);

		[Obsolete]
		Task<string> GetFeedListingIdsAsync(int idAppUser);

		[Obsolete]
		Task<int> SetFeedListingIdsAsync(int idAppUser, string feedListingIds);
	}
}
