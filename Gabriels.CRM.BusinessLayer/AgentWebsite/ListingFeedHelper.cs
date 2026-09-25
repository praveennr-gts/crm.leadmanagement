using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	/// <summary>
	/// Feed-level helpers shared by the Media Carousel reconciliation logic.
	/// </summary>
	/// <remarks>
	/// Every decision the sync makes about a raw <see cref="ListingES" /> goes through this class,
	/// so feed field access appears in exactly one place.
	/// </remarks>
	public static class ListingFeedHelper
	{
		/// <summary>
		/// The image a listing slide would display, or an empty string when there is none.
		/// </summary>
		/// <param name="listing">The feed listing.</param>
		/// <remarks>
		/// ! This must stay the single source of truth for a listing's image. If the image rule and
		/// the ListingES to Slide mapping ever disagree, a listing passes the rule, becomes a slide,
		/// and renders blank on the live site - which is the exact failure the image rule exists to
		/// prevent. WebsiteMapperProfile maps Slide.ImageUrl from this method for that reason.
		/// Photos is a List of KeyValuePair(int order, string url); the first entry carrying a value
		/// is the one used.
		/// </remarks>
		public static string GetImageUrl(ListingES listing)
		{
			if (listing?.Photos == null || !listing.Photos.Any())
			{
				return string.Empty;
			}

			var photoUrl = listing.Photos
				.Select(photo => photo.Value)
				.FirstOrDefault(url => !string.IsNullOrWhiteSpace(url));

			return photoUrl ?? string.Empty;
		}

		/// <summary>
		/// The image rule: a listing slide must never run without an image, so a listing only
		/// qualifies for auto-activation when it would produce a slide with one.
		/// </summary>
		/// <param name="listing">The feed listing.</param>
		public static bool HasImage(ListingES listing)
			=> !string.IsNullOrWhiteSpace(GetImageUrl(listing));

		/// <summary>
		/// De-duplicated, non-empty listing ids for a feed result.
		/// </summary>
		/// <param name="listings">A feed result; null reads as empty.</param>
		/// <remarks>
		/// Used for the daily snapshot, which records the feed exactly as it was returned -
		/// no image filtering, no activation filtering.
		/// </remarks>
		public static List<string> GetFeedListingIds(IEnumerable<ListingES> listings)
			=> (listings ?? Enumerable.Empty<ListingES>())
				.Select(listing => listing?.IdListing)
				.Where(idListing => !string.IsNullOrWhiteSpace(idListing))
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.ToList();

		/// <summary>
		/// Indexes a feed by IdListing so slide-to-listing lookups stay O(1) during cleanup.
		/// </summary>
		/// <param name="listings">A feed result; null reads as empty.</param>
		public static Dictionary<string, ListingES> ToFeedIndex(IEnumerable<ListingES> listings)
		{
			var feedIndex = new Dictionary<string, ListingES>(StringComparer.OrdinalIgnoreCase);
			foreach (var listing in listings ?? Enumerable.Empty<ListingES>())
			{
				if (!string.IsNullOrWhiteSpace(listing?.IdListing) && !feedIndex.ContainsKey(listing.IdListing))
				{
					feedIndex.Add(listing.IdListing, listing);
				}
			}

			return feedIndex;
		}
	}
}
