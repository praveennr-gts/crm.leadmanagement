using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// Agent and brokerage listings are never mixed: once the agent's own listings arrive, every
	/// brokerage-sourced slide goes.
	/// </summary>
	[TestFixture]
	public class MediaCarouselMutualExclusivityTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
		}

		[Test]
		public async Task Test_EnforceMutualExclusivityAsync_WhenBrokerFallbackSlidesExist_RemovesThem()
		{
			//Arrange
			var idFallbackSlide = GivenListingSlide("B1", SlideOrigin.BrokerFallback);
			GivenListingSlide("A1", SlideOrigin.AgentSelected);
			var context = BuildContext(activeSlidesCount: 2, listingSlidesCount: 2);
			var outcome = new UserSyncOutcome { IdAppUser = IdAppUser, IsAgent = true };

			//Act
			var result = await mediaCarouselBL.EnforceMutualExclusivityAsync(context, outcome);

			//Assert
			Assert.IsTrue(result);
			Assert.AreEqual(new[] { idFallbackSlide }, outcome.MutualExclusivitySlideIds.ToArray());
			Assert.IsFalse(SlideExists("B1"));
			Assert.IsTrue(SlideExists("A1"));
		}

		[Test]
		public async Task Test_EnforceMutualExclusivityAsync_WhenInheritedSlidesExist_RemovesThemToo()
		{
			//Arrange
			// Seeded from the brokerage's default agent at creation - brokerage-sourced either way.
			GivenListingSlide("I1", SlideOrigin.InheritedFromDefaultAgent);
			var context = BuildContext(activeSlidesCount: 1, listingSlidesCount: 1);
			var outcome = new UserSyncOutcome { IdAppUser = IdAppUser, IsAgent = true };

			//Act
			await mediaCarouselBL.EnforceMutualExclusivityAsync(context, outcome);

			//Assert
			Assert.AreEqual(1, outcome.MutualExclusivitySlideIds.Count);
			Assert.IsFalse(SlideExists("I1"));
		}

		[Test]
		public async Task Test_EnforceMutualExclusivityAsync_WhenSourceIsBrokerListings_DoesNothing()
		{
			//Arrange
			// The carousel is deliberately showing brokerage listings, so there is nothing to enforce.
			GivenListingSlide("B1", SlideOrigin.BrokerFallback);
			var context = BuildContext(listingSource: ListingSource.BrokerListings,
				activeSlidesCount: 1, listingSlidesCount: 1);
			var outcome = new UserSyncOutcome { IdAppUser = IdAppUser, IsAgent = true };

			//Act
			var result = await mediaCarouselBL.EnforceMutualExclusivityAsync(context, outcome);

			//Assert
			Assert.IsFalse(result);
			Assert.IsTrue(SlideExists("B1"));
		}

		[Test]
		public async Task Test_EnforceMutualExclusivityAsync_WhenOnlyAgentSlidesExist_DoesNothing()
		{
			//Arrange
			GivenListingSlide("A1", SlideOrigin.AgentSelected);
			var context = BuildContext(activeSlidesCount: 1, listingSlidesCount: 1);
			var outcome = new UserSyncOutcome { IdAppUser = IdAppUser, IsAgent = true };

			//Act
			var result = await mediaCarouselBL.EnforceMutualExclusivityAsync(context, outcome);

			//Assert
			Assert.IsFalse(result);
			Assert.IsEmpty(outcome.MutualExclusivitySlideIds);
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenAgentListingsArrive_ClearsTheFallbackSlides()
		{
			//Arrange
			// The carousel was on fallback; the agent now has a listing of their own.
			GivenListingSlide("B1", SlideOrigin.BrokerFallback);
			GivenFeed(BuildListing("A_NEW"));
			GivenSnapshot("SEEN");
			var context = BuildContext(autoActivateEnabled: true, activeSlidesCount: 1, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.AreEqual(1, outcome.AutoActivatedSlideIds.Count);
			Assert.AreEqual(1, outcome.MutualExclusivitySlideIds.Count);
			Assert.IsFalse(SlideExists("B1"));
			Assert.IsTrue(SlideExists("A_NEW"));
			Assert.IsTrue(outcome.AuditEntries.Any(entry =>
				entry.ActionType == SyncActionTypes.MutualExclusivityCleanup));
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenNothingWasActivated_LeavesFallbackSlidesInPlace()
		{
			//Arrange
			// Nothing new arrived, so the fallback slides are still the only thing running.
			GivenListingSlide("B1", SlideOrigin.BrokerFallback);
			GivenFeed(BuildListing("B1"));
			GivenSnapshot("B1");
			var context = BuildContext(autoActivateEnabled: true, activeSlidesCount: 1, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.IsEmpty(outcome.MutualExclusivitySlideIds);
			Assert.IsTrue(SlideExists("B1"));
		}
	}
}
