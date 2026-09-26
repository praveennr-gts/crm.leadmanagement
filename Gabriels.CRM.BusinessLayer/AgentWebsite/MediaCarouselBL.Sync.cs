using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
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
	/// Media Carousel listing slide reconciliation, driven nightly by
	/// Gabriels.CRM.Services.MediaCarouselSync.
	/// </summary>
	/// <remarks>
	/// Lives on <see cref="MediaCarouselBL" /> as a partial so it shares the DAL, the feed
	/// business layer and the private slide helpers with the rest of the carousel logic, and so
	/// the UI flow and the agent creation flow can call the same methods.
	/// ! Everything here assumes a persisted listing slide is ALWAYS active. Image-less listings
	/// never become slides - they surface in the picker straight from the feed instead.
	/// ! Every slide read here passes readOnly: true. The broker studio's ordinary read marks the
	/// brokerage's trial as visited, which the nightly run must never do (script 22).
	/// </remarks>
	public partial class MediaCarouselBL
	{
		/// <summary>
		/// Reconciles one user's listing slides against the current feed: removes what no longer
		/// belongs, activates what is new, and falls back to brokerage listings when the carousel
		/// would otherwise run empty.
		/// </summary>
		/// <param name="context">Per-user inputs and live slide counters.</param>
		/// <returns>A <see cref="UserSyncOutcome" /> describing everything that changed.</returns>
		/// <remarks>
		/// The pass runs in a fixed order and the order matters:
		///		1. cleanup - always, never gated on Auto Activate
		///		2. auto-activation - only for users opted in
		///		3. mutual exclusivity - only when agent listings arrived
		///		4. fallback - LAST, so it only fires when the carousel is genuinely still empty
		///		5. snapshot - the raw feed, recorded as tomorrow's baseline
		/// Steps 2-4 in that order are what stops the fallback creating slides that mutual
		/// exclusivity deletes seconds later in the same run.
		/// </remarks>
		public async Task<UserSyncOutcome> SyncListingSlidesAsync(SlideSyncContext context)
		{
			var outcome = new UserSyncOutcome
			{
				IdAppUser = context.IdAppUser,
				IdWebsite = context.IdWebsite,
				IsAgent = context.IsAgent,
				AutoActivateEnabled = context.AutoActivateEnabled
			};

			// 1. Load the feed once - both jobs work from the same result.
			var feedListings = (await _listingsBL.GetExclusiveListingsFeedAsync(context.ListingsQueryContext))
				.ToList();

			// 2. Read the baseline BEFORE writing today's snapshot at the end of the pass.
			var previousFeedListingIds = await _feedSnapshotDAL.GetLatestSnapshotAsync(
				context.IdAppUser, context.IsAgent);

			// 3. Job 1 - cleanup.
			await CleanupListingSlidesAsync(context, feedListings, outcome);

			// 4. Job 2 - auto-activation, for opted-in users only. Cleanup may have switched the
			//    flag back on for an agent, in which case they become eligible in this same pass.
			if (context.AutoActivateEnabled || outcome.AutoActivateReEnabled)
			{
				await AutoActivateNewListingSlidesAsync(context, feedListings, previousFeedListingIds, outcome);
			}

			// 5. Fallback - checked last, against the counters as they now stand.
			if (context.ActiveSlidesCount == 0)
			{
				await ApplyBrokerFallbackAsync(context, outcome);
			}

			// 6. Record the feed exactly as it came back - no filtering of any kind.
			await _feedSnapshotDAL.SaveSnapshotAsync(
				context.IdAppUser,
				context.IsAgent,
				DateTime.UtcNow.Date,
				ListingFeedHelper.GetFeedListingIds(feedListings));

			return outcome;
		}

		/// <summary>
		/// Job 1. Removes listing slides whose listing left the feed or lost its image, then
		/// re-enables Auto Activate for agents left with no listing slides at all.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="feedListings">Today's feed for the carousel.</param>
		/// <param name="outcome">Collects this carousel's counters, alerts and audit entries for the run.</param>
		/// <remarks>
		/// Deletions are never gated on Auto Activate - a delisted property must come down
		/// regardless of the user's opt-in state.
		/// An image loss deletes the slide rather than deactivating it, because inactive listing
		/// slides are not persisted. The listing reappears in the picker, flagged, straight from
		/// the feed.
		/// </remarks>
		private async Task CleanupListingSlidesAsync(SlideSyncContext context,
			IEnumerable<ListingES> feedListings, UserSyncOutcome outcome)
		{
			// 1. Everything this returns is active - inactive listing slides do not exist.
			var dbListingSlides = (await GetDbSlidesWithMappingAsync(
				context.IdAppUser, SlideType.listing.ToString(), context.WebsiteStudio, readOnly: true)).ToList();

			if (!dbListingSlides.Any())
			{
				return;
			}

			var feedIndex = ListingFeedHelper.ToFeedIndex(feedListings);
			var delisted = new List<Slide>();
			var imageless = new List<Slide>();

			foreach (var slide in dbListingSlides.Where(s => s.IdSlide > 0))
			{
				var idListing = slide.IdListing ?? string.Empty;

				// 2. Listing left the feed.
				if (!feedIndex.TryGetValue(idListing, out var listing))
				{
					delisted.Add(slide);
					continue;
				}

				// 3. Listing is still there but lost its image.
				if (!ListingFeedHelper.HasImage(listing))
				{
					imageless.Add(slide);
				}
			}

			// One delete per reason, not one per slide: each call renumbers OrderNo and writes the
			// publisher's change-log row once, where the single-slide procedure did both per slide.
			await RemoveListingSlidesAsync(context, outcome, delisted, SyncActionTypes.SlideRemoved,
				"Listing no longer present in the feed.");
			await RemoveListingSlidesAsync(context, outcome, imageless, SyncActionTypes.SlideRemovedNoImage,
				"Listing no longer has an image.");

			// 4. An agent left with no listing slides gets Auto Activate switched back on so the
			//    carousel can recover by itself. Brokers are excluded - their flag is a deliberate
			//    setting and the system must not overwrite it.
			if (context.IsAgent && context.ListingSlidesCount == 0 && !context.AutoActivateEnabled)
			{
				await ReEnableAutoActivateAsync(context, outcome);
			}
		}

		/// <summary>
		/// Job 2. Creates and activates slides for listings that are new since the previous snapshot.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="feedListings">Today's feed for the carousel.</param>
		/// <param name="previousFeedListingIds">Listing ids from the previous snapshot; null when there is none yet.</param>
		/// <param name="outcome">Collects this carousel's counters, alerts and audit entries for the run.</param>
		/// <remarks>
		/// "New" and "activate" are two independent decisions:
		///		new      = present in the feed and absent from the previous snapshot
		///		activate = the listing has an image
		/// A listing that arrives without an image is therefore recorded in the snapshot and never
		/// auto-activates later, even once a photo is added. The agent can still activate it by
		/// hand from the picker. Same for listings beyond the per-run cap.
		/// The snapshot check is also what stops the job resurrecting a slide the agent deleted
		/// manually - the listing is in yesterday's snapshot, so it is not new.
		/// </remarks>
		private async Task AutoActivateNewListingSlidesAsync(SlideSyncContext context, List<ListingES> feedListings,
			IEnumerable<string> previousFeedListingIds, UserSyncOutcome outcome)
		{
			// 1. No baseline means this user has never been seen. Record one and activate nothing,
			//    otherwise the whole feed would look new and land on the carousel at once.
			if (previousFeedListingIds == null)
			{
				outcome.SnapshotBaselineOnly = true;
				AddAuditEntry(context, outcome, SyncActionTypes.SnapshotBaselineOnly, null, null,
					"No previous snapshot - baseline recorded, auto-activation skipped.");
				return;
			}

			var knownIdListings = previousFeedListingIds.ToHashSet(StringComparer.OrdinalIgnoreCase);

			// 2. A listing that already has a slide is not new either.
			var dbSlides = (await GetDbSlidesWithMappingAsync(context.IdAppUser, null, context.WebsiteStudio,
				readOnly: true)).ToList();
			foreach (var idListing in dbSlides.Select(slide => slide.IdListing)
				         .Where(idListing => !string.IsNullOrWhiteSpace(idListing)))
			{
				knownIdListings.Add(idListing);
			}

			// 3. New listings with an image, capped at the per-run limit.
			var newListings = feedListings
				.Where(listing => !string.IsNullOrWhiteSpace(listing?.IdListing))
				.Where(listing => !knownIdListings.Contains(listing.IdListing))
				.Where(ListingFeedHelper.HasImage)
				.Take(context.BackgroundListingSlideCount)
				.ToList();

			if (!newListings.Any())
			{
				return;
			}

			// 4. Create them, already active - a persisted listing slide is always active.
			var createdSlides = await CreateListingSlidesAsync(context, newListings, SlideOrigin.AutoActivated,
				dbSlides);

			foreach (var slide in createdSlides)
			{
				outcome.AutoActivatedSlideIds.Add(slide.IdSlide);
				AddAuditEntry(context, outcome, SyncActionTypes.SlideAutoActivated, slide.IdListing, slide.IdSlide,
					"New listing in the feed.");
			}

			// 5. Agent listings are now present, so brokerage-sourced slides must go.
			if (createdSlides.Any())
			{
				await EnforceMutualExclusivityAsync(context, outcome);
			}
		}

		/// <summary>
		/// Populates an empty carousel with the brokerage's top listings.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="outcome">Collects this carousel's counters, alerts and audit entries for the run.</param>
		/// <remarks>
		/// Only called when the carousel holds no active slides of ANY type - a carousel with an
		/// active custom or location slide is still running something and is left alone.
		/// GetFallbackBrokerListingsFeedAsync is expected to return exactly the requested number of
		/// runnable listings: sales channel, image present, highest price first.
		/// Public so the agent creation flow can seed a new carousel through the same path.
		/// </remarks>
		public async Task<bool> ApplyBrokerFallbackAsync(SlideSyncContext context, UserSyncOutcome outcome)
		{
			// 1. Ask for the brokerage's listings. Scoping is by IdWebsite inside the feed query.
			var brokerListings = (await _listingsBL.GetFallbackBrokerListingsFeedAsync(
				context.ListingsQueryContext, context.FallbackListingCount)).ToList();

			// 2. Nothing runnable came back - alert rather than publish an empty carousel.
			if (!brokerListings.Any())
			{
				outcome.Alerts.Add(SyncAlertTypes.FallbackProducedNoSlides);
				ExceptionLogger.LogException(new CRMException(
					$"MediaCarouselSync: brokerage fallback for IdAppUser {context.IdAppUser} (IdWebsite {context.IdWebsite}) returned no runnable listings. Carousel left empty."));
				return false;
			}

			// 3. Carousel is empty of active slides, but inactive slides of other types may still
			//    be there, so ordering still has to respect them.
			var dbSlides = (await GetDbSlidesWithMappingAsync(context.IdAppUser, null, context.WebsiteStudio,
				readOnly: true)).ToList();
			var createdSlides = await CreateListingSlidesAsync(context, brokerListings, SlideOrigin.BrokerFallback,
				dbSlides);

			foreach (var slide in createdSlides)
			{
				outcome.FallbackSlideIds.Add(slide.IdSlide);
				AddAuditEntry(context, outcome, SyncActionTypes.FallbackApplied, slide.IdListing, slide.IdSlide,
					"Carousel had no active slides.");
			}

			return createdSlides.Any();
		}

		/// <summary>
		/// Removes brokerage-sourced slides once the agent has listings of their own.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="outcome">Collects this carousel's counters, alerts and audit entries for the run.</param>
		/// <remarks>
		/// Agent and brokerage listings are never mixed. Both brokerage origins go - fallback
		/// slides and slides inherited from the brokerage's default agent at creation time.
		/// Public so the UI source-switch flow can call exactly this logic.
		/// </remarks>
		public async Task<bool> EnforceMutualExclusivityAsync(SlideSyncContext context, UserSyncOutcome outcome)
		{
			var brokerSlides = (await GetDbSlidesWithMappingAsync(context.IdAppUser, SlideType.listing.ToString(),
					context.WebsiteStudio, readOnly: true))
				.Where(slide => IsBrokerSourced(slide.SlideOrigin))
				.ToList();

			if (!brokerSlides.Any())
			{
				return false;
			}

			var removed = await DeleteListingSlidesAsync(context, brokerSlides);
			foreach (var slide in removed)
			{
				outcome.MutualExclusivitySlideIds.Add(slide.IdSlide);
				AddAuditEntry(context, outcome, SyncActionTypes.MutualExclusivityCleanup, slide.IdListing,
					slide.IdSlide, "Agent listings present - brokerage slide removed.");
			}

			return outcome.MutualExclusivitySlideIds.Any();
		}

		/// <summary>
		/// Creates listing slides from feed listings, ordered by the user's insertion strategy.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="listings">The feed listings to create slides for.</param>
		/// <param name="slideOrigin">The SlideOrigin stamped on every created slide.</param>
		/// <param name="existingSlides">The carousel's persisted slides, read by the caller.</param>
		/// <returns>The created slides, with their assigned IdSlide values.</returns>
		/// <remarks>
		/// Positioning and the two-batch save (shifted rows, then new rows) are InsertSlidesAsync's
		/// job - the same path the UI takes, so the nightly run cannot place a slide differently from
		/// a click.
		/// </remarks>
		private async Task<List<Slide>> CreateListingSlidesAsync(SlideSyncContext context,
			IEnumerable<ListingES> listings, string slideOrigin, List<Slide> existingSlides)
		{
			var listingsToCreate = listings.ToList();
			var newSlides = Mapper.Map<List<Slide>>(listingsToCreate);

			// 1. Listing slides are created active - there is no inactive state for them.
			foreach (var slide in newSlides)
			{
				slide.IdSlide = 0;
				slide.Type = SlideType.listing.ToString();
				slide.Active = SlideActiveFlag.Active;
				slide.SlideOrigin = slideOrigin;
			}

			// 2. Position among the active slides and insert: shifted rows first (UPDATE), new rows
			//    second (INSERT). InsertSlidesAsync is the same path the UI uses.
			if (!await InsertSlidesAsync(context.IdAppUser, context.WebsiteStudio, existingSlides, newSlides))
			{
				return new List<Slide>();
			}

			// 3. Read back to pick up the assigned IdSlide values.
			var idListingsCreated = listingsToCreate
				.Select(listing => listing.IdListing)
				.ToHashSet(StringComparer.OrdinalIgnoreCase);

			var refreshedSlides = (await GetDbSlidesWithMappingAsync(context.IdAppUser, null, context.WebsiteStudio,
				readOnly: true)).ToList();

			var createdSlides = refreshedSlides.Where(
					slide => slide.IdSlide > 0
					         && !string.IsNullOrWhiteSpace(slide.IdListing)
					         && idListingsCreated.Contains(slide.IdListing))
				.ToList();

			context.ActiveSlidesCount += createdSlides.Count;
			context.ListingSlidesCount += createdSlides.Count;

			return createdSlides;
		}

		/// <summary>
		/// Deletes a set of listing slides for one reason, keeps the counters current and records
		/// one audit row per slide actually removed.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="outcome">Collects this carousel's counters, alerts and audit entries for the run.</param>
		/// <param name="slides">The slides to delete.</param>
		/// <param name="actionType">The SyncActionTypes value recorded for each removed slide.</param>
		/// <param name="details">Free-text detail for the audit rows.</param>
		private async Task RemoveListingSlidesAsync(SlideSyncContext context, UserSyncOutcome outcome,
			List<Slide> slides, string actionType, string details)
		{
			var removed = await DeleteListingSlidesAsync(context, slides);

			foreach (var slide in removed)
			{
				if (actionType == SyncActionTypes.SlideRemovedNoImage)
				{
					outcome.RemovedNoImageSlideIds.Add(slide.IdSlide);
				}
				else
				{
					outcome.RemovedSlideIds.Add(slide.IdSlide);
				}

				AddAuditEntry(context, outcome, actionType, slide.IdListing, slide.IdSlide, details);
			}
		}

		/// <summary>
		/// Bulk-deletes listing slides and returns the ones that are actually gone.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="slides">The slides to delete; only persisted ones (IdSlide above 0) are sent.</param>
		/// <remarks>
		/// The procedure reports how many rows it deleted, not which. When the count matches the
		/// request, every slide went and there is nothing to check. When it does not - a slide
		/// removed by the agent in the UI moments earlier, say - the carousel is re-read once and
		/// the survivors are excluded, so the audit trail only ever records deletions that happened.
		/// Counters move by the confirmed number, not the requested one.
		/// </remarks>
		private async Task<List<Slide>> DeleteListingSlidesAsync(SlideSyncContext context, List<Slide> slides)
		{
			var requested = slides.Where(slide => slide.IdSlide > 0).ToList();
			if (!requested.Any())
			{
				return new List<Slide>();
			}

			var deleted = await BulkDeleteSlidesAsync(context.IdAppUser, requested.Select(slide => slide.IdSlide),
				context.WebsiteStudio);

			if (deleted <= 0)
			{
				return new List<Slide>();
			}

			var removed = requested;
			if (deleted < requested.Count)
			{
				var survivors = (await GetDbSlidesWithMappingAsync(context.IdAppUser, SlideType.listing.ToString(),
						context.WebsiteStudio, readOnly: true))
					.Select(slide => slide.IdSlide)
					.ToHashSet();

				removed = requested.Where(slide => !survivors.Contains(slide.IdSlide)).ToList();
			}

			context.ActiveSlidesCount -= removed.Count;
			context.ListingSlidesCount -= removed.Count;

			return removed;
		}

		/// <summary>
		/// Switches Auto Activate back on for an agent whose listing slides have run out.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="outcome">Collects this carousel's counters, alerts and audit entries for the run.</param>
		/// <remarks>
		/// DisplayOption is a whole-object write, so this reads the current options first and
		/// changes only the one flag.
		/// </remarks>
		private async Task ReEnableAutoActivateAsync(SlideSyncContext context, UserSyncOutcome outcome)
		{
			var displayOption = await GetDisplayOptionAsync(context.IdAppUser, context.WebsiteStudio);
			if (displayOption == null)
			{
				return;
			}

			displayOption.AutoActivate = true;
			if (!await SetDisplayOptionAsync(context.IdAppUser, displayOption, context.WebsiteStudio))
			{
				return;
			}

			outcome.AutoActivateReEnabled = true;
			AddAuditEntry(context, outcome, SyncActionTypes.AutoActivateReEnabled, null, null,
				"Listing slide count reached zero.");

			ExceptionLogger.LogInfo(new CRMException(
				$"MediaCarouselSync: Auto Activate re-enabled for IdAppUser {context.IdAppUser}."));
		}

		/// <summary>
		/// Whether a slide's origin marks it as the brokerage's rather than the agent's own choice: a
		/// fallback slide, or one inherited from the default agent at creation. These are the slides
		/// mutual exclusivity removes once the agent has listings of their own.
		/// </summary>
		/// <param name="slideOrigin">The slide's SlideOrigin.</param>
		private static bool IsBrokerSourced(string slideOrigin)
			=> string.Equals(slideOrigin, SlideOrigin.BrokerFallback, StringComparison.OrdinalIgnoreCase)
			   || string.Equals(slideOrigin, SlideOrigin.InheritedFromDefaultAgent, StringComparison.OrdinalIgnoreCase);

		/// <summary>
		/// Records one audit row for the run, stamped with the carousel's identity.
		/// </summary>
		/// <param name="context">The carousel and the run the row belongs to.</param>
		/// <param name="outcome">The outcome the row is added to.</param>
		/// <param name="actionType">The SyncActionTypes value for the row.</param>
		/// <param name="idListing">The listing concerned, if any.</param>
		/// <param name="idSlide">The slide concerned, if any.</param>
		/// <param name="details">Free-text detail.</param>
		private static void AddAuditEntry(SlideSyncContext context, UserSyncOutcome outcome,
			string actionType, string idListing, int? idSlide, string details)
			=> outcome.AuditEntries.Add(new SyncAuditEntry
			{
				IdRun = context.IdRun,
				IdAppUser = context.IdAppUser,
				IdWebsite = context.IdWebsite,
				IsAgent = context.IsAgent,
				ActionType = actionType,
				IdListing = idListing,
				IdSlide = idSlide,
				Details = details
			});
	}
}
