using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The UI-triggered feed check, in both website studios. It reads and writes the same snapshot
	/// table as the nightly sync, keyed by studio, so the two agree on the baseline: if the UI wrote
	/// one place and the sync read another, each would keep detecting the same listings as new.
	/// </summary>
	[TestFixture]
	public class MediaCarouselCheckNewFeedListingsTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
			displayOption.AutoActivate = true;
			GivenUserFeed();
		}

		// ---- what the check does ----

		[Test]
		public async Task Test_CheckNewFeedListings_WhenListingIsNewSinceSnapshot_CreatesTheSlideActive()
		{
			//Arrange
			GivenUserFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(BuildUser());

			//Assert
			Assert.IsTrue(result);
			Assert.IsTrue(SlideExists("NEW"));
			Assert.AreEqual(SlideActiveFlag.Active, SlideFor("NEW").Active, "listing slides have no inactive state");
			Assert.AreEqual(SlideOrigin.AutoActivated, SlideFor("NEW").SlideOrigin);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenListingWasInSnapshot_CreatesNothing_AndStillCompletes()
		{
			//Arrange
			GivenUserFeed(BuildListing("SEEN"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(BuildUser());

			//Assert
			Assert.IsTrue(result, "completed - nothing new is not a failure");
			Assert.IsEmpty(slidesInDb);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenAutoActivateIsOff_DoesNothing_AndStillCompletes()
		{
			//Arrange
			displayOption.AutoActivate = false;
			GivenUserFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(BuildUser());

			//Assert
			Assert.IsTrue(result);
			Assert.IsEmpty(slidesInDb);
			listingsBL.Verify(bl => bl.GetExclusiveListingsFeedAsync(), Times.Never, "the feed is not even read");
		}

		[Test]
		public async Task Test_CheckNewFeedListings_Always_WritesTheFeedBackAsTheSnapshot()
		{
			//Arrange
			GivenUserFeed(BuildListing("L1"), BuildListing("L2"));
			GivenSnapshot("L1");

			//Act
			await mediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(BuildUser());

			//Assert
			CollectionAssert.AreEquivalent(new[] { "L1", "L2" }, savedSnapshot);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenNewSlidesAreCreated_PositionsThemUnderTheOrderNoModel()
		{
			//Arrange
			// A lone active slide sitting at 4 is healed to 1; the new slide lands at 2.
			GivenListingSlide("EXISTING", orderNo: 4);
			GivenUserFeed(BuildListing("EXISTING"), BuildListing("NEW"));
			GivenSnapshot("EXISTING");

			//Act
			await mediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(BuildUser());

			//Assert
			Assert.AreEqual(1, SlideFor("EXISTING").OrderNo);
			Assert.AreEqual(2, SlideFor("NEW").OrderNo);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_WhenSeveralNewSlides_GivesThemDistinctContiguousOrderNumbers()
		{
			//Arrange
			GivenUserFeed(BuildListing("N1"), BuildListing("N2"), BuildListing("N3"));
			GivenSnapshot("SEEN");

			//Act
			await mediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(BuildUser());

			//Assert
			CollectionAssert.AreEquivalent(new[] { 1, 2, 3 }, slidesInDb.Select(slide => slide.OrderNo));
		}

		// ---- the studio decides the snapshot ----

		[Test]
		public async Task Test_CheckNewFeedListings_AgentStudio_ReadsAndWritesTheAgentSnapshot()
		{
			//Arrange
			GivenUserFeed(BuildListing("L1"));
			GivenSnapshot("L1");

			//Act
			await mediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(BuildUser());

			//Assert
			feedSnapshotDAL.Verify(dal => dal.GetLatestSnapshotAsync(IdAppUser, true), Times.Once);
			feedSnapshotDAL.Verify(dal => dal.SaveSnapshotAsync(IdAppUser, true,
				It.IsAny<DateTime>(), It.IsAny<IEnumerable<string>>()), Times.Once);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_BrokerStudio_ReadsAndWritesTheBrokerSnapshot()
		{
			//Arrange
			GivenUserFeed(BuildListing("L1"));
			GivenSnapshot("L1");

			//Act
			await mediaCarouselBL.CheckBrokerWebsiteNewFeedListingsAsync(BuildUser(isBroker: true));

			//Assert
			feedSnapshotDAL.Verify(dal => dal.GetLatestSnapshotAsync(IdAppUser, false), Times.Once);
			feedSnapshotDAL.Verify(dal => dal.SaveSnapshotAsync(IdAppUser, false,
				It.IsAny<DateTime>(), It.IsAny<IEnumerable<string>>()), Times.Once);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_BrokerStudio_ReadsTheFlagFromTheBrokerStudio()
		{
			//Arrange
			GivenUserFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			await mediaCarouselBL.CheckBrokerWebsiteNewFeedListingsAsync(BuildUser(isBroker: true));

			//Assert
			brokerWebsiteDAL.Verify(dal => dal.GetAutoActivateNewListingSlidesAsync(IdAppUser), Times.Once);
			agentWebsiteDAL.Verify(dal => dal.GetAutoActivateNewListingSlidesAsync(It.IsAny<int>()), Times.Never);
		}

		[Test]
		public async Task Test_CheckNewFeedListings_BrokerStudio_RefusesAnAgent()
		{
			//Arrange
			GivenUserFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckBrokerWebsiteNewFeedListingsAsync(BuildUser(isBroker: false));

			//Assert
			Assert.IsFalse(result);
			Assert.IsEmpty(slidesInDb);
			feedSnapshotDAL.Verify(dal => dal.SaveSnapshotAsync(It.IsAny<int>(), It.IsAny<bool>(),
				It.IsAny<DateTime>(), It.IsAny<IEnumerable<string>>()), Times.Never);
		}
	}
}
