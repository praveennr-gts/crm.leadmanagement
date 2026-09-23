using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Moq;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The rule that switches Auto Activate back on when an agent runs out of listing slides.
	/// </summary>
	/// <remarks>
	/// Agents only. A broker's flag is a deliberate setting - if the system flipped it back on,
	/// a brokerage deliberately opted out of auto-activation would silently opt back in the first
	/// night its listing slides hit zero.
	/// </remarks>
	[TestFixture]
	public class MediaCarouselAutoActivateReEnableTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenAgentRunsOutOfListingSlides_ReEnablesAutoActivate()
		{
			//Arrange
			GivenListingSlide("LAST_ONE");
			GivenFeed();
			GivenSnapshot("LAST_ONE");
			GivenFallbackListings();
			var context = BuildContext(isAgent: true, autoActivateEnabled: false,
				activeSlidesCount: 1, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.IsTrue(outcome.AutoActivateReEnabled);
			Assert.IsTrue(outcome.AuditEntries.Any(entry =>
				entry.ActionType == SyncActionTypes.AutoActivateReEnabled));
			agentWebsiteDAL.Verify(dal => dal.SetDisplayOptionAsync(IdAppUser,
				It.Is<DisplayOptionInfo>(option => option.AutoActivate == true)), Times.Once);
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenBrokerRunsOutOfListingSlides_LeavesAutoActivateAlone()
		{
			//Arrange
			GivenListingSlide("LAST_ONE");
			GivenFeed();
			GivenSnapshot("LAST_ONE");
			GivenFallbackListings();
			var context = BuildContext(isAgent: false, autoActivateEnabled: false,
				activeSlidesCount: 1, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.IsFalse(outcome.AutoActivateReEnabled);
			agentWebsiteDAL.Verify(dal => dal.SetDisplayOptionAsync(It.IsAny<int>(),
				It.IsAny<DisplayOptionInfo>()), Times.Never);
			brokerWebsiteDAL.Verify(dal => dal.SetDisplayOptionAsync(It.IsAny<int>(),
				It.IsAny<DisplayOptionInfo>()), Times.Never);
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenAgentStillHasListingSlides_DoesNotReEnable()
		{
			//Arrange
			GivenListingSlide("KEEP");
			GivenFeed(BuildListing("KEEP"));
			GivenSnapshot("KEEP");
			var context = BuildContext(isAgent: true, autoActivateEnabled: false,
				activeSlidesCount: 1, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.IsFalse(outcome.AutoActivateReEnabled);
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenAutoActivateAlreadyOn_DoesNotWriteTheFlagAgain()
		{
			//Arrange
			GivenListingSlide("LAST_ONE");
			GivenFeed();
			GivenSnapshot("LAST_ONE");
			GivenFallbackListings();
			var context = BuildContext(isAgent: true, autoActivateEnabled: true,
				activeSlidesCount: 1, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.IsFalse(outcome.AutoActivateReEnabled);
			agentWebsiteDAL.Verify(dal => dal.SetDisplayOptionAsync(It.IsAny<int>(),
				It.IsAny<DisplayOptionInfo>()), Times.Never);
			brokerWebsiteDAL.Verify(dal => dal.SetDisplayOptionAsync(It.IsAny<int>(),
				It.IsAny<DisplayOptionInfo>()), Times.Never);
		}

		[Test]
		public async Task Test_SyncListingSlidesAsync_WhenReEnabledMidPass_ActivatesInTheSameRun()
		{
			//Arrange
			// Cleanup empties the carousel and switches the flag on; the user becomes eligible for
			// activation immediately rather than waiting for tomorrow.
			GivenListingSlide("GONE");
			GivenFeed(BuildListing("NEW"));
			GivenSnapshot("GONE");
			var context = BuildContext(isAgent: true, autoActivateEnabled: false,
				activeSlidesCount: 1, listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.IsTrue(outcome.AutoActivateReEnabled);
			Assert.AreEqual(1, outcome.AutoActivatedSlideIds.Count);
			Assert.IsTrue(SlideExists("NEW"));
		}
	}
}
