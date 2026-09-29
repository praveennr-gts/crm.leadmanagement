using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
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
	/// scoped to the brokerage, listing slides only. ActivateBrokerListingSlideAsync and
	/// DeactivateBrokerListingSlideAsync act on that list; the pre-existing
	/// BrokerSlidesActivationAsync serves the broker's own carousel and is left alone.
	/// </remarks>
	public partial class MediaCarouselBL
	{
		/// <summary>
		/// The brokerage's listings, as listing slides, for the Broker Listings picker.
		/// </summary>
		/// <param name="idAppUser">The agent (or broker) whose carousel is being edited.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>Listing slides built from the brokerage feed.</returns>
		/// <remarks>
		/// Nothing here is persisted. Slides that already exist on the carousel come back active so
		/// the picker can show what is already running - including one whose listing has left the
		/// brokerage feed, and when the feed comes back empty, since it is live on the website until
		/// the nightly sync removes it. Everything else comes back inactive. Only listing slides are
		/// returned - custom, location and neighborhood slides never appear in a brokerage listing
		/// list, whatever the caller asks for. Built by BuildListingSlidesFromFeedAsync, the same
		/// builder the studio screens use, so the picker and the screen always agree.
		/// </remarks>
		public async Task<IEnumerable<Slide>> GetBrokerListingSlidesAsync(int idAppUser, WebsiteStudio ws)
		{
			var brokerListings = (await _listingsBL.GetBrokerListingsFeedAsync()).ToList();

			return await BuildListingSlidesFromFeedAsync(idAppUser, ws, brokerListings);
		}

		/// <summary>
		/// Which set of listings the carousel is currently built from.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>"AgentListings" or "BrokerListings"; never null.</returns>
		public async Task<string> GetListingSourceAsync(int idAppUser, WebsiteStudio ws)
		{
			var displayOption = await GetDisplayOptionAsync(idAppUser, ws);

			return ListingSource.Normalize(displayOption?.ListingSource);
		}

		/// <summary>
		/// Records which set of listings the carousel is built from.
		/// </summary>
		/// <param name="idAppUser">The user whose carousel is being changed.</param>
		/// <param name="listingSource">"AgentListings" or "BrokerListings".</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <param name="removeExistingListingSlides">
		/// Pass false only when the caller has already dealt with the existing slides itself.
		/// </param>
		/// <returns>True when the source was stored.</returns>
		/// <remarks>
		/// Switching source replaces the slide set rather than adding to it: agent and brokerage
		/// listings are never mixed, so the listing slides belonging to the old source are removed.
		/// Other slide types are left alone - a custom or location slide has nothing to do with
		/// which listing feed the carousel follows.
		///
		/// ! The front end is expected to confirm with the agent before calling this when slides
		/// already exist. This method does not ask; it does what it is told.
		/// </remarks>
		public async Task<bool> SetListingSourceAsync(int idAppUser, string listingSource, WebsiteStudio ws,
			bool removeExistingListingSlides = true)
		{
			if (!ListingSource.TryParse(listingSource, out var requestedSource))
			{
				throw new CRMException(
					$"'{listingSource}' is not a valid listing source. Expected '{ListingSource.AgentListings}' or '{ListingSource.BrokerListings}'.");
			}

			var displayOption = await GetDisplayOptionAsync(idAppUser, ws);
			if (displayOption == null)
			{
				return false;
			}

			var currentSource = ListingSource.Normalize(displayOption.ListingSource);
			if (currentSource == requestedSource)
			{
				// Already on that source - saying so again should not wipe the carousel.
				return true;
			}

			displayOption.ListingSource = requestedSource;
			if (!await SetDisplayOptionAsync(idAppUser, displayOption, ws))
			{
				return false;
			}

			ExceptionLogger.LogInfo(new CRMException(
				$"MediaCarousel: listing source for IdAppUser {idAppUser} changed from " +
				$"{currentSource} to {requestedSource}."));

			if (removeExistingListingSlides)
			{
				await RemoveAllListingSlidesAsync(idAppUser, ws);
			}

			return true;
		}

		/// <summary>
		/// Puts brokerage listings from the picker onto the carousel - one, or all of them.
		/// </summary>
		/// <param name="idAppUser">The agent (or broker) whose carousel is being edited.</param>
		/// <param name="idSlide">The id the picker returned - real or synthetic. Null with no idListing means all.</param>
		/// <param name="idListing">Preferred for a single slide: the listing id, which is stable either way.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when the requested slides are on the carousel and active.</returns>
		/// <remarks>
		/// Picker slides are built from the feed and do not exist in the database, so their IdSlide
		/// is synthesized from the listing id - it is not a key. Activating one therefore means
		/// CREATING the slide: saved active, origin BrokerSelected, positioned by the user's
		/// insertion strategy. A slide that already exists is left as it is.
		///
		/// Bulk: idSlide null and idListing empty means every listing in the picker, following the
		/// convention the other activation actions use. Only listings not yet on the carousel are
		/// created, so "activate all" is safe to call twice. Listings without an image are skipped
		/// in bulk - a slide with no image publishes a blank panel, and choosing one deliberately
		/// (single activation) is a different thing from sweeping them in with everything else.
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
		public async Task<bool> ActivateBrokerListingSlideAsync(int idAppUser, int? idSlide, string idListing,
			WebsiteStudio ws)
		{
			// 1. Only meaningful on a brokerage-sourced carousel.
			var listingSource = await GetListingSourceAsync(idAppUser, ws);
			if (!ListingSource.IsBrokerListings(listingSource))
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"MediaCarousel: IdAppUser {idAppUser} tried to activate brokerage listings while the " +
					$"carousel source is {listingSource}. Switch the source first."));
				return false;
			}

			// 2. The same list the picker showed. Slides already on the carousel come back with
			//    their real id; the rest carry a synthetic one.
			var pickerSlides = (await GetBrokerListingSlidesAsync(idAppUser, ws)).ToList();
			var isBulk = !idSlide.HasValue && string.IsNullOrWhiteSpace(idListing);

			if (isBulk)
			{
				// 3a. Everything not yet on the carousel that would produce a runnable slide.
				var slidesToCreate = pickerSlides
					.Where(slide => slide.IsSynthetic())
					.Where(slide => !string.IsNullOrWhiteSpace(slide.ImageUrl))
					.ToList();

				// Nothing left to add is a success, not a failure - the carousel already shows all of it.
				return !slidesToCreate.Any() || await CreateBrokerListingSlidesAsync(idAppUser, slidesToCreate, ws);
			}

			// 3b. One slide, found by listing id when given, otherwise by the id the picker returned.
			var selectedSlide = !string.IsNullOrWhiteSpace(idListing)
				? pickerSlides.FirstOrDefault(slide =>
					string.Equals(slide.IdListing, idListing, StringComparison.OrdinalIgnoreCase))
				: pickerSlides.FirstOrDefault(slide => idSlide.HasValue && slide.IdSlide == idSlide.Value);

			if (selectedSlide == null)
			{
				return false;
			}

			// Already persisted - a real id - and a persisted listing slide is always active.
			if (!selectedSlide.IsSynthetic())
			{
				return true;
			}

			return await CreateBrokerListingSlidesAsync(idAppUser, new List<Slide> { selectedSlide }, ws);
		}

		/// <summary>
		/// Takes brokerage listings off the carousel - one, or all of them.
		/// </summary>
		/// <param name="idAppUser">The agent (or broker) whose carousel is being edited.</param>
		/// <param name="idSlide">The REAL id, as returned by the picker once the slide is on the carousel. Null means all.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <remarks>
		/// Listing slides have no inactive state - a persisted one is always active - so removing one
		/// from the carousel means deleting the row. The listing stays in the picker, built from the
		/// feed, ready to be chosen again.
		/// 
		/// Bulk: idSlide null means every listing slide on the carousel. Under the BrokerListings
		/// source those are all brokerage-sourced by definition - agent and brokerage listings never
		/// mix - so there is nothing to tell apart. Other slide types are never touched.
		/// </remarks>
		public async Task<bool> DeactivateBrokerListingSlideAsync(int idAppUser, int? idSlide, WebsiteStudio ws)
		{
			var listingSlides = (await GetDbSlidesWithMappingAsync(idAppUser, SlideType.listing.ToString(), ws))
				.Where(slide => slide.IdSlide > 0)
				.ToList();

			if (!idSlide.HasValue)
			{
				// Nothing on the carousel is a success - it is already in the requested state.
				if (!listingSlides.Any())
				{
					return true;
				}

				// One call: one owner-checked delete, one OrderNo renumbering, one change-log row.
				var deleted = await BulkDeleteSlidesAsync(idAppUser,
					listingSlides.Select(slide => slide.IdSlide), ws);
				await NormalizeOrderNoAsync(idAppUser, ws);

				return deleted == listingSlides.Count;
			}

			if (idSlide.Value <= 0 || listingSlides.All(slide => slide.IdSlide != idSlide.Value))
			{
				// A synthetic id - the slide was never on the carousel - or not a listing slide,
				// which this action does not touch.
				return false;
			}

			var removed = await DeleteSlideAsync(idAppUser, idSlide.Value, ws);
			await NormalizeOrderNoAsync(idAppUser, ws);

			return removed;
		}

		/// <summary>
		/// Creates listing slides from picker entries: active, origin BrokerSelected, positioned by the
		/// user's insertion strategy, through InsertSlidesAsync.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="slidesToCreate">The picker entries to create; they are stamped active and BrokerSelected here.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <remarks>
		/// Every slide goes in with IdSlide 0, which makes the INSERT batch an insert; InsertSlidesAsync
		/// saves any shifted active slides first, in a separate UPDATE batch.
		/// </remarks>
		private async Task<bool> CreateBrokerListingSlidesAsync(int idAppUser, List<Slide> slidesToCreate, WebsiteStudio ws)
		{
			foreach (var slide in slidesToCreate)
			{
				slide.IdSlide = 0;
				slide.Type = SlideType.listing.ToString();
				slide.Active = SlideActiveFlag.Active;
				slide.SlideOrigin = SlideOrigin.BrokerSelected;
			}

			var existingSlides = (await GetDbSlidesWithMappingAsync(idAppUser, null, ws)).ToList();
			if (!await InsertSlidesAsync(idAppUser, ws, existingSlides, slidesToCreate))
			{
				return false;
			}

			return true;
		}

		/// <summary>
		/// Deletes every listing slide on a carousel, leaving other slide types in place.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>How many slides were removed.</returns>
		private async Task<int> RemoveAllListingSlidesAsync(int idAppUser, WebsiteStudio ws)
		{
			var idSlides = (await GetDbSlidesAsync(idAppUser, SlideType.listing.ToString(), ws))
				.Where(slide => slide.IdSlide > 0)
				.Select(slide => slide.IdSlide)
				.ToList();

			return idSlides.Any()
				? await BulkDeleteSlidesAsync(idAppUser, idSlides, ws)
				: 0;
		}
	}
}
