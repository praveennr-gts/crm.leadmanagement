using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements;
using System;
using System.Linq;
using System.Web;
using System.Web.Caching;

namespace Gabriels.CRM.BusinessLayer.Listings.Mappers
{
    /// <summary>
    /// Caches the open houses coming back from ES on a per-listing basis so that a momentary
    /// gap in the ES record (re-index lag, partial document, etc.) doesn't make open house
    /// info disappear from the site.
    ///
    /// Behavior:
    ///  - If ES returned open house data for the listing, that data wins, is returned as-is,
    ///    and is (re)written to the cache - refreshing its expiration on every call.
    ///  - If ES returned no open house data, whatever is currently cached for that listing
    ///    (if anything, and if not yet expired) is returned instead.
    ///
    /// Cache lifetime: expires (LatestOpenHouse.To + 1 hour) - i.e. shortly after the last
    /// open house for the listing would have ended - so stale open houses don't linger forever.
    /// </summary>
    public static class OpenHouseCacheProvider
    {
        private const string CacheKeyPrefix = "OpenHouseCache_ListingId_";

        private static readonly TimeSpan ExpirationBuffer = TimeSpan.FromHours(1);

        /// <summary>
        /// Returns the open houses to use for the given listing: ES data when present,
        /// otherwise the last cached data for that listing (or null if nothing is cached).
        /// </summary>
        public static OpenHouse[] GetOpenHouses(string listingId, OpenHouse[] esOpenHouses)
        {
            if (esOpenHouses != null && esOpenHouses.Length > 0)
            {
                SetCache(listingId, esOpenHouses);
                return esOpenHouses;
            }

            return GetCache(listingId);
        }

        private static OpenHouse[] GetCache(string listingId)
        {
            if (string.IsNullOrEmpty(listingId))
            {
                return null;
            }

            return HttpRuntime.Cache[GetCacheKey(listingId)] as OpenHouse[];
        }

        private static void SetCache(string listingId, OpenHouse[] openHouses)
        {
            if (string.IsNullOrEmpty(listingId) || openHouses == null || openHouses.Length == 0)
            {
                return;
            }

            // Some ES documents may have an OpenHouse entry with a missing/blank "to" value, which
            // deserializes as default(DateTimeOffset) rather than a real date. We can't compute a
            // meaningful expiration without it, so just skip caching entirely in that case.
            var validTos = openHouses
                .Where(oh => oh.To != default(DateTimeOffset))
                .Select(oh => oh.To.DateTime)
                .ToList();

            if (!validTos.Any())
            {
                return;
            }

            // NOTE: .DateTime is the wall-clock value with the offset stripped (Kind = Unspecified) -
            // e.g. "2026-08-30 16:00:00 -0400" becomes 2026-08-30 16:00:00, NOT the UTC instant.
            // Fine as long as server + listings are all US-based/same effective zone.
            // Expiration is always latest OpenHouse.To + 1 hour, even if that's already in the past
            // (Cache.Insert will just expire it right away in that case).
            var expiration = validTos.Max().Add(ExpirationBuffer);

            // Insert (rather than Add) so an existing entry is overwritten and its expiration reset
            // every time this is called with fresh ES data.
            HttpRuntime.Cache.Insert(
                GetCacheKey(listingId),
                openHouses,
                null,
                expiration,
                Cache.NoSlidingExpiration);
        }

        private static string GetCacheKey(string listingId)
        {
            return $"{CacheKeyPrefix}{listingId}";
        }
    }
}