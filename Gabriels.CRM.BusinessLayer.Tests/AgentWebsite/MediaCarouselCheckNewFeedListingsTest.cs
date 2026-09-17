using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The broker UI path, which now reads and writes the same snapshot table as the nightly sync
	/// instead of the FeedListingIds column.
	/// </summary>
	/// <remarks>
	/// Both paths must agree on the baseline: if the UI wrote one place and the sync read another,
	/// each would keep detecting the same listings as new.
	/// </remarks>
	[TestFixture]
	public class MediaCarouselCheckNewFeedListingsTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();

			brokerWebsiteDAL
				.Setup(dal => dal.GetAutoActivateNewListingSlidesAsync(It.IsAny<int>()))
				.ReturnsAsync(true);
			brokerWebsiteDAL
				.Setup(dal => dal.GetLastFeedListingIdsCheckUtcAsync(It.IsAny<int>()))
				.ReturnsAsync((DateTime?)null);
			brokerWebsiteDAL
				.Setup(dal => dal.SetLastFeedListingIdsCheckUtcAsync(It.IsAny<int>(), It.IsAny<DateTime>()))
				.ReturnsAsync(1);
			brokerWebsiteDAL
				.Setup(dal => dal.SetHasNewListingsBeenAddedAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(1);

			listingsBL
				.Setup(bl => bl.GetExclusiveListingsFeedAsync())
				.ReturnsAsync(new List<ListingES>());
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenListingIsNewSinceSnapshot_CreatesTheSlide()
		{
			//Arrange
			GivenUiFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckNewFeedListings(IdAppUser);

			//Assert
			Assert.IsTrue(result);
			Assert.IsTrue(SlideExists("NEW"));
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenListingWasInSnapshot_CreatesNothing()
		{
			//Arrange
			GivenUiFeed(BuildListing("SEEN"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckNewFeedListings(IdAppUser);

			//Assert
			Assert.IsFalse(result);
			Assert.IsEmpty(slidesInDb);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_Always_WritesTheFeedBackAsTheSnapshot()
		{
			//Arrange
			GivenUiFeed(BuildListing("L1"), BuildListing("L2"));
			GivenSnapshot("L1");

			//Act
			await mediaCarouselBL.CheckNewFeedListings(IdAppUser);

			//Assert
			CollectionAssert.AreEquivalent(new[] { "L1", "L2" }, savedSnapshot);
			feedSnapshotDAL.Verify(dal => dal.SaveSnapshotAsync(IdAppUser, false,
				It.IsAny<DateTime>(), It.IsAny<IEnumerable<string>>()), Times.Once);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_Always_ReadsTheBrokerSnapshot()
		{
			//Arrange
			// isAgent false - the brokerage snapshot is keyed by website, and the stored procedure
			// resolves that from the app user.
			GivenUiFeed(BuildListing("L1"));
			GivenSnapshot("L1");

			//Act
			await mediaCarouselBL.CheckNewFeedListings(IdAppUser);

			//Assert
			feedSnapshotDAL.Verify(dal => dal.GetLatestSnapshotAsync(IdAppUser, false), Times.Once);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenNewSlidesAreCreated_GivesThemAnOrderNo()
		{
			//Arrange
			// The defect this replaces: new slides were saved without an OrderNo, so they all landed
			// on 0 and jumped ahead of the whole carousel. Under the OrderNo model the carousel is
			// also healed on the way: a lone active slide sitting at 4 becomes 1, and the new one 2.
			GivenListingSlide("EXISTING", orderNo: 4);
			GivenUiFeed(BuildListing("EXISTING"), BuildListing("NEW"));
			GivenSnapshot("EXISTING");

			//Act
			await mediaCarouselBL.CheckNewFeedListings(IdAppUser);

			//Assert
			Assert.AreEqual(1, SlideFor("EXISTING").OrderNo);
			Assert.AreEqual(2, SlideFor("NEW").OrderNo);
			Assert.AreEqual("Y", SlideFor("NEW").Active, "created active - no save-then-activate step any more");
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenSeveralNewSlides_GivesThemDistinctOrderNumbers()
		{
			//Arrange
			GivenUiFeed(BuildListing("N1"), BuildListing("N2"), BuildListing("N3"));
			GivenSnapshot("SEEN");

			//Act
			await mediaCarouselBL.CheckNewFeedListings(IdAppUser);

			//Assert
			var orderNumbers = slidesInDb.Select(slide => slide.OrderNo).ToList();
			Assert.AreEqual(3, orderNumbers.Distinct().Count());
			CollectionAssert.DoesNotContain(orderNumbers, 0);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenAutoActivateIsOff_CreatesNothing()
		{
			//Arrange
			brokerWebsiteDAL
				.Setup(dal => dal.GetAutoActivateNewListingSlidesAsync(It.IsAny<int>()))
				.ReturnsAsync(false);
			GivenUiFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckNewFeedListings(IdAppUser);

			//Assert
			Assert.IsFalse(result);
			Assert.IsEmpty(slidesInDb);
		}

		[Test]
		public async Task Test_CheckNewFeedListingsThrottled_WhenCheckedRecently_SkipsTheFeedEntirely()
		{
			//Arrange
			brokerWebsiteDAL
				.Setup(dal => dal.GetLastFeedListingIdsCheckUtcAsync(It.IsAny<int>()))
				.ReturnsAsync(DateTime.UtcNow.AddMinutes(-1));
			GivenUiFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckNewFeedListingsThrottled(IdAppUser);

			//Assert
			Assert.IsFalse(result);
			listingsBL.Verify(bl => bl.GetExclusiveListingsFeedAsync(), Times.Never);
			feedSnapshotDAL.Verify(dal => dal.SaveSnapshotAsync(It.IsAny<int>(), It.IsAny<bool>(),
				It.IsAny<DateTime>(), It.IsAny<IEnumerable<string>>()), Times.Never);
		}

		[Test]
		public async Task Test_CheckNewFeedListingsThrottled_WhenThrottleHasExpired_RunsTheCheck()
		{
			//Arrange
			brokerWebsiteDAL
				.Setup(dal => dal.GetLastFeedListingIdsCheckUtcAsync(It.IsAny<int>()))
				.ReturnsAsync(DateTime.UtcNow.AddHours(-2));
			GivenUiFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			await mediaCarouselBL.CheckNewFeedListingsThrottled(IdAppUser);

			//Assert
			listingsBL.Verify(bl => bl.GetExclusiveListingsFeedAsync(), Times.Once);
		}

		/// <summary>The UI path uses the parameterless overload - there is an ambient user there.</summary>
		private void GivenUiFeed(params ListingES[] listings)
			=> listingsBL
				.Setup(bl => bl.GetExclusiveListingsFeedAsync())
				.ReturnsAsync(listings.ToList());
	}
}
