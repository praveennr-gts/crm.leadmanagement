using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class MediaCarouselBL : BaseBL, IMediaCarouselBL
	{
		/// <summary>
		/// Throttling strategy options:
		/// * 15 min (recommended)	=>	Normal dashboard usage
		/// * 30–60 min			=>	Large ES feeds
		/// * Once per day	=>	Very heavy processing
		/// * Background job only	=>	Enterprise scale
		/// </summary>
		private static readonly TimeSpan ListingFeedCheckThrottle = TimeSpan.FromMinutes(60);

		private readonly IMediaCarouselDAL _mediaCarouselDAL;
		private readonly IListingsBL _listingsBL;
		private readonly IAdminToolBL _adminToolBL;
		private readonly IWebsiteManagementDAL _websiteManagementDAL;

		public MediaCarouselBL(IMediaCarouselDAL mediaCarouselDAL, IListingsBL listingsBL,
			IAdminToolBL adminToolBL, IWebsiteManagementDAL websiteManagementDAL)
		{
			_mediaCarouselDAL = mediaCarouselDAL;
			_listingsBL = listingsBL;
			_adminToolBL = adminToolBL;
			_websiteManagementDAL = websiteManagementDAL;
		}


		/// <summary>
		/// Get the slides for Broker's Media Carousel
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="type">the parameter send from UI</param>
		/// <returns></returns>
		public async Task<IEnumerable<Slide>> GetBrokerSlidesAsync(int idAppUser, string type = null)
		{
			// if the user preselected listing slides only
			if (type == SlideType.listing.ToString())
			{
				return await GetListingSlidesAsync(idAppUser, false);
			}

			// if the user preselected any other type, get them directly from DB (this was the old functionality)
			var dbSlides = await GetDbSlidesWithMappingAsync(idAppUser, type, false);
			if (!string.IsNullOrWhiteSpace(type))
			{
				return dbSlides;
			}

			// if the type is null, from the slides from the DB, remove all listing slides
			var nonListingSlides = dbSlides.Where(s => s.Type != SlideType.listing.ToString()).ToList();

			// get the listing slides from the new functionality, and
			var listingSlides = (await GetListingSlidesAsync(idAppUser, false)).ToList();

			// merge it with the rest of the slides.
			return nonListingSlides.Concat(listingSlides);
		}

		/// <summary>
		/// New method for getting the listing slides directly from ES Feed for Media Carousel
		/// Note: Used only on Broker side for now, but needs to be implemented for Agents as well
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="isAgent"></param>
		/// <returns></returns>
		public async Task<IEnumerable<Slide>> GetListingSlidesAsync(int idAppUser, bool isAgent)
		{
			// get and process the ES feed listings
			var myExclusiveListings = (await _listingsBL.GetExclusiveListingsFeedAsync()).ToList();
			if (!myExclusiveListings.Any())
			{
				return new List<Slide>();
			}

			var listingSlides = Mapper.Map<List<Slide>>(myExclusiveListings);

			var feedListingSlides = SlideHelper.ProcessListingSlidesFromFeed(listingSlides).ToList();

			// get and map the active listing slides from the DB
			var dbListingSlideInfos = await GetDbSlidesAsync(idAppUser, SlideType.listing.ToString(),
				isAgent);
			if (!dbListingSlideInfos.Any())
			{
				return feedListingSlides;
			}

			var dbListingSlides = Mapper.Map<IEnumerable<Slide>>(dbListingSlideInfos);
			var dbActiveListingSlides = dbListingSlides
				.Where(s => string.Equals(s.Active?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
				.ToList();


			// get the slides from the DB that are still available in the current ES feed
			var activeSlides = SlideComparer.GetCommonSlides(dbActiveListingSlides, feedListingSlides);

			// get the slides that are in the ES feed but are not in in the DB
			var inactiveSlides = SlideComparer.GetUniqueSlides(feedListingSlides, dbActiveListingSlides);

			return SlideComparer.CombineListingSlides(activeSlides, inactiveSlides);
		}


		/// <summary>
		/// Old method for getting the listing slides for Media Carousel - used only on Agent side now
		/// </summary>
		/// <param name="user">the logged-in user</param>
		/// <param name="type">the parameter send from UI</param>
		/// <param name="adminApiUrl">URL used for retrieving neighborhood slides</param>
		/// <returns></returns>
		/// [Obsolete ("We'll need to implement something similar to GetBrokerSlidesAsync that return listing slides from current feed and not from old DB data.")]
		public async Task<IEnumerable<Slide>> GetAgentSlidesAsync(ApplicationUser user, string type = null,
			string adminApiUrl = null)
		{
			var dbSlides = (await GetDbSlidesWithMappingAsync(user.IdAppUser, type, !user.IsBroker)).ToList();

			// if the user preselected any type, get them directly from DB (this was the old functionality)
			if (type != null)
			{
				return dbSlides;
			}

			return await InitializeListingNeighborhoodSlides(user, adminApiUrl, dbSlides)
				? await GetDbSlidesWithMappingAsync(user.IdAppUser, type, !user.IsBroker)
				: dbSlides;
		}


		public async Task<IEnumerable<Location>> GetVideoLocationsAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _mediaCarouselDAL.GetVideoLocationsAsync(idAppUser, isAgent);

			return Mapper.Map<List<Location>>(result);
		}

		public async Task<IEnumerable<Slide>> GetVideosByLocationAsync(int idAppUser, int idRegion, bool isAgent = true)
		{
			var result = await _mediaCarouselDAL.GetVideosByLocationAsync(idAppUser, idRegion, isAgent);

			return Mapper.Map<List<Slide>>(result);
		}


		/// <summary>
		/// Handles the status retrieval for the AutoActivate new listing slides option for Broker's Media Carousel
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <returns></returns>
		public async Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser)
			=> await _mediaCarouselDAL.GetAutoActivateNewListingSlidesAsync(idAppUser);

		/// <summary>
		/// Handles the enable/disable for the AutoActivate new listing slides option for Broker's Media Carousel
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="autoActivate"></param>
		/// <returns></returns>
		public async Task<bool> AutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate)
		{
			// persist AutoActivate flag in DB
			if (await _mediaCarouselDAL.SetAutoActivateNewListingSlidesAsync(idAppUser, autoActivate) <= 0)
			{
				return false;
			}

			if (!autoActivate)
			{
				// clear FeedListingIds (set it to NULL in the DB) when disabling
				await _mediaCarouselDAL.SetFeedListingIdsAsync(idAppUser, null);
				return true;
			}

			// AutoActivate was just turned ON:

			// initialize FeedListingIds snapshot from current ES feed
			var myExclusiveListings = await _listingsBL.GetExclusiveListingsFeedAsync();

			var feedIds = myExclusiveListings
				.Select(l => l.IdListing)
				.Where(id => !string.IsNullOrWhiteSpace(id))
				.Distinct(StringComparer.OrdinalIgnoreCase);

			var feedIdsCsv = string.Join(",", feedIds);

			await _mediaCarouselDAL.SetFeedListingIdsAsync(idAppUser, feedIdsCsv);
			return true;
		}

		/// <summary>
		/// Handles the ES feed check and the update for the FeedListingIds field for Broker's Media Carousel
		/// </summary>
		/// <remarks>
		/// When to call CheckNewFeedListings - Best options:
		///   * Scheduled background job(ideal)
		///   * After ES feed refresh
		///   * Broker login / dashboard load(with throttling)
		///   ! Do NOT call it from AutoActivateNewListingSlidesAsync
		/// </remarks>
		/// <param name="idAppUser"></param>
		/// <returns></returns>
		public async Task<bool> CheckNewFeedListings(int idAppUser)
		{
			// 1. Check if AutoActivate is enabled
			var isAutoActivateEnabled = await _mediaCarouselDAL.GetAutoActivateNewListingSlidesAsync(idAppUser);
			if (!isAutoActivateEnabled)
			{
				return true;
			}

			// 2. load previous saved feed IDs (FeedListingIds) via the new SP from the DB
			var oldFeedListingsIds = await _mediaCarouselDAL.GetFeedListingIdsAsync(idAppUser) ?? string.Empty;

			// parse CSV string to a list of IDs (trimming spaces just in case)
			var oldIds = oldFeedListingsIds
				.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(x => x.Trim())
				.ToHashSet(StringComparer.OrdinalIgnoreCase);

			// 3. load current ES feed IDs - process the ES feed listings
			var myExclusiveListings = (await _listingsBL.GetExclusiveListingsFeedAsync()).ToList();
			var newIds = myExclusiveListings
				.Select(l => l.IdListing)
				.Where(id => !string.IsNullOrWhiteSpace(id))
				.ToHashSet(StringComparer.OrdinalIgnoreCase);

			// 4. Detect newly added listings
			var newlyAdded = newIds.Except(oldIds).ToHashSet(StringComparer.OrdinalIgnoreCase);

			// for new IDs, if any
			if (!newlyAdded.Any())
			{
				return true;
			}

			// 5. Build listing slides from ES feed for the newly added listings
			var newListings = myExclusiveListings.Where(l => newlyAdded.Contains(l.IdListing)).ToList();
			var newListingSlides = Mapper.Map<List<Slide>>(newListings);

			if (newListingSlides.Any())
			{
				foreach (var slide in newListingSlides)
				{
					slide.IdSlide = 0;
					slide.Type = SlideType.listing.ToString();
					slide.Active = "N";
				}

				// 6. Save new listing slides to DB
				await SaveSlidesAsync(idAppUser, newListingSlides, false);

				// 7. Fetch DB saved listing slides to get IdSlide values
				var dbListingSlides = (await GetDbSlidesAsync(
					idAppUser, SlideType.listing.ToString(), false)).ToList();

				// 8. Activate only the newly added listing slides
				foreach (var dbSlide in dbListingSlides
					         .Where(s => s.IdSlide > 0 &&
					                     newlyAdded.Contains(s.IdListing)))
				{
					//TODO: replace with bulk activation SP (multiple IDs at once).
					await _mediaCarouselDAL.SlidesActivationByIdAsync(idAppUser, true, dbSlide.IdSlide, false);
				}
			}

			// 9. Update feed snapshot
			var newFeedListingsIds = string.Join(",", newIds);
			await _mediaCarouselDAL.SetFeedListingIdsAsync(idAppUser, newFeedListingsIds);

			/*
			 * Notifications / Events:
			 *		After auto-activating new slides, raise an event/response/flag back to FE so a modal/notification can be shown to the user.
			 *		Provide slide IDs in the response so FE can link directly to them/MediaCarousel.
			 */

			return true;
		}

		/// <summary>
		/// Dashboard after-load should only trigger, never decide.
		/// The backend owns throttling, safety, and correctness.
		/// </summary>
		/// <remarks>
		/// This should replace the call for <see cref="CheckNewFeedListings" /> in MediaCarouselHandler.ashx/CheckNewFeedListings action, if throttled is approved.
		/// </remarks>
		/// <param name="idAppUser"></param>
		/// <returns></returns>
		public async Task<bool> CheckNewFeedListingsThrottled(int idAppUser)
		{
			// 1. Check AutoActivate flag first (cheap)
			var isAutoActivateEnabled = await _mediaCarouselDAL.GetAutoActivateNewListingSlidesAsync(idAppUser);
			if (!isAutoActivateEnabled)
			{
				return true;
			}

			// 2. Read last execution time
			var lastCheckUtc = await _mediaCarouselDAL.GetLastFeedListingIdsCheckUtcAsync(idAppUser);

			// 3. Throttle
			if (lastCheckUtc.HasValue && DateTime.UtcNow - lastCheckUtc.Value < ListingFeedCheckThrottle)
			{
				return true; // silently skip
			}

			// 4. Update timestamp FIRST (prevents concurrent runs)
			await _mediaCarouselDAL.SetLastFeedListingIdsCheckUtcAsync(idAppUser, DateTime.UtcNow);

			// 5. Execute actual logic
			return await CheckNewFeedListings(idAppUser);
		}

		/// <summary>
		/// Reconciles a single user's listing slides against the current ES feed.
		/// Always deletes stale active listing slides (slides whose IdListing is no
		/// longer in the feed). Adds new listing slides only when AutoActivate is
		/// enabled for that user. Updates the FeedListingIds snapshot whenever
		/// anything changes. Returns a <see cref="UserSyncOutcome"/> describing
		/// exactly what was changed.
		/// </summary>
		/// <remarks>
		/// Designed for batch / scheduled use (e.g., the Media Carousel sync service).
		/// Takes a <see cref="ListingsQueryContext"/> so it can run without an
		/// authenticated logged-in user. Takes <paramref name="autoActivateEnabled"/>
		/// as an input to avoid an extra DB roundtrip — the scheduler already knows
		/// the value from sp_GetActiveAgentsAndBrokers.
		/// </remarks>
		/// <param name="idAppUser">The user whose slides are being reconciled.</param>
		/// <param name="isAgent">True for agent users, false for brokers.</param>
		/// <param name="autoActivateEnabled">Whether the user is opted-in to auto-activate.</param>
		/// <param name="context">The listings query context built from the SP row.</param>
		/// <returns>A <see cref="UserSyncOutcome"/> with the IDs of slides actually added and deleted.</returns>
		public async Task<UserSyncOutcome> SyncListingSlidesAsync(int idAppUser, bool isAgent, bool autoActivateEnabled,
			ListingsQueryContext context)
		{
			var outcome = new UserSyncOutcome
			{
				IdAppUser = idAppUser,
				IsAgent = isAgent,
				AutoActivateEnabled = autoActivateEnabled
			};

			// 1. Fetch the current ES feed for this user
			var myExclusiveListings = (await _listingsBL.GetExclusiveListingsFeedAsync(context)).ToList();

			// build feed-side IdListing set (case-insensitive, IdListing is a string)
			var feedIdListings = myExclusiveListings.Select(l => l.IdListing)
				.Where(id => !string.IsNullOrWhiteSpace(id))
				.ToHashSet(StringComparer.OrdinalIgnoreCase);

			// 2. Load currently-active DB listing slides for this user
			var dbListingSlideInfos = await _mediaCarouselDAL.GetSlidesAsync(
				idAppUser, SlideType.listing.ToString(), isAgent);
			var dbListingSlides = (Mapper.Map<IEnumerable<Slide>>(dbListingSlideInfos)
			                       ?? new List<Slide>())
				.Where(s => string.Equals(s.Active?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
				.ToList();

			// 3. DELETE PASS — always runs, regardless of AutoActivate
			//    Stale = DB-active slide whose IdListing is no longer in the feed.
			var staleSlides = dbListingSlides
				.Where(s => !feedIdListings.Contains(s.IdListing ?? string.Empty))
				.ToList();

			foreach (var stale in staleSlides)
			{
				// TODO: replace with bulk delete SP (multiple IDs at once)
				var rows = await _mediaCarouselDAL.DeleteSlideAsync(idAppUser, stale.IdSlide, isAgent);
				if (rows > 0)
				{
					outcome.DeletedSlideIds.Add(stale.IdSlide);
				}
			}

			// 4. ADD PASS — only for users opted-in to AutoActivate
			if (autoActivateEnabled)
			{
				var dbIdListings = dbListingSlides
					.Select(s => s.IdListing)
					.Where(id => !string.IsNullOrWhiteSpace(id))
					.ToHashSet(StringComparer.OrdinalIgnoreCase);

				var newListings = myExclusiveListings
					.Where(l => !string.IsNullOrWhiteSpace(l.IdListing) && !dbIdListings.Contains(l.IdListing))
					.ToList();

				if (newListings.Any())
				{
					var newListingSlides = Mapper.Map<List<Slide>>(newListings);
					foreach (var slide in newListingSlides)
					{
						slide.IdSlide = 0;
						slide.Type = SlideType.listing.ToString();
						slide.Active = "N";
					}

					// Save new slides
					await SaveSlidesAsync(idAppUser, newListingSlides, isAgent);

					// Fetch back to learn assigned IdSlide values, then activate the new ones
					var refreshedDbSlides = (await GetDbSlidesAsync(idAppUser, SlideType.listing.ToString(), isAgent)).ToList();

					var newIdListingsSet = newListings.Select(l => l.IdListing).ToHashSet(StringComparer.OrdinalIgnoreCase);

					foreach (var dbSlide in refreshedDbSlides
						         .Where(s => s.IdSlide > 0
						                     && !string.IsNullOrWhiteSpace(s.IdListing)
						                     && newIdListingsSet.Contains(s.IdListing)))
					{
						// TODO: replace with bulk activation SP (multiple IDs at once)
						var rows = await _mediaCarouselDAL.SlidesActivationByIdAsync(idAppUser, true, dbSlide.IdSlide, isAgent);
						if (rows > 0)
						{
							outcome.AddedSlideIds.Add(dbSlide.IdSlide);
						}
					}
				}
			}

			// 5. Update FeedListingIds snapshot if anything changed
			//    TODO: GetFeedListingIdsAsync/SetFeedListingIdsAsync only exist on the BROKER side today.
			//    Agents will need analogous SPs when the agent UI part ships.
			//    For now we only update the snapshot for brokers.
			if (!isAgent && outcome.WasModified)
			{
				var feedIdsCsv = string.Join(",", myExclusiveListings
					.Select(l => l.IdListing)
					.Where(id => !string.IsNullOrWhiteSpace(id))
					.Distinct(StringComparer.OrdinalIgnoreCase));
				await _mediaCarouselDAL.SetFeedListingIdsAsync(idAppUser, feedIdsCsv);
			}

			return outcome;
		}

		/// <summary>
		/// Handles the status retrieval for the HasNewListingsBeenAdded field for Broker's Media Carousel
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <returns></returns>
		public async Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser)
			=> await _mediaCarouselDAL.GetHasNewListingsBeenAddedAsync(idAppUser);

		/// <summary>
		/// Handles the status update for the HasNewListingsBeenAdded field for Broker's Media Carousel
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		public async Task<bool> SetHasNewListingsBeenAddedAsync(int idAppUser, bool status)
			=> await _mediaCarouselDAL.SetHasNewListingsBeenAddedAsync(idAppUser, status) > 0;

		/// <summary>
		/// Handles Broker's slides activation adn deactivation actions, with listing slides from ES Feed
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idSlide"></param>
		/// <param name="allSlides"></param>
		/// <param name="allListingSlides"></param>
		/// <param name="allNeighborhoodSlides"></param>
		/// <param name="allCustomSlides"></param>
		/// <param name="activateSlides"></param>
		/// <returns></returns>
		public async Task<bool> BrokerSlidesActivationAsync(int idAppUser, int? idSlide, bool? allSlides,
			bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides)
		{
			if (!activateSlides)
			{
				return idSlide.HasValue
					? await _mediaCarouselDAL.SlidesActivationByIdAsync(idAppUser, false, idSlide.Value, false) > 0
					: allSlides.HasValue
						? await _mediaCarouselDAL.SlidesActivationAllAsync(idAppUser, false, false) > 0
						: await _mediaCarouselDAL.SlidesActivationByTabAsync(idAppUser, false,
							allListingSlides, allNeighborhoodSlides, allCustomSlides, false) > 0;
			}

			// check if the activated slide is listing in the BE, and if so, we need to save it to the DB before activating it
			var listingSlides = (await GetListingSlidesAsync(idAppUser, false)).ToList();

			//check if idSlide is a listing slide
			if (idSlide.HasValue)
			{
				if (listingSlides.ContainsIdSlide(idSlide.Value))
				{
					var selectedSlide = listingSlides.GetSlideByIdSlide(idSlide.Value);
					if (selectedSlide != null &&
					    selectedSlide.IdSlide == SlideHelper.GetIdSlideFromIdListing(selectedSlide.IdListing))
					{
						selectedSlide.IdSlide = 0;
						// TODO - in DB: refactor SP so when saving a slide to return IdSlide, so we don't do a second query to DB
						var wasSlideSaved = await SaveSlidesAsync(idAppUser, selectedSlide, false);
						if (wasSlideSaved)
						{
							// get and map the active listing slides from the DB
							var dbListingSlideInfos = (await GetDbSlidesAsync(
								idAppUser, SlideType.listing.ToString(), false)).ToList();
							if (dbListingSlideInfos.Any())
							{
								var savedListingSlide = dbListingSlideInfos.FirstOrDefault(
									s => string.Equals(s.IdListing, selectedSlide.IdListing,
										StringComparison.OrdinalIgnoreCase));
								if (savedListingSlide != null && savedListingSlide.IdSlide > 0)
								{
									return await _mediaCarouselDAL.SlidesActivationByIdAsync(
										idAppUser, true, savedListingSlide.IdSlide, false) > 0;
								}
							}
						}
					}
				}
				else
				{
					return await _mediaCarouselDAL.SlidesActivationByIdAsync(idAppUser, true, idSlide.Value, false) > 0;
				}
			}

			if (allSlides.HasValue)
			{
				// check if there are any listing slides and save them all
				if (listingSlides.Any())
				{
					foreach (var slide in listingSlides)
					{
						slide.IdSlide = 0;
					}

					await SaveSlidesAsync(idAppUser, listingSlides, false);
				}

				return await _mediaCarouselDAL.SlidesActivationAllAsync(idAppUser, true, false) > 0;
			}

			// check if all listing slides need to be activated, if it's so, check if there are any listing slides in the current feed, and save them all
			if (allListingSlides && listingSlides.Any())
			{
				// check if there are any listing slides and save them all
				if (listingSlides.Any())
				{
					foreach (var slide in listingSlides)
					{
						slide.IdSlide = 0;
					}
				}

				await SaveSlidesAsync(idAppUser, listingSlides, false);
			}

			return await _mediaCarouselDAL.SlidesActivationByTabAsync(idAppUser, true,
				allListingSlides, allNeighborhoodSlides, allCustomSlides, false) > 0;
		}


		/// <summary>
		/// Old Slide's Activation function that is being used only for Agent's slides activation adn deactivation for now,
		/// until we'll implement the listing slides from ES Feed here too
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idSlide"></param>
		/// <param name="allSlides"></param>
		/// <param name="allListingSlides"></param>
		/// <param name="allNeighborhoodSlides"></param>
		/// <param name="allCustomSlides"></param>
		/// <param name="activateSlides"></param>
		/// <param name="isAgent"></param>
		/// <returns></returns>
		/// [Obsolete]
		public async Task<bool> SlidesActivationAsync(int idAppUser, int? idSlide, bool? allSlides,
			bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides,
			bool isAgent = true)
			=> idSlide.HasValue
				? await _mediaCarouselDAL.SlidesActivationByIdAsync(
					idAppUser, activateSlides, idSlide.Value, isAgent) > 0
				: allSlides.HasValue
					? await _mediaCarouselDAL.SlidesActivationAllAsync(idAppUser, activateSlides, isAgent) > 0
					: await _mediaCarouselDAL.SlidesActivationByTabAsync(idAppUser, activateSlides,
						allListingSlides, allNeighborhoodSlides, allCustomSlides, isAgent) > 0;

		public async Task<bool> ReorderSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo, bool isAgent = true)
		{
			var allSlides = isAgent 
				? (await GetAgentSlidesAsync(user)).ToList()
				: (await GetBrokerSlidesAsync(user.IdAppUser)).ToList();

            // check for index out of bounds and for no slides
            if (idSlide <= 0 || newOrderNo <= 0 || !allSlides.Any())
			{
				return false;
			}

			// get slide for requested idSlide
			var reorderedSlide = allSlides.FirstOrDefault(slide => slide.IdSlide == idSlide);
			if (reorderedSlide == null)
			{
				return false;
			}

			// if slide already on order no position, return true
			if (reorderedSlide.OrderNo == newOrderNo)
			{
				return true;
			}

			// order slides in an array
			var orderedSlides = allSlides.OrderBy(s => s.OrderNo).ToArray();
			if (newOrderNo > orderedSlides.Length)
			{
				return false;
			}

			// make sure you have consecutive values for order numbers
			for (var slideIndex = 0; slideIndex < orderedSlides.Length; slideIndex++)
			{
				orderedSlides[slideIndex].OrderNo = slideIndex + 1;
			}

			// if slide already on order no position, return true
			if (reorderedSlide.OrderNo == newOrderNo)
			{
				return true;
			}

			// make room for new order
			if (newOrderNo < reorderedSlide.OrderNo)
			{
				for (var i = newOrderNo - 1; i < reorderedSlide.OrderNo - 1; i++)
				{
					orderedSlides[i].OrderNo++;
				}
			}
			else
			{
				for (var i = reorderedSlide.OrderNo; i < newOrderNo; i++)
				{
					orderedSlides[i].OrderNo--;
				}
			}

			// place element on newOrderNo position and save list
			reorderedSlide.OrderNo = newOrderNo;
			return await SaveSlidesAsync(user.IdAppUser, orderedSlides.ToList(), isAgent);
		}

		public async Task<bool> SetDisplayOptionAsync(int idAppUser, DisplayOption displayOption, bool isAgent = true)
		{
			var displayOptionInfo = Mapper.Map<DisplayOptionInfo>(displayOption);
			return await _mediaCarouselDAL.SetDisplayOptionAsync(idAppUser, displayOptionInfo, isAgent) > 0;
		}

		public async Task<DisplayOption> GetDisplayOptionAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _mediaCarouselDAL.GetDisplayOptionAsync(idAppUser, isAgent);
			var savedDisplayOption = Mapper.Map<DisplayOption>(result);

			var currentDisplayOption = new DisplayOption();

			if (!string.IsNullOrWhiteSpace(savedDisplayOption.ActiveMedia))
			{
				currentDisplayOption.ActiveMedia = savedDisplayOption.ActiveMedia;
			}

			if (!string.IsNullOrWhiteSpace(savedDisplayOption.Listing))
			{
				currentDisplayOption.Listing = savedDisplayOption.Listing;
			}

			if (!string.IsNullOrWhiteSpace(savedDisplayOption.Neighborhood))
			{
				currentDisplayOption.Neighborhood = savedDisplayOption.Neighborhood;
			}

			if (!string.IsNullOrWhiteSpace(savedDisplayOption.Custom))
			{
				currentDisplayOption.Custom = savedDisplayOption.Custom;
			}

			if (savedDisplayOption.AutoActivate.HasValue)
			{
				currentDisplayOption.AutoActivate = savedDisplayOption.AutoActivate;
			}

			if (savedDisplayOption.AutoUpdateListings.HasValue)
			{
				currentDisplayOption.AutoUpdateListings = savedDisplayOption.AutoUpdateListings;
			}

			if (savedDisplayOption.UseMediaInRandomOrder.HasValue)
			{
				currentDisplayOption.UseMediaInRandomOrder = savedDisplayOption.UseMediaInRandomOrder;
			}

			return currentDisplayOption;
		}

		public async Task<bool> DeleteSlideAsync(int idAppUser, int idSlide, bool isAgent = true)
		{
			// TODO: CLM-16486
			// on deleteSlide action you should make sure you delete image when type === "custom".
			// the image was generated on the FE using "/serviceProxy/awsService/uploadpublicmulti" and send the "imageUrl".
			return await _mediaCarouselDAL.DeleteSlideAsync(idAppUser, idSlide, isAgent) > 0;
		}

		public async Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser, string idListing,
			bool isAgent = true)
		{
			var slideInfos = await _mediaCarouselDAL.GetListingSlideSettingsAsync(idAppUser, idListing, isAgent);
			var result = Mapper.Map<List<Slide>>(slideInfos);
			return result;
		}

		public async Task<int> SetSlideSettingsAsync(int idAppUser, Slide slide, bool isAgent = true)
		{
			var slideInfo = Mapper.Map<SlideInfo>(slide);
			return (await _mediaCarouselDAL.SetSlideSettingsAsync(idAppUser, slideInfo, isAgent)).FirstOrDefault();
		}

		public async Task<bool> SetImageSlideSettingsAsync(int idAppUser, int? idSlide, string title,
			string clickThroughLink, string imageUrl, int orderNo, bool isAgent = true)
			=> await _mediaCarouselDAL.SetImageSlideSettingsAsync(idAppUser, idSlide, title,
				clickThroughLink, imageUrl, orderNo, isAgent) > 0;

		public async Task<bool> SetVideoSlideSettingsAsync(int idAppUser, int? idSlide, string title,
			string clickThroughLink, string imageUrl, string videoUrl, int orderNo, bool isAgent = true)
			=> await _mediaCarouselDAL.SetVideoSlideSettingsAsync(idAppUser, idSlide, title,
				clickThroughLink, imageUrl, videoUrl, orderNo, isAgent) > 0;


		private async Task<IEnumerable<SlideInfo>> GetDbSlidesAsync(int idAppUser, string type, bool isAgent)
			=> await _mediaCarouselDAL.GetSlidesAsync(idAppUser, type, isAgent);

		private async Task<IEnumerable<Slide>> GetDbSlidesWithMappingAsync(int idAppUser, string type, bool isAgent)
			=> await GetDbSlidesAsync(idAppUser, type, isAgent) is var slides && slides.Any()
				? Mapper.Map<IEnumerable<Slide>>(slides)
				: Enumerable.Empty<Slide>();


		private async Task<bool> InitializeListingNeighborhoodSlides(ApplicationUser user, string adminApiUrl,
			List<Slide> dbSlides)
		{
			var initSlides = false;

            // TODO: When adding feed listings to agent - Check if AutoActivate is enabled
            //var isAutoActivateEnabled = await _mediaCarouselDAL.GetAutoActivateNewListingSlidesAsync(user.IdAppUser);

            // check DB slides for listings
            if (dbSlides.ContainsNotSlideType(SlideType.listing)) // && isAutoActivateEnabled
            {
				// if it's true, there are no listing slides in the DB, so it needs to be initialized
				initSlides = await InitListingSlidesAsync(user.IdAppUser, !user.IsBroker);
			}

			// check DB slides for neighborhoods
			if (adminApiUrl != null && !dbSlides.ContainsNotSlideType(SlideType.neighborhood))
			{
				// if it's true, there are no neighborhood slides in the DB, so it needs to be initialized - only if the website wasn't published yet
				var pDate = await _websiteManagementDAL.GetLastPublishDate(user.IdAppUser, !user.IsBroker);
				if (pDate == null)
				{
					initSlides = initSlides || await InitNeighborhoodSlidesAsync(user, adminApiUrl, !user.IsBroker);
				}
			}

			return initSlides;
		}

		private async Task<bool> InitListingSlidesAsync(int idAppUser, bool isAgent = true)
		{
			var myListings = (await _listingsBL.GetExclusiveListingsFeedAsync()).ToList();
			if (!myListings.Any())
			{
				return false;
			}

			var listingSlides = Mapper.Map<IEnumerable<Slide>>(myListings).ToList();

			foreach (var slide in listingSlides)
			{
				slide.Type = SlideType.listing.ToString();
				slide.Active = "Y";
			}

			return await SaveSlidesAsync(idAppUser, listingSlides, isAgent);
		}

		private async Task<bool> InitNeighborhoodSlidesAsync(ApplicationUser user, string adminApiUrl,
			bool isAgent = true)
		{
			var affinitySlides = (await _adminToolBL.GetPremiumAgentWebsiteFromAffinityAsync(
					adminApiUrl, user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAgent))
				?.slides;
			if (affinitySlides == null)
			{
				return false;
			}

			var neighborhoodAffinitySlides = affinitySlides.Where(i => i.IsNeighborhood);
			if (!neighborhoodAffinitySlides.Any())
			{
				return false;
			}

			var slides = Mapper.Map<IEnumerable<Slide>>(neighborhoodAffinitySlides).ToList();

			foreach (var slide in slides)
			{
				slide.Type = SlideType.neighborhood.ToString();
			}

			return await SaveSlidesAsync(user.IdAppUser, slides, isAgent);
		}

		private async Task<bool> SaveSlidesAsync(int idAppUser, Slide slide, bool isAgent = true)
			=> await SaveSlidesAsync(idAppUser, new List<Slide> { slide }, isAgent);

		private async Task<bool> SaveSlidesAsync(int idAppUser, IEnumerable<Slide> slides, bool isAgent = true)
		{
			var slidesInfo = Mapper.Map<List<SlideInfo>>(slides);

			return await _mediaCarouselDAL.SaveSlidesAsync(idAppUser, slidesInfo, isAgent) > 0;
		}
	}
}
