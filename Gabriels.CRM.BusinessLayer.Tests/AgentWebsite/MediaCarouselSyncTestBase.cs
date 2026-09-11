using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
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

		public Mock<IMediaCarouselDAL> mediaCarouselDAL;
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

			mediaCarouselDAL = new Mock<IMediaCarouselDAL>();
			listingsBL = new Mock<IListingsBL>();
			adminToolBL = new Mock<IAdminToolBL>();
			websiteManagementDAL = new Mock<IWebsiteManagementDAL>();
			feedSnapshotDAL = new Mock<IFeedSnapshotDAL>();

			mediaCarouselDAL
				.Setup(dal => dal.GetSlidesAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>()))
				.ReturnsAsync((int idAppUser, string type, bool isAgent) => slidesInDb
					.Where(slide => string.IsNullOrWhiteSpace(type) || slide.Type == type)
					.Select(Clone)
					.ToList());

			mediaCarouselDAL
				.Setup(dal => dal.SaveSlidesAsync(It.IsAny<int>(), It.IsAny<IEnumerable<SlideInfo>>(), It.IsAny<bool>()))
				.ReturnsAsync((int idAppUser, IEnumerable<SlideInfo> slideInfos, bool isAgent) => SaveSlides(slideInfos));

			mediaCarouselDAL
				.Setup(dal => dal.DeleteSlideAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync((int idAppUser, int idSlide, bool isAgent) =>
					slidesInDb.RemoveAll(slide => slide.IdSlide == idSlide));

			// Bulk delete behaves like the stored procedure: removes what matches, reports how many.
			mediaCarouselDAL
				.Setup(dal => dal.DeleteSlidesAsync(It.IsAny<int>(), It.IsAny<IEnumerable<int>>(), It.IsAny<bool>()))
				.ReturnsAsync((int idAppUser, IEnumerable<int> idSlides, bool isAgent) =>
				{
					var ids = new HashSet<int>(idSlides);
					return slidesInDb.RemoveAll(slide => ids.Contains(slide.IdSlide));
				});

			mediaCarouselDAL
				.Setup(dal => dal.SlidesActivationByIdAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(1);

			mediaCarouselDAL
				.Setup(dal => dal.GetDisplayOptionAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(() => displayOption);

			mediaCarouselDAL
				.Setup(dal => dal.SetDisplayOptionAsync(It.IsAny<int>(), It.IsAny<DisplayOptionInfo>(), It.IsAny<bool>()))
				.ReturnsAsync(1);

			feedSnapshotDAL
				.Setup(dal => dal.SaveSnapshotAsync(It.IsAny<int>(), It.IsAny<bool>(),
					It.IsAny<System.DateTime>(), It.IsAny<IEnumerable<string>>()))
				.ReturnsAsync((int idAppUser, bool isAgent, System.DateTime date, IEnumerable<string> idListings) =>
				{
					savedSnapshot = idListings.ToList();
					return savedSnapshot.Count;
				});

			mediaCarouselBL = new MediaCarouselBL(mediaCarouselDAL.Object, listingsBL.Object,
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
				Active = "Y",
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
				Active = active ? "Y" : "N",
				OrderNo = orderNo,
				SlideOrigin = SlideOrigin.AgentSelected
			};
			slidesInDb.Add(slideInfo);
			return slideInfo.IdSlide;
		}

		protected void GivenFeed(params ListingES[] listings)
			=> listingsBL
				.Setup(bl => bl.GetExclusiveListingsFeedAsync(It.IsAny<ListingsQueryContext>()))
				.ReturnsAsync(listings.ToList());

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
