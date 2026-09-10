using Gabriels.CRM.BusinessLayer.AgentWebsite.Insertion;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	/// <summary>
	/// Brokerage listings in the Media Carousel: the picker an agent chooses them from, and the
	/// record of which set the carousel is currently built from.
	/// </summary>
	/// <remarks>
	/// A separate partial so nothing in MediaCarouselBL.cs has to be edited.
	///
	/// What this replaces: getBrokerSlides answers "give me the slides for this carousel", and for
	/// listings it builds them from the logged-in user's own exclusive feed and merges them with
	/// what is in the database. That is right for a broker looking at their own carousel, and wrong
	/// for an agent who wants to browse the brokerage's listings - they get their own listings back.
	/// GetBrokerListingSlidesAsync answers the other question: "what can this agent pick from",
	/// scoped to the brokerage, listing slides only.
	/// ActivateBrokerListingSlideAsync and DeactivateBrokerListingSlideAsync act on that list;
	/// the pre-existing BrokerSlidesActivationAsync serves the broker's own carousel and is left alone.
	/// </remarks>
	public partial class MediaCarouselBL
	{
		private const string ActiveFlag = "Y";

		/// <summary>
		/// The brokerage's listings, as listing slides, for the Broker Listings picker.
		/// </summary>
		/// <remarks>
		/// Nothing here is persisted. Slides that already exist on the carousel come back active so
		/// the picker can show what is already running; everything else comes back inactive. Only
		/// listing slides are returned - custom, location and neighborhood slides never appear in a
		/// brokerage listing list, whatever the caller asks for.
		/// </remarks>
		/// <param name="idAppUser">The agent (or broker) whose carousel is being edited.</param>
		/// <param name="isAgent">True for agents, false for brokers.</param>
		/// <returns>Listing slides built from the brokerage feed.</returns>
		public async Task<IEnumerable<Slide>> GetBrokerListingSlidesAsync(int idAppUser, bool isAgent)
		{
			var brokerListings = (await _listingsBL.GetBrokerListingsFeedAsync()).ToList();

			return await BuildListingSlidesFromFeedAsync(idAppUser, isAgent, brokerListings);
		}

		/// <summary>
		/// Which set of listings the carousel is currently built from.
		/// </summary>
		/// <returns>"AgentListings" or "BrokerListings"; never null.</returns>
		public async Task<string> GetListingSourceAsync(int idAppUser, bool isAgent = true)
		{
			var displayOption = await GetDisplayOptionAsync(idAppUser, isAgent);

			return NormalizeListingSource(displayOption?.ListingSource);
		}

		/// <summary>
		/// Records which set of listings the carousel is built from.
		/// </summary>
		/// <remarks>
		/// Switching source replaces the slide set rather than adding to it: agent and brokerage
		/// listings are never mixed, so the listing slides belonging to the old source are removed.
		/// Other slide types are left alone - a custom or location slide has nothing to do with
		/// which listing feed the carousel follows.
		///
		/// ! The front end is expected to confirm with the agent before calling this when slides
		/// already exist. This method does not ask; it does what it is told.
		/// </remarks>
		/// <param name="idAppUser">The user whose carousel is being changed.</param>
		/// <param name="listingSource">"AgentListings" or "BrokerListings".</param>
		/// <param name="isAgent">True for agents, false for brokers.</param>
		/// <param name="removeExistingListingSlides">
		/// Pass false only when the caller has already dealt with the existing slides itself.
		/// </param>
		/// <returns>True when the source was stored.</returns>
		public async Task<bool> SetListingSourceAsync(int idAppUser, string listingSource,
			bool isAgent = true, bool removeExistingListingSlides = true)
		{
			var requestedSource = NormalizeListingSource(listingSource, throwOnUnknown: true);

			var displayOption = await GetDisplayOptionAsync(idAppUser, isAgent);
			if (displayOption == null)
			{
				return false;
			}

			var currentSource = NormalizeListingSource(displayOption.ListingSource);
			if (string.Equals(currentSource, requestedSource, StringComparison.OrdinalIgnoreCase))
			{
				// Already on that source - saying so again should not wipe the carousel.
				return true;
			}

			displayOption.ListingSource = requestedSource;
			if (!await SetDisplayOptionAsync(idAppUser, displayOption, isAgent))
			{
				return false;
			}

			ExceptionLogger.LogInfo(new CRMException(
				$"MediaCarousel: listing source for IdAppUser {idAppUser} changed from " +
				$"{currentSource} to {requestedSource}."));

			if (removeExistingListingSlides)
			{
				await RemoveAllListingSlidesAsync(idAppUser, isAgent);
			}

			return true;
		}

		/// <summary>
		/// Puts a brokerage listing from the picker onto the carousel.
		/// </summary>
		/// <remarks>
		/// Picker slides are built from the feed and do not exist in the database, so their IdSlide
		/// is synthesised from the listing id - it is not a key. Activating one therefore means
		/// CREATING the slide: saved active, origin BrokerSelected, positioned by the user's
		/// insertion strategy. A slide that already exists is simply switched on.
		///
		/// This is the agent-side counterpart of BrokerSlidesActivationAsync, which serves the
		/// broker's own carousel: that method searches the logged-in user's own feed and writes to
		/// the broker tables, so an agent calling it finds nothing and would have saved into the
		/// brokerage's carousel if it had.
		///
		/// Refuses when the carousel is not on BrokerListings. Agent and brokerage listings never
		/// mix, and switching source deletes slides - too destructive to do as a side effect of a
		/// click. The front end switches source first; this guards against a stale screen.
		/// </remarks>
		/// <param name="idAppUser">The agent (or broker) whose carousel is being edited.</param>
		/// <param name="idSlide">The id the picker returned - real or synthetic.</param>
		/// <param name="idListing">Preferred: the listing id, which is stable either way.</param>
		/// <param name="isAgent">True for agents, false for brokers.</param>
		/// <returns>True when the slide is on the carousel and active.</returns>
		public async Task<bool> ActivateBrokerListingSlideAsync(int idAppUser, int? idSlide, string idListing,
			bool isAgent)
		{
			if (!idSlide.HasValue && string.IsNullOrWhiteSpace(idListing))
			{
				return false;
			}

			// 1. Only meaningful on a brokerage-sourced carousel.
			var listingSource = await GetListingSourceAsync(idAppUser, isAgent);
			if (!string.Equals(listingSource, ListingSource.BrokerListings, StringComparison.OrdinalIgnoreCase))
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"MediaCarousel: IdAppUser {idAppUser} tried to activate a brokerage listing while the " +
					$"carousel source is {listingSource}. Switch the source first."));
				return false;
			}

			// 2. Find the slide in the same list the picker showed.
			var pickerSlides = (await GetBrokerListingSlidesAsync(idAppUser, isAgent)).ToList();
			var selectedSlide = !string.IsNullOrWhiteSpace(idListing)
				? pickerSlides.FirstOrDefault(
					slide => string.Equals(slide.IdListing, idListing, StringComparison.OrdinalIgnoreCase))
				: pickerSlides.FirstOrDefault(slide => idSlide.HasValue && slide.IdSlide == idSlide.Value);

			if (selectedSlide == null)
			{
				return false;
			}

			// 3. Already persisted - a real id - so just make sure it is on.
			var isSynthetic = selectedSlide.IdSlide == SlideHelper.GetIdSlideFromIdListing(selectedSlide.IdListing);
			if (!isSynthetic && selectedSlide.IdSlide > 0)
			{
				return await _mediaCarouselDAL.SlidesActivationByIdAsync(
					idAppUser, true, selectedSlide.IdSlide, isAgent) > 0;
			}

			// 4. Not in the database yet: create it, active, with a position.
			//    A persisted listing slide is always active, so there is no save-inactive step.
			selectedSlide.IdSlide = 0;
			selectedSlide.Type = SlideType.listing.ToString();
			selectedSlide.Active = ActiveFlag;
			selectedSlide.SlideOrigin = SlideOrigin.BrokerSelected;

			var displayOption = await GetDisplayOptionAsync(idAppUser, isAgent);
			var strategy = SlideInsertionStrategyFactory.Create(displayOption?.UseMediaInRandomOrder ?? false);
			var existingSlides = (await GetDbSlidesWithMappingAsync(idAppUser, null, isAgent)).ToList();
			strategy.AssignOrderNo(existingSlides, new List<Slide> { selectedSlide });

			if (!await SaveSlidesAsync(idAppUser, selectedSlide, isAgent))
			{
				return false;
			}

			// 5. Random-order users get the carousel reshuffled, same as every other insertion path.
			if (strategy.RequiresReorderAfterInsert)
			{
				var refreshedSlides = (await GetDbSlidesWithMappingAsync(idAppUser, null, isAgent))
					.Where(slide => slide.IdSlide > 0).ToList();
				strategy.Reorder(refreshedSlides);
				await SaveSlidesAsync(idAppUser, refreshedSlides, isAgent);
			}

			return true;
		}

		/// <summary>
		/// Takes a brokerage listing off the carousel.
		/// </summary>
		/// <remarks>
		/// Listing slides have no inactive state - a persisted one is always active - so removing one
		/// from the carousel means deleting the row. The listing stays in the picker, built from the
		/// feed, ready to be chosen again.
		/// Only ever deletes listing slides belonging to this user; a custom or location slide id
		/// passed here is refused.
		/// </remarks>
		/// <param name="idAppUser">The agent (or broker) whose carousel is being edited.</param>
		/// <param name="idSlide">The REAL id - as returned by the picker once the slide is on the carousel.</param>
		/// <param name="isAgent">True for agents, false for brokers.</param>
		/// <returns>True when the slide is on the carousel and active.</returns>
		public async Task<bool> DeactivateBrokerListingSlideAsync(int idAppUser, int idSlide, bool isAgent)
		{
			if (idSlide <= 0)
			{
				return false;
			}

			var listingSlides = await GetDbSlidesWithMappingAsync(idAppUser, SlideType.listing.ToString(), isAgent);
			var slide = listingSlides.FirstOrDefault(candidate => candidate.IdSlide == idSlide);
			if (slide == null)
			{
				// Either a synthetic id - nothing to remove, the slide was never on the carousel -
				// or not a listing slide, which this action does not touch.
				return false;
			}

			return await _mediaCarouselDAL.DeleteSlideAsync(idAppUser, idSlide, isAgent) > 0;
		}

		/// <summary>
		/// Deletes every listing slide on a carousel, leaving other slide types in place.
		/// </summary>
		/// <returns>How many slides were removed.</returns>
		private async Task<int> RemoveAllListingSlidesAsync(int idAppUser, bool isAgent)
		{
			var listingSlides = (await GetDbSlidesAsync(idAppUser, SlideType.listing.ToString(), isAgent)).ToList();
			var removed = 0;

			foreach (var slide in listingSlides.Where(slide => slide.IdSlide > 0))
			{
				//TODO: replace with a bulk delete SP (multiple IDs at once).
				if (await _mediaCarouselDAL.DeleteSlideAsync(idAppUser, slide.IdSlide, isAgent) > 0)
				{
					removed++;
				}
			}

			return removed;
		}

		/// <summary>
		/// Turns a feed into picker slides, marking the ones already on the carousel as active.
		/// </summary>
		/// <remarks>
		/// Same shape as the existing GetListingSlidesAsync, against a caller-supplied feed rather
		/// than the logged-in user's own. That method could be pointed at this one to remove the
		/// duplication; left alone for now so this change adds code rather than moving it.
		/// </remarks>
		private async Task<IEnumerable<Slide>> BuildListingSlidesFromFeedAsync(int idAppUser, bool isAgent,
			List<ListingES> feedListings)
		{
			if (!feedListings.Any())
			{
				return new List<Slide>();
			}

			var listingSlides = Mapper.Map<List<Slide>>(feedListings);
			var feedListingSlides = SlideHelper.ProcessListingSlidesFromFeed(listingSlides).ToList();

			var dbListingSlideInfos = await GetDbSlidesAsync(idAppUser, SlideType.listing.ToString(), isAgent);
			if (!dbListingSlideInfos.Any())
			{
				return feedListingSlides;
			}

			var dbActiveListingSlides = Mapper.Map<IEnumerable<Slide>>(dbListingSlideInfos)
				.Where(slide => string.Equals(slide.Active?.Trim(), ActiveFlag, StringComparison.OrdinalIgnoreCase))
				.ToList();

			// Already on the carousel and still in the feed.
			var activeSlides = SlideComparer.GetCommonSlides(dbActiveListingSlides, feedListingSlides);

			// In the feed but not on the carousel yet.
			var inactiveSlides = SlideComparer.GetUniqueSlides(feedListingSlides, dbActiveListingSlides);

			return SlideComparer.CombineListingSlides(activeSlides, inactiveSlides);
		}

		/// <summary>
		/// Anything unrecognised reads as AgentListings.
		/// </summary>
		/// <remarks>
		/// Defaulting the other way would silently point a carousel at the brokerage feed, which is
		/// visible to site visitors. Defaulting to the agent's own listings shows fewer slides at
		/// worst. The write path is strict instead - a bad value from the front end is a bug worth
		/// surfacing rather than absorbing.
		/// </remarks>
		private static string NormalizeListingSource(string listingSource, bool throwOnUnknown = false)
		{
			if (string.Equals(listingSource, ListingSource.BrokerListings, StringComparison.OrdinalIgnoreCase))
			{
				return ListingSource.BrokerListings;
			}

			if (string.Equals(listingSource, ListingSource.AgentListings, StringComparison.OrdinalIgnoreCase))
			{
				return ListingSource.AgentListings;
			}

			if (throwOnUnknown)
			{
				throw new CRMException(
					$"'{listingSource}' is not a valid listing source. Expected " +
					$"'{ListingSource.AgentListings}' or '{ListingSource.BrokerListings}'.");
			}

			return ListingSource.AgentListings;
		}
	}
}
