using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// Shared setup for the Media Carousel sync fixtures.
	/// </summary>
	/// <remarks>
	/// The reconciliation is a multi-step conversation with the DAL - read slides, delete some,
	/// save new ones, read them back to learn their ids - so a plain Setup().Returns() per method
	/// cannot express it. The mock is backed by a slide list that behaves like the table: saves
	/// assign ids, deletes remove rows, reads see the result. Tests then arrange a starting state
	/// and assert the final one.
	/// </remarks>
	public abstract class MediaCarouselSyncTestBase
	{
		protected const int IdAppUser = 1001;
		protected const int IdWebsite = 55;
		protected const string ListingType = "listing";
		protected const string CustomType = "custom";
		protected const string NeighborhoodType = "neighborhood";

		public Mock<IAgentWebsiteMediaCarouselDAL> agentWebsiteDAL;
		public Mock<IBrokerWebsiteMediaCarouselDAL> brokerWebsiteDAL;
		public Mock<IListingsBL> listingsBL;
		public Mock<IAdminToolBL> adminToolBL;
		public Mock<IWebsiteManagementDAL> websiteManagementDAL;
		public Mock<IFeedSnapshotDAL> feedSnapshotDAL;
		public MediaCarouselBL mediaCarouselBL;

		/// <summary>Stands in for the slides table.</summary>
		protected List<SlideInfo> slidesInDb;

		/// <summary>What GetDisplayOptionAsync returns; tests can change it before acting.</summary>
		protected DisplayOptionInfo displayOption;

		/// <summary>Snapshot rows written during the run, so tests can assert what was recorded.</summary>
		protected List<string> savedSnapshot;

		private int _nextIdSlide;

		protected void SetupMediaCarouselBL()
		{
			slidesInDb = new List<SlideInfo>();
			savedSnapshot = null;
			_nextIdSlide = 500;

			displayOption = new DisplayOptionInfo
			{
				AutoActivate = false,
				UseMediaInRandomOrder = false
			};

			agentWebsiteDAL = new Mock<IAgentWebsiteMediaCarouselDAL>();
			brokerWebsiteDAL = new Mock<IBrokerWebsiteMediaCarouselDAL>();
			listingsBL = new Mock<IListingsBL>();
			adminToolBL = new Mock<IAdminToolBL>();
			websiteManagementDAL = new Mock<IWebsiteManagementDAL>();
			feedSnapshotDAL = new Mock<IFeedSnapshotDAL>();

			// Two studio DALs with identical method names, both backed by the same in-memory
			// table. The business layer picks the studio; a test arranges either kind of user and
			// sees one consistent set of slides either way.
			SetupStudio(agentWebsiteDAL);
			SetupStudio(brokerWebsiteDAL);

			feedSnapshotDAL
				.Setup(dal => dal.SaveSnapshotAsync(It.IsAny<int>(), It.IsAny<bool>(),
					It.IsAny<System.DateTime>(), It.IsAny<IEnumerable<string>>()))
				.ReturnsAsync((int idAppUser, bool isAgent, System.DateTime date, IEnumerable<string> idListings) =>
				{
					savedSnapshot = idListings.ToList();
					return savedSnapshot.Count;
				});

			mediaCarouselBL = new MediaCarouselBL(agentWebsiteDAL.Object, brokerWebsiteDAL.Object, listingsBL.Object,
				adminToolBL.Object, websiteManagementDAL.Object, feedSnapshotDAL.Object);
		}

		// ---- arrangement helpers ---------------------------------------------

		protected SlideSyncContext BuildContext(bool isAgent = true, bool autoActivateEnabled = false,
			bool useMediaInRandomOrder = false, int activeSlidesCount = 0, int listingSlidesCount = 0,
			string listingSource = null)
			=> new SlideSyncContext
			{
				IdAppUser = IdAppUser,
				IdWebsite = IdWebsite,
				IsAgent = isAgent,
				WebsiteStudio = isAgent ? WebsiteStudio.AgentWebsite : WebsiteStudio.BrokerWebsite,
				AutoActivateEnabled = autoActivateEnabled,
				UseMediaInRandomOrder = useMediaInRandomOrder,
				ListingSource = listingSource ?? ListingSource.AgentListings,
				ListingsQueryContext = new ListingsQueryContext
				{
					IsAgent = isAgent,
					ContextAccountHierarchies = new List<string>()
				},
				IdRun = 42,
				BackgroundListingSlideCount = 10,
				FallbackListingCount = 10,
				ActiveSlidesCount = activeSlidesCount,
				ListingSlidesCount = listingSlidesCount
			};

		/// <summary>Adds an existing listing slide to the fake table and returns its id.</summary>
		protected int GivenListingSlide(string idListing, string slideOrigin = null, int orderNo = 1)
		{
			var slideInfo = new SlideInfo
			{
				IdSlide = _nextIdSlide++,
				IdListing = idListing,
				Title = idListing,
				Type = ListingType,
				Active = SlideActiveFlag.Active,
				OrderNo = orderNo,
				SlideOrigin = slideOrigin ?? SlideOrigin.AgentSelected
			};
			slidesInDb.Add(slideInfo);
			return slideInfo.IdSlide;
		}

		/// <summary>Adds a non-listing slide, which unlike listing slides may be inactive.</summary>
		protected int GivenOtherSlide(string type = CustomType, bool active = true, int orderNo = 1)
		{
			var slideInfo = new SlideInfo
			{
				IdSlide = _nextIdSlide++,
				Title = type,
				Type = type,
				Active = active ? SlideActiveFlag.Active : SlideActiveFlag.Inactive,
				OrderNo = orderNo,
				SlideOrigin = SlideOrigin.AgentSelected
			};
			slidesInDb.Add(slideInfo);
			return slideInfo.IdSlide;
		}

		/// <summary>The feed as the nightly sync reads it - through an explicit query context.</summary>
		protected void GivenFeed(params ListingES[] listings)
			=> listingsBL
				.Setup(bl => bl.GetExclusiveListingsFeedAsync(It.IsAny<ListingsQueryContext>()))
				.ReturnsAsync(listings.ToList());

		/// <summary>The feed as the UI reads it - for the ambient (logged-in) user, no context.</summary>
		protected void GivenUserFeed(params ListingES[] listings)
			=> listingsBL
				.Setup(bl => bl.GetExclusiveListingsFeedAsync())
				.ReturnsAsync(listings.ToList());


		/// <summary>The brokerage feed, for a BrokerListings-sourced carousel.</summary>
		protected void GivenBrokerageFeed(params ListingES[] listings)
			=> listingsBL
				.Setup(bl => bl.GetBrokerListingsFeedAsync())
				.ReturnsAsync(listings.ToList());

		/// <summary>
		/// The logged-in user the studio methods take. If ApplicationUser cannot be built with an
		/// initializer in this codebase, this is the one place to change.
		/// </summary>
		protected static ApplicationUser BuildUser(bool isBroker = false)
			=> new ApplicationUser
			{
				IdAppUser = IdAppUser,
				RecordType = isBroker ? RecordType.Broker : RecordType.Agent
			};

		/// <summary>The fake table, as the business layer sees it, ordered like the carousel.</summary>
		protected List<SlideInfo> ActiveSlidesInOrder()
			=> slidesInDb.Where(slide => slide.Active == SlideActiveFlag.Active).OrderBy(slide => slide.OrderNo).ToList();

		protected void GivenSnapshot(params string[] idListings)
			=> feedSnapshotDAL
				.Setup(dal => dal.GetLatestSnapshotAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(idListings.ToList());

		/// <summary>No snapshot at all - the user has never been seen before.</summary>
		protected void GivenNoSnapshot()
			=> feedSnapshotDAL
				.Setup(dal => dal.GetLatestSnapshotAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync((IEnumerable<string>)null);

		protected void GivenFallbackListings(params ListingES[] listings)
			=> listingsBL
				.Setup(bl => bl.GetFallbackBrokerListingsFeedAsync(It.IsAny<ListingsQueryContext>(), It.IsAny<int>()))
				.ReturnsAsync(listings.ToList());

		protected static ListingES BuildListing(string idListing, bool withImage = true)
			=> new ListingES
			{
				IdListing = idListing,
				AddrDisplay = $"{idListing} Main Street",
				AddrCity = "Testville",
				AddrStateAbbr = "TS",
				Photos = withImage
					? new List<KeyValuePair<int, string>> { new KeyValuePair<int, string>(0, $"https://images/{idListing}.jpg") }
					: new List<KeyValuePair<int, string>>()
			};

		protected SlideInfo SlideFor(string idListing)
			=> slidesInDb.FirstOrDefault(slide => slide.IdListing == idListing);

		protected bool SlideExists(string idListing)
			=> slidesInDb.Any(slide => slide.IdListing == idListing);

		// ---- fake table behaviour --------------------------------------------

		/// <summary>The shared studio operations, wired to the fake table. Same for both studios.</summary>
		private void SetupStudio<TDal>(Mock<TDal> dal) where TDal : class, IWebsiteMediaCarouselDAL
		{
			dal.Setup(d => d.GetSlidesAsync(It.IsAny<int>(), It.IsAny<string>()))
				.ReturnsAsync((int idAppUser, string type) => ReadSlides(type));

			// The sync's read: the same rows, without the broker procedure's trial-visit side effect.
			dal.Setup(d => d.GetSlidesReadOnlyAsync(It.IsAny<int>(), It.IsAny<string>()))
				.ReturnsAsync((int idAppUser, string type) => ReadSlides(type));

			dal.Setup(d => d.SaveSlidesAsync(It.IsAny<int>(), It.IsAny<IEnumerable<SlideInfo>>()))
				.ReturnsAsync((int idAppUser, IEnumerable<SlideInfo> slideInfos) => SaveSlides(slideInfos));

			dal.Setup(d => d.DeleteSlideAsync(It.IsAny<int>(), It.IsAny<int>()))
				.ReturnsAsync((int idAppUser, int idSlide) => slidesInDb.RemoveAll(slide => slide.IdSlide == idSlide));

			// Bulk delete behaves like the stored procedure: removes what matches, reports how many.
			dal.Setup(d => d.DeleteSlidesAsync(It.IsAny<int>(), It.IsAny<IEnumerable<int>>()))
				.ReturnsAsync((int idAppUser, IEnumerable<int> idSlides) => DeleteSlides(idSlides));

			dal.Setup(d => d.GetDisplayOptionAsync(It.IsAny<int>()))
				.ReturnsAsync(() => displayOption);

			dal.Setup(d => d.SetDisplayOptionAsync(It.IsAny<int>(), It.IsAny<DisplayOptionInfo>()))
				.ReturnsAsync(1);

			// The feed-check flags. Auto-activate reads the display option's flag, as the agent studio's
			// procedure does; tests flip displayOption.AutoActivate to arrange it.
			dal.Setup(d => d.GetAutoActivateNewListingSlidesAsync(It.IsAny<int>()))
				.ReturnsAsync(() => displayOption.AutoActivate ?? false);
			dal.Setup(d => d.SetAutoActivateNewListingSlidesAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(1);
			dal.Setup(d => d.GetHasNewListingsBeenAddedAsync(It.IsAny<int>()))
				.ReturnsAsync(false);
			dal.Setup(d => d.SetHasNewListingsBeenAddedAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(1);
		}

		private List<SlideInfo> ReadSlides(string type)
			=> slidesInDb
				.Where(slide => string.IsNullOrWhiteSpace(type) || slide.Type == type)
				.Select(Clone)
				.ToList();

		private int DeleteSlides(IEnumerable<int> idSlides)
		{
			var ids = new HashSet<int>(idSlides);
			return slidesInDb.RemoveAll(slide => ids.Contains(slide.IdSlide));
		}

		private int SaveSlides(IEnumerable<SlideInfo> slideInfos)
		{
			var incoming = slideInfos.ToList();
			var affected = 0;

			// Mirrors the stored procedure: a batch is either all inserts or all updates, decided
			// by whether any row carries an id.
			if (incoming.Any(slideInfo => slideInfo.IdSlide > 0))
			{
				foreach (var slideInfo in incoming.Where(slideInfo => slideInfo.IdSlide > 0))
				{
					var existing = slidesInDb.FirstOrDefault(slide => slide.IdSlide == slideInfo.IdSlide);
					if (existing == null)
					{
						continue;
					}

					existing.IdListing = slideInfo.IdListing;
					existing.Title = slideInfo.Title;
					existing.Type = slideInfo.Type;
					existing.Active = slideInfo.Active;
					existing.ImageUrl = slideInfo.ImageUrl;
					existing.OrderNo = slideInfo.OrderNo;
					existing.Location = slideInfo.Location;
					existing.SlideOrigin = slideInfo.SlideOrigin;
					affected++;
				}

				return affected;
			}

			foreach (var slideInfo in incoming)
			{
				var inserted = Clone(slideInfo);
				inserted.IdSlide = _nextIdSlide++;
				inserted.SlideOrigin = string.IsNullOrWhiteSpace(inserted.SlideOrigin)
					? SlideOrigin.AgentSelected
					: inserted.SlideOrigin;
				slidesInDb.Add(inserted);
				affected++;
			}

			return affected;
		}

		private static SlideInfo Clone(SlideInfo slideInfo)
			=> new SlideInfo
			{
				IdSlide = slideInfo.IdSlide,
				IdListing = slideInfo.IdListing,
				Title = slideInfo.Title,
				Active = slideInfo.Active,
				ClickThroughLink = slideInfo.ClickThroughLink,
				ImageUrl = slideInfo.ImageUrl,
				VideoUrl = slideInfo.VideoUrl,
				Type = slideInfo.Type,
				OrderNo = slideInfo.OrderNo,
				Location = slideInfo.Location,
				SlideOrigin = slideInfo.SlideOrigin
			};
	}
}
