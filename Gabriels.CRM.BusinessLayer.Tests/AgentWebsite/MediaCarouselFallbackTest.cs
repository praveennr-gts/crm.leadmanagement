using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Moq;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The brokerage fallback, which fills a carousel that would otherwise publish nothing.
	/// </summary>
	[TestFixture]
	public class MediaCarouselFallbackTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenNoActiveSlidesRemain_AppliesTheFallback()
		{
			//Arrange
			GivenListingSlide("GONE");
			GivenFeed();
			GivenSnapshot("GONE");
			GivenFallbackListings(BuildListing("B1"), BuildListing("B2"));
			var context = BuildContext(activeSlidesCount: 1, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.AreEqual(2, outcome.FallbackSlideIds.Count);
			Assert.AreEqual(SlideOrigin.BrokerFallback, SlideFor("B1").SlideOrigin);
			Assert.AreEqual(SlideActiveFlag.Active, SlideFor("B1").Active);
			Assert.IsTrue(outcome.AuditEntries.Any(entry =>
				entry.ActionType == SyncActionTypes.FallbackApplied));
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenAnActiveSlideOfAnotherTypeRemains_DoesNotFallBack()
		{
			//Arrange
			// The carousel still runs something - an active custom slide - so it is not empty.
			GivenListingSlide("GONE");
			GivenOtherSlide(active: true);
			GivenFeed();
			GivenSnapshot("GONE");
			GivenFallbackListings(BuildListing("B1"));
			var context = BuildContext(activeSlidesCount: 2, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.IsEmpty(outcome.FallbackSlideIds);
			listingsBL.Verify(bl => bl.GetFallbackBrokerListingsFeedAsync(
				It.IsAny<ListingsQueryContext>(), It.IsAny<int>()), Times.Never);
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenOnlyInactiveSlidesRemain_FallsBack()
		{
			//Arrange
			// Slides exist, but none of them are active, so the website would publish an empty
			// carousel. That is the case the fallback is for.
			GivenOtherSlide(active: false);
			GivenFeed();
			GivenSnapshot("SEEN");
			GivenFallbackListings(BuildListing("B1"));
			var context = BuildContext(activeSlidesCount: 0, listingSlidesCount: 0);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.AreEqual(1, outcome.FallbackSlideIds.Count);
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenFallbackReturnsNothing_RaisesAnAlert()
		{
			//Arrange
			// Every brokerage candidate was unusable. Alert rather than publish an empty carousel.
			GivenFeed();
			GivenSnapshot("SEEN");
			GivenFallbackListings();
			var context = BuildContext(activeSlidesCount: 0, listingSlidesCount: 0);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.IsEmpty(outcome.FallbackSlideIds);
			CollectionAssert.Contains(outcome.Alerts, SyncAlertTypes.FallbackProducedNoSlides);
		}

		[Test]
		public async Task Test_ApplyBrokerFallbackAsync_WhenCalledDirectly_ActivatesEverythingReturned()
		{
			//Arrange
			// The agent creation flow calls this directly, so it has to work outside a full sync.
			GivenFallbackListings(BuildListing("B1"), BuildListing("B2"), BuildListing("B3"));
			var context = BuildContext(activeSlidesCount: 0, listingSlidesCount: 0);
			var outcome = new UserSyncOutcome { IdAppUser = IdAppUser, IsAgent = true };

			//Act
			var result = await mediaCarouselBL.ApplyBrokerFallbackAsync(context, outcome);

			//Assert
			Assert.IsTrue(result);
			Assert.AreEqual(3, outcome.FallbackSlideIds.Count);
			Assert.AreEqual(3, context.ActiveSlidesCount);
		}

		[Test]
		public async Task Test_ApplyBrokerFallbackAsync_Always_RequestsTheConfiguredCount()
		{
			//Arrange
			GivenFallbackListings(BuildListing("B1"));
			var context = BuildContext(activeSlidesCount: 0, listingSlidesCount: 0);
			context.FallbackListingCount = 7;

			//Act
			await mediaCarouselBL.ApplyBrokerFallbackAsync(context, new UserSyncOutcome());

			//Assert
			listingsBL.Verify(bl => bl.GetFallbackBrokerListingsFeedAsync(
				It.IsAny<ListingsQueryContext>(), 7), Times.Once);
		}
	}
}
